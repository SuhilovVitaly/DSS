using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Dialogue;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    public ScenarioResourcesView? CaptureScenarioResources()
    {
        lock (_worldStateLock)
        {
            if (_scenarioContext == null || _registry.Scope is not { } scope) return null;
            return new(_scenarioContext.View, scope.ContentRoot, scope.Root, scope.English, scope.Russian,
                scope.Manifest.Assets ?? ImmutableDictionary<string, string>.Empty,
                scope.Dialogues.Where(d => d.Beacon != null).ToImmutableDictionary(d => d.DialogueId, d => d.Beacon!),
                scope.Graph?.Scene("interrogate"), scope.Manifest.SensorContact) { Comics = scope.Comics };
        }
    }

    private sealed record StoryPlan(ScenarioContext Context, DialogueProgressState Progress,
        string? Dialogue, bool Pause, DemoCampaignData? Campaign, string? StationName, RescueTransfer? Transfer = null);

    private void DispatchBattleEvent(string battleId, string when)
    {
        if (_scenarioContext is not { NodeId: { } cursor } context ||
            _registry.Scope?.Graph?.Node(cursor).When != when) return;
        var id = when + "/" + battleId;
        if (!context.AppliedEventIds.Any(e => e.Id == id)) DispatchStory(id, when, context.Revision);
    }

    private void TickStoryFlow(long gameTimeMs)
    {
        if (_scenarioContext is not { NodeId: { } cursor } context || _dialogue.Active != null ||
            _encounterStoragePending || _registry.Scope?.Graph?.Node(cursor).When is not ("tick" or "outpostRevealed")) return;
        string trigger = _registry.Scope.Graph.Node(cursor).When;
        string id = FormattableString.Invariant($"{trigger}/{gameTimeMs}");
        if (context.AppliedEventIds.Any(r => r.Id == id)) return;
        DispatchStory(id, trigger, context.Revision);
    }

    internal string DispatchStory(string eventId, string when, long expectedRevision)
    {
        lock (_worldStateLock)
        {
            var status = PlanStory(_scenarioContext, eventId, when, expectedRevision,
                _dialogue.Progress, _objects, PlayerShipObjectId, _dialogue.Active != null || BattleResultsPending || LootOpen, null, null, out var plan);
            if (plan != null) CommitStory(plan, eventId, _processedSimulationTimeMs);
            return status;
        }
    }

    private string PlanStory(ScenarioContext? context, string eventId, string when, long expectedRevision,
        DialogueProgressState progress, IReadOnlyList<SpaceObjectRuntime> objects, string? player,
        bool busy, string? dialogue, string? choice, out StoryPlan? plan)
    {
        plan = null;
        if (context == null || _registry.Scope?.Graph is not { } graph) return "waiting";
        if (string.IsNullOrWhiteSpace(eventId)) return "rejected";
        string fingerprint = Convert.ToHexString(SHA256.HashData(
            JsonSerializer.SerializeToUtf8Bytes(new { when, expectedRevision, dialogue, choice })));
        var prior = context.AppliedEventIds.FirstOrDefault(r => r.Id == eventId);
        if (prior != null) return prior.Fingerprint == fingerprint ? "duplicate" : "rejected";
        if (expectedRevision != context.Revision) return "rejected";
        if (context.NodeId == null) return "waiting";
        var node = when == "ambushLost" && _demoDefinitions.OpeningOnly && _demoCampaign.Opening is { Phase: DemoOpeningPhase.Ambush } ambush &&
eventId == "ambushLost/" + ambush.BattleId && graph.Handler("endAmbush") is { } loss ? loss : graph.Node(context.NodeId);
        if (node.When != when) return "waiting";

        if (when == "docked")
        {
            if (!_demoDefinitions.ChapterOne || context.FirstDocked || !context.ArrivalReached ||
                dialogue != DockDialogueId || _demoCampaign.Lieutenant == null ||
                !objects.Any(o => o.InitialMotion.ObjectId == player && o.IsDocked && o.DockedStationObjectId == AuroraRoute.StationId))
                return "rejected";
            context = context with { FirstDocked = true };
        }
        RescueTransfer? transfer = null;
        DemoCampaignData? candidate = null;
        string? stationName = null;
        bool pause = false;
        string? open = null, participant = context.ParticipantId, cursor;
        do
        {
            bool allowed = node.Guard switch
            {
                null => true,
                { Type: "openingPhase" } g => _demoCampaign.Opening?.Phase.ToString() == g.Args["phase"],
                { Type: "hasCaptive" } => _demoCampaign.OpeningPrisonerId != null,
                { Type: "flag" } g => progress.Flags.Contains(g.Args["key"]),
                { Type: "choice" } g => g.Args["dialogueId"] == dialogue && g.Args["choiceId"] == choice,
                { Type: "questActive" } g => progress.Quests.GetValueOrDefault(g.Args["questId"])?.Status == "active",
                _ => false
            };
            if (!allowed && node.OnFailure == null) return "waiting";
            if (allowed)
            {
                foreach (var op in node.Actions)
                {
                    switch (op.Type)
                    {
                        case "beginOpening":
                            if (busy || open != null || player == null || when != "start") return "rejected";
                            participant = player;
                            open = op.Args["dialogueId"];
                            break;
                        case "chooseService":
                            if (!_demoDefinitions.ChapterOne || !context.FirstDocked || context.FreeportSection != null ||
                                dialogue != "security" || choice is not ("orders" or "shop") || busy) return "rejected";
                            context = context with { FreeportSection = op.Args[choice] };
                            participant = null;
                            break;
                        case "crossPassage":
                            if (!_demoDefinitions.ChapterOne || _demoCampaign.Passage != null || context.Revision != 1 ||
                                _demoCampaign.Opening?.Phase != DemoOpeningPhase.Intro || busy) return "rejected";
                            candidate = _demoCampaign with { Passage = PassageData.Cross(context.CampaignRunId, eventId, _auroraSystem!.BeaconX, _auroraSystem.BeaconY) };
                            pause = true;
                            break;
                        case "enterAmbush":
                            if (_demoCampaign.Opening?.Phase != DemoOpeningPhase.Intro) return "rejected";
                            if (_demoDefinitions.ChapterOne && (_demoCampaign.Passage == null || context.Revision != 2 ||
                                dialogue != "ambush" || choice != "launch" || player != context.ParticipantId)) return "rejected";
                            candidate = _demoCampaign with { Opening = new(DemoOpeningPhase.ReadyForAmbush) };
                            pause = true;
                            break;
                        case "interrogate":
                            if (busy || open != null || _demoCampaign.Opening?.Phase != DemoOpeningPhase.Interrogation ||
                                _demoCampaign.OpeningPrisonerId is not { } prisoner) return "rejected";
                            participant = prisoner;
                            open = op.Args["dialogueId"];
                            break;
                        case "confine":
                            if (!_demoDefinitions.ChapterOne || busy || _demoCampaign.Confinement != null ||
                                _demoCampaign.Opening is not { Phase: DemoOpeningPhase.Interrogation, BattleId: { } battleId } ||
                                _demoCampaign.OpeningPrisonerId is not { } pilot || participant != pilot) return "rejected";
                            transfer = PrepareRescue(new(pilot, battleId, eventId));
                            if (transfer == null) return "rejected";
                            participant = LieutenantId;
                            open = "shuttle";
                            pause = true;
                            break;
                        case "flyShuttle":
                            if (!_demoDefinitions.ChapterOne || _demoCampaign.Lieutenant == null ||
                                _demoCampaign.AuroraRescue == null || _dialogue.Active?.CurrentNodeId != "speed") return "rejected";
                            pause = true;
                            break;
                        case "revealOutpost":
                            if (_demoCampaign.Opening is not { Phase: DemoOpeningPhase.Interrogation } opening ||
                                BuildOpeningInvestigation() is not { } investigation) return "rejected";
                            candidate = _demoCampaign with
                            {
                                Opening = opening with { Phase = DemoOpeningPhase.FuelBriefingPending },
                                Story = (_demoCampaign.Story ?? new()) with { OpeningInvestigation = investigation }
                            };
                            pause = true;
                            break;
                        case "endAmbush":
                            if (_demoCampaign.Opening?.Phase != DemoOpeningPhase.Ambush || _tacticalBattleSession?.Battle.Result is not { } outcome ||
                             outcome.Kind.ToString() == _tacticalBattleSession.PlayerSide) return "rejected";
                            participant = null; pause = true;
                            candidate = _demoCampaign with { Opening = null };
                            break;
                        case "handOverShuttle":
                            if (dialogue != graph.Scene("showSabotage") || choice != "continue" || busy) return "rejected";
                            try { transfer = PrepareRescue(); } catch (ScenarioException) { return "rejected"; }
                            if (transfer == null) return "rejected";
                            participant = null;
                            pause = true;
                            break;
                        case "showSabotage":
                            if (busy || open != null || !_demoDefinitions.OpeningOnly || _demoCampaign.AuroraMotionMs != 2500 ||
                                _demoCampaign.OpeningPrisonerId is not { } captive) return "rejected";
                            participant = captive;
                            open = op.Args["dialogueId"];
                            pause = true;
                            break;
                        case "reportDamage":
                            if (!_demoDefinitions.OpeningOnly || !objects.Any(o => o.InitialMotion.ObjectId == player &&
                                o.Crew.Any(c => c.Id == op.Args["speakerId"] && c.DialogueDuty == "Navigator"))) return "rejected";
                            goto case "recommendRefuel";
                        case "recommendRefuel":
                            if (busy || open != null || player == null ||
                                _demoCampaign.Opening?.Phase != DemoOpeningPhase.FuelBriefingPending ||
                                _demoCampaign.Story?.OpeningInvestigation is not { } target) return "rejected";
                            stationName = target.RecommendedStationName;
                            participant = player;
                            open = op.Args["dialogueId"];
                            break;
                        case "setRescueCourse":
                            if (!_demoDefinitions.OpeningOnly) return "rejected";
                            participant = _demoCampaign.OpeningPrisonerId;
                            goto case "guide";
                        case "guide":
                            if (_demoCampaign.Opening is not { Phase: DemoOpeningPhase.FuelBriefingPending } pending ||
                                _demoCampaign.Story?.OpeningInvestigation is not { } destination) return "rejected";
                            candidate = _demoCampaign with
                            {
                                Opening = pending with { Phase = DemoOpeningPhase.Guidance },
                                AuroraMotionMs = _demoDefinitions.OpeningOnly ? 0 : null,
                                Story = _demoCampaign.Story with { OpeningInvestigation = destination with { Stage = DemoOpeningPhase.Guidance } }
                            };
                            break;
                        case "objective":
                            string quest = op.Args["questId"];
                            if (progress.Quests.ContainsKey(quest)) return "rejected";
                            var definition = _registry.Quests.GetDefinition(_registry.Quests.GetIndex(quest));
                            progress = progress with { Quests = progress.Quests.Add(quest, QuestStateStore.Start(definition)) };
                            break;
                        case "dialogue":
                            if (busy || open != null) return "rejected";
                            open = op.Args["dialogueId"];
                            participant = op.Get("participantId") ?? player;
                            if (participant == null || !objects.Any(o => o.InitialMotion.ObjectId == participant ||
                                !o.Crew.IsDefaultOrEmpty && o.Crew.Any(c => c.Id == participant))) return "rejected";
                            break;
                        case "pause": pause = true; break;
                        case "finish": break;
                        default: return "rejected";
                    }
                }
            }
            cursor = allowed ? node.Next : node.OnFailure;
            if (cursor == null) break;
            node = graph.Node(cursor);
        } while (node.When == "immediate");

        if (open != null && DialogueChoiceValidator.Validate(
            _registry.Dialogues.GetDefinition(_registry.Dialogues.GetIndex(open)).Conditions, progress) != null)
            return "rejected";
        plan = new(context with
        {
            NodeId = cursor,
            ParticipantId = participant,
            Revision = context.Revision + 1,
            AppliedEventIds = context.AppliedEventIds.Add(new(eventId, fingerprint))
        }, progress, open, pause, candidate, stationName, transfer);
        return "applied";
    }

    private void CommitStory(StoryPlan? plan, string id, long time)
    {
        if (plan == null) return;
        if (plan.Transfer != null) CommitRescue(plan.Transfer);
        if (plan.Campaign != null) _demoCampaign = plan.Campaign;
        if (id == "start" && plan.Dialogue != null && plan.Dialogue == _registry.Scope?.Graph?.Scene("beginOpening"))
            _demoCampaign = _demoCampaign with { Opening = new(DemoOpeningPhase.Intro) };
        _dialogue.Progress = plan.Progress;
        if (plan.Pause)
        {
            StopAllTurnHolds();
            _clock.Reset(_processedWorldTimeMs, SimulationSpeed.Speed0, time, _clock.Capture().MotionQuarterRemainder);
        }
        if (plan.Dialogue != null)
            StartDialogue(plan.Dialogue, null, plan.Context.ParticipantId!, id, time);
        if (plan.StationName != null)
            _dialogue.Active = _dialogue.Active! with { Parameters = _dialogue.Active.Parameters.SetItem("stationName", plan.StationName) };
        _scenarioContext = plan.Context;
    }

    private bool PlanStoryChoice(DialogueState active, DialogueCommand command, DialogueEffectResult? result, out StoryPlan? plan)
    {
        plan = null;
        if (_scenarioContext == null || _registry.Scope?.Graph == null) return true;
        if (active.DialogueDefinitionId == _registry.Scope.Graph.Scene("showSabotage") &&
            (active.CurrentNodeId != "escape" || _registry.Scope.Graph.Handler("handOverShuttle") == null)) return false;
        var trigger = active.DialogueDefinitionId == _registry.Scope.Graph.Scene("showSabotage") ? "evacuationConfirmed" :
            active.DialogueDefinitionId == _registry.Scope.Graph.Scene("reportDamage") ? "reportClosed" : "choice";
        if (_demoDefinitions.ChapterOne && active.DialogueDefinitionId == DockDialogueId)
        {
            if (_scenarioContext.FirstDocked || result == null || !result.Objects.Any(o =>
                o.InitialMotion.ObjectId == PlayerShipObjectId && o.IsDocked && o.DockedStationObjectId == AuroraRoute.StationId))
                return true;
            trigger = "docked";
        }
        var status = PlanStory(_scenarioContext, "choice/" + command.CommandId, trigger, _scenarioContext.Revision,
            result?.Progress ?? _dialogue.Progress, result == null ? _objects : result.Objects, PlayerShipObjectId,
            false, active.DialogueDefinitionId, command.ChoiceId, out plan);
        return status == "applied" || status == "waiting" && trigger != "docked" && !IsOpeningScene(active.DialogueDefinitionId);
    }
}
