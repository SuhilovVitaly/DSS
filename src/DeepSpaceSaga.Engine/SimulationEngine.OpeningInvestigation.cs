using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private bool IsOpeningScene(string? id) => id != null && _registry.Scope?.Graph is { } graph &&
        (_demoDefinitions.ChapterOne && id is "ambush" or "shuttle" or "security" || id == graph.Scene("showSabotage") || id == graph.Scene("beginOpening") || id == graph.Scene("interrogate") || id == graph.Scene("reportDamage") || id == graph.Scene("recommendRefuel"));

    private static ScenarioContext RestoreOpeningCursor(StoryGraph graph, ScenarioContext context, DemoCampaignData campaign, GameStateData world)
    {
        // The chapter cursor was validated together with its receipt sequence.
        if (context is { ScenarioId: "aurora", StoryVersion: 2 }) return context;
        if (graph.Handler("beginOpening") == null) return context;
        var active = world.DialogueState?.ActiveDialogue;
        string? action = campaign.Opening?.Phase switch
        {
            DemoOpeningPhase.Intro => "enterAmbush",
            DemoOpeningPhase.ReadyForAmbush or DemoOpeningPhase.Loot => "interrogate",
            DemoOpeningPhase.Interrogation => active == null ? "interrogate" : "revealOutpost",
            DemoOpeningPhase.FuelBriefingPending when graph.Handler("reportDamage") != null => active == null ? "reportDamage" : "setRescueCourse",
            DemoOpeningPhase.FuelBriefingPending => active == null ? "recommendRefuel" : "guide",
            _ => null
        };
        if (campaign.Opening?.Phase == DemoOpeningPhase.ReadyForAmbush)
            return context with { NodeId = graph.Handler("enterAmbush")?.Next, ParticipantId = null };
        var cursor = action == null ? null : graph.Handler(action)?.Id ??
            throw new ScenarioException($"No installed opening transition for {action}.");
        return context with { NodeId = cursor, ParticipantId = active?.ParticipantId };
    }

    internal static IOrderedEnumerable<(string Id, double Distance)> OrderOpeningStations(IEnumerable<(string Id, double Distance)> stations) =>
        stations.OrderBy(station => station.Distance).ThenBy(station => station.Id, StringComparer.Ordinal);

    private void ValidateSavedOpening(DemoCampaignData campaign, GameStateData world)
    {
        ValidateChapterOrders(campaign, world);
        ValidateChapterShop(campaign, world);
        ValidateWreckScan(campaign, world);
        var survey = campaign.Knowledge;
        bool surveyed = _demoDefinitions.ChapterOne && (campaign.AuroraRescue != null ||
            campaign.Opening?.Phase is DemoOpeningPhase.Loot or DemoOpeningPhase.Interrogation);
        if (surveyed != (survey != null) ||
            survey != null && (survey.BattleId != (campaign.AuroraRescue?.BattleId ?? campaign.Opening?.BattleId) ||
                world.AuroraSystem == null || survey.Bodies.IsDefault ||
                survey.Beacon != new SurveySignal("aurora-17b", world.AuroraSystem.BeaconX, world.AuroraSystem.BeaconY, SurveySource.FleetBeacon) ||
                survey.Freeport != new SurveySignal("SPC-0002", world.AuroraSystem.StationX, world.AuroraSystem.StationY, SurveySource.StationEmission) ||
                !survey.Bodies.SequenceEqual(world.AuroraSystem.Bodies.Select(b => b.Id))))
            throw new ScenarioException("Inconsistent Aurora survey.");
        if (_demoDefinitions.ChapterOne)
        {
            if (world.ScenarioContext is not { } context)
            {
                if (campaign.Passage != null || campaign.ChapterCheckpoint != null || campaign.AuroraRescue != null)
                    throw new ScenarioException("Chapter state in a new game.");
                return;
            }
            if (context is not { ScenarioId: "aurora", StoryVersion: 2 } ||
                world.AuroraSystem == null || !PassageData.Matches(context, campaign.Passage, world.AuroraSystem.BeaconX, world.AuroraSystem.BeaconY) ||
                (campaign.Passage == null) != (world.DialogueState?.ActiveDialogue?.DialogueDefinitionId == "passage") ||
                campaign.Passage == null && (context.NodeId != _registry.Scope!.Graph!.Handler("crossPassage")?.Id ||
                    world.DialogueState?.ActiveDialogue?.ParticipantId != context.ParticipantId || context.ParticipantId != world.PlayerShipObjectId) ||
                !ChapterCheckpoint.Matches(context, campaign, world.PlayerShipObjectId!) ||
                campaign.AuroraMotionMs != null || campaign.PirateWorld != null || campaign.Opening?.Phase == DemoOpeningPhase.Ambush ||
                campaign.AuroraRescue is { } transfer && (transfer.RunId != context.CampaignRunId ||
                    transfer.Revision > context.Revision || transfer.MotionMs > world.MotionTimeMs || campaign.Opening != null) ||
                context.AmbushLoss != null && (campaign.AuroraRescue != null || world.DialogueState?.ActiveDialogue != null))
                throw new ScenarioException("Inconsistent chapter checkpoint.");
            var active = world.DialogueState?.ActiveDialogue;
            var player = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
            if (context.AutoDock && (context.FreeportSection == null || player.IsDocked || active != null) ||
                active?.DialogueDefinitionId == "arrival" && (!context.ArrivalReached || context.FirstDocked ||
                    active.StationObjectId != AuroraRoute.StationId || player.IsDocked || world.CurrentSpeed != "Speed0"))
                throw new ScenarioException("Invalid Aurora approach.");
            if (context.FreeportSection != null && (!context.FirstDocked || context.FreeportSection is not ("orders" or "shop")) ||
                (context.FirstDocked && context.FreeportSection == null) != (active?.DialogueDefinitionId == "security") ||
                active?.DialogueDefinitionId == "security" && (player.DockedStationObjectId != "SPC-0002" ||
                    context.NodeId != _registry.Scope!.Graph!.Handler("chooseService")?.Id || active.ParticipantId != "SPC-0002") ||
                !context.FirstDocked && player.IsDocked)
                throw new ScenarioException("Invalid freeport visit.");
            if (campaign.AuroraRescue is { } evacuation)
            {
                if (campaign.Lieutenant is { } profile && (!ValidLieutenant(profile, restoring: true) ||
                    player.CaptainDisplayName != profile.DisplayName || player.CaptainPortraitImage != profile.PortraitId ||
                    player.Crew?.Count(c => c.CrewId == LieutenantId && c.DisplayName == profile.DisplayName &&
                        c.PortraitAssetId == profile.PortraitId && c.Role == "Captain") != 1))
                    throw new ScenarioException("Inconsistent lieutenant.");
                if (campaign.LootSession is not { Phase: LootPhases.Closed } victory ||
                    victory.BattleId != evacuation.BattleId || victory.Map.SourceShipId != evacuation.OldShipId)
                    throw new ScenarioException("Missing chapter victory.");
                string sourceId = ChapterSurvivor(victory.Map.Units.Where(u => u.Side != victory.Map.PlayerSide))?.Id ?? ChapterPodId;
                if (victory.Sources.FirstOrDefault(s => s.ObjectId == sourceId)?.Pilot is not { Alive: true } captive ||
                    campaign.Confinement?.PrisonerId != "prisoner:" + captive.SourcePilotId ||
                    campaign.Confinement.BattleId != evacuation.BattleId || !evacuation.LostCrewIds.IsEmpty ||
                    campaign.MissingCrew is not { Length: > 0 } missing || !missing.Contains("CHR-0001") || missing.Contains(LieutenantId) ||
                    campaign.PilotMemorial.Any(m => m.BattleId == "evacuation/" + evacuation.BattleId) ||
                    evacuation.X != world.AuroraSystem.BeaconX || evacuation.Y != world.AuroraSystem.BeaconY ||
                    evacuation.CaptainId != LieutenantId || evacuation.NewShipId != evacuation.OldShipId + "-RESCUE" ||
                    !campaign.Prisoners.IsEmpty || campaign.OpeningPrisonerId != null ||
                    (campaign.Lieutenant == null) != (active is { DialogueDefinitionId: "shuttle", CurrentNodeId: "wake" or "identity" }) ||
                    active?.DialogueDefinitionId == "shuttle" && (active.ParticipantId != LieutenantId ||
                        world.CurrentSpeed != "Speed0" || world.MotionTimeMs != evacuation.MotionMs || world.PlayerTokens != 0))
                    throw new ScenarioException("Invalid chapter evacuation.");
            }
            else if (campaign.Lieutenant != null || campaign.MissingCrew != null || campaign.Confinement != null)
                throw new ScenarioException("Missing evacuation.");
            if (campaign.Confinement is { } cell &&
                (!context.AppliedEventIds.Any(e => e.Id == cell.EventId) || !cell.EventId.StartsWith("choice/", StringComparison.Ordinal) ||
                 campaign.AuroraRescue == null && (cell.BattleId != campaign.Opening?.BattleId || cell.PrisonerId != campaign.OpeningPrisonerId)) ||
                campaign.Opening?.Phase == DemoOpeningPhase.Interrogation && active != null &&
                (active.DialogueDefinitionId != "interrogation" || active.ParticipantId != campaign.OpeningPrisonerId ||
                 active.ParticipantId != context.ParticipantId || campaign.Confinement != null) ||
                campaign.Story?.OpeningInvestigation != null)
                throw new ScenarioException("Inconsistent interrogation.");
            if (context.AmbushLoss is { } loss && (context.NodeId != null || campaign.Opening != null ||
                player.CarrierState?.LastSettlement?.BattleId != loss || campaign.BattleResults is { } frozen && frozen.BattleId != loss) ||
                campaign.Opening?.Phase == DemoOpeningPhase.Intro && (active?.DialogueDefinitionId != (campaign.Passage == null ? "passage" : "ambush") ||
                    active.ParticipantId != context.ParticipantId || context.ParticipantId != player.ObjectId) ||
                campaign.Opening?.Phase == DemoOpeningPhase.ReadyForAmbush && (world.CurrentSpeed != "Speed0" || active != null ||
                    context.NodeId != _registry.Scope!.Graph!.Handler("enterAmbush")?.Next || context.Revision != 3))
                throw new ScenarioException("Invalid chapter encounter cursor.");
            return;
        }
        if (campaign.Lieutenant != null || campaign.MissingCrew != null || campaign.Confinement != null || campaign.ChapterCheckpoint != null || campaign.Passage != null) throw new ScenarioException("Chapter state outside Aurora v2.");
        if (_demoDefinitions.OpeningOnly && world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId) is { ShipClassId: not RescueClass } carrier &&
            carrier.Crew?.Count(c => c.CrewId == "CHR-PLAYER-ENGINEER" && c.DialogueDuty == "Navigator") != 1)
            throw new ScenarioException("Missing assigned Aurora navigator.");
        if (_demoDefinitions.OpeningOnly && (campaign.StationJobs != null || campaign.PirateWorld != null ||
            campaign.WorldEncounter != null || campaign.RadioEvents.Count != 0 || campaign.StoryJobs.Count != 0 ||
            !campaign.CargoContracts.IsEmpty || !campaign.PassengerContracts.IsEmpty || !campaign.BountyOrders.IsEmpty))
            throw new ScenarioException("Aurora cannot restore interstation jobs or encounters.");
        var scene = world.DialogueState?.ActiveDialogue;
        var opening = campaign.Opening;
        var target = campaign.Story?.OpeningInvestigation;
        bool specialScene = IsOpeningScene(scene?.DialogueDefinitionId);
        if (campaign.AuroraMotionMs is not null && (!_demoDefinitions.OpeningOnly || opening?.Phase != DemoOpeningPhase.Guidance))
            throw new ScenarioException("Unexpected carrier timer.");
        if (_demoDefinitions.OpeningOnly && opening?.Phase == DemoOpeningPhase.Guidance)
        {
            var graph = _registry.Scope!.Graph!;
            var cursor = world.ScenarioContext;
            bool triggered = campaign.AuroraMotionMs == 2500;
            if (campaign.AuroraMotionMs is not (>= 0 and <= 2500) || cursor == null ||
                cursor.ParticipantId != campaign.OpeningPrisonerId ||
                cursor.NodeId != (triggered ? graph.Handler("showSabotage")?.Next : graph.Handler("setRescueCourse")?.Next) ||
                triggered != cursor.AppliedEventIds.Any(r => r.Id == "motion/" + cursor.CampaignRunId) ||
triggered && (world.CurrentSpeed != "Speed0" || scene == null || scene.CanAbort || scene.DialogueDefinitionId != graph.Scene("showSabotage") ||
                    scene.ParticipantId != campaign.OpeningPrisonerId || scene.Revision != (scene.CurrentNodeId switch { "captive" => 0, "explosion" => 1, "escape" => 2, _ => -1 })))
                throw new ScenarioException("Inconsistent evacuation frame or movement.");
        }
        var ship = world.SpaceObjects.SingleOrDefault(o => o.ObjectId == world.PlayerShipObjectId);
        if (world.ScenarioContext?.AmbushLoss is { } lost)
        {
            if (!_demoDefinitions.OpeningOnly || world.CurrentSpeed != "Speed0" || scene != null || opening != null || campaign.AuroraRescue != null ||
            campaign.LootSession != null || campaign.Prisoners.Length != 0 || world.ScenarioContext.NodeId != null ||
            ship?.CarrierState?.LastSettlement?.BattleId != lost || campaign.BattleResults is { } results && results.BattleId != lost)
                throw new ScenarioException("Inconsistent Aurora defeat.");
        }
        else if (_demoDefinitions.OpeningOnly && world.ScenarioContext != null && opening == null && campaign.AuroraRescue == null &&
        ship?.CarrierState?.LastSettlement != null) throw new ScenarioException("Missing Aurora outcome.");
        if (campaign.AuroraRescue is { } rescue)
        {
            if (!_demoDefinitions.OpeningOnly || opening != null || specialScene || campaign.BattleResults != null ||
            campaign.OpeningPrisonerId != null || campaign.OpeningPrisonerSource != null || !campaign.Prisoners.IsEmpty ||
            target != (BuildOpeningInvestigation()! with { Stage = DemoOpeningPhase.Guidance }) ||
            world.ScenarioContext is not { NodeId: null, ParticipantId: null } completed || completed.CampaignRunId != rescue.RunId ||
            completed.Revision != rescue.Revision || !completed.AppliedEventIds.Any(r => r.Id == "motion/" + rescue.RunId) ||
            ship is not { ShipClassId: RescueClass } || ship.ObjectId != rescue.NewShipId || rescue.NewShipId != rescue.OldShipId + "-RESCUE" ||
            world.SpaceObjects.Any(o => o.ObjectId == rescue.OldShipId) || ship.Crew is not [{ Role: "Captain" } survivor] || survivor.CrewId != rescue.CaptainId ||
            campaign.LootSession is not { Phase: LootPhases.Closed } loot || loot.Map.SourceShipId != rescue.OldShipId || loot.BattleId != rescue.BattleId ||
            rescue.MotionMs < 2500 || rescue.MotionMs > world.MotionTimeMs || !double.IsFinite(rescue.X) || !double.IsFinite(rescue.Y) ||
            rescue.LostCrewIds.IsDefaultOrEmpty || !rescue.LostCrewIds.SequenceEqual(campaign.PilotMemorial.Where(m => m.BattleId == "evacuation/" + rescue.BattleId).Select(m => m.Pilot.Id)))
                throw new ScenarioException("Invalid Aurora transfer history.");
            return;
        }
        if (_demoDefinitions.OpeningOnly && ship?.ShipClassId == RescueClass) throw new ScenarioException("Missing evacuation record.");
        if (opening is null)
        {
            if (specialScene || target is not null || campaign.OpeningPrisonerId is not null || campaign.OpeningPrisonerSource is not null)
                throw new ScenarioException("Opening scene, prisoner or target has no owning opening phase.");
            return;
        }

        if (_demoDefinitions.OpeningOnly && (campaign.Prisoners.Length > 1 ||
            campaign.Prisoners.Any(p => p.SourceBattleId != opening.BattleId || p.ShipId != world.PlayerShipObjectId ||
                campaign.OpeningPrisonerId != null && campaign.OpeningPrisonerId != p.Id)))
            throw new ScenarioException("Aurora requires one captive from the opening battle.");
        bool prebattle = opening.Phase is DemoOpeningPhase.Intro or DemoOpeningPhase.ReadyForAmbush;
        bool needsPrisoner = opening.Phase is DemoOpeningPhase.Interrogation or DemoOpeningPhase.FuelBriefingPending or DemoOpeningPhase.Guidance;
        bool revealed = opening.Phase is DemoOpeningPhase.FuelBriefingPending or DemoOpeningPhase.Guidance;
        if (!Enum.IsDefined(opening.Phase) || opening.Phase == DemoOpeningPhase.Ambush ||
            (prebattle ? opening.BattleId is not null : string.IsNullOrWhiteSpace(opening.BattleId)) ||
            needsPrisoner != (campaign.OpeningPrisonerId is not null) || needsPrisoner && campaign.OpeningPrisonerSource is null ||
            revealed != (target is not null))
            throw new ScenarioException("Inconsistent saved opening phase or prisoner.");
        if (opening.Phase == DemoOpeningPhase.Loot && (campaign.LootSession?.BattleId != opening.BattleId ||
            campaign.LootSession?.Phase != LootPhases.Open || campaign.BattleResults?.BattleId != opening.BattleId))
            throw new ScenarioException("Opening loot must reference open results of its own victory.");
        if (target is not null && (target.Stage != opening.Phase || !double.IsFinite(target.OutpostX) || !double.IsFinite(target.OutpostY) ||
            target.ObjectiveKey != "Demo.Opening.FindPilots" || target.NextStepKey != (_demoDefinitions.OpeningOnly ? "Aurora.Target" : "Demo.Opening.RefuelAt") ||
            _demoDefinitions.OpeningOnly && target != (BuildOpeningInvestigation()! with { Stage = target.Stage }) ||
            string.IsNullOrWhiteSpace(target.RecommendedStationName) ||
            !world.SpaceObjects.Any(o => o.ObjectId == target.RecommendedStationId && o.ObjectType == SpaceObjectType.Station)))
            throw new ScenarioException("Invalid opening investigation destination.");

        bool validScene = opening.Phase switch
        {
            DemoOpeningPhase.Intro => scene != null && scene.DialogueDefinitionId == _registry.Scope?.Graph?.Scene("beginOpening") && scene.ParticipantId == world.PlayerShipObjectId,
            DemoOpeningPhase.ReadyForAmbush => scene is null && world.CurrentSpeed == "Speed0",
            DemoOpeningPhase.Loot => scene is null,
            DemoOpeningPhase.Interrogation => scene is null || scene.DialogueDefinitionId == _registry.Scope?.Graph?.Scene("interrogate") && scene.ParticipantId == campaign.OpeningPrisonerId,
            DemoOpeningPhase.FuelBriefingPending => scene is null || scene.DialogueDefinitionId == (_registry.Scope?.Graph?.Scene("reportDamage") ?? _registry.Scope?.Graph?.Scene("recommendRefuel")) &&
                scene.ParticipantId == world.PlayerShipObjectId && scene.Parameters.GetValueOrDefault("stationName") == target!.RecommendedStationName,
            DemoOpeningPhase.Guidance when campaign.AuroraMotionMs == 2500 => true,
            _ => !specialScene
        };
        if (!validScene) throw new ScenarioException("Saved opening scene does not match its phase or participant.");
    }

    private OpeningInvestigationSnapshot? BuildOpeningInvestigation()
    {
        if (_demoDefinitions.OpeningOnly)
            return new(10000, -18000, DemoOpeningPhase.FuelBriefingPending, "SPC-0002", "Aurora X",
                "Demo.Opening.FindPilots", "Aurora.Target");
        int shipIndex = _objects.FindIndex(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        if (shipIndex < 0 || !_registry.ItemTypes.Contains("item.fuel")) return null;
        var ship = _objects[shipIndex];
        var tanks = ship.Modules.Select((module, index) => (Module: module, Index: index, Type: _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex)))
            .Where(t => t.Type.FuelCapacityKg > 0 && t.Type.FuelEfficiencyKmPerKg > 0 && CanExecuteModuleCommand(t.Module)).ToArray();
        if (tanks.Length == 0 || tanks.Any(t => t.Type.FuelEfficiencyKmPerKg != tanks[0].Type.FuelEfficiencyKmPerKg)) return null;
        long efficiency = tanks[0].Type.FuelEfficiencyKmPerKg!.Value;
        long fuel = tanks.Sum(t => t.Module.FuelAmountKg);
        var start = PredictMotion(ship, Math.Max(0, _processedSimulationTimeMs - ship.StartGameTimeMs));
        var candidates = _objects.Select((station, index) => (Station: station, Index: index))
            .Where(s => s.Station.ObjectType == SpaceObjectType.Station && !s.Station.IsDestroyed && s.Station.IsKnown &&
                !IsAiBase(s.Station.InitialMotion.ObjectId) &&
                !(_dialogue.Progress.StationAccessStates.GetValueOrDefault(s.Station.InitialMotion.ObjectId)?.AccessDenied ?? false))
            .ToDictionary(s => s.Station.InitialMotion.ObjectId, s =>
            {
                var pos = PredictMotion(s.Station, Math.Max(0, _processedSimulationTimeMs - s.Station.StartGameTimeMs));
                double dx = pos.X - start.X, dy = pos.Y - start.Y;
                return (s.Station, s.Index, pos.X, pos.Y, Dx: dx, Dy: dy, Distance: Math.Sqrt(dx * dx + dy * dy));
            }, StringComparer.Ordinal);
        int fuelIndex = _registry.ItemTypes.GetIndex("item.fuel");
        foreach (var (id, distance) in OrderOpeningStations(candidates.Select(kv => (kv.Key, kv.Value.Distance))))
        {
            var station = candidates[id];
            long used = distance == 0 ? 0 : CalculateVoyageFuel(CaptureFuelDistance(distance / WorldUnitsPerKm), 1000, efficiency);
            if (used > fuel) continue;
            int stock = FindInventoryIndex(station.Station.Inventory, fuelIndex);
            if (stock < 0) continue;
            // Preserve sufficient room and credit for the refuel even if approach consumes less than the estimate.
            long purchase = checked(used + 1);
            bool affordable = tanks.Any(t =>
            {
                var target = new TradeTarget(shipIndex, ship, t.Index, t.Module, t.Type, station.Index, station.Station,
                    stock, fuelIndex, _registry.ItemTypes.GetDefinition(fuelIndex), purchase);
                var quote = ComputeQuoteTerms(target, TradeCommandTypes.Refuel);
                return quote.DisabledReason is null && quote.Price is { TotalCredits: > 0 } price &&
                    price.TotalCredits <= PlayerCredits - station.Station.PortFeeCreditsPerDay;
            });
            if (!affordable) continue;
            double leg = (fuel + 0.5) * efficiency * WorldUnitsPerKm;
            double x = station.X + (distance == 0 ? 1 : station.Dx / distance) * leg;
            double y = station.Y + (distance == 0 ? 0 : station.Dy / distance) * leg;
            return new(x, y, DemoOpeningPhase.FuelBriefingPending, id, station.Station.Name ?? id,
                "Demo.Opening.FindPilots", "Demo.Opening.RefuelAt");
        }
        return null;
    }
}
