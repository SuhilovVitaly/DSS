using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Engine.LocalClient;

public sealed partial class LocalGameSessionConnection
{
    public static PointFailure ScenarioPointFailure(Exception error) =>
        error is PointException failure ? failure.Reason : PointFailure.StorageFailed;

    private readonly bool _scenarioDebug;
    private readonly Guid _epoch = Guid.NewGuid();
    public ValueTask<ScenarioPointList> ListScenarioPointsAsync(CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed, this);
        return ValueTask.FromResult(_scenarioDebug ? _engine.ListScenarioPoints() with { SessionEpoch = _epoch } : ScenarioPointList.Unavailable());
    }

    private volatile bool _retired, _staging;
    private bool PointBlocked => _chapterWrite != null || _pendingLootCheckpoint != null || _pendingDialogueCheckpoint != null || _pendingEncounterCheckpoint != null || _rescueStatus is RescueCheckpointStatus.Failed or RescueCheckpointStatus.Pending;
    public async ValueTask<ScenarioPointResult> PrepareScenarioPointAsync(ScenarioPointRequest request, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        if (!_scenarioDebug || _staging) return ScenarioPointResult.Reject(PointFailure.Unsupported);
        if (_saveDirectory == null) return ScenarioPointResult.Reject(PointFailure.StorageFailed);
        if (_engine.PointOwner is not { } owner) return ScenarioPointResult.Reject(PointFailure.NoPoints);
        if (!await _checkpointGate.WaitAsync(0, token).ConfigureAwait(false)) return ScenarioPointResult.Reject(PointFailure.Busy);
        PointCandidate? lease = null;
        DebugBranchStorage? storage = null;
        SimulationEngine? verified = null;
        try
        {
            string key = DebugBranchStorage.BranchKey(owner, _engine.ScenarioPointRevision);
            string root = DebugBranchStorage.RootFor(_saveDirectory, key);
            var previous = DebugBranchStorage.PointerVersion(root);
            if (DebugBranchStorage.Retry(root, DebugBranchStorage.PublishedKey(previous), request) is { } repeat) return repeat;
            if (_disposed || _retired || _debugStorage is { Writable: false } || request.SessionEpoch != _epoch || request.CommandId == Guid.Empty) return ScenarioPointResult.Reject(PointFailure.Stale);
            if (_engine.IsTacticalBattleActive)
            {
                var battle = _engine.GetTacticalBattleState();
                if (battle == null || battle.BattleId != request.BattleId || battle.Revision != request.BattleRevision) return ScenarioPointResult.Reject(PointFailure.Stale);
                if (battle.Phase == TacticalBattlePhase.Over) return ScenarioPointResult.Reject(PointFailure.Busy);
            }
            if (PointBlocked) return ScenarioPointResult.Reject(PointFailure.Busy);
            lease = await Task.Run(() => _engine.PreparePoint(request), token).ConfigureAwait(false);
            storage = new(_saveDirectory, key, Guid.NewGuid().ToString("N"), owner.CampaignRunId);
            Directory.CreateDirectory(storage.DirectoryPath);
            string continuation = storage.PathFor(SaveSlotNaming.ContinuationSlotId);
            string settings = Path.Combine(ScenarioResources!.ContentRoot, "Settings.json");
            var saved = storage.Stamp(lease.World.CaptureSaveState());
            await File.WriteAllTextAsync(continuation, Scenario.ScenarioLoader.Serialize(saved), token).ConfigureAwait(false);
            if (lease.World.RescueOrigin is { FirstDocked: false } origin &&
                (origin.StoryVersion != 2 || lease.Number == 4))
            {
                var rescue = lease.World.PointRescue;
                if (rescue == null)
                {
                    using var original = VerifyPoint(RescueFile ?? throw new InvalidDataException());
                    var entry = original.CaptureSaveState();
                    var context = entry.GameState.ScenarioContext!;
                    rescue = entry with { GameState = entry.GameState with { ScenarioContext = context with { BranchKind = "debug", PointRevision = origin.PointRevision } } };
                }
                SaveStageForTests?.Invoke("before_point_rescue");
                storage.WriteRescue(rescue, settings, lease.World, token);
            }
            await File.WriteAllTextAsync(Path.Combine(storage.DirectoryPath, "receipt"), System.Text.Json.JsonSerializer.Serialize(new DebugBranchStorage.Receipt(request, lease.Number)), token).ConfigureAwait(false);
            verified = SimulationEngine.CreateFromSaveFile(settings, continuation);
            if (verified.ListScenarioPoints().LastReached != lease.Number || verified.PointOwner is not { BranchKind: "debug" } point ||
                point.CampaignRunId != owner.CampaignRunId || point.StoryVersion != owner.StoryVersion ||
                point.DebugGeneration != storage.Generation || point.PointRevision != _engine.ScenarioPointRevision ||
                DebugBranchStorage.BranchKey(point, verified.ScenarioPointRevision) != key)
                throw new InvalidDataException("Mismatched scenario point generation.");
            token.ThrowIfCancellationRequested();
            var connection = new LocalGameSessionConnection(verified, _saveDirectory, true, storage) { _staging = true };
            verified = null;
            var result = new PreparedPoint(this, lease, connection, previous);
            lease.World.Dispose(); lease = null; storage = null;
            return ScenarioPointResult.Ready(result);
        }
        catch (PointException ex) { return ScenarioPointResult.Reject(ex.Reason); }
        catch (Exception ex) when (ex is not (OperationCanceledException or OutOfMemoryException))
        {
            return ScenarioPointResult.Reject(ex is IOException or UnauthorizedAccessException ? PointFailure.StorageFailed : PointFailure.Incompatible);
        }
        finally
        {
            _checkpointGate.Release(); lease?.World.Dispose(); lease?.Dispose(); verified?.Dispose(); storage?.Discard();
        }
    }
    private sealed class PreparedPoint(LocalGameSessionConnection source, PointCandidate lease, LocalGameSessionConnection next, string? previous) : IPreparedScenarioPoint
    {
        private bool _committed, _disposed;
        public IGameSessionConnection Candidate => next;
        public int Number => lease.Number;
        public async ValueTask CommitAsync(CancellationToken token = default)
        {
            await source._checkpointGate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                lock (this)
                {
                    if (_committed) return;
                    if (_disposed || source._disposed || source._retired || source.PointBlocked || next._disposed) throw new PointException(PointFailure.Stale);
                    lease.Publish(() =>
                    {
                        source.SaveStageForTests?.Invoke("before_pointer");
                        next._debugStorage!.Publish(previous, token);
                        source._retired = true;
                        next._staging = false;
                        _committed = true;
                    });
                }
            }
            finally { source._checkpointGate.Release(); }
        }
        public async ValueTask DisposeAsync()
        {
            lock (this)
            {
                if (_disposed) return;
                _disposed = true;
                lease.Dispose();
                if (_committed) return;
            }
            await next.DisposeAsync().ConfigureAwait(false);
            next._debugStorage!.Discard();
        }
    }
}
