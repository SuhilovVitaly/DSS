namespace DeepSpaceSaga.Engine.LocalClient;

public interface IFailedChapterExit
{
    bool ChapterAbandoned => false;
    bool HasFailedChapterWrite { get; }
    ValueTask AbandonFailedChapterAsync(CancellationToken token = default);
}

public sealed partial class LocalGameSessionConnection : IFailedChapterExit
{
    private volatile bool _abandoned;
    public bool ChapterAbandoned => _abandoned;
    public bool HasFailedChapterWrite => !_retired && !_disposed && _chapterWrite is { StorageFailed: true };

    public async ValueTask AbandonFailedChapterAsync(CancellationToken token = default)
    {
        Task? autosave;
        await _checkpointGate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (!_abandoned)
            {
                // A retry that reached replace owns the result. Never retire a healthy session.
                if (!HasFailedChapterWrite) throw new InvalidOperationException("No failed chapter write.");
                await _saveGate.WaitAsync(token).ConfigureAwait(false);
                try
                {
                    _retired = true;
                    _abandoned = true;
                    _cts.Cancel();
                    _chapterWrite!.Published.TrySetCanceled(_cts.Token);
                }
                finally { _saveGate.Release(); }
            }
            lock (_autosaveGate) autosave = _autosaveTask;
        }
        finally { _checkpointGate.Release(); }

        // Queued saves need the checkpoint gate to observe retirement. Their original
        // callers still receive the failure. After retirement cleanup cannot be cancelled.
        if (autosave != null) await autosave.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        await DisposeAsync().ConfigureAwait(false);
    }
}
