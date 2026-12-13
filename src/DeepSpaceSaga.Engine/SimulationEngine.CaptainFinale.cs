using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private const string CampaignEndedReason = "campaign_ended";
    private bool CampaignEnded => _scenarioContext?.AmbushLoss != null || _demoCampaign.FinaleResult is not null;

    private bool CaptainWaiting(string groupId, bool docked) =>
        _demoDefinitions.Encounters?.Captain?.GroupId == groupId && (!_demoCampaign.CaptainSignalSent || docked);

    private void EnsureCaptainEncounter()
    {
        if (CurrentStoryObjective() != CampaignStoryIds.Captain || _demoDefinitions.Encounters?.Captain is not { } c ||
            _demoCampaign.PirateWorld is not { } world || world.Groups.Any(g => g.GroupId == c.GroupId)) return;
        var station = _objects.Single(o => o.InitialMotion.ObjectId == c.StationId);
        var port = PredictMotion(station, Math.Max(0, _processedSimulationTimeMs - station.StartGameTimeMs));
        var start = _objects.Single(o => o.InitialMotion.ObjectId == _demoDefinitions.Cluster!.StartStationId).InitialMotion;
        double dx = port.X - start.X, dy = port.Y - start.Y;
        double length = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        double x = port.X + 100 * dx / length, y = port.Y + 100 * dy / length;
        string carrier = c.GroupId + ":carrier:1";
        string sensor = _demoDefinitions.Encounters.Profiles.Single(p => p.SignatureTypeId == c.SignatureTypeId).SensorModuleTypeId;
        var engine = world.Groups[0].Members[0].Engine.ModuleTypeId;
        ShipModuleData Module(string id, string type) => new(c.GroupId + ":" + id + ":1", type, [new(0, 0)],
            _registry.ModuleTypes.GetDefinition(_registry.ModuleTypes.GetIndex(type)).StructurePointsMax, "On", "Ready", null, []);
        var group = new PirateGroupData(c.GroupId, x, y, 90, 0,
            [new(carrier, c.SignatureTypeId, Module("sensor", sensor), Module("engine", engine))],
            [new(x, y), new(x + 10, y), new(x + 10, y + 10), new(x, y + 10)]);
        CommitStoryChange(_demoCampaign with { PirateWorld = world with { Groups = world.Groups.Add(group) } });
    }

    private string? CaptainSignalBlocker()
    {
        if (CurrentStoryObjective() != CampaignStoryIds.Captain || _demoDefinitions.Encounters?.Captain is not { } c ||
            _demoCampaign.PirateWorld?.Groups.Any(g => g.GroupId == c.GroupId && !g.Retired) != true)
            return CampaignStoryReasons.WrongStage;
        if (_demoCampaign.CaptainSignalSent) return CampaignStoryReasons.AlreadySeen;
        var ship = _objects.Single(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        return ship.IsDocked && ship.DockedStationObjectId == c.StationId ? null : StationJobReasons.NotDockedAtOrigin;
    }

    private CaptainChallengeSnapshot? BuildCaptainChallenge()
    {
        if (CurrentStoryObjective() != CampaignStoryIds.Captain || _demoDefinitions.Encounters?.Captain is not { } c) return null;
        var dialogue = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(CampaignEvents!.EncounterClosed));
        return new(c.GroupId, c.StationId, c.SignatureTypeId,
            _demoDefinitions.Encounters.Profiles.Single(p => p.SignatureTypeId == c.SignatureTypeId).DroneCount,
            dialogue.Node(dialogue.EntryNodeId).TextKey, _demoCampaign.CaptainSignalSent, CaptainSignalBlocker());
    }

    private static long SumStoryIncome(IEnumerable<long> payments) =>
        (long)Math.Min(long.MaxValue, payments.Sum(p => (decimal)p));

    private static long StoryIncome(DemoCampaignData campaign, long reward)
    {
        var jobs = campaign.StationJobs?.Obligations.Where(o => o.Status == StationJobStatuses.Completed).Select(o => o.Payout) ?? [];
        return SumStoryIncome(jobs.Concat(campaign.BountyPayments.Select(p => p.RewardTokens)).Append(campaign.GrossMarketSales ?? 0).Append(reward));
    }

    private static ImmutableArray<string> StoryLostDrones(DemoCampaignData campaign, IEnumerable<OwnedDroneData> wing) =>
        wing.Where(d => d.Destroyed).Select(d => d.DroneId).Concat(campaign.EncounterResults.SelectMany(r =>
            r.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side == r.PlayerSide && u.Hull == 0).Select(u => u.Id)))
            .Distinct().Order(StringComparer.Ordinal).ToImmutableArray();

    private (DemoCampaignData Campaign, QuestState? Quest, long Balance) PrepareStoryEnding(DemoCampaignData campaign,
        string battleId, bool shipDestroyed, IEnumerable<OwnedDroneData> wing)
    {
        if (campaign.FinaleResult is not null || MainQuest is not { Status: "active" } quest ||
            CurrentStoryObjective() is not { } objective || _demoDefinitions.Encounters?.Captain is not { } c ||
            campaign.EncounterResults.FirstOrDefault(r => r.Binding.BattleId == battleId) is not { } result ||
            !shipDestroyed && result.Binding.GroupId != c.GroupId) return (campaign, null, PlayerCredits);
        string outcome = shipDestroyed ? CaptainFinaleOutcomes.CarrierLost :
            result.PlayerWon ? CaptainFinaleOutcomes.Victory : CaptainFinaleOutcomes.Defeat;
        bool won = outcome == CaptainFinaleOutcomes.Victory;
        long reward = won ? Math.Min(c.RewardTokens, long.MaxValue - PlayerCredits) : 0;
        var completed = QuestStateStore.SetObjective(quest, objective, won ? "completed" : "failed");
        long gross = StoryIncome(campaign, reward);
        var drones = StoryLostDrones(campaign, wing);
        var dialogue = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(CampaignEvents!.EncounterClosed));
        var summary = new DemoFinaleSnapshot(outcome, battleId, _processedWorldTimeMs, gross,
            campaign.PilotMemorial.Select(m => m.Pilot.Id).Distinct().Order(StringComparer.Ordinal).ToImmutableArray(),
            drones,
            MainObjectives.Count(id => completed.ObjectiveStates.GetValueOrDefault(id) == "completed"),
            reward > 0 ? "finale:" + battleId : null, dialogue.Node(CampaignEvents.Outcome[outcome]).TextKey, reward);
        return (campaign with { FinaleResult = summary }, completed, checked(PlayerCredits + reward));
    }

    private void ValidateStoryEnding(DemoCampaignData campaign, GameStateData world)
    {
        var quest = world.DialogueState?.Progress.Quests.GetValueOrDefault(CampaignStoryIds.MainQuest);
        var captain = _demoDefinitions.Encounters?.Captain;
        var group = campaign.PirateWorld?.Groups.FirstOrDefault(g => g.GroupId == captain?.GroupId);
        if (group is not null && (captain is null || CampaignEvents == null || MainObjectives.SkipLast(1).Any(id => quest?.ObjectiveStates.GetValueOrDefault(id) != "completed") ||
            group.Members.Length != 1 || group.Members[0].SignatureTypeId != captain.SignatureTypeId ||
            group.Members[0].CarrierId != captain.GroupId + ":carrier:1" ||
            campaign.PirateCompositions.Where(p => p.GroupId == captain.GroupId).SelectMany(p => p.Drones).Any(d => d.LayoutId != captain.EscortLayoutId)) ||
            campaign.CaptainSignalSent && group is null) throw new ScenarioException("Invalid captain encounter binding.");
        var terminal = campaign.FinaleResult;
        if (terminal is null)
        {
            if (group?.Retired == true || quest?.Status is "completed" or "failed") throw new ScenarioException("Missing campaign settlement.");
            return;
        }
        var result = campaign.EncounterResults.FirstOrDefault(r => r.Binding.BattleId == terminal.BattleId);
        if (CampaignEvents == null || captain is null || result is null || quest is null || terminal.ElapsedGameTimeMs < 0 || terminal.ElapsedGameTimeMs > world.GameTimeMs ||
            terminal.EarnedTokens < terminal.FinalRewardTokens || terminal.FinalRewardTokens < 0 || terminal.FinalRewardTokens > captain.RewardTokens ||
            terminal.LostCrewIds.IsDefault || terminal.LostDroneIds.IsDefault ||
            terminal.LostCrewIds.Any(string.IsNullOrWhiteSpace) || terminal.LostDroneIds.Any(string.IsNullOrWhiteSpace) ||
            terminal.CompletedJobs != MainObjectives.Count(id => quest.ObjectiveStates.GetValueOrDefault(id) == "completed") ||
            terminal.FinalRewardReceipt != (terminal.FinalRewardTokens > 0 ? "finale:" + terminal.BattleId : null))
            throw new ScenarioException("Invalid saved campaign outcome.");
        var carrier = result.Units.Single(u => u.Side == result.PlayerSide && u.Kind == TacticalUnitKind.Carrier);
        string expected = carrier.Hull == 0 ? CaptainFinaleOutcomes.CarrierLost : result.PlayerWon ? CaptainFinaleOutcomes.Victory : CaptainFinaleOutcomes.Defeat;
        var wing = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId).CarrierState?.OwnedDrones ?? [];
        var script = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(CampaignEvents!.EncounterClosed));
        if (terminal.NarrativeTextKey != script.Node(CampaignEvents.Outcome[expected]).TextKey || terminal.EarnedTokens != StoryIncome(campaign, terminal.FinalRewardTokens) ||
            !terminal.LostCrewIds.SequenceEqual(campaign.PilotMemorial.Select(m => m.Pilot.Id).Distinct().Order(StringComparer.Ordinal)) ||
            !terminal.LostDroneIds.SequenceEqual(StoryLostDrones(campaign, wing)) ||
            expected == CaptainFinaleOutcomes.Victory && world.PlayerTokens < long.MaxValue && terminal.FinalRewardTokens != captain.RewardTokens ||
            terminal.Outcome != expected || expected != CaptainFinaleOutcomes.CarrierLost && result.Binding.GroupId != captain.GroupId ||
            expected == CaptainFinaleOutcomes.Victory && quest.Status != "completed" ||
            expected != CaptainFinaleOutcomes.Victory && (quest.Status != "failed" || terminal.FinalRewardTokens != 0))
            throw new ScenarioException("Campaign outcome disagrees with battle or quest.");
    }
}
