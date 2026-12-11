namespace DeepSpaceSaga.Contracts;

public sealed record AcknowledgeIntroCommand(string CommandId, long ExpectedRevision, bool Skip) : DemoCampaignCommand(CommandId, ExpectedRevision);

public sealed record StoryObjectiveSnapshot(string QuestId, string ObjectiveId, string State, string TextKey,
    string? ContractId = null, string? TargetGroupId = null);

public sealed partial record DemoStorySnapshot
{
    public StoryObjectiveSnapshot? Objective { get; init; }
}

public static class CampaignStoryIds
{
    public const string MainQuest = "demo.main";
    public const string Intro = "intro";
    public const string FirstJob = "first-job";
    public const string DangerousJob = "dangerous-job";
    public const string Captain = "captain";
}

public static class CampaignStoryReasons
{
    public const string WrongStage = "story_wrong_stage";
    public const string AlreadySeen = "story_intro_seen";
}
