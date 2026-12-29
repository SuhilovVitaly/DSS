using System.Collections.Immutable;
using System.Globalization;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private string? DockDialogueId => _registry.Scope == null ? "dialogue.station-docking" : _registry.Scope.Manifest.DockRequested;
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
                (AuroraPermit(_dialogue.Active) || IsOpeningScene(_dialogue.Active.DialogueDefinitionId) || _dialogue.Active.DialogueDefinitionId == CampaignBriefingDialogue);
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

    // Only remap an exact match for a retired opening frame. The ordinary validation below
    // still checks the replacement against the installed package and the restored crew.
    private DialogueState? RestoreOpeningFrame(DialogueState active, IReadOnlyList<SpaceObjectRuntime> objects,
        string? player, DemoCampaignData campaign)
    {
        if (active.Frame is not { } frame || active.CanAbort || active.Choices.IsDefault || frame.Choices.IsDefault ||
            active.DialogueDefinitionId is not ("passage" or "ambush") || !_registry.Dialogues.Contains(active.DialogueDefinitionId))
            return null;

        var scene = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(active.DialogueDefinitionId));
        bool passage = scene.DialogueId == "passage";
        if (passage ? scene.Nodes is not [{ Comic: "log", NodeId: "bridge" }]
            : scene.Nodes.FirstOrDefault(n => n.NodeId == "call")?.ListenerTextKey != "Aurora.ambush.call.captain")
            return null;
        string id = active.CurrentNodeId;
        string key = $"Aurora.{scene.DialogueId}.{id}";
        DialogueChoice Link(string action, string? to = null) => new(action, key + "." + action, to, EndsScene: to == null);
        DialogueNode? retired = (scene.DialogueId, id) switch
        {
            ("passage", "bridge") => new(id, "Navigator", key, [Link("display", "survey")], "asset:bridge"),
            ("passage", "survey") => new(id, "Navigator", key, [Link("protocol", "beacon")], "asset:survey"),
            ("passage", "beacon") => new(id, "Navigator", key, [Link("check", "transit"), Link("confirm", "transit")], "asset:beacon"),
            ("passage", "transit") => new(id, null!, key, [Link("enter")], "asset:transit", "CHR-0001"),
            ("ambush", "contact") => new(id, "Navigator", key, [Link("hail", "call")], "asset:contact"),
            ("ambush", "call") => new(id, null!, key, [Link("retry", "trail"), Link("emergency", "trail")], "asset:bridge", "CHR-0001"),
            ("ambush", "trail") => new(id, null!, key, [Link("report", "collapse")], "asset:trail", "CHR-PLAYER-DEFENSE"),
            ("ambush", "collapse") => new(id, null!, key, [Link("launch")], "asset:collapse", "CHR-PLAYER-DEFENSE"),
            _ => null
        };
        if (retired == null || frame.SpeakerRole != retired.SpeakerRole || frame.SpeakerId != retired.SpeakerId) return null;
        var old = DialogueRuntime.Bind(active, retired, FrameParticipant(active, retired, objects, player, campaign));
        if (!MatchesFrame(active, old)) return null;
        var next = scene.Nodes.FirstOrDefault(n => n.NodeId == (passage ? "bridge" : id));
        return next == null ? null : DialogueRuntime.Bind(active, next, FrameParticipant(active, next, objects, player, campaign));
    }

    // The old save stores the portrait twice. Migrate only matching pairs before normal frame validation.
    private DialogueState? RestoreFreeportFrame(DialogueState active)
    {
        if (active.Frame is not { } frame || active.SpeakerPortraitImage != frame.Portrait ||
            UpdatedFreeportPortrait(frame.ParticipantId, frame.Portrait) is not { } current)
            return null;
        return active with { SpeakerPortraitImage = current, Frame = frame with { Portrait = current } };
    }

    private string? UpdatedFreeportPortrait(string id, string? previous)
    {
        // Early local saves referenced the standalone officer frame through the M10 catalogue.
        if (id == "AR-SECURITY" && previous == "Images/Persons/M10/Whole/Etienne_Morel/OXBLOODAEGIS/portrait/indifference.png")
            return "asset:officer";
        string? alias = (id, previous) switch
        {
            ("CHR-0003", "Images/Persons/W10/Whole/Marina_Ayala/IVORYFLIGHT/portrait/indifference.png") => "dispatch",
            ("CHR-0003", "Images/Persons/W10/Whole/Marina_Ayala/OXBLOODAEGIS/portrait/indifference.png") => "dispatch",
            ("AR-BUYER", "Images/Persons/W10/Whole/Abril_Cervantes/IVORYFLIGHT/portrait/indifference.png") => "buyer",
            ("AR-BUYER", "Images/Persons/W10/Whole/Abril_Cervantes/OXBLOODAEGIS/portrait/indifference.png") => "buyer",
            ("AR-COLLECTOR", "Images/Persons/W10/Whole/Aiko_Fujisawa/IVORYFLIGHT/portrait/indifference.png") => "collector",
            ("AR-COLLECTOR", "Images/Persons/W10/Whole/Aiko_Fujisawa/OXBLOODAEGIS/portrait/indifference.png") => "collector",
            _ => null
        };
        return alias != null && _registry.Scope?.Manifest.Assets?.TryGetValue(alias, out var path) == true &&
            path.StartsWith("shared:", StringComparison.Ordinal) ? path[7..] : null;
    }

    private static bool MatchesFrame(DialogueState active, DialogueState expected) =>
        active.Frame is { } frame && !frame.Choices.IsDefault && !active.Choices.IsDefault &&
        active with { Frame = expected.Frame, Choices = expected.Choices } == expected &&
        frame with { Choices = expected.Choices } == expected.Frame &&
        frame.Choices.SequenceEqual(expected.Choices) && active.Choices.SequenceEqual(expected.Choices);

    private void ValidateDialogueState(DialogueSaveState? save, IReadOnlyList<SpaceObjectRuntime> objects,
        string? player, DemoCampaignData campaign)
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
            if (_registry.Scope?.HasFrames == true)
            {
                var node = definition.Node(active.CurrentNodeId);
                var expected = DialogueRuntime.Bind(active, node, FrameParticipant(active, node, objects, player, campaign));
                if (active.CanAbort != definition.CanAbort || !MatchesFrame(active, expected))
                    throw new ScenarioException("Invalid saved dialogue frame.");
            }
            else if (active.Frame != null) throw new ScenarioException("Unexpected dialogue frame.");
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
        string instance = $"dialogue-{_dialogue.NextInstanceId + 1}";
        var parameters = ImmutableDictionary<string, string>.Empty;
        if (definitionId == "arrival" && _demoCampaign.Lieutenant is { } profile)
            parameters = parameters.Add("lieutenant", profile.DisplayName);
        if (station?.PortFeeCreditsPerDay is { } fee)
            parameters = parameters.Add("portFeeCreditsPerDay", fee.ToString(CultureInfo.InvariantCulture));
        DialogueState initial = new(instance, definitionId, stationId, participantId, node.NodeId, 0,
            definition.CanAbort, [], node.TextKey, node.SpeakerRole, crew?.DisplayName ?? shipCrew?.DisplayName ?? participantId,
            crew?.PortraitImage ?? shipCrew?.PortraitAssetId, parameters);
        if (_registry.Scope?.HasFrames == true)
        {
            try { initial = DialogueRuntime.Bind(initial, node, FrameParticipant(initial, node, _objects, PlayerShipObjectId, _demoCampaign)); }
            catch (ContentException ex) { return ex.Message; }
        }
        _dialogue.NextInstanceId++;
        _dialogue.Active = initial;
        _dialogue.ResumeSpeed = _clock.Speed;
        // Freeze exactly at the command's authoritative time, including on save-before-snapshot.
        StopAllTurnHolds();
        _clock.Reset(_processedWorldTimeMs, SimulationSpeed.Speed0, time, _clock.Capture().MotionQuarterRemainder);
        _dialogue.Emit(instance, "dialogue_started", time, commandId);
        return null;
    }

    private string? ValidateDialogueDock(DialogueState active, long time)
    {
        if (IsAiBase(active.StationObjectId)) return "station_access_denied";
        if (active.DialogueDefinitionId != DockDialogueId) return "dialogue_start_not_allowed";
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
        if (!_demoDefinitions.OpeningOnly && _registry.Scope?.Graph?.Handler("revealOutpost")?.Guard is { } reveal &&
            active.DialogueDefinitionId == reveal.Get("dialogueId") && choice.ChoiceId == reveal.Get("choiceId") &&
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
        if (AuroraPermit(active))
        {
            var parameters = active.Parameters.Remove("sightAuto");
            active = active with { Parameters = HasDockProtocol(active) ? parameters.SetItem("sightAuto", "1") : parameters };
        }
        if (active.Frame is { } frame)
        {
            var choices = frame.Choices.Select((c, i) =>
            {
                var error = PrepareChoice(active, node.Choices[i], time, out _);
                return c with { Enabled = error == null, DisabledReasonKey = error };
            }).ToImmutableArray();
            return active with { Frame = frame with { Choices = choices }, Choices = choices };
        }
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

    internal static SceneSpeaker ResolveParticipant(string scene, DialogueNode node, SceneSpeaker binding,
        IEnumerable<SceneSpeaker> available)
    {
        if (binding.Source is "cast" or "neutral") return binding;
        var matches = available.Where(p => p.Source == binding.Source &&
            (node.SpeakerId != null ? p.Id == node.SpeakerId : p.Role == node.SpeakerRole)).Take(2).ToArray();
        if (matches.Length != 1 || string.IsNullOrWhiteSpace(matches[0].Name))
            throw new ContentException($"{scene}/{node.NodeId}: no unique participant for {binding.Role}.");
        return matches[0];
    }

    private SceneSpeaker FrameParticipant(DialogueState active, DialogueNode node, IReadOnlyList<SpaceObjectRuntime> objects,
        string? player, DemoCampaignData campaign)
    {
        var scope = _registry.Scope!;
        var binding = scope.Speaker(active.DialogueDefinitionId, node);
        string portrait = scope.Manifest.Assets![binding.Portrait[6..]];
        if (portrait.StartsWith("shared:", StringComparison.Ordinal)) portrait = portrait[7..];
        else portrait = binding.Portrait;
        IEnumerable<SceneSpeaker> Available()
        {
            var ship = objects.SingleOrDefault(o => o.InitialMotion.ObjectId == player);
            if (ship != null)
            {
                foreach (var c in ship.Crew)
                    yield return new(c.Id, c.DialogueDuty ?? c.Role ?? "", c.DisplayName, c.PortraitAssetId ?? portrait, "crew");
                if (ship.CaptainDisplayName is { } name)
                    yield return new(binding.Id, "Player", name, ship.CaptainPortraitImage ?? portrait, "player");
            }
            foreach (var station in objects.Where(o => o.InitialMotion.ObjectId == active.StationObjectId))
                foreach (var c in station.StationCrew)
                    yield return new(c.Id, c.Role, c.DisplayName, c.PortraitImage ?? portrait, "station");
            foreach (var p in campaign.Prisoners.Where(p => p.Id == active.ParticipantId && p.ShipId == player))
                yield return new(p.Id, "Prisoner", p.DisplayName, p.PortraitAssetId ?? portrait, "prisoner");
        }
        return ResolveParticipant(active.DialogueDefinitionId, node, binding with { Portrait = portrait }, Available());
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
        else if (ship is not null && node.SpeakerRole is "Engineer" or "Scanner" or "Navigator")
        {
            var crew = node.SpeakerRole == "Navigator" ? ship.Crew.FirstOrDefault(member => member.DialogueDuty == "Navigator" && (!_demoDefinitions.OpeningOnly || member.Id == "CHR-PLAYER-ENGINEER"))
                : node.SpeakerRole == "Engineer"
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
        if (command.Docking != null && (command.Action != DialogueAction.Choose || _dialogue.Active is not { } owner || !AuroraPermit(owner))) return "invalid_dock_request";
        if (command.Action == DialogueAction.Start)
        {
            if (command.DialogueDefinitionId is not { } id || !_registry.Dialogues.Contains(id)) return "unknown_dialogue";
            var definition = _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(id));
            // Docking can only start through the fully validated navigation command.
            if (!definition.AllowManualStart || id == DockDialogueId || id == SensorReportDialogueId) return "dialogue_start_not_allowed";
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
        if (_demoDefinitions.ChapterOne && active is { DialogueDefinitionId: "shuttle", CurrentNodeId: "identity" })
            return "profile_required";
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
            EndDialogue(time, command.CommandId, "dialogue_completed");
            CommitStory(terminalPlan, "choice/" + command.CommandId, time);
            return null;
        }
        var choice = currentNode.Choices.FirstOrDefault(c => c.ChoiceId == command.ChoiceId);
        if (choice is null) return "unknown_dialogue_choice";
        if (active.Revision == long.MaxValue) return "dialogue_value_overflow";
        if (AuroraPermit(active))
        {
            var dockError = CheckApproach(active, command, out bool issue);
            if (dockError != null) return dockError;
            if (issue)
            {
                var denied = PrepareChoice(active, choice, time, out _);
                if (denied != null) return denied;
                if (PreparePermit(active) is not { } assigned) return "invalid_dock_request";
                _dialogue.Active = assigned;
                _dialogue.Emit(active.InstanceId, "dialogue_advanced", time, command.CommandId);
                return null;
            }
        }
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
        DialogueState? nextFrame = null;
        if (active.Frame != null && choice.NextNodeId is { } target)
        {
            var next = definitionForChoice.Node(target);
            try
            {
                var speaker = FrameParticipant(active, next, result!.Objects, PlayerShipObjectId, _demoCampaign);
                nextFrame = DialogueRuntime.Bind(active with { Revision = active.Revision + 1 }, next, speaker);
            }
            catch (ContentException ex) { return ex.Message; }
        }
        var previous = active.Frame == null ? ResolveUtterance(active, currentNode) : null;
        _objects.Clear();
        _objects.AddRange(result!.Objects);
        PlayerCredits = result.Credits;
        _dialogue.Progress = result.Progress;
        _voyageLedgers = finance;
        if (choice.NextNodeId is null || result.EndDialogue)
        {
            if (active.DialogueDefinitionId == CampaignBriefingDialogue && CampaignEvents?.Choices.Contains(choice.ChoiceId) == true)
            {
                CompleteCampaignIntro();
                CommitStoryChange(_demoCampaign);
            }
            EndDialogue(time, command.CommandId, "dialogue_completed");
            CommitStory(choicePlan, "choice/" + command.CommandId, time);
            if (ChapterServices && active.DialogueDefinitionId == DockDialogueId && ChapterShip.IsDocked)
                ReturnChapterLoads();
            return null;
        }
        var node = definitionForChoice.Node(choice.NextNodeId);
        _dialogue.Active = nextFrame ?? active with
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
