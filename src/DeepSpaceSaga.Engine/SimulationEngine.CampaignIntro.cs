using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private const string CampaignBriefingDialogue = "dialogue.demo-campaign-intro";
    private const string SurvivedOpeningLoss = "demo.main.survived-opening-loss";
    private QuestState? MainQuest => _dialogue.Progress.Quests.GetValueOrDefault(CampaignStoryIds.MainQuest);

    private void TryStartCampaignBriefing()
    {
        if (_demoCampaign.CatalogFingerprint is null || MainQuest is not null || _dialogue.Active is not null ||
            CombatOrLootOpen || HasCapturedEncounter || _encounterStoragePending ||
            !_registry.Dialogues.Contains(CampaignBriefingDialogue) || !_registry.Quests.Contains(CampaignStoryIds.MainQuest)) return;
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (ship is null || ship.IsDestroyed) return;
        const string visitedPort = "demo.main.visited-refuel-port";
        bool guidance = _demoCampaign.Opening?.Phase == DemoOpeningPhase.Guidance;
        if (guidance && ship.IsDocked && !_dialogue.Progress.Flags.Contains(visitedPort))
            _dialogue.Progress = _dialogue.Progress with { Flags = _dialogue.Progress.Flags.Add(visitedPort) };
        bool finishedPortVisit = guidance && _dialogue.Progress.Flags.Contains(visitedPort) &&
            (!ship.IsDocked || CaptureCommandReceipts().Any(r => r.CommandType == TradeCommandTypes.Refuel &&
                r.Status == CommandResultStatus.Executed && r.TradeReceipt?.StationObjectId == ship.DockedStationObjectId));
        if (!finishedPortVisit && !(_demoCampaign.LegacyBriefingPending && ship.IsDocked) && !_dialogue.Progress.Flags.Contains(SurvivedOpeningLoss)) return;
        var station = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == _demoDefinitions.Cluster?.StartStationId);
        var dispatcher = station?.StationCrew.FirstOrDefault(c => c.Role == "Dock Operator");
        if (station is not null && dispatcher is not null)
            StartDialogue(CampaignBriefingDialogue, station.InitialMotion.ObjectId, dispatcher.Id, "demo-main-briefing", _processedSimulationTimeMs);
    }

    private void CompleteCampaignIntro()
    {
        if (MainQuest is not null) return;
        var definition = _registry.Quests.GetDefinition(_registry.Quests.GetIndex(CampaignStoryIds.MainQuest));
        var quest = QuestStateStore.SetObjective(QuestStateStore.Start(definition), CampaignStoryIds.Intro, "completed");
        _dialogue.Progress = _dialogue.Progress with { Quests = _dialogue.Progress.Quests.Add(quest.QuestId, quest) };
    }

    private void PrepareIntroAcknowledgement(AcknowledgeIntroCommand command, ref string? reason, ref Action? commit)
    {
        if (MainQuest is not null) { reason = CampaignStoryReasons.AlreadySeen; return; }
        if (_dialogue.Active is not { DialogueDefinitionId: CampaignBriefingDialogue } active || !command.Skip && active.CurrentNodeId != "captain")
        { reason = CampaignStoryReasons.WrongStage; return; }
        commit = () =>
        {
            CompleteCampaignIntro();
            EndDialogue(_processedSimulationTimeMs, command.CommandId, "dialogue_completed");
        };
    }

    private DemoStorySnapshot? BuildStoryProjection()
    {
        if (_demoCampaign.FinaleResult is { } finale)
            return (_demoCampaign.Story ?? new()) with { Objective = null, Finale = finale };
        string? objective = CurrentStoryObjective() ??
            (_dialogue.Active?.DialogueDefinitionId == CampaignBriefingDialogue ? CampaignStoryIds.Intro : null);
        if (objective is null) return _demoCampaign.Story;
        return (_demoCampaign.Story ?? new()) with
        {
            Objective = new(CampaignStoryIds.MainQuest, objective, "active", "Demo.CampaignStory." + objective,
                _demoCampaign.StoryJobs.GetValueOrDefault(objective)?.ContractId),
            FirstJob = BuildFirstStoryJob(),
            DangerousJob = BuildDangerousStoryJob(),
            Captain = BuildCaptainChallenge(),
            OptionalEvents = BuildOptionalRadio()
        };
    }

    private void ValidateStoryDialogue(DialogueSaveState? save)
    {
        if (save is null) return;
        var quest = save.Progress.Quests.GetValueOrDefault(CampaignStoryIds.MainQuest);
        if (save.ActiveDialogue?.DialogueDefinitionId == CampaignBriefingDialogue &&
            (quest is not null || !_registry.Quests.Contains(CampaignStoryIds.MainQuest)))
            throw new ScenarioException("Campaign briefing conflicts with saved quest.");
        if (quest is null) return;
        if (!_registry.Quests.Contains(CampaignStoryIds.MainQuest) || quest.QuestId != CampaignStoryIds.MainQuest ||
            quest.ObjectiveStates is null || quest.ObjectiveStates.GetValueOrDefault(CampaignStoryIds.Intro) != "completed" ||
            !_registry.Quests.GetDefinition(_registry.Quests.GetIndex(CampaignStoryIds.MainQuest)).Objectives.ToHashSet().SetEquals(quest.ObjectiveStates.Keys) ||
            quest.ObjectiveStates.Values.Any(v => v is not ("active" or "completed" or "failed")))
            throw new ScenarioException("Invalid saved campaign quest.");
        var ordered = MainObjectives.Select(id => quest.ObjectiveStates[id]).SkipWhile(status => status == "completed").ToArray();
        string expected = ordered.Length == 0 ? "completed" : ordered[0];
        if (quest.Status != expected || ordered.Skip(1).Any(status => status != "active"))
            throw new ScenarioException("Saved campaign objectives disagree with their sequence.");
    }
}
