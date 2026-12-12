using System.Collections.Immutable;
using System.Globalization;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private const string OpeningInterrogationDialogue = "dialogue.demo-opening-interrogation";
    private readonly DialogueRuntime _dialogue = new();
    private readonly Queue<DialogueCommand> _pendingDialogueCommands = new();

    public void ReceiveDialogueCommand(DialogueCommand command) => QueueDialogueCommand(command);

    /// <summary>Queue the command and report whether its owning scene requires a continuation checkpoint.</summary>
    public bool QueueDialogueCommand(DialogueCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        lock (_worldStateLock)
        {
            if (CombatOrLootOpen) RejectDialogueCommandDuringTacticalBattle(command);
            else _pendingDialogueCommands.Enqueue(command);
            return _dialogue.Active?.InstanceId == command.DialogueInstanceId &&
                _dialogue.Active.DialogueDefinitionId is OpeningAmbushDialogue or OpeningInterrogationDialogue or OpeningFuelDialogue or CampaignBriefingDialogue;
        }
    }

    // Mirrors the ordinary queue's duplicate handling, but answers at once so the command can
    // never apply after the battle ends. Only the dialogue command journal and events change.
    private void RejectDialogueCommandDuringTacticalBattle(DialogueCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.CommandId)) return;
        long time = _clock.Capture().MotionTimeMs;
        if (_dialogue.ProcessedCommandIds.Contains(command.CommandId))
        {
            _dialogue.Emit(command.DialogueInstanceId, "dialogue_duplicate", time, command.CommandId);
            return;
        }
        _dialogue.ProcessedCommandIds = _dialogue.ProcessedCommandIds.Add(command.CommandId);
        _dialogue.Emit(command.DialogueInstanceId, TacticalBattleActiveReason, time, command.CommandId);
    }

    private void ValidateDialogueState(DialogueSaveState? save, IReadOnlyList<SpaceObjectRuntime> objects)
    {
        ValidateStoryDialogue(save);
        foreach (var station in objects)
            if (station.PortFeeCreditsPerDay < 0 || station.SecurityZoneRadiusKm <= 0 || station.PiracyWarningGracePeriodMs < 0)
                throw new ScenarioException("Invalid station docking/security configuration.");
        if (save?.ActiveDialogue is { } active)
        {
            if (!_registry.Dialogues.Contains(active.DialogueDefinitionId))
                throw new ScenarioException("Unknown saved dialogue definition.");
            var definition = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(active.DialogueDefinitionId));
            if (!definition.Nodes.Any(n => n.NodeId == active.CurrentNodeId) || active.Revision < 0 ||
                active.StationObjectId is not null && !objects.Any(o => o.InitialMotion.ObjectId == active.StationObjectId))
                throw new ScenarioException("Invalid saved dialogue context.");
        }
    }

    private void LoadDialogueState(DialogueSaveState? save, long time)
    {
        _pendingDialogueCommands.Clear();
        _dialogue.Load(save);
        if (_dialogue.Active is not null)
        {
            _dialogue.ResumeSpeed ??= _clock.Speed;
            StopAllTurnHolds();
            _clock.Reset(_processedWorldTimeMs, SimulationSpeed.Speed0, time, _clock.Capture().MotionQuarterRemainder);
        }
    }

    private string? StartDialogue(string definitionId, string? stationId, string participantId, string commandId, long time)
    {
        if (_dialogue.Active is not null) return "dialogue_active";
        if (!_registry.Dialogues.Contains(definitionId)) return "unknown_dialogue";
        var definition = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(definitionId));
        var error = DialogueChoiceValidator.Validate(definition.Conditions, _dialogue.Progress);
        if (error is not null) return error;
        var node = definition.Node(definition.EntryNodeId);
        var station = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == stationId);
        var crew = station?.StationCrew.FirstOrDefault(c => c.Id == participantId);
        var shipCrew = stationId is null ? _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId)?.Crew.FirstOrDefault(c => c.Id == participantId) : null;
        string instance = $"dialogue-{++_dialogue.NextInstanceId}";
        var parameters = ImmutableDictionary<string, string>.Empty;
        if (station?.PortFeeCreditsPerDay is { } fee)
            parameters = parameters.Add("portFeeCreditsPerDay", fee.ToString(CultureInfo.InvariantCulture));
        _dialogue.Active = new(instance, definitionId, stationId, participantId, node.NodeId, 0,
            definition.CanAbort, [], node.TextKey, node.SpeakerRole, crew?.DisplayName ?? shipCrew?.DisplayName ?? participantId,
            crew?.PortraitImage ?? shipCrew?.PortraitAssetId, parameters);
        _dialogue.ResumeSpeed = _clock.Speed;
        // Freeze exactly at the command's authoritative time, including on save-before-snapshot.
        StopAllTurnHolds();
        _clock.Reset(_processedWorldTimeMs, SimulationSpeed.Speed0, time, _clock.Capture().MotionQuarterRemainder);
        _dialogue.Emit(instance, "dialogue_started", time, commandId);
        return null;
    }

    private string? ValidateDialogueDock(DialogueState active, long time)
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        var nav = ship?.Modules.FirstOrDefault(m => IsNavigationCommandType(
            _registry.ModuleTypes.GetDefinition(m.ModuleTypeIndex), NavigationComputerCommandTypes.Dock));
        if (ship is null || nav is null) return CommandReasonCodes.ModuleUnavailable;
        var outcome = TryStartNavigationCommand(new("dialogue-validation", 0, PlayerShipObjectId!, nav.ModuleId,
            NavigationComputerCommandTypes.Dock, TargetObjectId: active.StationObjectId), time, validateOnly: true);
        return outcome.Disposition == CommandStartDisposition.Rejected ? outcome.ReasonCode : null;
    }

    private string? PrepareChoice(DialogueState active, DialogueChoice choice, long time, out DialogueEffectResult? result)
    {
        result = null;
        if (active.DialogueDefinitionId == OpeningInterrogationDialogue && choice.ChoiceId == "reveal-outpost" &&
            BuildOpeningInvestigation() is null) return "opening_refuel_unavailable";
        var error = DialogueChoiceValidator.Validate(choice.Conditions, _dialogue.Progress);
        return error ?? DialogueEffectTransaction.Prepare(_registry, _objects.ToImmutableArray(), PlayerShipObjectId!,
            active, _dialogue.Progress, PlayerCredits, time, choice.Effects,
            () => ValidateDialogueDock(active, time), PlayerFreeHoldKg, out result, _processedWorldTimeMs);
    }

    private DialogueState? BuildDialogueSnapshot(long time)
    {
        if (_dialogue.Active is not { } active) return null;
        var definition = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(active.DialogueDefinitionId));
        var node = definition.Node(active.CurrentNodeId);
        var utterance = ResolveUtterance(active, node);
        return active with
        {
            SpeakerRole = utterance.SpeakerRole,
            SpeakerDisplayName = utterance.SpeakerDisplayName,
            SpeakerPortraitImage = utterance.SpeakerPortraitImage,
            PortraitBackground = node.PortraitBackground ?? definition.PortraitBackground,
            Choices = node.Choices.IsEmpty
                ? [new DialogueChoiceSnapshot("continue", "Dialogue.Continue", true)]
                : node.Choices.Select(choice =>
        {
            var error = PrepareChoice(active, choice, time, out _);
            return new DialogueChoiceSnapshot(choice.ChoiceId, choice.TextKey, error is null, error);
        }).ToImmutableArray()
        };
    }

    private DialogueUtteranceSnapshot ResolveUtterance(DialogueState active, DialogueNode node)
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        var station = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == active.StationObjectId);
        var stationCrew = station?.StationCrew.FirstOrDefault(member => member.Role == node.SpeakerRole);
        (string? name, string? portrait) = (active.SpeakerDisplayName, active.SpeakerPortraitImage);
        if (node.SpeakerRole == "Captain" && ship is not null)
            (name, portrait) = (ship.CaptainDisplayName, ship.CaptainPortraitImage);
        else if (stationCrew is not null)
            (name, portrait) = (stationCrew.DisplayName, stationCrew.PortraitImage);
        else if (node.SpeakerRole == "Prisoner")
        {
            var prisoner = _demoCampaign.Prisoners.FirstOrDefault(p => p.Id == active.ParticipantId && p.ShipId == PlayerShipObjectId);
            (name, portrait) = (prisoner?.DisplayName, prisoner?.PortraitAssetId);
        }
        else if (ship is not null && node.SpeakerRole is "Engineer" or "Scanner")
        {
            var crew = node.SpeakerRole == "Engineer"
                ? ship.Crew.FirstOrDefault(member => IsEngineer(member.Role))
                : ship.Crew.FirstOrDefault(member => member.Id == BuildSensorOperatorProjection()?.CrewId);
            (name, portrait) = (crew?.DisplayName, crew?.PortraitAssetId);
        }
        return new(node.SpeakerRole, name, portrait, node.TextKey, active.Parameters);
    }

    private void ApplyPendingDialogueCommands(long time)
    {
        while (_pendingDialogueCommands.TryDequeue(out var command))
        {
            if (string.IsNullOrWhiteSpace(command.CommandId)) continue;
            if (_dialogue.ProcessedCommandIds.Contains(command.CommandId))
            {
                _dialogue.Emit(command.DialogueInstanceId, "dialogue_duplicate", time, command.CommandId);
                continue;
            }
            _dialogue.ProcessedCommandIds = _dialogue.ProcessedCommandIds.Add(command.CommandId);
            var error = ApplyDialogueCommand(command, time);
            if (error is not null) _dialogue.Emit(command.DialogueInstanceId, error, time, command.CommandId);
        }
    }

    private string? ApplyDialogueCommand(DialogueCommand command, long time)
    {
        if (CampaignEnded) return CampaignEndedReason;
        if (CombatOrLootOpen) return TacticalBattleActiveReason;
        if (command.Action == DialogueAction.Start)
        {
            if (command.DialogueDefinitionId is not { } id || !_registry.Dialogues.Contains(id)) return "unknown_dialogue";
            var definition = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(id));
            // Docking can only start through the fully validated navigation command.
            if (!definition.AllowManualStart || id == "dialogue.station-docking") return "dialogue_start_not_allowed";
            if (string.IsNullOrWhiteSpace(command.ParticipantId) || !_objects.Any(o =>
                o.InitialMotion.ObjectId == command.ParticipantId ||
                !o.StationCrew.IsDefaultOrEmpty && o.StationCrew.Any(c => c.Id == command.ParticipantId) ||
                !o.Crew.IsDefaultOrEmpty && o.Crew.Any(c => c.Id == command.ParticipantId))) return "unknown_participant";
            var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
            if (ship is null || ship.IsDestroyed) return "player_destroyed";
            if (command.StationObjectId is { } stationId && !_objects.Any(o => o.InitialMotion.ObjectId == stationId && o.ObjectType == SpaceObjectType.Station)) return "unknown_station";
            return StartDialogue(id, command.StationObjectId, command.ParticipantId, command.CommandId, time);
        }
        if (_dialogue.Active is not { } active || command.DialogueInstanceId != active.InstanceId) return "dialogue_instance_mismatch";
        if (command.ExpectedRevision != active.Revision) return "dialogue_revision_mismatch";
        if (command.Action is DialogueAction.Abort or DialogueAction.Choose && ActiveRadioEvent(active.DialogueDefinitionId) is { } eventId)
        {
            var response = ExecuteDemoCampaign(new ChooseDemoEventCommand(command.CommandId, _demoCampaign.Revision, eventId,
                command.Action == DialogueAction.Abort ? "decline" : command.ChoiceId ?? ""));
            return response.Applied ? null : response.Reason;
        }
        if (command.Action == DialogueAction.Abort)
        {
            if (!active.CanAbort) return "dialogue_abort_not_allowed";
            EndDialogue(time, command.CommandId, "dialogue_aborted");
            return null;
        }
        if (command.Action != DialogueAction.Choose) return "unknown_dialogue_action";
        var definitionForChoice = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(active.DialogueDefinitionId));
        var currentNode = definitionForChoice.Node(active.CurrentNodeId);
        if (currentNode.Choices.IsEmpty && command.ChoiceId == "continue")
        {
            if (!PlanStoryChoice(active, command, null, out var terminalPlan)) return "story_rejected";
            if (active.DialogueDefinitionId == OpeningFuelDialogue && _demoCampaign.Opening is { Phase: DemoOpeningPhase.FuelBriefingPending } opening &&
                _demoCampaign.Story?.OpeningInvestigation is { } investigation)
                _demoCampaign = _demoCampaign with
                {
                    Opening = opening with { Phase = DemoOpeningPhase.Guidance },
                    Story = _demoCampaign.Story with { OpeningInvestigation = investigation with { Stage = DemoOpeningPhase.Guidance } }
                };
            EndDialogue(time, command.CommandId, "dialogue_completed");
            CommitStory(terminalPlan, "choice/" + command.CommandId, time);
            return null;
        }
        var choice = currentNode.Choices.FirstOrDefault(c => c.ChoiceId == command.ChoiceId);
        if (choice is null) return "unknown_dialogue_choice";
        if (active.Revision == long.MaxValue) return "dialogue_value_overflow";
        var error = PrepareChoice(active, choice, time, out var result);
        if (error is not null) return error;
        System.Collections.Immutable.ImmutableArray<VoyageLedgerEntry> finance;
        try
        {
            finance = PrepareVoyageDockingFinance(result!.Objects, result.Credits);
            foreach (var removed in result.CargoRemovals) finance = PrepareVoyageCargoRemoval(finance, removed.ItemTypeIndex, removed.Quantity, removed.RealizedCost);
        }
        catch (OverflowException) { return "dialogue_value_overflow"; }
        StoryPlan? choicePlan = null;
        if ((choice.NextNodeId == null || result!.EndDialogue) && !PlanStoryChoice(active, command, result, out choicePlan))
            return "story_rejected";
        var previous = ResolveUtterance(active, currentNode);
        _objects.Clear();
        _objects.AddRange(result!.Objects);
        PlayerCredits = result.Credits;
        _dialogue.Progress = result.Progress;
        _voyageLedgers = finance;
        if (choice.NextNodeId is null || result.EndDialogue)
        {
            if (active.DialogueDefinitionId == CampaignBriefingDialogue && choice.ChoiceId is "accept" or "skip")
            {
                CompleteCampaignIntro();
                CommitStoryChange(_demoCampaign);
            }
            if (active.DialogueDefinitionId == OpeningAmbushDialogue && choice.ChoiceId == "enter-battle" &&
                _demoCampaign.Opening?.Phase == DemoOpeningPhase.Intro)
            {
                _demoCampaign = _demoCampaign with { Opening = new(DemoOpeningPhase.ReadyForAmbush) };
                _dialogue.ResumeSpeed = SimulationSpeed.Speed0;
            }
            if (active.DialogueDefinitionId == OpeningInterrogationDialogue && choice.ChoiceId == "reveal-outpost" &&
                _demoCampaign.Opening is { Phase: DemoOpeningPhase.Interrogation } opening)
            {
                var investigation = BuildOpeningInvestigation()!;
                _demoCampaign = _demoCampaign with
                {
                    Opening = opening with { Phase = DemoOpeningPhase.FuelBriefingPending },
                    Story = (_demoCampaign.Story ?? new()) with { OpeningInvestigation = investigation }
                };
                _dialogue.ResumeSpeed = SimulationSpeed.Speed0;
            }
            EndDialogue(time, command.CommandId, "dialogue_completed");
            CommitStory(choicePlan, "choice/" + command.CommandId, time);
            return null;
        }
        var node = definitionForChoice.Node(choice.NextNodeId);
        _dialogue.Active = active with
        {
            PreviousUtterance = previous,
            CurrentNodeId = node.NodeId,
            TextKey = node.TextKey,
            SpeakerRole = node.SpeakerRole,
            Revision = active.Revision + 1
        };
        // Terminal nodes expose an acknowledgement so the final line stays visible while time remains paused.
        _dialogue.Emit(active.InstanceId, "dialogue_advanced", time, command.CommandId, node.TextKey, active.Parameters);

        return null;
    }

    private void EndDialogue(long time, string? commandId, string code, string? textKey = null)
    {
        var active = _dialogue.Active!;
        _dialogue.Emit(active.InstanceId, code, time, commandId, textKey, active.Parameters);
        _dialogue.Active = null;
        bool sensorReport = active.DialogueDefinitionId == SensorReportDialogueId;
        if (sensorReport) AcknowledgeSensorReport();
        var speed = sensorReport || _demoCampaign.PendingSensorReport is not null ? SimulationSpeed.Speed0 : _dialogue.ResumeSpeed ?? SimulationSpeed.Speed0;
        _dialogue.ResumeSpeed = null;
        _clock.Reset(_processedWorldTimeMs, speed, time, _clock.Capture().MotionQuarterRemainder);
    }

    private void UpdateStationSecurity(long time)
    {
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        _dialogue.Progress = StationSecuritySystem.Update(_objects, PlayerShipObjectId, _dialogue.Progress, time);
        if (index < 0 || _objects[index] is not { IsDestroyed: true } ship) return;
        _objects[index] = ship with { InitialMotion = ClearSteeringControls(ship.InitialMotion) };
        if (SelectedObjectId == ship.InitialMotion.ObjectId) SelectedObjectId = null;
        if (ActiveObjectId == ship.InitialMotion.ObjectId) ActiveObjectId = null;
        StopAtStationSecurityDeadline(ship.StartGameTimeMs);
    }
}
