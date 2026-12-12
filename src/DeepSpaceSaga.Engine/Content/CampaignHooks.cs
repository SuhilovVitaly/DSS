using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Content;

internal sealed record CampaignHooks(string QuestId, string SideQuestId, string DialogueId,
    ImmutableArray<string> StationVisited, ImmutableArray<string> Choices, ImmutableArray<string> QuestChanged,
    ImmutableArray<string> Radio, string EncounterClosed, ImmutableDictionary<string, string> Outcome)
{
    internal bool Publishes(string eventId) => Radio.Contains(eventId);

    internal void Validate(ScenarioContent scope)
    {
        bool Reserved(string id) => id == scope.Manifest.DockRequested || id == scope.Manifest.SensorContact;
        if (Reserved(DialogueId) || Reserved(EncounterClosed))
            throw new ContentException("Campaign cannot claim a world event dialogue.");
        var quest = scope.Quests.SingleOrDefault(q => q.QuestId == QuestId);
        var side = scope.Quests.SingleOrDefault(q => q.QuestId == SideQuestId);
        var briefing = scope.Dialogues.SingleOrDefault(d => d.DialogueId == DialogueId);
        var finale = scope.Dialogues.SingleOrDefault(d => d.DialogueId == EncounterClosed);
        if (finale == null || Outcome == null || !Outcome.Keys.ToHashSet().SetEquals(
            new[] { CaptainFinaleOutcomes.Victory, CaptainFinaleOutcomes.Defeat, CaptainFinaleOutcomes.CarrierLost }) ||
            Outcome.Values.Any(id => !finale.Nodes.Any(n => n.NodeId == id)))
            throw new ContentException("Invalid encounter outcome binding.");
        if (quest == null || QuestId != CampaignStoryIds.MainQuest || side == null || briefing == null ||
            StationVisited.IsDefaultOrEmpty || StationVisited.Any(s => s is not ("afterRefuel" or "afterDeparture" or "legacyDock" or "survivedLoss")) ||
            Choices.IsDefaultOrEmpty || !Choices.ToHashSet().SetEquals(briefing.Nodes.SelectMany(n => n.Choices)
                .Where(c => c.NextNodeId == null).Select(c => c.ChoiceId)) ||
            QuestChanged.IsDefaultOrEmpty || QuestChanged[^1] != CampaignStoryIds.Captain ||
            QuestChanged.Distinct().Count() != QuestChanged.Length ||
            !QuestChanged.Prepend(CampaignStoryIds.Intro).ToHashSet().SetEquals(quest.Objectives) ||
            !QuestChanged.SkipLast(1).ToHashSet().SetEquals(new[] { CampaignStoryIds.FirstJob, CampaignStoryIds.DangerousJob }) ||
            Radio.IsDefault || Radio.Distinct().Count() != Radio.Length ||
            Radio.Any(id => string.IsNullOrWhiteSpace(id) || side.RadioCalls?.GetValueOrDefault(id) is not { } rule ||
                Reserved(rule.DialogueId) || !QuestChanged.Contains(rule.DuringObjective) || !scope.Dialogues.Any(d => d.DialogueId == rule.DialogueId)))
            throw new ContentException("Invalid campaign event bindings.");
    }
}
