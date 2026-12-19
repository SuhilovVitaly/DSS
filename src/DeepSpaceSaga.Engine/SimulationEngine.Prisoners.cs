using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Rng;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    internal static string LootPilotIdentity(string battle, string drone, string pilot) => battle + "/" + drone + "/pilot/" + pilot;
    internal const string ChapterPodId = "escape-pod/auxiliary";
    internal const string ReservePilot = "Ada Ferrer";
    internal const string ReservePortrait = "Images/Persons/W11/Whole/Ada_Ferrer/IVORYFLIGHT/portrait/indifference.png";
    private const string LegacyReservePortrait = "Images/Persons/W10/Whole/Ada_Ferrer/IVORYFLIGHT/portrait/indifference.png";

    internal static TacticalUnitSnapshot? ChapterSurvivor(IEnumerable<TacticalUnitSnapshot> enemies) =>
        enemies.Where(u => u.Kind == TacticalUnitKind.Drone && u.State == TacticalUnitState.Disabled &&
            // Old M4 opponents never replaced the auxiliary pod in saved chapter victories.
            (u.Build is { PilotGender: CrewGender.Female } ||
             u.Build is { PilotGender: CrewGender.Male } male && EventPortraits.Includes(CrewGender.Male, male.PilotPortraitAssetId)))
            .OrderBy(u => u.Build!.PilotGender != CrewGender.Female)
            .ThenBy(u => u.Id, StringComparer.Ordinal).FirstOrDefault();

    private TacticalBattleSnapshot IdentifyAmbushPilots(TacticalBattleSnapshot map, out string podPortrait)
    {
        var seed = RngStreamSeedDerivation.DeriveStreamSeed(_auroraSystem!.Seed, "aurora/captive/" + _scenarioContext!.CampaignRunId);
        var faces = new EventPortraits(seed);
        var units = map.Units.ToBuilder();
        foreach (var unit in map.Units.Where(u => u.Side != map.PlayerSide && u.Kind == TacticalUnitKind.Drone &&
                     u.State == TacticalUnitState.Disabled).OrderBy(u => u.Id, StringComparer.Ordinal))
        {
            if (unit.Build is not { PilotGender: { } gender } pilot) continue;
            var (name, portrait) = faces.Draw(gender);
            if (!PackedPortraitCatalog.ContentImageExists(_registry.Scope!.ContentRoot, portrait))
                throw new ScenarioException($"Missing event portrait: {portrait}");
            units[map.Units.IndexOf(unit)] = unit with
            {
                Build = pilot with { PilotName = name, PilotPortraitAssetId = portrait }
            };
        }
        // The auxiliary pilot has no drone. She gets the same first draw on a replay with no disabled units.
        podPortrait = faces.Draw(CrewGender.Female).Portrait;
        if (ChapterSurvivor(units.Where(u => u.Side != map.PlayerSide)) == null &&
            !PackedPortraitCatalog.ContentImageExists(_registry.Scope!.ContentRoot, podPortrait))
            throw new ScenarioException($"Missing auxiliary portrait: {podPortrait}");
        return map with { Units = units.ToImmutable() };
    }

    private static string ChapterPilotName(string portrait) =>
        portrait is ReservePortrait or LegacyReservePortrait ? ReservePilot :
        portrait.Split('/') is ["Images", "Persons", "W10" or "W11", "Whole", var person, "ONYXWING", "portrait", "indifference.png"] &&
        (PackedPortraitCatalog.EditionFor(portrait) == PortraitEdition.W10 || EventPortraits.Includes(CrewGender.Female, portrait))
            ? person.Replace('_', ' ') : throw new ScenarioException("Invalid captive portrait.");

    private static LootSourceData? ChapterPod(TacticalBattleSnapshot map, string portrait)
    {
        var enemy = map.Units.Where(u => u.Side != map.PlayerSide);
        if (ChapterSurvivor(enemy) != null) return null;
        var pose = enemy.First(u => u.Kind == TacticalUnitKind.Carrier).Pose;
        return new(ChapterPodId, LootSourceKinds.EscapePod, "escape-pod", pose.X, pose.Y, pose.Course,
            new(LootPilotIdentity(map.BattleId, ChapterPodId, "auxiliary"), ChapterPilotName(portrait), portrait,
                true, null, Gender: CrewGender.Female), [], null, []);
    }

    private DemoCampaignData CaptureSurvivor(DemoCampaignData campaign, BattleLootData loot)
    {
        var map = loot.Map;
        var drones = map.Units.Where(u => u.Side != map.PlayerSide && u.Kind == TacticalUnitKind.Drone).ToImmutableArray();
        var id = ChapterSurvivor(drones)?.Id ?? ChapterPodId;
        var pilot = loot.Sources.Single(s => s.ObjectId == id).Pilot!;
        PrisonerSnapshot survivor = new("prisoner:" + pilot.SourcePilotId, PlayerShipObjectId!, loot.BattleId, id,
            pilot.SourcePilotId, pilot.DisplayName, pilot.PortraitAssetId, _clock.GameTimeMs, pilot.Gender);
        return campaign with
        {
            OpeningPrisonerSource = new(loot.BattleId, PlayerShipObjectId!, map.PlayerSide, drones),
            OpeningPrisonerId = survivor.Id,
            Prisoners = [survivor]
        };
    }

    private int GetPrisonerCount(string shipId) => _demoCampaign.Prisoners.Count(p => p.ShipId == shipId);
    private int GetAvailablePrisonerCabins(SpaceObjectRuntime ship, DemoCampaignData state)
    {
        return BuildCabinReservationProjection(ship, state).FreeCabins;
    }
    private string? ArrestReason(DemoCampaignData state, BattleLootData loot, LootSourceData? source, int? freeCabins = null, bool? shipAvailable = null)
    {
        if (loot.Phase != LootPhases.Open) return BattleLootReasons.LootClosed;
        if (source is not { Kind: "DisabledDrone" or LootSourceKinds.EscapePod, Pilot: { Alive: true } pilot }) return PrisonerCustodyReasons.NotCapturable;
        if (state.Prisoners.Any(p => p.SourceBattleId == loot.BattleId && p.SourceDroneId == source.ObjectId)) return PrisonerCustodyReasons.AlreadyCaptured;
        if (_demoDefinitions.OpeningOnly && state.Opening?.BattleId == loot.BattleId &&
            state.Prisoners.Any(p => p.SourceBattleId == loot.BattleId)) return "aurora_capture_limit";
        if (shipAvailable is { } available)
            return !available ? DemoCampaignReasons.CarrierDestroyed : freeCabins < 1 ? PrisonerCustodyReasons.NoCabin : null;
        var ship = _objects.FirstOrDefault(s => s.InitialMotion.ObjectId == PlayerShipObjectId && !s.IsDestroyed);
        return ship is null ? DemoCampaignReasons.CarrierDestroyed : GetAvailablePrisonerCabins(ship, state) < 1 ? PrisonerCustodyReasons.NoCabin : null;
    }
    private void PrepareArrestPilot(ArrestPilotCommand command, ref DemoCampaignData candidate, ref string? reason)
    {
        if (candidate.LootSession is not { } loot || loot.BattleId != command.BattleId) { reason = BattleLootReasons.WrongBattle; return; }
        var source = loot.Sources.FirstOrDefault(s => s.ObjectId == command.DroneId);
        reason = ArrestReason(candidate, loot, source);
        if (reason is not null) return;
        var debugSources = candidate.DebugSortiePrisonerSources;
        if (loot.DebugSortie && !debugSources.Any(entry => entry.BattleId == loot.BattleId))
        {
            var map = loot.Map;
            debugSources = debugSources.Add(new(loot.BattleId, PlayerShipObjectId!, map.PlayerSide,
                map.Units.Where(unit => unit.Side != map.PlayerSide && unit.Kind == TacticalUnitKind.Drone &&
                    unit.State == TacticalUnitState.Disabled).ToImmutableArray()));
        }
        var pilot = source!.Pilot!;
        candidate = candidate with
        {
            OpeningPrisonerSource = candidate.Opening?.BattleId == loot.BattleId
                ? candidate.OpeningPrisonerSource ?? new(loot.BattleId, PlayerShipObjectId!, loot.Map.PlayerSide,
                    loot.Map.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side != loot.Map.PlayerSide).ToImmutableArray())
                : candidate.OpeningPrisonerSource,
            DebugSortiePrisonerSources = debugSources,
            Prisoners = candidate.Prisoners.Add(new("prisoner:" + pilot.SourcePilotId,
            PlayerShipObjectId!, loot.BattleId, source.ObjectId, pilot.SourcePilotId, pilot.DisplayName, pilot.PortraitAssetId,
            _clock.GameTimeMs, pilot.Gender))
        };
    }
    private LootPilotSnapshot? ProjectLootPilot(BattleLootData loot, LootSourceData source, SpaceObjectRuntime? ship, int freeCabins) => source.Pilot is not { } pilot ? null : pilot with
    {
        Captured = _demoCampaign.Prisoners.Any(p => p.SourceBattleId == loot.BattleId && p.SourceDroneId == source.ObjectId),
        CaptureReason = ArrestReason(_demoCampaign, loot, source, freeCabins, ship is not null)
    };
}
