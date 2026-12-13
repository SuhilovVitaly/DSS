using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private QuestDefinition? SideJobs => CampaignEvents is { } hooks && _registry.Quests.Contains(hooks.SideQuestId) ?
        _registry.Quests.GetDefinition(_registry.Quests.GetIndex(hooks.SideQuestId)) : null;
    private static string RadioFlag(string id, string choice) => "demo.radio." + id + "." + choice;
    private string? ActiveRadioEvent(string dialogueId) => SideJobs?.RadioCalls?.FirstOrDefault(r => r.Value.DialogueId == dialogueId).Key;

    private void PublishOptionalRadio(long now)
    {
        if (_voyageState?.Phase is not (VoyagePhases.Undocking or VoyagePhases.InTransit) ||
            CurrentStoryObjective() is not { } objective || SideJobs is not { RadioCalls: { } calls } side ||
            _demoCampaign.StoryJobs.GetValueOrDefault(objective)?.ContractId is null ||
            _demoCampaign.StationJobs is not { } jobs) return;
        foreach (var (id, rule) in calls)
        {
            if (CampaignEvents?.Publishes(id) != true || rule.DuringObjective != objective || _demoCampaign.RadioEvents.ContainsKey(id)) continue;
            OptionalRadioData row;
            if (rule.Kind == "bounty")
            {
                var order = _demoCampaign.BountyOrders.Where(o => !o.Tracking &&
                    ProjectBounty(_demoCampaign, o).Eligibility == BountyEligibility.TargetAvailable).OrderBy(o => o.Id, StringComparer.Ordinal).FirstOrDefault();
                if (order is null) continue;
                row = new(id, order.Id);
            }
            else
            {
                var route = side.StoryRoutes![id];
                var map = CurrentVoyageMap();
                var edge = map?.Edges.FirstOrDefault(e => e.FromStationObjectId == route.OriginStationId && e.ToStationObjectId == route.DestinationStationId ||
                    e.ToStationObjectId == route.OriginStationId && e.FromStationObjectId == route.DestinationStationId);
                var ship = _objects.Single(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
                if (edge is null || _demoDefinitions.Jobs is not { } rules) continue;
                var frozen = BuildStationJobOffer(rules, route.OriginStationId, jobs.PublishedBucket, 0, StationJobTypes.Cargo,
                    route.DestinationStationId, edge, PirateRandom(MasterSeed, "radio:" + id), 0, 0,
                    rules.Limits.CargoTonnesMin, GetMaxSpeedKmS(ship) ?? map!.Rules.ReferenceSpeedMps / 1000, now) with
                { Id = "radio:" + id, ExpiresAtGameTimeMs = long.MaxValue };
                row = new(id, frozen.Id, frozen);
            }
            CommitStoryChange(_demoCampaign with { RadioEvents = _demoCampaign.RadioEvents.Add(id, row) });
        }
    }

    private ImmutableArray<OptionalEventSnapshot> BuildOptionalRadio()
    {
        if (SideJobs?.RadioCalls is not { } calls) return [];
        var items = ImmutableArray.CreateBuilder<OptionalEventSnapshot>();
        foreach (var row in _demoCampaign.RadioEvents.Values.OrderBy(e => e.EventId, StringComparer.Ordinal))
        {
            var rule = calls[row.EventId];
            var script = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(rule.DialogueId));
            var node = script.Node(script.EntryNodeId);
            var bounty = row.Offer is null ? _demoCampaign.BountyOrders.Single(b => b.Id == row.BindingId) : null;
            var choices = node.Choices.Select(choice => new DemoEventChoice(choice.ChoiceId, choice.TextKey,
                choice.ChoiceId == "decline" ? "Demo.Radio.NoChange" : rule.Kind == "cargo" ? "Demo.Radio.Pickup" : "Demo.Radio.Tracked")).ToImmutableArray();
            string? blocked = bounty is not null && row.Choice is null && ProjectBounty(_demoCampaign, bounty).Eligibility != BountyEligibility.TargetAvailable ?
                TargetBountyReasons.Unavailable : null;
            items.Add(new(row.EventId, rule.DialogueId, node.TextKey, row.Offer?.OriginStationId ?? bounty!.IssuerStationId,
                row.Offer?.DestinationStationId, row.Offer?.Payout ?? bounty!.RewardTokens, choices, row.Choice, row.ReceiptId, row.BindingId, blocked));
        }
        return items.ToImmutable();
    }

    private void PrepareRadioOpen(OpenDemoEventCommand command, ref string? reason, ref Action? commit)
    {
        var item = BuildOptionalRadio().FirstOrDefault(e => e.Id == command.EventId);
        if (item is null || item.Consumed || MainQuest?.Status != "active" || _dialogue.Active is not null)
        { reason = CampaignStoryReasons.WrongStage; return; }
        var station = _objects.Single(o => o.InitialMotion.ObjectId == _demoDefinitions.Cluster!.StartStationId);
        var dispatcher = station.StationCrew.FirstOrDefault(c => c.Role == "Dock Operator");
        if (dispatcher is null) { reason = DemoCampaignReasons.Unavailable; return; }
        commit = () => StartDialogue(item.DialogueId, station.InitialMotion.ObjectId, dispatcher.Id, command.CommandId, _processedSimulationTimeMs);
    }

    private void PrepareRadioChoice(ChooseDemoEventCommand command, ref DemoCampaignData candidate, ref string? reason, ref Action? commit)
    {
        if (string.IsNullOrWhiteSpace(command.EventId) || candidate.RadioEvents.GetValueOrDefault(command.EventId) is not { } row ||
            row.Choice is not null || MainQuest?.Status != "active" || _dialogue.Active is not { } active ||
            ActiveRadioEvent(active.DialogueDefinitionId) != row.EventId)
        { reason = CampaignStoryReasons.WrongStage; return; }
        var dialogue = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(active.DialogueDefinitionId));
        if (!dialogue.Node(active.CurrentNodeId).Choices.Any(c => c.ChoiceId == command.ChoiceId) || command.ChoiceId is not ("accept" or "decline"))
        { reason = "unknown_dialogue_choice"; return; }
        if (command.ChoiceId == "accept")
        {
            if (row.Offer is { } offer && candidate.StationJobs is { } jobs)
                candidate = candidate with { StationJobs = jobs with { Offers = jobs.Offers.Add(offer) } };
            else
                PrepareTargetBounty(new AcceptBountyCommand(command.CommandId, command.ExpectedRevision, row.BindingId), ref candidate, ref reason);
            if (reason is not null) return;
        }
        candidate = candidate with { RadioEvents = candidate.RadioEvents.SetItem(row.EventId, row with { Choice = command.ChoiceId, ReceiptId = command.CommandId }) };
        commit = () =>
        {
            _dialogue.Progress = _dialogue.Progress with { Flags = _dialogue.Progress.Flags.Add(RadioFlag(row.EventId, command.ChoiceId)) };
            EndDialogue(_processedSimulationTimeMs, command.CommandId, "dialogue_completed");
        };
    }

    private void ValidateOptionalRadio(DemoCampaignData campaign, GameStateData world)
    {
        if (campaign.RadioEvents is null) throw new ScenarioException("Invalid radio inbox.");
        var flags = world.DialogueState?.Progress.Flags;
        if (flags?.Any(flag => flag.StartsWith("demo.radio.", StringComparison.Ordinal) &&
            !campaign.RadioEvents.Values.Any(row => row?.Choice is not null && RadioFlag(row.EventId, row.Choice) == flag)) == true)
            throw new ScenarioException("Saved optional radio flag has no matching inbox receipt.");
        foreach (var (id, row) in campaign.RadioEvents)
        {
            if (row is null || row.EventId != id || SideJobs?.RadioCalls?.GetValueOrDefault(id) is not { } rule ||
                world.DialogueState?.Progress.Quests.ContainsKey(CampaignStoryIds.MainQuest) != true ||
                row.Choice is not (null or "accept" or "decline") || (row.Choice is null) != (row.ReceiptId is null) ||
                row.Choice is not null && (string.IsNullOrWhiteSpace(row.ReceiptId) || !campaign.CommittedCommandHashes.ContainsKey(row.ReceiptId) || !world.DialogueState.Progress.Flags.Contains(RadioFlag(id, row.Choice))))
                throw new ScenarioException("Invalid saved optional radio choice.");
            if (rule.Kind == "bounty")
            {
                if (row.Offer is not null || !campaign.BountyOrders.Any(o => o.Id == row.BindingId))
                    throw new ScenarioException("Optional event references an unknown bounty.");
                continue;
            }
            var route = SideJobs!.StoryRoutes![id];
            if (row.Offer is not { } offer || offer.Id != "radio:" + id || row.BindingId != offer.Id || offer.Type != StationJobTypes.Cargo ||
                offer.OriginStationId != route.OriginStationId || offer.DestinationStationId != route.DestinationStationId ||
                offer.MassKg <= 0 || offer.Count <= 0 || string.IsNullOrWhiteSpace(offer.ItemTypeId) || offer.Terms is null ||
                offer.Payout != StationJobPayout(offer.Terms) || offer.DeadlineDurationMs <= 0 || offer.ExpiresAtGameTimeMs != long.MaxValue)
                throw new ScenarioException("Invalid saved optional cargo offer.");
            var board = campaign.StationJobs ?? throw new ScenarioException("Optional cargo requires the station job board.");
            if ((row.Choice == "accept") != (board.Offers.Any(o => o == offer) || board.Obligations.Any(o => o.OfferId == offer.Id &&
                o.OriginStationId == offer.OriginStationId && o.DestinationStationId == offer.DestinationStationId && o.Payout == offer.Payout)))
                throw new ScenarioException("Optional cargo receipt disagrees with the job board.");
        }
        if (world.DialogueState?.ActiveDialogue is { } active && ActiveRadioEvent(active.DialogueDefinitionId) is { } eventId &&
            (!campaign.RadioEvents.TryGetValue(eventId, out var item) || item.Choice is not null))
            throw new ScenarioException("Active optional message disagrees with the inbox.");
    }
}
