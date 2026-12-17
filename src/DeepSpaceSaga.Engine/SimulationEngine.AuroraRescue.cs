using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    // Loading an earlier slot can fork a second evacuation within the same campaign.
    public string? RescueIdentity
    {
        get
        {
            lock (_worldStateLock)
            {
                if (_demoCampaign.AuroraRescue is not { } transfer || _scenarioContext is not { } context) return null;
                if (_demoDefinitions.ChapterOne)
                {
                    var key = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new
                    {
                        transfer,
                        context.BranchKind,
                        context.StoryVersion,
                        _demoCampaign.Confinement,
                        _demoCampaign.Lieutenant
                    });
                    return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(key));
                }
                var stamp = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(new
                {
                    transfer,
                    context.BranchKind,
                    context.StoryVersion,
                    Receipt = context.AppliedEventIds.LastOrDefault(),
                    Time = _demoCampaign.PilotMemorial.First(m => m.BattleId == "evacuation/" + transfer.BattleId).GameTimeMs
                });
                return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stamp));
            }
        }
    }

    public ScenarioContext? RescueOrigin
    {
        get { lock (_worldStateLock) return _demoCampaign.AuroraRescue == null ? null : _scenarioContext; }
    }

    public bool MatchesRescueOrigin(string scenarioId, string campaignRunId, string branchKind, int storyVersion)
    {
        lock (_worldStateLock)
        {
            if (_scenarioContext is not { ScenarioId: "aurora", ArrivalReached: false } scope || scenarioId != scope.ScenarioId ||
            scope.CampaignRunId != campaignRunId || scope.BranchKind != branchKind || scope.StoryVersion != storyVersion ||
            _demoCampaign.AuroraRescue is not { } record || _dialogue.Active != null || PlayerCredits != 0 ||
            _clock.Speed != SimulationSpeed.Speed0 || _processedSimulationTimeMs != record.MotionMs ||
            _demoDefinitions.ChapterOne && (_demoCampaign.Lieutenant == null || _demoCampaign.Knowledge == null ||
                record.CaptainId != LieutenantId || record.RunId != scope.CampaignRunId || record.X != _auroraSystem?.BeaconX ||
                record.Y != _auroraSystem?.BeaconY || scope.FirstDocked || _processedWorldTimeMs != 0) ||
            !_demoDefinitions.ChapterOne && !_demoCampaign.PilotMemorial.Any(m => m.BattleId == "evacuation/" + record.BattleId && m.GameTimeMs == _processedWorldTimeMs)) return false;
            var ship = _objects.Single(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
            if (ship.IsDestroyed || ship.IsDocked || ship.ShipClassId != RescueClass || ship.Crew.Length != 1 || ship.Crew[0].Id != record.CaptainId ||
            ship.EmergencyRations != 12 || BuildRescueProjection()?.FuelKg != 125 || ship.Modules.Any(m => m.ActiveCycle != null)) return false;
            var expected = BuildAuroraRescue(record.NewShipId, BuildSaveCrewMember(ship.Crew[0]), record.X, record.Y);
            return ship.InitialMotion.X == record.X && ship.InitialMotion.Y == record.Y && ship.InitialMotion.SpeedKmS == 1 &&
            ship.InitialMotion.Direction == expected.DirectionDegrees && BuildSaveModules(ship).All(m => m.Cargo is not { Count: > 0 } && !m.Destroyed);
        }
    }

    private RescueRoute AuroraRoute => _registry.Scope?.Manifest.Rescue is { StationId: "SPC-0002", FuelKg: 125 } route && _demoDefinitions.OpeningOnly
            ? route : throw new ScenarioException("Missing or invalid Aurora rescue route.");

    private FlightFuelBasis? RescueBasis()
    {
        if (BuildRescueProjection() is not { } shuttle) return null;
        var fuel = new FlightFuelBasis(shuttle.FuelKg, RescueEfficiency, 0);
        return _scenarioContext is { ScenarioId: "aurora", ArrivalReached: false }
            ? fuel with { BoundaryId = AuroraRoute.StationId, BoundaryKm = ArrivalKm }
            : fuel;
    }

    private double ArrivalKm => _registry.CommandDefinitions.GetDefinition(
        _registry.CommandDefinitions.GetIndex(NavigationComputerCommandTypes.Dock)).RangeKm
        ?? throw new ScenarioException("Missing docking radius.");

    private static double DistanceKm(double x, double y) => Math.Sqrt(x * x + y * y) / WorldUnitsPerKm;

    private void ValidateAuroraRoute(GameStateData world, bool fresh)
    {
        var route = AuroraRoute;
        if (ArrivalKm != 200) throw new ScenarioException("Invalid Aurora docking radius.");
        if (!fresh) return;
        var ship = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        var port = world.SpaceObjects.Single(o => o.ObjectId == route.StationId);
        double vmax = RescueModule("module.engine.basic").MaxSpeedMps ?? 0;
        double initial = DistanceKm(ship.PositionX - port.PositionX, ship.PositionY - port.PositionY);
        if (vmax <= 0 || initial + (_demoDefinitions.ChapterOne ? 0 : 2.5 * vmax / 1000) - ArrivalKm > route.FuelKg * RescueModule(RescueEngine).FuelEfficiencyKmPerKg!.Value)
            throw new ScenarioException("The shuttle cannot reach Aurora after the evacuation interval.");
    }

    internal SpaceObjectData BuildAuroraRescue(string shipId, ShipCrewMemberData captain, double x, double y)
    {
        var route = AuroraRoute;
        var port = _objects.Single(o => o.InitialMotion.ObjectId == route.StationId).InitialMotion;
        double dx = port.X - x, dy = port.Y - y;
        if (DistanceKm(dx, dy) - ArrivalKm > route.FuelKg * RescueModule(RescueEngine).FuelEfficiencyKmPerKg!.Value)
            throw new ScenarioException("Aurora is outside the emergency fuel range.");
        double course = (Math.Atan2(dx, -dy) * 180 / Math.PI + 360) % 360;
        return CreateRescueShuttle(shipId, captain, x, y, course, route.FuelKg);
    }

    // Prepare all fallible content lookups before closing the modal. Commit under the world lock.
    private sealed record RescueTransfer(int Index, SpaceObjectRuntime Ship, DemoCampaignData Campaign);

    internal const string LieutenantId = "CHR-AURORA-LIEUTENANT";

    private RescueTransfer? PrepareRescue(Confinement? custody = null)
    {
        if (!_demoDefinitions.OpeningOnly || _demoCampaign.AuroraRescue != null ||
            (_demoDefinitions.ChapterOne
                ? custody == null || _dialogue.Active is not { DialogueDefinitionId: "interrogation", CurrentNodeId: "silence" }
                : _demoCampaign.AuroraMotionMs != 2500 || _dialogue.Active is not { CurrentNodeId: "escape" }) ||
            _dialogue.Active.ParticipantId != _demoCampaign.OpeningPrisonerId ||
        _demoCampaign.LootSession is not { Phase: LootPhases.Closed } victory || victory.BattleId != _demoCampaign.Opening?.BattleId ||
        _scenarioContext is not { } context || PlayerShipObjectId is not { } oldId) return null;
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == oldId && !o.IsDestroyed);
        string id = oldId + "-RESCUE";
        if (index < 0 || _objects.Any(o => o.InitialMotion.ObjectId == id)) return null;
        var old = _objects[index];
        var leader = _demoDefinitions.ChapterOne
            ? new CrewMemberRuntime(LieutenantId, "Lieutenant", Role: "Captain") : old.Crew.SingleOrDefault(c => c.Role == "Captain");
        if (leader == null) return null;
        long at = _processedSimulationTimeMs;
        var position = PredictMotion(old, at - old.StartGameTimeMs);
        if (_demoDefinitions.ChapterOne)
        {
            if (_demoCampaign.Knowledge?.Beacon is not { } beacon) return null;
            position = position with { X = beacon.X, Y = beacon.Y };
        }
        var shuttle = BuildAuroraRescue(id, BuildSaveCrewMember(leader), position.X, position.Y);
        var ship = new SpaceObjectRuntime(new(id, position.X, position.Y, shuttle.SpeedMps / 1000.0, shuttle.DirectionDegrees),
        shuttle.ObjectType, at, BuildRuntimeModules(shuttle, SaveFormat.CurrentSaveFormatVersion), Name: shuttle.Name, IsKnown: true,
        HullLayout: shuttle.HullLayout, Crew: [leader], StationCrew: [], Inventory: [], Passengers: [], CaptainDisplayName: shuttle.CaptainDisplayName,
        CaptainPortraitImage: shuttle.CaptainPortraitImage, ShipClassId: RescueClass, EmergencyRations: shuttle.EmergencyRations, RescueFuelUsedFraction: 0);
        var others = BuildCrewProjection(old).Where(p => p.Id != leader.Id).ToArray();
        var lost = _demoDefinitions.ChapterOne ? [] : others;
        var record = new AuroraRescueData(victory.BattleId, oldId, id, leader.Id, lost.Select(p => p.Id).ToImmutableArray(), at, position.X, position.Y, context.CampaignRunId, context.Revision + 1);
        var campaign = _demoCampaign with
        {
            AuroraRescue = record,
            Confinement = custody,
            MissingCrew = custody != null ? others.Select(c => c.Id).Order(StringComparer.Ordinal).ToArray() : null,
            AuroraMotionMs = null,
            Opening = null,
            OpeningPrisonerId = null,
            OpeningPrisonerSource = null,
            Prisoners = [],
            Employment = [],
            PilotMemorial = _demoCampaign.PilotMemorial.AddRange(lost.Select(p => new PilotMemorialEntry(p, "evacuation/" + victory.BattleId, _processedWorldTimeMs))),
            Revision = checked(_demoCampaign.Revision + 1),
            CommitSequence = checked(_demoCampaign.CommitSequence + 1)
        };
        return new(index, ship, campaign);
    }

    private void CommitRescue(RescueTransfer replacement)
    {
        ClearCarrierState();
        _objects[replacement.Index] = replacement.Ship;
        PlayerShipObjectId = replacement.Ship.InitialMotion.ObjectId;
        PlayerCredits = 0;
        _demoCampaign = replacement.Campaign;
        _frozenBattleResults = null;
        lock (_commandGate) _pendingCommands.RemoveAll(c => c.ObjectId == replacement.Campaign.AuroraRescue!.OldShipId);
    }

    // Search in physical milliseconds. A shuttle cannot cover more than one metre/ms,
    // including during hold turns. Discard unreachable intervals before subdivision.
    private long ObserveAuroraArrival(int index, long until, Func<long, long> calendar)
    {
        if (!_demoDefinitions.OpeningOnly || _scenarioContext is not { } context ||
            context.ArrivalReached && (!_demoDefinitions.ChapterOne || context.FirstDocked && !context.AutoDock))
            return until;
        var ship = _objects[index];
        var port = _objects.Single(o => o.InitialMotion.ObjectId == AuroraRoute.StationId).InitialMotion;
        double radius = ArrivalKm;
        double Gap(long time)
        {
            var p = PredictMotion(ship, Math.Max(0, time - ship.StartGameTimeMs));
            return DistanceKm(p.X - port.X, p.Y - port.Y) - radius;
        }
        long? First(long from, long to, double a, double b)
        {
            if (a <= 1e-9) return from;
            if (to <= from || Math.Max(a, b) > (to - from) / 1000.0 + 1e-9) return null;
            if (to - from == 1) return b <= 1e-9 ? to : null;
            long middle = from + (to - from) / 2;
            var gap = Gap(middle);
            return First(from, middle, a, gap) ?? First(middle, to, gap, b);
        }
        long start = _appliedMotionTimeMs;
        double gap = Gap(start);
        if (context.ArrivalReached && gap <= 1e-9 ||
            First(start, until, gap, Gap(until)) is not long at) return until;
        if (context.ArrivalReached)
        {
            _dockBoundary = true;
            return at;
        }
        var remaining = BuildRescueProjection()!.FuelKg - RescueDistance(ship, at) / RescueEfficiency;
        _scenarioContext = context with { ArrivalReached = true, ArrivalMotionMs = at, ArrivalCalendarMs = calendar(at), ArrivalFuelKg = Math.Max(0, remaining) };
        if (!_demoDefinitions.ChapterOne) return until;
        _incomingPortCall = _dockBoundary = true;
        return at;
    }

    // Reading the dialogue must not consume frame events or command results.
    public bool IsRescueDeparture(DialogueCommand command)
    {
        lock (_worldStateLock)
            return command.Action == DialogueAction.Choose && _dialogue.Active is { } active &&
                active.InstanceId == command.DialogueInstanceId && active.Revision == command.ExpectedRevision &&
                (command.ChoiceId == "continue" && BuildAuroraOpening()?.FrameId == "escape" ||
                 command.ChoiceId == "fly" && _demoDefinitions.ChapterOne &&
                 active is { DialogueDefinitionId: "shuttle", CurrentNodeId: "speed" });
    }
}
