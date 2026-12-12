using System.Collections.Immutable;
namespace DeepSpaceSaga.Contracts;

public enum PointPosition { Unavailable, Before, At, Between, After }
public sealed record ScenarioPointEntry(int Number, string TitleKey, string DescriptionKey);
public sealed record ScenarioPointList(string ScenarioId, int StoryVersion, Guid SessionEpoch, long Revision,
 PointPosition Position, int? LastReached, int? Next, ImmutableArray<ScenarioPointEntry> Entries, string? Error = null)
{
    public static ScenarioPointList Unavailable(string reason = "unsupported") => new("", 0, Guid.Empty, 0, PointPosition.Unavailable, null, null, [], reason);
}
