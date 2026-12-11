using System.Collections.Immutable;

namespace DeepSpaceSaga.Contracts;

public sealed record PilotExperienceSnapshot(string CrewId, int TotalXp, string? LastAwardBattleId, int EarnedDelta,
    int? NextThreshold, string? AwardReason);

public sealed partial record DemoProgressionSnapshot
{
    public ImmutableArray<PilotExperienceSnapshot> Experience { get; init; } = [];
    public int ParticipationXp { get; init; }
    public int VictoryBonusXp { get; init; }
}

public static class PilotAwardReasons
{
    public const string Participation = "participation";
    public const string Victory = "victory";
}
