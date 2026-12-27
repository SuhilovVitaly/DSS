using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.LocalClient;

public sealed partial class LocalGameSessionConnection : IFreeportRecovery
{
    private volatile RescueCheckpointStatus _freeportStatus;
    private volatile bool _freeportEnabled;
    private ScenarioFile? _pendingFreeport;

    public RescueCheckpointStatus FreeportStatus =>
        !_freeportEnabled || _disposed || _retired || _staging ? RescueCheckpointStatus.Unavailable :
        _freeportStatus == RescueCheckpointStatus.Pending ? _freeportStatus :
        PointBlocked || !_engine.CanReturnToFreeport() ? RescueCheckpointStatus.Unavailable : _freeportStatus;

    private string? FreeportFile => _saveDirectory != null && _debugStorage == null &&
        _engine.PointOwner is { ScenarioId: "aurora", StoryVersion: 2, BranchKind: "normal" } owner &&
        Guid.TryParseExact(owner.CampaignRunId, "N", out var run) && run != Guid.Empty
            ? Path.Combine(_saveDirectory, "Freeport", run.ToString("N") + ".json") : null;

    public void EnableFreeportRecovery()
    {
        if (_freeportEnabled || FreeportFile is not { } path) return;
        _freeportEnabled = true;
        if (_engine.PointOwner?.FreeportSection == null) return;
        _freeportStatus = RescueCheckpointStatus.Pending;
        _ = Task.Run(async () =>
        {
            await _checkpointGate.WaitAsync().ConfigureAwait(false);
            try
            {
                if (_disposed || _retired) return;
                using var existing = VerifyFreeport(path);
                _freeportStatus = RescueCheckpointStatus.Ready;
            }
            catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
            {
                _freeportStatus = RescueCheckpointStatus.Unavailable;
            }
            catch (Exception ex) when (ex is not OutOfMemoryException) { _freeportStatus = RescueCheckpointStatus.Failed; }
            finally { _checkpointGate.Release(); }
        });
    }

    private SimulationEngine VerifyFreeport(string path)
    {
        if (SaveSlotRepository.Defeated(_saveDirectory!, _engine.PointOwner)) throw new InvalidDataException();
        using (File.OpenRead(path)) { }
        var settings = Path.Combine(ScenarioResources!.ContentRoot, "Settings.json");
        var candidate = SimulationEngine.CreateFromSaveFile(settings, path);
        try
        {
            if (!candidate.CanReturnToFreeport(requireFirstVisit: true) ||
                candidate.PointOwner!.CampaignRunId != _engine.PointOwner!.CampaignRunId ||
                candidate.RescueIdentity != _engine.RescueIdentity)
                throw new InvalidDataException("Invalid first visit.");
            return candidate;
        }
        catch { candidate.Dispose(); throw; }
    }

    // Continuation is already durable. A failed pin never invalidates it or authorizes a later capture.
    private async Task PublishFreeportAsync(ScenarioFile first)
    {
        try
        {
            var path = FreeportFile ?? throw new InvalidDataException();
            if (File.Exists(path)) { using var existing = VerifyFreeport(path); }
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                var temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    await File.WriteAllTextAsync(temp, ScenarioLoader.Serialize(first)).ConfigureAwait(false);
                    using (var check = VerifyFreeport(temp)) { }
                    SaveStageForTests?.Invoke("before_freeport");
                    File.Move(temp, path, overwrite: false);
                }
                finally { if (File.Exists(temp)) File.Delete(temp); }
            }
            _freeportStatus = RescueCheckpointStatus.Ready;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException) { _freeportStatus = RescueCheckpointStatus.Failed; }
    }

    public async ValueTask<IGameSessionConnection> OpenFreeportAsync(CancellationToken token = default)
    {
        await _checkpointGate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            if (FreeportStatus != RescueCheckpointStatus.Ready || FreeportFile is not { } path)
                throw new InvalidOperationException("Freeport unavailable.");
            _freeportStatus = RescueCheckpointStatus.Pending;
            SimulationEngine? candidate = null;
            try
            {
                candidate = await Task.Run(() => VerifyFreeport(path), token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                if (!_engine.CanReturnToFreeport() || _retired || _disposed) throw new InvalidOperationException();
                var opened = new LocalGameSessionConnection(candidate, _saveDirectory, _scenarioDebug);
                candidate = null;
                _freeportStatus = RescueCheckpointStatus.Ready;
                return opened;
            }
            catch (OperationCanceledException) { _freeportStatus = RescueCheckpointStatus.Ready; throw; }
            catch { _freeportStatus = RescueCheckpointStatus.Failed; throw; }
            finally { candidate?.Dispose(); }
        }
        finally { _checkpointGate.Release(); }
    }
}
