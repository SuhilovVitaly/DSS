using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Demo;

internal static class CampaignIntroPresentation
{
    internal static string? Objective(DemoStorySnapshot? story) =>
        story?.Objective is { QuestId: CampaignStoryIds.MainQuest } goal ? Localization.Get(goal.TextKey) : null;
}
