using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.LocalClient;

public sealed partial class LocalGameSessionConnection
{
    private volatile RescueCheckpointStatus _rescueStatus;
    private ScenarioFile? _pendingRescue;
    public RescueCheckpointStatus RescueWriteStatus => _rescueStatus;
    public RescueCheckpointStatus RescueStatus => _engine.RescueOrigin?.FirstDocked == true
        ? RescueCheckpointStatus.Unavailable : _rescueStatus;
    private string? RescueFile => _debugStorage != null ? (_engine.RescueOrigin != null ? _debugStorage.Rescue : null) : _saveDirectory != null && _engine.RescueOrigin is { BranchKind: "normal", ScenarioId: "aurora" } owner &&
    Guid.TryParseExact(owner.CampaignRunId, "N", out var run) && run != Guid.Empty && _engine.RescueIdentity is { } identity ?
    Path.Combine(_saveDirectory, "Rescue", run.ToString("N"), identity, SaveSlotNaming.RescueSlot + ".json") : null;

    private void BlockDuringRescue()
    {
        if (_rescueStatus is RescueCheckpointStatus.Pending or RescueCheckpointStatus.Failed)
            throw new InvalidOperationException("Rescue checkpoint pending.");
    }

    private SimulationEngine VerifyPoint(string path)
    {
        var owner = _engine.RescueOrigin ?? throw new InvalidDataException();
        var settings = Path.Combine(ScenarioResources!.ContentRoot, "Settings.json");
        var candidate = SimulationEngine.CreateFromSaveFile(settings, path);
        try
        {
            if (candidate.RescueIdentity != _engine.RescueIdentity || !candidate.MatchesRescueOrigin(owner.ScenarioId, owner.CampaignRunId, owner.BranchKind, owner.StoryVersion))
                throw new InvalidDataException("Incompatible rescue point.");
            return candidate;
        }
        catch { candidate.Dispose(); throw; }
    }

    // The same immutable world feeds both files. Only publish Ready after both renames.
    private async ValueTask PersistRescueAsync(CancellationToken token)
    {
        _rescueStatus = RescueCheckpointStatus.Pending;
        try
        {
            var saved = _pendingRescue!;
            _debugStorage?.PrepareWrite();
            var path = RescueFile ?? throw new InvalidDataException();
            if (!File.Exists(path))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    SaveStageForTests?.Invoke("before_rescue");
                    await File.WriteAllTextAsync(temp, ScenarioLoader.Serialize(_debugStorage?.Stamp(saved) ?? saved), token).ConfigureAwait(false);
                    using (var candidate = VerifyPoint(temp)) { }
                    token.ThrowIfCancellationRequested();
                    File.Move(temp, path, false);
                    SaveStageForTests?.Invoke("after_rescue");
                }
                finally { if (File.Exists(temp)) File.Delete(temp); }
            }
            else { using var existing = VerifyPoint(path); }
            await WriteSaveAsync(SaveSlotNaming.ContinuationSlotId, null, token, () => saved).ConfigureAwait(false);
            _pendingRescue = null;
            _pendingDialogueCheckpoint = null;
            _rescueStatus = RescueCheckpointStatus.Ready;
        }
        catch (OperationCanceledException) { _rescueStatus = RescueCheckpointStatus.Failed; throw; }
        catch (Exception ex) when (ex is not OutOfMemoryException) { _rescueStatus = RescueCheckpointStatus.Failed; }
        finally { _engine.RequestSnapshot(); }
    }

    public async ValueTask RetryRescueWriteAsync(CancellationToken token = default)
    {
        await _checkpointGate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (_rescueStatus == RescueCheckpointStatus.Failed && _pendingRescue != null) await PersistRescueAsync(token).ConfigureAwait(false);
            if (_rescueStatus != RescueCheckpointStatus.Ready) throw new IOException("Rescue point is not available.");
        }
        finally { _checkpointGate.Release(); }
    }

    public async ValueTask<IGameSessionConnection> OpenRescueAsync(CancellationToken token = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (RescueStatus != RescueCheckpointStatus.Ready || RescueFile is not { } path) throw new InvalidOperationException();
        var candidate = await Task.Run(() => VerifyPoint(path), token).ConfigureAwait(false);
        try
        {
            token.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed, this);
            if (RescueStatus != RescueCheckpointStatus.Ready || candidate.RescueIdentity != _engine.RescueIdentity)
                throw new InvalidOperationException("Flight has ended.");
            return new LocalGameSessionConnection(candidate, _saveDirectory, _scenarioDebug, _debugStorage);
        }
        catch { candidate.Dispose(); throw; }
    }
}
