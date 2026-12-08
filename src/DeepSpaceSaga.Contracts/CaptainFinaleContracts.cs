namespace DeepSpaceSaga.Contracts;

public static class CaptainFinaleOutcomes
{
    public const string Victory = "victory", CarrierLost = "carrier_lost", Defeat = "defeat";
}

public sealed record CaptainChallengeSnapshot(string GroupId, string StationId, string SignatureTypeId, int EscortCount,
    string BriefingTextKey, bool SignalSent, string? UnavailableReason);
public sealed record ChallengeCaptainCommand(string CommandId, long ExpectedRevision) : DemoCampaignCommand(CommandId, ExpectedRevision);
public sealed record DemoFinaleSnapshot(string Outcome, string BattleId, long ElapsedGameTimeMs, long EarnedTokens,
    System.Collections.Immutable.ImmutableArray<string> LostCrewIds, System.Collections.Immutable.ImmutableArray<string> LostDroneIds,
    int CompletedJobs, string? FinalRewardReceipt, string? NarrativeTextKey = null, long FinalRewardTokens = 0);
public sealed partial record DemoStorySnapshot
{
    public CaptainChallengeSnapshot? Captain { get; init; }
    public DemoFinaleSnapshot? Finale { get; init; }
}
