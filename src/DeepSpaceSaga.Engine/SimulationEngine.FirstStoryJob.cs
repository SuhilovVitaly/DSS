using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private System.Collections.Immutable.ImmutableArray<string> MainObjectives => CampaignEvents?.QuestChanged ?? [];
    private string? CurrentStoryObjective() => MainQuest is { Status: "active" } quest ?
        MainObjectives.FirstOrDefault(id => quest.ObjectiveStates.GetValueOrDefault(id) == "active") : null;

    private StoryRouteRule? StoryRule(string objective) => _registry.Quests.Contains(CampaignStoryIds.MainQuest)
        ? _registry.Quests.GetDefinition(_registry.Quests.GetIndex(CampaignStoryIds.MainQuest)).StoryRoutes?.GetValueOrDefault(objective) : null;

    private void TickStoryJobs(long now)
    {
        if (CurrentStoryObjective() is { } id && StoryRule(id)?.PublishedCorridorRisk == true) { TickDangerousStoryJob(id, now); return; }
        if (CurrentStoryObjective() != CampaignStoryIds.FirstJob || _demoCampaign.StationJobs is not { } jobs ||
            StoryRule(CampaignStoryIds.FirstJob) is not { } rule) return;
        var row = _demoCampaign.StoryJobs.GetValueOrDefault(CampaignStoryIds.FirstJob);
        var obligation = jobs.Obligations.FirstOrDefault(o => o.ContractId == row?.ContractId);
        if (obligation?.Status == StationJobStatuses.Completed && row?.SaleId is not null)
        { CompleteStoryObjective(CampaignStoryIds.FirstJob); return; }
        EnsureStoryOffer(CampaignStoryIds.FirstJob, rule, now, jobs, row, obligation);
    }

    private void CommitStoryChange(DemoCampaignData next) => _demoCampaign = next with
    { Revision = checked(next.Revision + 1), CommitSequence = checked(next.CommitSequence + 1) };

    private void CompleteStoryObjective(string id)
    {
        if (MainQuest is not { } quest || quest.ObjectiveStates.GetValueOrDefault(id) != "active") return;
        var next = QuestStateStore.SetObjective(quest, id, "completed");
        _dialogue.Progress = _dialogue.Progress with { Quests = _dialogue.Progress.Quests.SetItem(quest.QuestId, next) };
        CommitStoryChange(_demoCampaign);
    }

    private void EnsureStoryOffer(string objective, StoryRouteRule rule, long now, StationJobsStateData jobs, StoryJobData? row, JobObligation? obligation)
    {
        if (obligation?.Status is StationJobStatuses.Completed or StationJobStatuses.Active ||
            row is { ContractId: null } && jobs.Offers.Any(o => o.Id == row.OfferId && o.ExpiresAtGameTimeMs > now)) return;
        int attempt = checked((row?.Attempt ?? 0) + 1);
        var offer = jobs.Offers.Where(o => o.OriginStationId == rule.OriginStationId && o.DestinationStationId == rule.DestinationStationId &&
            o.Type == rule.Type && o.ExpiresAtGameTimeMs > now).OrderBy(o => o.Count).ThenBy(o => o.Id, StringComparer.Ordinal).FirstOrDefault();
        if (offer is null)
        {
            var map = CurrentVoyageMap();
            var edge = map?.Edges.FirstOrDefault(e => e.FromStationObjectId == rule.OriginStationId && e.ToStationObjectId == rule.DestinationStationId ||
                e.ToStationObjectId == rule.OriginStationId && e.FromStationObjectId == rule.DestinationStationId);
            var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
            if (ship is null || map is null || edge is null || _demoDefinitions.Jobs is not { } rules) return;
            var generated = BuildStationJobOffer(rules, rule.OriginStationId, jobs.PublishedBucket, 0, rule.Type, rule.DestinationStationId, edge,
                new Random(attempt), 1, 1, Math.Max(1, rules.Limits.CargoTonnesMin), GetMaxSpeedKmS(ship) ?? map.Rules.ReferenceSpeedMps / 1000, now);
            offer = generated with { Id = $"story:{objective}:{attempt}" };
            jobs = jobs with { Offers = jobs.Offers.Add(offer) };
        }
        CommitStoryChange(_demoCampaign with { StationJobs = jobs, StoryJobs = _demoCampaign.StoryJobs.SetItem(objective, new(attempt, offer.Id)) });
    }

    private void BindStoryAcceptance(AcceptJobOfferCommand accepted, ref DemoCampaignData candidate)
    {
        if (CurrentStoryObjective() is not { } id || candidate.StoryJobs.GetValueOrDefault(id) is not { ContractId: null } row ||
            row.OfferId != accepted.OfferId) return;
        var obligation = candidate.StationJobs!.Obligations.Single(o => o.OfferId == accepted.OfferId);
        candidate = candidate with { StoryJobs = candidate.StoryJobs.SetItem(id, row with { ContractId = obligation.ContractId }) };
    }

    private void RecordFirstStorySale(string commandId, TradeExecutionReceipt receipt)
    {
        const string id = CampaignStoryIds.FirstJob;
        if (_demoCampaign.StoryJobs.GetValueOrDefault(id) is not { ContractId: not null, Sale: null } row ||
            CurrentStoryObjective() != id || StoryRule(id) is not { } rule || receipt.StationObjectId != rule.DestinationStationId ||
            receipt.ItemTypeId != rule.TradeItemId || receipt.ExecutedQuantity <= 0 ||
            !_demoCampaign.StationJobs!.Obligations.Any(o => o.ContractId == row.ContractId &&
                o.Status is StationJobStatuses.Active or StationJobStatuses.Completed)) return;
        CommitStoryChange(_demoCampaign with { StoryJobs = _demoCampaign.StoryJobs.SetItem(id, row with { SaleId = commandId, Sale = receipt }) });
    }

    private string? StoryBriefingKey(StoryRouteRule rule)
    {
        if (!_registry.Dialogues.Contains(rule.BriefingDialogueId)) return null;
        var definition = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(rule.BriefingDialogueId));
        return definition.Node(definition.EntryNodeId).TextKey;
    }

    private FirstStoryJobSnapshot? BuildFirstStoryJob()
    {
        const string id = CampaignStoryIds.FirstJob;
        if (_demoCampaign.StoryJobs.GetValueOrDefault(id) is not { } row || StoryRule(id) is not { } rule ||
            _demoCampaign.StationJobs is not { } jobs) return null;
        var offer = jobs.Offers.FirstOrDefault(o => o.Id == row.OfferId);
        var obligation = jobs.Obligations.FirstOrDefault(o => o.ContractId == row.ContractId);
        return new(rule.OriginStationId, rule.DestinationStationId, rule.TradeItemId!, offer?.Id, row.ContractId,
            row.SaleId, obligation?.Status == StationJobStatuses.Completed, offer is null ? null : StationJobBlocker(offer, jobs, StationJobsNow), StoryBriefingKey(rule));
    }

    private void ValidateStoryJobsForLoad(DemoCampaignData state, GameStateData world)
    {
        if (state.StoryJobs is null) throw new ScenarioException("Missing story job bindings.");
        var quest = world.DialogueState?.Progress.Quests.GetValueOrDefault(CampaignStoryIds.MainQuest);
        foreach (var id in MainObjectives.SkipLast(1))
        {
            var row = state.StoryJobs.GetValueOrDefault(id);
            if (quest?.ObjectiveStates.GetValueOrDefault(id) == "completed" &&
                (row?.ContractId is null || state.StationJobs?.Obligations.Any(o => o.ContractId == row.ContractId &&
                    o.Status == StationJobStatuses.Completed) != true || id == CampaignStoryIds.FirstJob && row.Sale is null))
                throw new ScenarioException("Completed campaign delivery has no matching settlement.");
            if (row != null && MainObjectives.TakeWhile(previous => previous != id)
                .Any(previous => quest?.ObjectiveStates.GetValueOrDefault(previous) != "completed"))
                throw new ScenarioException("Shipment precedes its prerequisite.");
        }
        foreach (var (id, row) in state.StoryJobs)
        {
            if (row is null || row.Attempt < 1 || string.IsNullOrWhiteSpace(row.OfferId) || StoryRule(id) is not { } rule ||
                state.StationJobs is not { } jobs || world.DialogueState?.Progress.Quests.ContainsKey(CampaignStoryIds.MainQuest) != true)
                throw new ScenarioException("Invalid story job binding.");
            var obligation = jobs.Obligations.FirstOrDefault(o => o.OfferId == row.OfferId);
            var offer = jobs.Offers.FirstOrDefault(o => o.Id == row.OfferId);
            if (row.ContractId != obligation?.ContractId || obligation is not null &&
                (obligation.OriginStationId != rule.OriginStationId || obligation.DestinationStationId != rule.DestinationStationId || obligation.Type != rule.Type) ||
                offer is not null && (offer.OriginStationId != rule.OriginStationId || offer.DestinationStationId != rule.DestinationStationId || offer.Type != rule.Type) ||
                (row.Sale is null) != (row.SaleId is null) || row.Sale is { } sale && (string.IsNullOrWhiteSpace(row.SaleId) ||
                id != CampaignStoryIds.FirstJob || row.ContractId is null || sale.TotalCredits <= 0 || sale.StationObjectId != rule.DestinationStationId || sale.ItemTypeId != rule.TradeItemId || sale.ExecutedQuantity <= 0))
                throw new ScenarioException("Story job does not match its contract or sale.");
            if (row.SaleId is not null && world.CommandReceipts?.FirstOrDefault(r => r.CommandId == row.SaleId) is { } receipt &&
                (receipt.Status != CommandResultStatus.Executed || receipt.CommandType != TradeCommandTypes.Sell || receipt.TradeReceipt is not { } trade ||
                trade.StationObjectId != row.Sale!.StationObjectId || trade.ItemTypeId != row.Sale.ItemTypeId ||
                trade.ExecutedQuantity != row.Sale.ExecutedQuantity || trade.TotalCredits != row.Sale.TotalCredits))
                throw new ScenarioException("Saved story sale conflicts with the market receipt.");
        }
    }
}
