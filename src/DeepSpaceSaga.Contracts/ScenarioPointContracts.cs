using System.Collections.Immutable;
namespace DeepSpaceSaga.Contracts;

public enum PointPosition { Unavailable, Before, At, Between, After }
public sealed record ScenarioPointEntry(int Number, string TitleKey, string DescriptionKey);
public sealed record ScenarioPointList(string ScenarioId, int StoryVersion, Guid SessionEpoch, long Revision,
 PointPosition Position, int? LastReached, int? Next, ImmutableArray<ScenarioPointEntry> Entries, string? Error = null)
{
    public static ScenarioPointList Unavailable(string reason = "unsupported") => new("", 0, Guid.Empty, 0, PointPosition.Unavailable, null, null, [], reason);
}

public sealed record ScenarioPointRequest(Guid CommandId, Guid SessionEpoch, long ExpectedRevision, string? BattleId = null, ulong? BattleRevision = null, int? Number = null);
public enum PointFailure { Unsupported, NoPoints, End, Dialogue, Busy, Stale, InvalidNumber, Incompatible, StorageFailed, Terminal, ChooseCaptive, NoFuel }
public enum PointStatus { Prepared, AlreadyCommitted, Rejected }
public interface IPreparedScenarioPoint : IAsyncDisposable
{
    IGameSessionConnection Candidate { get; }
    int Number { get; }
    ValueTask CommitAsync(CancellationToken token = default);
}
public sealed class ScenarioPointResult
{
    private ScenarioPointResult(PointStatus status, IPreparedScenarioPoint? prepared, int? number, PointFailure? failure)
    { Status = status; Prepared = prepared; Number = number; Failure = failure; }
    public PointStatus Status { get; }
    public IPreparedScenarioPoint? Prepared { get; }
    public int? Number { get; }
    public PointFailure? Failure { get; }
    public static ScenarioPointResult Ready(IPreparedScenarioPoint point) => new(PointStatus.Prepared, point, point.Number, null);
    public static ScenarioPointResult Committed(int number) => new(PointStatus.AlreadyCommitted, null, number, null);
    public static ScenarioPointResult Reject(PointFailure reason) => new(PointStatus.Rejected, null, null, reason);
}
