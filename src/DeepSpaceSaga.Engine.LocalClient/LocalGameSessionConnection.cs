using System.Runtime.CompilerServices;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.LocalClient;

/// <summary>
/// In-process adapter between Client and Engine.
/// Starts the engine loop and forwards snapshots to the client via Channel.
/// Replaceable by NetworkGameSessionConnection without client changes.
/// </summary>
public sealed partial class LocalGameSessionConnection : IGameSessionConnection, IScenarioResourceSource
{
    public ScenarioResourcesView? ScenarioResources => _engine.CaptureScenarioResources();
    private readonly SimulationEngine _engine;
    private readonly SnapshotMailbox _snapshots = new();
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _engineLoopTask;
    private readonly string? _saveDirectory;
    private readonly DebugBranchStorage? _debugStorage;
    public string? DebugScenario => _debugStorage?.ScenarioId;
    public static LocalGameSessionConnection OpenDebug(string settings, string normal, string scenario, string slot)
    {
        var path = SaveSlotRepository.DebugPath(normal, scenario, slot);
        var engine = SimulationEngine.CreateFromSaveFile(settings, path);
        try
        {
            if (engine.PointOwner is not { BranchKind: "debug" } owner || DebugBranchStorage.BranchKey(owner, engine.ScenarioPointRevision) != scenario) throw new InvalidDataException();
            var storage = new DebugBranchStorage(normal, scenario, DebugBranchStorage.Key(owner.DebugGeneration), owner.CampaignRunId);
            if (storage.PathFor(slot) != path || !Directory.Exists(storage.DirectoryPath)) throw new InvalidDataException("Invalid generation.");
            if (slot != SaveSlotNaming.ContinuationSlotId) storage = storage.Fork(engine.RescueOrigin is { FirstDocked: false } && File.Exists(storage.Rescue));
            return new(engine, normal, true, storage);
        }
        catch { engine.Dispose(); throw; }
    }
    private readonly SemaphoreSlim _saveGate = new(1, 1);
    internal Action<string>? SaveStageForTests { get; set; }
    internal Func<string, string, CancellationToken, Task>? WriteSaveTempForTests { get; set; }
    // Owned-exit receipts by BattleId and the subset whose continuation checkpoint reached disk.
    // Guarded by _checkpointGate, which serializes the engine call + storage phase so concurrent
    // duplicate exits settle exactly once.
    private readonly Dictionary<string, TacticalBattleResponse> _settledExits = new(StringComparer.Ordinal);
    private readonly HashSet<string> _checkpointedBattles = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _checkpointGate = new(1, 1);
    private volatile bool _disposed;
    private readonly TaskCompletionSource _snapshotReaderStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <param name="saveDirectory">
    /// Directory SaveAsync writes slot files into — each slot becomes
    /// "&lt;sanitized-slot-id&gt;.json" inside it (see SaveSlotNaming). The only place
    /// that decides this directory is the client's composition root (Program.cs) —
    /// this class just remembers whatever it's given. Optional so existing
    /// callers/tests that never save keep working unchanged.
    /// </param>
    public LocalGameSessionConnection(SimulationEngine engine, string? saveDirectory = null, bool enableScenarioDebug = false) : this(engine, saveDirectory, enableScenarioDebug, null) { }
    internal LocalGameSessionConnection(SimulationEngine engine, string? saveDirectory, bool enableScenarioDebug, DebugBranchStorage? storage)
    {
        if ((engine.PointOwner?.BranchKind == "debug") != (storage != null)) throw new InvalidDataException("Wrong save branch.");
        _debugStorage = storage;
        _engine = engine;
        _scenarioDebug = enableScenarioDebug;
        _saveDirectory = saveDirectory;
        if (_engine.RescueOrigin is { FirstDocked: false } && RescueFile is { } file && File.Exists(file)) _rescueStatus = RescueCheckpointStatus.Ready;
        _engineLoopTask = Task.Run(() => RunEngineLoopAsync(_cts.Token));
    }

    public static LocalGameSessionConnection CreateFromSettingsFile(string settingsPath, string? saveDirectory = null,
        string? debugTuningPath = null, Action<string>? startupWarning = null, bool enableScenarioDebug = false)
    {
        var engine = SimulationEngine.CreateFromSettingsFile(settingsPath);
        engine.ApplyStartupDebugTuningFile(debugTuningPath ?? DefaultDebugTuningPath, startupWarning);
        return new LocalGameSessionConnection(engine, saveDirectory, enableScenarioDebug);
    }

    /// <summary>
    /// Bootstrap a new connection from a save file (F9 quickload path). Mirrors
    /// CreateFromSettingsFile but loads save-format JSON (gameTimeMs may be &gt; 0).
    /// saveDirectory defaults to savePath's own directory when omitted, so a bare
    /// two-argument call keeps saving future slots (e.g. a quicksave overwrite) next
    /// to the file it just loaded from.
    /// </summary>
    public static LocalGameSessionConnection CreateFromSaveFile(
        string settingsPath, string savePath, string? saveDirectory = null, string? debugTuningPath = null, Action<string>? startupWarning = null, bool enableScenarioDebug = false)
    {
        var engine = SimulationEngine.CreateFromSaveFile(settingsPath, savePath);
        if (SaveSlotRepository.Defeated(Path.GetDirectoryName(Path.GetFullPath(savePath))!, engine.PointOwner))
        {
            engine.Dispose();
            throw new InvalidDataException("Aurora attempt ended.");
        }
        if (engine.PointOwner?.BranchKind == "debug") { engine.Dispose(); throw new InvalidDataException("Use the debug slot selector."); }
        engine.ApplyStartupDebugTuningFile(debugTuningPath ?? DefaultDebugTuningPath, startupWarning);
        return new LocalGameSessionConnection(engine, saveDirectory ?? Path.GetDirectoryName(savePath), enableScenarioDebug);
    }

    /// <summary>
    /// Bootstrap a new connection from an explicitly chosen scenario file (the New Game -&gt;
    /// scenario picker path) instead of settings' defaultScenario. Mirrors
    /// CreateFromSettingsFile — unlike CreateFromSaveFile, saveDirectory is NOT defaulted
    /// from scenarioPath's directory (a scenario file under Scenarios/ is not a place to
    /// write future saves into); callers pass the real Saves/ directory explicitly, same as
    /// CreateFromSettingsFile's callers do.
    /// </summary>
    public static LocalGameSessionConnection CreateFromScenarioFile(
        string settingsPath, string scenarioPath, string? saveDirectory = null, string? debugTuningPath = null, Action<string>? startupWarning = null, bool enableScenarioDebug = false)
    {
        var engine = SimulationEngine.CreateFromScenarioFile(settingsPath, scenarioPath);
        engine.ApplyStartupDebugTuningFile(debugTuningPath ?? DefaultDebugTuningPath, startupWarning);
        return new LocalGameSessionConnection(engine, saveDirectory, enableScenarioDebug);
    }

    /// <summary>
    /// True if the save/scenario just loaded into this connection's engine had no
    /// masterSeed, so the engine generated a fresh one. Legitimate composition-root callers
    /// (Program.cs) check this after CreateFromSaveFile specifically — not after
    /// CreateFromSettingsFile, where a missing masterSeed is the expected New Game case —
    /// to decide whether to surface a legacy-save warning to InterfaceLog (Engine itself
    /// cannot reference InterfaceLog; it lives in Client).
    /// </summary>
    public bool MasterSeedWasMissingOnLoad => _engine.MasterSeedWasMissingOnLoad;
    private static string DefaultDebugTuningPath => Path.Combine(AppContext.BaseDirectory, "DebugTuning", "debug-tuning.json");
    public static DebugTuningSnapshot LoadDebugTuningDefaults(string settingsPath) =>
        Content.EngineContentLoader.LoadDebugTuningDefaults(settingsPath);

    public static DemoDebugSettings ConfigurePirateSquadChance(int? percent = null) =>
        SimulationEngine.ConfigurePirateSquadChance(percent);

    // Process state is consulted by Engine before the first publication, including loaded sessions.
    public static DemoDebugSettings ConfigureFogOfWar(bool? enabled = null) =>
        SimulationEngine.ConfigureFogOfWar(enabled);

    private async Task RunEngineLoopAsync(CancellationToken ct)
    {
        try
        {
            await _snapshotReaderStarted.Task.WaitAsync(ct).ConfigureAwait(false);
            await foreach (var snapshot in _engine.RunAsync(ct).ConfigureAwait(false))
            {
                if (snapshot.DemoCampaign?.Aurora?.Terminal == true && _engine.PointOwner is { StoryVersion: 2 } &&
                    _saveDirectory != null && !_defeatStored) continue;
                // Do not discard event-bearing snapshots while the chapter write is being retried.
                if (_chapterWrite is { } write)
                    await write.Published.Task.WaitAsync(ct).ConfigureAwait(false);
                if (_dockWrite is { } docking) await docking.Task.WaitAsync(ct).ConfigureAwait(false);
                _snapshots.Publish(snapshot);
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        catch (Exception error)
        {
            _snapshots.Complete(error);
        }
        finally
        {
            _snapshots.Complete();
        }
    }

    public ValueTask SendCommandAsync(
        PlayerCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        BlockDuringRescue();
        RequirePublishedChapter();
        _engine.ReceiveCommand(command);
        return ValueTask.CompletedTask;
    }

    public ValueTask<TacticalBattleOptions> GetTacticalBattleOptionsAsync(CancellationToken cancellationToken = default) =>
        TacticalCall(_engine.GetTacticalBattleOptions, cancellationToken);
    public ValueTask<TacticalBattleSnapshot?> GetTacticalBattleStateAsync(CancellationToken cancellationToken = default) =>
        TacticalCall(_engine.GetTacticalBattleState, cancellationToken);
    public async ValueTask<TacticalBattleResponse> StartTacticalBattleAsync(StartTacticalBattleRequest request, CancellationToken cancellationToken = default)
    {
        // Keep a recoverable living world even for the first tutorial sortie.
        return await TacticalLootCall(() => _engine.StartTacticalBattle(request!), cancellationToken,
            checkpointBeforeOwnedStart: request?.SourceShipId is not null).ConfigureAwait(false);
    }
    public ValueTask<TacticalBattleResponse> MoveTacticalBattleAsync(MoveTacticalBattleRequest request, CancellationToken cancellationToken = default) =>
        TacticalLootCall(() => _engine.MoveTacticalBattle(request), cancellationToken);
    public ValueTask<TacticalBattleResponse> FireTacticalBattleAsync(FireTacticalBattleRequest request, CancellationToken cancellationToken = default) =>
        TacticalLootCall(() => _engine.FireTacticalBattle(request), cancellationToken);
    public ValueTask<TacticalBattleResponse> DebugDestroyTacticalUnitAsync(DebugDestroyTacticalUnitRequest request, CancellationToken cancellationToken = default) =>
        TacticalLootCall(() => _engine.DebugDestroyTacticalUnit(request), cancellationToken);

    private sealed record ChapterWrite(DemoCampaignCommand Command)
    {
        public volatile bool StorageFailed;
        public DemoCampaignResponse? Receipt { get; set; }
        public TaskCompletionSource Published { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    private volatile ChapterWrite? _chapterWrite;
    private void RequirePublishedChapter()
    {
        if (_chapterWrite != null) throw new InvalidOperationException("chapter_checkpoint_pending");
    }

    private volatile bool _defeatStored;
    private string? _pendingLootCheckpoint;
    private DialogueCommand? _pendingDialogueCheckpoint;
    private volatile TaskCompletionSource? _dockWrite;
    private void PublishDock()
    {
        var pending = _dockWrite;
        _dockWrite = null;
        pending?.TrySetResult();
    }

    private static bool SameDialogue(DialogueCommand a, DialogueCommand b)
    {
        if (a == b) return true;
        return a.Docking is { } x && b.Docking is { } y &&
            a with { Docking = null } == b with { Docking = null } && x.Operation == y.Operation && x.AttemptId == y.AttemptId &&
            !x.Inputs.IsDefault && !y.Inputs.IsDefault && x.Inputs.SequenceEqual(y.Inputs);
    }
    private async ValueTask<TacticalBattleResponse> TacticalLootCall(Func<TacticalBattleResponse> action, CancellationToken token,
        bool checkpointBeforeOwnedStart = false)
    {
        await _checkpointGate.WaitAsync(token).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed || _retired, this);
            if (_pendingLootCheckpoint is { } pending) await WriteContinuationCheckpointAsync(pending, token).ConfigureAwait(false);
            await FlushDialogueCheckpointAsync(token).ConfigureAwait(false);
            RequirePublishedChapter();
            if (checkpointBeforeOwnedStart && !string.IsNullOrWhiteSpace(_saveDirectory) && _engine.GetTacticalBattleState() is null)
                await WriteSaveAsync(SaveSlotNaming.ContinuationSlotId, null, token).ConfigureAwait(false);
            var response = action();
            if (response.Accepted && response.Settlement is { } settlement && !_checkpointedBattles.Contains(settlement.BattleId))
            {
                var campaign = _engine.CaptureSnapshot().DemoCampaign;
                if (campaign?.BattleResults is { Stage: BattleResultsStage.AwaitingOpen } results && results.BattleId == settlement.BattleId ||
                    campaign?.Rewards?.Loot is { Phase: LootPhases.Open } loot && loot.BattleId == settlement.BattleId)
                    await CheckpointBattleAsync(settlement.BattleId, token).ConfigureAwait(false);
            }
            return response;
        }
        finally { _checkpointGate.Release(); }
    }

    /// <summary>
    /// Exit the active battle and own the campaign-continuation storage phase (EP-0029 US-0012).
    /// An owned sortie settles exactly once in the engine; its accepted receipt is cached by
    /// BattleId, and the post-commit world is written atomically to the reserved continuation slot
    /// (see <see cref="SaveAsync"/>). Repeating the same BattleId — even with a new CommandId —
    /// retries only a previously failed checkpoint write and never re-settles. A storage failure
    /// after the commit surfaces as a recoverable <see cref="IOException"/> while the cached
    /// receipt stays retryable; diagnostic (non-owned) exits and rejections pass through unchanged.
    /// </summary>
    public async ValueTask<TacticalBattleResponse> ExitTacticalBattleAsync(ExitTacticalBattleRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        if (request is null)
            return _engine.ExitTacticalBattle(request!);
        if (string.IsNullOrEmpty(request.BattleId))
            return _engine.ExitTacticalBattle(request); // engine rejects an unroutable battle id

        await _checkpointGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed || _retired, this);
            if (_pendingLootCheckpoint is { } pending) await WriteContinuationCheckpointAsync(pending, cancellationToken).ConfigureAwait(false);
            if (_settledExits.TryGetValue(request.BattleId, out var accepted))
            {
                if (!_checkpointedBattles.Contains(request.BattleId))
                    await WriteContinuationCheckpointAsync(request.BattleId, cancellationToken).ConfigureAwait(false);
                return accepted;
            }

            bool campaignBattle = _engine.CaptureSnapshot().DemoCampaign?.WorldEncounter is { Phase: WorldEncounterPhases.PendingBattle };
            if (campaignBattle) _engine.SetEncounterStoragePending(true);
            var response = _engine.ExitTacticalBattle(request);
            if (!response.Accepted || response.Settlement is null)
            {
                if (campaignBattle) _engine.SetEncounterStoragePending(false);
                return response;
            }

            // Cache before the write: a failed or cancelled checkpoint must stay retryable and
            // must never reach the engine (and its loss/settlement) a second time.
            _settledExits[request.BattleId] = response;
            await WriteContinuationCheckpointAsync(request.BattleId, cancellationToken).ConfigureAwait(false);
            return response;
        }
        finally
        {
            _checkpointGate.Release();
        }
    }

    /// <summary>
    /// Write the continuation checkpoint for an already-settled owned exit. SaveAsync captures the
    /// post-commit world under <see cref="SimulationEngine.CaptureSaveState"/>, which the engine
    /// refuses while a battle is active, so this must run only after ExitTacticalBattle cleared
    /// the session. Legacy/test connections without a save directory have nothing to write and
    /// are marked checkpointed.
    /// </summary>
    private async ValueTask WriteContinuationCheckpointAsync(string battleId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_saveDirectory))
        {
            _checkpointedBattles.Add(battleId);
            _pendingLootCheckpoint = null;
            _pendingEncounterCheckpoint = null;
            _engine.SetEncounterStoragePending(false);
            return;
        }

        try
        {
            if (_engine.PointOwner is { StoryVersion: 2, ScenarioId: "aurora", AmbushLoss: { } loss } owner && loss == battleId)
            {
                string directory = _debugStorage?.DirectoryPath ?? _saveDirectory;
                Directory.CreateDirectory(directory);
                string target = SaveSlotRepository.DefeatFile(directory, owner);
                string temp = target + "." + Guid.NewGuid().ToString("N");
                try
                {
                    await File.WriteAllTextAsync(temp, loss, cancellationToken).ConfigureAwait(false);
                    File.Move(temp, target, true);
                    _defeatStored = true;
                }
                finally { if (File.Exists(temp)) File.Delete(temp); }
            }
            else await WriteSaveAsync(SaveSlotNaming.ContinuationSlotId, null, cancellationToken).ConfigureAwait(false);
            _checkpointedBattles.Add(battleId);
            _pendingLootCheckpoint = null;
            _pendingEncounterCheckpoint = null;
            _engine.SetEncounterStoragePending(false);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or OperationCanceledException or InvalidOperationException)
        {
            // The world is already committed: storage is a recoverable post-commit phase. The
            // Client maps this IOException to an Unavailable receipt instead of an engine rejection.
            throw new IOException($"campaign checkpoint failed: {error.Message}", error);
        }
    }

    private async ValueTask CheckpointBattleAsync(string battleId, CancellationToken cancellationToken)
    {
        _pendingLootCheckpoint = battleId;
        _engine.SetEncounterStoragePending(true);
        await WriteContinuationCheckpointAsync(battleId, cancellationToken).ConfigureAwait(false);
    }

    public ValueTask<CarrierCommandResponse> RearmDroneAsync(RearmDroneRequest request, CancellationToken cancellationToken = default) =>
        TacticalCall(() => _engine.RearmDrone(request), cancellationToken);

    public async ValueTask<DemoCampaignResponse> ExecuteDemoCampaignAsync(DemoCampaignCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        if (command is ConfirmLieutenantCommand or ShopCommand or ScanWrecksCommand)
        {
            await _checkpointGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                await FlushDialogueCheckpointAsync(cancellationToken).ConfigureAwait(false);
                ObjectDisposedException.ThrowIf(_disposed || _retired, this);
                if (_chapterWrite is { } pending && pending.Command != command)
                    return new(command.CommandId, false, pending.Command.CommandId == command.CommandId
                        ? DemoCampaignReasons.IdentityConflict : "chapter_checkpoint_pending", pending.Receipt!.Revision);

                var write = _chapterWrite ??= new(command);
                bool previousStorageFailure = write.StorageFailed;
                write.StorageFailed = false;
                bool published = false;
                try
                {
                    // Retrying storage must never execute a second operation in the world.
                    var receipt = write.Receipt ??= _engine.ExecuteDemoCampaign(command);
                    if (receipt.Applied && _saveDirectory != null)
                        await WriteSaveAsync(SaveSlotNaming.ContinuationSlotId, null, cancellationToken).ConfigureAwait(false);
                    published = true;
                    return receipt;
                }
                catch (OperationCanceledException)
                {
                    write.StorageFailed = previousStorageFailure;
                    throw;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    write.StorageFailed = write.Receipt is { Applied: true };
                    throw;
                }
                finally
                {
                    if (published || write.Receipt is not { Applied: true })
                    {
                        _chapterWrite = null;
                        write.Published.TrySetResult();
                        _engine.RequestSnapshot();
                    }
                }
            }
            finally { _checkpointGate.Release(); }
        }
        RequirePublishedChapter();
        if (command is ILootCampaignCommand or OpenBattleResultsCommand or AcknowledgeBattleResultsCommand)
        {
            await _checkpointGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                ObjectDisposedException.ThrowIf(_disposed || _retired, this);
                RequirePublishedChapter();
                if (_pendingLootCheckpoint is { } pending) await WriteContinuationCheckpointAsync(pending, cancellationToken).ConfigureAwait(false);
                string? checkpointBattleId = command switch
                {
                    ILootCampaignCommand loot => loot.BattleId,
                    OpenBattleResultsCommand { AdoptLegacyCheckpoint: false } open when IsOwnedFrozenBattle(open.BattleId) => open.BattleId,
                    AcknowledgeBattleResultsCommand acknowledge when IsOwnedFrozenBattle(acknowledge.BattleId) => acknowledge.BattleId,
                    _ => null
                };
                var response = _engine.ExecuteDemoCampaign(command, out bool newlyApplied,
                    deferBattleResultsRelease: checkpointBattleId is not null && command is AcknowledgeBattleResultsCommand);
                if (newlyApplied && checkpointBattleId is not null && command is not StartLootOperationsCommand &&
                    response.Rewards?.Loot?.Operations.IsEmpty != false)
                    await CheckpointBattleAsync(checkpointBattleId, cancellationToken).ConfigureAwait(false);
                return response;
            }
            finally { _checkpointGate.Release(); }
        }
        if (command is BeginEncounterBattleCommand begin && !_engine.IsTacticalBattleActive)
        {
            await _checkpointGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                RequirePublishedChapter();
                DemoCampaignResponse? response = null;
                await WriteSaveAsync(SaveSlotNaming.ContinuationSlotId, null, cancellationToken,
                    capture: () => _engine.CapturePendingEncounterCheckpoint(begin),
                    afterWrite: saved =>
                    {
                        _pendingEncounterCheckpoint = saved;
                        response = _engine.ExecuteDemoCampaign(begin);
                    }).ConfigureAwait(false);
                if (response?.Applied == true && _engine.CaptureSnapshot().DemoCampaign?.BattleResults is
                    { Stage: BattleResultsStage.AwaitingOpen } results)
                    await CheckpointBattleAsync(results.BattleId, cancellationToken).ConfigureAwait(false);
                return response!;
            }
            finally { _checkpointGate.Release(); }
        }
        return await Task.Run(() =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ObjectDisposedException.ThrowIf(_disposed || _retired, this);
            RequirePublishedChapter();
            var response = _engine.ExecuteDemoCampaign(command);
            if (response.Applied && (command is ChooseDemoEventCommand || _engine.RescueOrigin?.StoryVersion == 2)) _engine.RequestSnapshot();
            return response;
        }, cancellationToken).ConfigureAwait(false);
    }

    private bool IsOwnedFrozenBattle(string battleId) =>
        _engine.GetTacticalBattleState() is { } battle && battle.BattleId == battleId &&
        (battle.SourceShipId is not null ||
         _engine.CaptureSnapshot().DemoCampaign?.Rewards?.Loot is { Phase: LootPhases.Open } loot && loot.BattleId == battleId);

    private ValueTask<T> TacticalCall<T>(Func<T> action, CancellationToken token)
    {
        // Engine methods serialize against the same lock as world ticks. The adapter owns no battle state.
        if (token.IsCancellationRequested) return ValueTask.FromCanceled<T>(token);
        try
        {
            ObjectDisposedException.ThrowIf(_disposed || _retired, this);
            return ValueTask.FromResult(action());
        }
        catch (Exception error) { return ValueTask.FromException<T>(error); }
    }

    /// <summary>
    /// Thin request-response adapter: returns the exact quote the engine issued. The engine guards its world
    /// state and quote cache itself, so there is no save gate, no local cache and no recomputation here.
    /// </summary>
    public ValueTask<TradeQuoteSnapshot> GetTradeQuoteAsync(
        TradeQuoteRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        return ValueTask.FromResult(_engine.GetTradeQuote(request));
    }

    public async ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        if (string.IsNullOrWhiteSpace(_saveDirectory))
        {
            _engine.ReceiveDialogueCommand(command);
            _engine.RequestSnapshot();
            return;
        }
        await _checkpointGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            RequirePublishedChapter();
            var pending = _pendingDialogueCheckpoint;
            if (pending is not null)
            {
                bool retry = SameDialogue(pending, command);
                if (pending.CommandId == command.CommandId && !retry)
                    throw new InvalidOperationException("Conflicting dialogue command identity.");
                await FlushDialogueCheckpointAsync(cancellationToken).ConfigureAwait(false);
                if (retry) return;
            }
            BlockDuringRescue();
            bool final = _engine.IsRescueDeparture(command);
            if (final) _rescueStatus = RescueCheckpointStatus.Pending;
            bool atSecurity = _freeportEnabled && _engine.PointOwner is { FirstDocked: true, FreeportSection: null };
            if (command.Docking != null || command.ChoiceId is "accept_fee" or "refuse_fee" && _engine.PointOwner is { StoryVersion: 2 })
                _dockWrite = new(TaskCreationOptions.RunContinuationsAsynchronously);
            if (_engine.QueueDialogueCommand(command))
            {
                _pendingDialogueCheckpoint = command;
                if (atSecurity)
                {
                    var capture = _engine.CaptureSaveState();
                    if (capture.GameState.ScenarioContext?.FreeportSection != null)
                    {
                        _freeportStatus = RescueCheckpointStatus.Pending;
                        _pendingFreeport = capture;
                    }
                }
                await FlushDialogueCheckpointAsync(cancellationToken).ConfigureAwait(false);
            }
            else { PublishDock(); if (final) _rescueStatus = RescueCheckpointStatus.Unavailable; _engine.RequestSnapshot(); }
        }
        finally { _checkpointGate.Release(); }
    }

    private async ValueTask FlushDialogueCheckpointAsync(CancellationToken token)
    {
        if (_pendingDialogueCheckpoint is null) return;
        if (_rescueStatus is RescueCheckpointStatus.Pending or RescueCheckpointStatus.Failed)
        {
            _pendingRescue ??= _engine.CaptureSaveState();
            if (_pendingRescue.GameState.DemoCampaign?.AuroraRescue != null)
            {
                await PersistRescueAsync(token).ConfigureAwait(false);
                return;
            }
            _pendingRescue = null;
            _rescueStatus = RescueCheckpointStatus.Unavailable;
        }
        if (_pendingFreeport is { } first)
        {
            await WriteSaveAsync(SaveSlotNaming.ContinuationSlotId, null, token, () => first).ConfigureAwait(false);
            _pendingFreeport = null;
            await PublishFreeportAsync(first).ConfigureAwait(false);
        }
        else await WriteSaveAsync(SaveSlotNaming.ContinuationSlotId, null, token).ConfigureAwait(false);
        _pendingDialogueCheckpoint = null;
        PublishDock();
        _engine.RequestSnapshot();
    }

    public ValueTask<StationTravelResult> TravelStationAsync(StationTravelCommand command,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        RequirePublishedChapter();
        return ValueTask.FromResult(_engine.TravelStation(command));
    }

    public SimulationSpeed? EffectiveSimulationSpeed => _engine.CurrentSpeed;

    public ValueTask SetSimulationSpeedAsync(
        SimulationSpeed speed,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        if (speed != SimulationSpeed.Speed0) { RequirePublishedChapter(); BlockDuringRescue(); }
        _engine.SetSpeed(speed);
        return ValueTask.CompletedTask;
    }

    public ValueTask SetObjectInteractionStateAsync(
        string? activeObjectId,
        string? selectedObjectId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        _engine.SetObjectInteractionState(activeObjectId, selectedObjectId);
        return ValueTask.CompletedTask;
    }

    public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed || _retired, this);
        _snapshotReaderStarted.TrySetResult();
        await foreach (var snapshot in _snapshots.ReadAllAsync(cancellationToken))
        {
            yield return snapshot;
        }
    }

    /// <summary>
    /// Capture the current world state (thread-safe against the background engine loop —
    /// see SimulationEngine._worldStateLock) and write it atomically to the given slot:
    /// serialize to a unique temp file, then rename over the slot's target path
    /// (saveDirectory/&lt;sanitized-slot-id&gt;.json, see SaveSlotNaming). A crash mid-write
    /// never corrupts the previous save for that slot. The gate covers capture, serialization,
    /// writing and rename: a queued save captures the world only after its predecessor commits.
    /// Failed or cancelled writes remove their own temporary file.
    /// </summary>
    public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default) =>
        WriteStableSaveAsync(slotId, null, cancellationToken);

    private async ValueTask WriteStableSaveAsync(string slotId, long? minimumSequence, CancellationToken cancellationToken)
    {
        await _checkpointGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            RequirePublishedChapter();
            if (_dockWrite != null) throw new InvalidOperationException("chapter_checkpoint_pending");
            if (_engine.HasActiveLootOperations) throw new InvalidOperationException(BattleLootReasons.OperationsRunning);
            if (_pendingLootCheckpoint is not null) throw new InvalidOperationException("battle_results_checkpoint_pending");
            await WriteSaveAsync(slotId, minimumSequence, cancellationToken).ConfigureAwait(false);
        }
        finally { _checkpointGate.Release(); }
    }

    private ScenarioFile? _pendingEncounterCheckpoint;
    private async ValueTask WriteSaveAsync(string slotId, long? minimumSequence, CancellationToken cancellationToken,
        Func<ScenarioFile>? capture = null, Action<ScenarioFile>? afterWrite = null)
    {
        if (string.IsNullOrWhiteSpace(_saveDirectory))
            throw new InvalidOperationException(
                "This LocalGameSessionConnection has no save directory configured.");

        if (SaveSlotNaming.Service(slotId) && slotId != SaveSlotNaming.ContinuationSlotId) throw new ArgumentException("Reserved rescue point.", nameof(slotId));
        if (capture == null) BlockDuringRescue();
        await _saveGate.WaitAsync(cancellationToken).ConfigureAwait(false);
        string? tempPath = null;
        try
        {
            ObjectDisposedException.ThrowIf(_disposed || _retired, this);
            // Capture stays inside the gate: Engine rejects a terminal world before any
            // directory/temp-file write, including saves queued while the player was alive.
            // An immutable pre-death capture may still finish its atomic write afterwards.
            if (_retired || _staging) throw new IOException("Inactive session.");
            SaveStageForTests?.Invoke("before_capture");
            var saveState = capture is not null ? capture() : _engine.CaptureSaveState();
            if (capture == null) BlockDuringRescue();
            var world = saveState.GameState;
            if (world.ScenarioContext?.AmbushLoss != null && slotId == SaveSlotNaming.ContinuationSlotId) return;
            if (slotId == SaveSlotNaming.ContinuationSlotId &&
                world.SpaceObjects.Any(o => o.ObjectId == world.PlayerShipObjectId && o.IsDestroyed) &&
                world.DemoCampaign?.WorldEncounter?.Phase != WorldEncounterPhases.Finished) return;
            if (capture is null && saveState.GameState.DemoCampaign?.WorldEncounter is { Phase: WorldEncounterPhases.Captured } &&
                _pendingEncounterCheckpoint is { } pending) saveState = pending;
            if (minimumSequence is { } required && (saveState.GameState.DemoCampaign?.CommitSequence ?? 0) < required)
                throw new InvalidOperationException("Requested campaign commit has not been captured.");
            _debugStorage?.PrepareWrite();
            if (_debugStorage != null) saveState = _debugStorage.Stamp(saveState);
            else if (saveState.GameState.ScenarioContext?.BranchKind == "debug") throw new InvalidDataException();
            string json = ScenarioLoader.Serialize(saveState);
            string targetPath = _debugStorage?.PathFor(slotId) ?? Path.Combine(_saveDirectory, SaveSlotNaming.ToFileName(slotId));
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath)!);
            tempPath = $"{targetPath}.{Guid.NewGuid():N}.tmp";
            if (WriteSaveTempForTests is { } write)
                await write(tempPath, json, cancellationToken).ConfigureAwait(false);
            else
                await File.WriteAllTextAsync(tempPath, json, cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();
            SaveStageForTests?.Invoke("before_replace");
            cancellationToken.ThrowIfCancellationRequested();
            if (_debugStorage != null) _debugStorage.Replace(tempPath, targetPath); else File.Move(tempPath, targetPath, overwrite: true);
            afterWrite?.Invoke(saveState);
        }
        finally
        {
            try { if (tempPath is not null && File.Exists(tempPath)) File.Delete(tempPath); }
            finally { _saveGate.Release(); }
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _checkpointGate.WaitAsync().ConfigureAwait(false);
        try
        {
            if (_disposed) return;
            _disposed = true;
            _cts.Cancel();
            _chapterWrite?.Published.TrySetCanceled(_cts.Token);
            try { await _engineLoopTask.ConfigureAwait(false); }
            finally
            {
                await _saveGate.WaitAsync().ConfigureAwait(false);
                try { _engine.Dispose(); _cts.Dispose(); }
                finally { _saveGate.Release(); }
            }
        }
        finally { _checkpointGate.Release(); }
    }
}
