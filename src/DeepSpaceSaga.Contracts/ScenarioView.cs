namespace DeepSpaceSaga.Contracts;

/// <summary>Identity of the accepted package and playthrough, independent of the save slot.</summary>
public sealed record ScenarioView(string ScenarioId, int StoryVersion, string CampaignRunId);
