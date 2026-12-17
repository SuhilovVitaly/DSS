using System.Threading.Channels;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client;

/// <summary>
/// Owns the lifetime of a game session.
/// Starts a background receive loop that reads snapshots from the connection
/// and feeds them into the SnapshotBuffer.
/// </summary>
public sealed partial class GameSessionHandle : IAsyncDisposable
{
    // UI thread only. Consumed once on returning from the journal to the map.
    internal (ulong World, string Ship, AuroraTarget Goal)? JournalCourse { get; set; }
    private readonly IGameSessionConnection _connection;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _receiveTask;
    internal DebugTuningFileWriter DebugTuningFiles { get; }
    private readonly Task _interactionStateSenderTask;
    private readonly Channel<(string? ActiveObjectId, string? SelectedObjectId)> _interactionStateChannel =
        Channel.CreateBounded<(string?, string?)>(new BoundedChannelOptions(1)
        {
            SingleReader = true,
            SingleWriter = false,
            FullMode = BoundedChannelFullMode.DropOldest
        });
    private bool _hasSentInteractionState;
    private string? _lastSentActiveObjectId;
    private string? _lastSentSelectedObjectId;
    private long _nextClientSequence;
    private bool _disposed;
    private readonly object _disposeGate = new();
    private Task? _disposeTask;
    private Exception? _failure;
    public Exception? Failure => Volatile.Read(ref _failure);
    // Disposed by the owning window; subscribers release UI-thread resources before awaits.
    internal event Action? Closing;

    private void Fail(Exception error)
    {
        Buffer.CurrentSpeed = SimulationSpeed.Speed0;
        if (Interlocked.CompareExchange(ref _failure, error, null) is null)
            WriteDiagnostic($"SESSION FAILED: {error}");
    }

    // Diagnostics must never become another reason to lose the session.
    private static void WriteDiagnostic(string message)
    {
        try { InterfaceLog.Write(message); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    public GameSessionHandle(IGameSessionConnection connection, bool deferDebugTuningWrites = false)
        : this(connection, new SnapshotBuffer(), debugTuningFiles: new(active: !deferDebugTuningWrites, warning: WriteDiagnostic)) { }

    internal GameSessionHandle(IGameSessionConnection connection, SnapshotBuffer buffer,
        DebugTuningFileWriter? debugTuningFiles = null)
    {
        _connection = connection;
        DebugTuningFiles = debugTuningFiles ?? new(warning: WriteDiagnostic);

        Buffer = buffer;

        // Background loop: connection → buffer
        _receiveTask = Task.Run(() => ReceiveLoopAsync(_cts.Token));

        // Background loop: coalesced ActiveObjectId/SelectedObjectId → connection
        _interactionStateSenderTask = Task.Run(() => InteractionStateSenderLoopAsync(_cts.Token));
    }

    public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default) =>
        _connection.SendDialogueCommandAsync(command, cancellationToken);

    internal async ValueTask<ScenarioPointResult> PrepareScenarioPointAsync(int? number, CancellationToken token, TacticalBattleSnapshot? battle = null)
    {
        var state = await ListScenarioPointsAsync(token);
        return await _connection.PrepareScenarioPointAsync(new(Guid.NewGuid(), state.SessionEpoch, state.Revision, battle?.BattleId, battle?.Revision, Number: number), token);
    }
    internal ValueTask<ScenarioPointList> ListScenarioPointsAsync(CancellationToken token) => _connection.ListScenarioPointsAsync(token);
    internal string? DebugScenario => (_connection as Engine.LocalClient.LocalGameSessionConnection)?.DebugScenario;
    internal string Slot(string id) => new SlotKey(DebugScenario, id).Encode();
    public IGameSessionConnection Connection => _connection;
    public SnapshotBuffer Buffer { get; }

    internal Task FlushDebugTuningAsync()
    {
        ObserveDebugTuningFiles();
        return DebugTuningFiles.FlushAsync();
    }

    internal Task DeactivateDebugTuningWritesAsync()
    {
        ObserveDebugTuningFiles();
        return DebugTuningFiles.DeactivateAsync();
    }
    /// <summary>The accepted world shows the player ship destroyed (station security); the session is terminal.</summary>
    public bool IsPlayerShipDestroyed => Buffer.Presented?.Snapshot is { PlayerShipObjectId: { } playerId } snapshot &&
        snapshot.Objects.Any(o => o.IsDestroyed && string.Equals(o.ObjectId, playerId, StringComparison.Ordinal));

    private int _stationTravelPending;
    public bool StationTravelPending => Volatile.Read(ref _stationTravelPending) != 0;
    public bool KeepPausedAfterStationTravel { get; private set; }

    public async ValueTask TravelStationAsync(StationDistrict destination)
    {
        if (Interlocked.CompareExchange(ref _stationTravelPending, 1, 0) != 0) return;
        try
        {
            var result = await _connection.TravelStationAsync(new(Guid.NewGuid().ToString("N"), destination));
            Buffer.Update(result.Snapshot);
            if (result.Accepted)
            {
                Buffer.CurrentSpeed = SimulationSpeed.Speed0;
                KeepPausedAfterStationTravel = true;
            }
        }
        finally { Volatile.Write(ref _stationTravelPending, 0); }
    }

    public void ClearStationTravelPause() => KeepPausedAfterStationTravel = false;
    internal UI.Screens.Trade.TradeJournal Trades { get; } = new();

    /// <summary>
    /// Send a module-addressed command (Commands Panel). The target object id is
    /// passed explicitly — UI selection is never an implicit authoritative target
    /// (the engine validates targetObjectId for target-requiring commands).
    /// </summary>
    public ValueTask SendCommandAsync(
        string objectId,
        string moduleId,
        string commandType,
        string? targetObjectId = null,
        CancellationToken cancellationToken = default)
        => SendCommandAsync(objectId, moduleId, commandType, out _, targetObjectId, cancellationToken);

    /// <summary>Expose identity before transport submission so UI can track retained command results.</summary>
    public ValueTask SendCommandAsync(
        string objectId,
        string moduleId,
        string commandType,
        out string commandId,
        string? targetObjectId = null,
        CancellationToken cancellationToken = default)
    {
        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        commandId = $"CMD-{sequence:D8}-{Guid.NewGuid():N}";
        var command = new PlayerCommand(
            CommandId: commandId,
            ClientSequence: sequence,
            ObjectId: objectId,
            ModuleId: moduleId,
            CommandType: commandType,
            TargetObjectId: targetObjectId);

        if (commandType == NavigationComputerCommandTypes.Approach)
            WriteDiagnostic($"APPROACH {command.CommandId}: send, ship={objectId}, target={targetObjectId}, speed={Buffer.CurrentSpeed}");

        return SubmitCommandAsync(command, cancellationToken);
    }

    internal ValueTask SendFlightAsync(string ship, string module, FlightRequest request, out string id,
        string? target = null, double? x = null, double? y = null)
    {
        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        id = $"CMD-{sequence:D8}-{Guid.NewGuid():N}";
        return SubmitCommandAsync(new PlayerCommand(id, sequence, ship, module,
            ShipEngineCommandTypes.FlightOrder, target, x, y, Flight: request));
    }

    private ValueTask SubmitCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default) =>
        PublicDemoProfile.Enabled && command.CommandType.StartsWith("debug.", StringComparison.OrdinalIgnoreCase)
            ? ValueTask.FromException(new InvalidOperationException("Debug commands are unavailable in the public demo."))
            : _connection.SendCommandAsync(command, cancellationToken);

    private void ObserveDebugTuningFiles()
    {
        if (!PublicDemoProfile.Enabled) DebugTuningFiles.Observe(Buffer.Latest?.Snapshot, Buffer.FindCommandResult);
    }

    public ValueTask SendDebugTuningAsync(DebugTuningPatch patch, out string commandId, bool resetAll = false)
    {
        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        commandId = $"CMD-{sequence:D8}-{Guid.NewGuid():N}";
        if (resetAll) DebugTuningFiles.RegisterReset(commandId, Buffer.Latest?.Snapshot.DebugTuning?.Revision ?? 0);
        return SendDebugAsync(new(commandId, sequence, "", "", DebugTuningCommandTypes.Apply, DebugTuning: patch));
    }

    private async ValueTask SendDebugAsync(PlayerCommand command)
    {
        try { await SubmitCommandAsync(command).ConfigureAwait(false); }
        catch { DebugTuningFiles.CancelReset(command.CommandId); throw; }
    }

    public ValueTask SendSpeedHoldAsync(string objectId, string moduleId, SpeedDirection direction, bool active, bool latched, out string commandId)
    {
        if (!Enum.IsDefined(direction)) throw new ArgumentOutOfRangeException(nameof(direction));
        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        commandId = $"CMD-{sequence:D8}-{Guid.NewGuid():N}";
        return SubmitCommandAsync(new(commandId, sequence, objectId, moduleId, ShipEngineCommandTypes.SpeedHold,
            SpeedDirection: direction, Active: active, Latched: latched));
    }

    public ValueTask SendTurnHoldAsync(string objectId, string moduleId, TurnDirection direction, bool active, out string commandId)
    {
        if (!Enum.IsDefined(direction)) throw new ArgumentOutOfRangeException(nameof(direction));
        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        commandId = $"CMD-{sequence:D8}-{Guid.NewGuid():N}";
        return SubmitCommandAsync(new(commandId, sequence, objectId, moduleId, ShipEngineCommandTypes.TurnHold,
            TurnDirection: direction, Active: active));
    }

    /// <summary>Release the player ship from its current station through the authoritative navigation computer.</summary>
    public string? SendUndockCommand(string? destinationStationObjectId = null)
    {
        var snapshot = Buffer.Latest?.Snapshot;
        if (snapshot is null || string.IsNullOrWhiteSpace(snapshot.PlayerShipObjectId))
            return null;

        var navigationModule = snapshot.InstalledModules.FirstOrDefault(module =>
            module.CommandTypeIds.Contains(NavigationComputerCommandTypes.Undock, StringComparer.Ordinal));
        if (navigationModule is null)
            return null;

        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        string commandId = $"CMD-{sequence:D8}-{Guid.NewGuid():N}";
        _ = SubmitCommandAsync(new PlayerCommand(commandId, sequence,
            snapshot.PlayerShipObjectId, navigationModule.ModuleId,
            NavigationComputerCommandTypes.Undock, TargetObjectId: destinationStationObjectId));
        return commandId;
    }

    public ValueTask SendEngineCommandAsync(
        string objectId,
        string moduleId,
        string commandType,
        CancellationToken cancellationToken = default)
    {
        return SendEngineCommandAsync(objectId, moduleId, commandType, targetWorldX: null, targetWorldY: null, cancellationToken);
    }

    /// <summary>
    /// Send an engine command with an explicit world-coordinate target
    /// (engine.orbit). The target is validated authoritatively by the
    /// engine (missing/non-finite → invalid_target_coordinates).
    /// </summary>
    public ValueTask SendEngineCommandAsync(
        string objectId,
        string moduleId,
        string commandType,
        double? targetWorldX,
        double? targetWorldY,
        CancellationToken cancellationToken = default)
    {
        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        var command = new PlayerCommand(
            CommandId: $"CMD-{sequence:D8}-{Guid.NewGuid():N}",
            ClientSequence: sequence,
            ObjectId: objectId,
            ModuleId: moduleId,
            CommandType: commandType,
            TargetWorldX: targetWorldX,
            TargetWorldY: targetWorldY);

        return SubmitCommandAsync(command, cancellationToken);
    }

    /// <summary>
    /// Send a trade command (Buy/Sell/Refuel) carrying ItemTypeId/Quantity. Unlike
    /// SendCommandAsync/SendEngineCommandAsync (fire-and-forget, no CommandId returned —
    /// callers infer success from resulting world-state changes, e.g. Dock's IsDocked),
    /// this returns the generated CommandId synchronously: a Trade rejection produces NO
    /// observable state change, so the caller (TradeScreen) must correlate the CommandId
    /// against the next snapshot's CommandResults to show a rejection reason at all. The
    /// actual send to the connection still happens fire-and-forget in the background,
    /// exactly like every other command — only ID generation is synchronous.
    /// </summary>
    public string SendTradeCommand(
        string objectId, string moduleId, string commandType, string itemTypeId, long quantity,
        CancellationToken cancellationToken = default) =>
        SendTrade(objectId, moduleId, commandType, itemTypeId, quantity, quoteId: null, marketRevision: null, cancellationToken);

    /// <summary>
    /// Send a quoted trade command: the requested <paramref name="quantity"/> together with the exact
    /// <paramref name="quoteId"/>/<paramref name="marketRevision"/> binding the player was shown. One CommandId
    /// is generated per call; the send itself stays fire-and-forget exactly like the unquoted overload.
    /// </summary>
    public string SendTradeCommand(
        string objectId, string moduleId, string commandType, string itemTypeId, long quantity,
        string quoteId, long marketRevision, CancellationToken cancellationToken = default) =>
        SendTrade(objectId, moduleId, commandType, itemTypeId, quantity, quoteId, marketRevision, cancellationToken);

    /// <summary>
    /// Pass-through authoritative trade quote request. Never awaited by the render loop: the caller keeps the
    /// task and observes its completion later. A failure or cancellation is returned to the caller and does not
    /// fail the session.
    /// </summary>
    public ValueTask<TradeQuoteSnapshot> GetTradeQuoteAsync(TradeQuoteRequest request,
        CancellationToken cancellationToken = default) =>
        _connection.GetTradeQuoteAsync(request, cancellationToken);

    private string SendTrade(string objectId, string moduleId, string commandType, string itemTypeId, long quantity,
        string? quoteId, long? marketRevision, CancellationToken cancellationToken)
    {
        ulong sequence = (ulong)Interlocked.Increment(ref _nextClientSequence);
        string commandId = $"CMD-{sequence:D8}-{Guid.NewGuid():N}";
        var command = new PlayerCommand(
            CommandId: commandId,
            ClientSequence: sequence,
            ObjectId: objectId,
            ModuleId: moduleId,
            CommandType: commandType,
            ItemTypeId: itemTypeId,
            Quantity: quantity,
            QuoteId: quoteId,
            MarketRevision: marketRevision);

        _ = SendTradeAsync(command, cancellationToken);

        return commandId;
    }

    private async Task SendTradeAsync(PlayerCommand command, CancellationToken token)
    {
        try { await SubmitCommandAsync(command, token); }
        catch (Exception error) { Fail(error); }
    }

    /// <summary>
    /// Set the simulation speed and immediately update the client-side tracker.
    /// Properly awaits the connection call — for local connections this completes
    /// synchronously; for network connections the speed is confirmed before the
    /// client-side state is updated.
    /// </summary>
    public async ValueTask SetSpeedAsync(SimulationSpeed speed)
    {
        if (IsPlayerShipDestroyed) { Buffer.CurrentSpeed = SimulationSpeed.Speed0; return; }
        await _connection.SetSimulationSpeedAsync(speed);
        Buffer.CurrentSpeed = Failure is null ? speed : SimulationSpeed.Speed0;
    }

    /// <summary>Capture and persist the current authoritative world state into the given save slot.</summary>
    public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default)
    {
        if (IsPlayerShipDestroyed) return ValueTask.FromException(new InvalidOperationException("player_destroyed"));
        return _connection.SaveAsync(slotId, cancellationToken);
    }

    /// <summary>
    /// Report the tactical map's current ActiveObjectId/SelectedObjectId to the engine.
    /// Non-blocking — never awaited by the render/input loop. Queued into a 1-slot
    /// channel that keeps only the latest full state (DropOldest): if the background
    /// sender hasn't caught up, intermediate states are coalesced away, but delivery
    /// order of whatever IS sent is preserved (single reader, processed strictly
    /// sequentially). The sender additionally dedups against the last state it actually
    /// sent, so redundant calls with an unchanged pair never reach the connection.
    /// </summary>
    public void UpdateObjectInteractionState(string? activeObjectId, string? selectedObjectId)
    {
        _interactionStateChannel.Writer.TryWrite((activeObjectId, selectedObjectId));
    }

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        try
        {
            await foreach (var snapshot in _connection.ReadSnapshotsAsync(ct))
            {
                if (ct.IsCancellationRequested || Volatile.Read(ref _disposed)) break;
                Buffer.Update(snapshot);
                ObserveDemoCampaign(snapshot.DemoCampaign);
                ObserveAutosave(snapshot);
                ObserveDebugTuningFiles();
                if (!snapshot.CommandResults.IsDefaultOrEmpty)
                    foreach (var result in snapshot.CommandResults)
                        if (result.CommandType == NavigationComputerCommandTypes.Approach &&
                            result.Status is CommandResultStatus.Rejected or CommandResultStatus.Failed)
                            WriteDiagnostic($"APPROACH {result.CommandId}: {result.Status}, reason={result.ReasonCode}, motionTimeMs={snapshot.MotionTimeMs}");
                if (Failure is not null) Buffer.CurrentSpeed = SimulationSpeed.Speed0;
            }
            if (!ct.IsCancellationRequested) Fail(new IOException("The simulation connection closed unexpectedly."));
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested) { }
        catch (Exception error) { Fail(error); }
    }

    private async Task InteractionStateSenderLoopAsync(CancellationToken ct)
    {
        try
        {
            await foreach (var state in _interactionStateChannel.Reader.ReadAllAsync(ct))
            {
                if (_hasSentInteractionState &&
                    state.ActiveObjectId == _lastSentActiveObjectId &&
                    state.SelectedObjectId == _lastSentSelectedObjectId)
                {
                    continue;
                }

                await SendWithRetryAsync(state, ct);
            }
        }
        catch (OperationCanceledException) { }
    }

    /// <summary>
    /// Send one interaction-state pair, retrying with capped exponential backoff on
    /// failure instead of silently dropping it — a transport error must not leave the
    /// engine stuck on a stale ActiveObjectId/SelectedObjectId forever when the client
    /// doesn't change state again afterwards. If a newer pair has already been queued
    /// (channel capacity 1) while this one was retrying, this attempt is abandoned in
    /// favor of the newer one — coalescing to "the latest full state" per §54 takes
    /// priority over finishing a retry of a now-superseded value.
    /// </summary>
    private async Task SendWithRetryAsync(
        (string? ActiveObjectId, string? SelectedObjectId) state, CancellationToken ct)
    {
        var delay = TimeSpan.FromMilliseconds(200);
        const int maxDelayMs = 5000;

        while (true)
        {
            try
            {
                await _connection.SetObjectInteractionStateAsync(
                    state.ActiveObjectId, state.SelectedObjectId, ct);
                _lastSentActiveObjectId = state.ActiveObjectId;
                _lastSentSelectedObjectId = state.SelectedObjectId;
                _hasSentInteractionState = true;
                return;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                InterfaceLog.Write($"SetObjectInteractionStateAsync failed, retrying: {ex.Message}");

                if (_interactionStateChannel.Reader.TryPeek(out _))
                    return; // a fresher state already superseded this one

                await Task.Delay(delay, ct);
                delay = TimeSpan.FromMilliseconds(Math.Min(delay.TotalMilliseconds * 2, maxDelayMs));
            }
        }
    }

    public ValueTask DisposeAsync()
    {
        lock (_disposeGate)
        {
            if (_disposeTask is not null) return new(_disposeTask);
            var completion = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _disposeTask = completion.Task;
            _ = CompleteDisposalAsync(completion);
            return new(_disposeTask);
        }
    }

    private async Task CompleteDisposalAsync(TaskCompletionSource<bool> completion)
    {
        try { await DisposeCoreAsync().ConfigureAwait(false); completion.TrySetResult(true); }
        catch (Exception error) { completion.TrySetException(error); }
    }

    private async Task DisposeCoreAsync()
    {
        _disposed = true;
        Closing?.Invoke();

        try { await SuspendAutosaveAsync().ConfigureAwait(false); }
        catch (Exception error) { WriteDiagnostic("CAMPAIGN shutdown save did not complete: " + error.Message); }

        _cts.Cancel();
        _interactionStateChannel.Writer.TryComplete();

        try { await _receiveTask.ConfigureAwait(false); } catch { }
        try { await _interactionStateSenderTask.ConfigureAwait(false); } catch { }

        _cts.Dispose();
        await DebugTuningFiles.DisposeAsync().ConfigureAwait(false);

        if (_connection is IAsyncDisposable asyncDisposable)
            await asyncDisposable.DisposeAsync().ConfigureAwait(false);
    }
}
