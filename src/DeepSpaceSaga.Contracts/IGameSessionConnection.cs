namespace DeepSpaceSaga.Contracts;

public enum RescueCheckpointStatus { Unavailable, Pending, Ready, Failed }

/// <summary>Optional, session-bound first freeport visit. Only the alpha host opts in.</summary>
public interface IFreeportRecovery
{
    void EnableFreeportRecovery();

    /// <summary>Cached availability. Reading this property never performs file I/O.</summary>
    RescueCheckpointStatus FreeportStatus { get; }

    /// <summary>Creates an independent paused candidate. The caller owns it until adoption.</summary>
    ValueTask<IGameSessionConnection> OpenFreeportAsync(CancellationToken token = default);
}

/// <summary>
/// Async/message-oriented contract between client and authoritative game session.
/// Same shape for in-process and remote (network) implementations.
///
/// Critical: the render loop must never await this connection synchronously.
/// Snapshots arrive independently and asynchronously via ReadSnapshotsAsync.
/// </summary>
public interface IGameSessionConnection : IAsyncDisposable
{
    ValueTask<ScenarioPointResult> PrepareScenarioPointAsync(ScenarioPointRequest request, CancellationToken token = default) => token.IsCancellationRequested ?
ValueTask.FromCanceled<ScenarioPointResult>(token) : ValueTask.FromResult(ScenarioPointResult.Reject(PointFailure.Unsupported));
    ValueTask<ScenarioPointList> ListScenarioPointsAsync(CancellationToken token = default) => token.IsCancellationRequested ?
    ValueTask.FromCanceled<ScenarioPointList>(token) : ValueTask.FromResult(ScenarioPointList.Unavailable());

    RescueCheckpointStatus RescueStatus => RescueCheckpointStatus.Unavailable;
    /// <summary>Write progress for the HUD. This must never wait for a world update.
    /// Use RescueStatus when checking whether a checkpoint can be opened.</summary>
    RescueCheckpointStatus RescueWriteStatus => RescueStatus;
    ValueTask RetryRescueWriteAsync(CancellationToken token = default) => token.IsCancellationRequested ?
     ValueTask.FromCanceled(token) : ValueTask.FromException(new NotSupportedException());
    ValueTask<IGameSessionConnection> OpenRescueAsync(CancellationToken token = default) => token.IsCancellationRequested ?
     ValueTask.FromCanceled<IGameSessionConnection>(token) : ValueTask.FromException<IGameSessionConnection>(new NotSupportedException());

    ValueTask<DemoCampaignResponse> ExecuteDemoCampaignAsync(DemoCampaignCommand command,
        CancellationToken cancellationToken = default) =>
        cancellationToken.IsCancellationRequested
            ? ValueTask.FromCanceled<DemoCampaignResponse>(cancellationToken)
            : ValueTask.FromResult(new DemoCampaignResponse(command?.CommandId ?? "", false,
                DemoCampaignReasons.Unsupported, 0));

    ValueTask<TacticalBattleOptions> GetTacticalBattleOptionsAsync(CancellationToken cancellationToken = default) =>
        cancellationToken.IsCancellationRequested ? ValueTask.FromCanceled<TacticalBattleOptions>(cancellationToken)
        : ValueTask.FromResult(new TacticalBattleOptions(new(false, new("", "connection", "Tactical battle is unsupported.")), [], [], [], [], []));
    ValueTask<TacticalBattleSnapshot?> GetTacticalBattleStateAsync(CancellationToken cancellationToken = default) =>
        cancellationToken.IsCancellationRequested ? ValueTask.FromCanceled<TacticalBattleSnapshot?>(cancellationToken)
        : ValueTask.FromResult<TacticalBattleSnapshot?>(null);
    ValueTask<TacticalBattleResponse> StartTacticalBattleAsync(StartTacticalBattleRequest request, CancellationToken cancellationToken = default) =>
        UnsupportedTactical(request?.CommandId, cancellationToken);
    ValueTask<TacticalBattleResponse> MoveTacticalBattleAsync(MoveTacticalBattleRequest request, CancellationToken cancellationToken = default) =>
        UnsupportedTactical(request?.CommandId, cancellationToken);
    ValueTask<TacticalBattleResponse> FireTacticalBattleAsync(FireTacticalBattleRequest request, CancellationToken cancellationToken = default) =>
        UnsupportedTactical(request?.CommandId, cancellationToken);
    ValueTask<TacticalBattleResponse> ExitTacticalBattleAsync(ExitTacticalBattleRequest request, CancellationToken cancellationToken = default) =>
        UnsupportedTactical(request?.CommandId, cancellationToken);
    /// <summary>Debug-console force destroy of one drone. The default rejects as unsupported.</summary>
    ValueTask<TacticalBattleResponse> DebugDestroyTacticalUnitAsync(DebugDestroyTacticalUnitRequest request, CancellationToken cancellationToken = default) =>
        UnsupportedTactical(request?.CommandId, cancellationToken);
    private static ValueTask<TacticalBattleResponse> UnsupportedTactical(string? id, CancellationToken token) =>
        token.IsCancellationRequested ? ValueTask.FromCanceled<TacticalBattleResponse>(token)
        : ValueTask.FromResult(new TacticalBattleResponse(id ?? "", false, TacticalBattleRejectionCode.Unsupported, null, null, []));

    /// <summary>
    /// Transfer torpedoes from the ship's cargo hold into one drone's magazine. The default rejects
    /// explicitly (a pre-rearm transport must never invent a successful transfer).
    /// </summary>
    ValueTask<CarrierCommandResponse> RearmDroneAsync(RearmDroneRequest request, CancellationToken cancellationToken = default) =>
        UnsupportedCarrier(request?.CommandId, cancellationToken);
    private static ValueTask<CarrierCommandResponse> UnsupportedCarrier(string? id, CancellationToken token) =>
        token.IsCancellationRequested ? ValueTask.FromCanceled<CarrierCommandResponse>(token)
        : ValueTask.FromResult(new CarrierCommandResponse(false, Reason: "unsupported"));

    ValueTask<StationTravelResult> TravelStationAsync(StationTravelCommand command,
        CancellationToken cancellationToken = default) =>
        ValueTask.FromException<StationTravelResult>(new NotSupportedException("Station travel is unavailable."));

    ValueTask SendDialogueCommandAsync(
        DialogueCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Request an authoritative <see cref="TradeQuoteSnapshot"/> for one trade binding. The quote carries the
    /// exact curve and total; a quoted <see cref="PlayerCommand"/> then executes it by id. Invalid requests are
    /// answered with a disabled quote. Connections that do not support quotes keep this default, which fails
    /// with <see cref="NotSupportedException"/> instead of inventing a quote.
    /// </summary>
    ValueTask<TradeQuoteSnapshot> GetTradeQuoteAsync(
        TradeQuoteRequest request,
        CancellationToken cancellationToken = default) =>
        ValueTask.FromException<TradeQuoteSnapshot>(new NotSupportedException("Trade quotes are unavailable."));

    /// <summary>Send a player command to the authoritative session.</summary>
    ValueTask SendCommandAsync(
        PlayerCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Set the authoritative simulation speed (e.g. pause / resume).
    /// Session-control — separate from gameplay module commands.
    /// </summary>
    ValueTask SetSimulationSpeedAsync(
        SimulationSpeed speed,
        CancellationToken cancellationToken = default);

    /// <summary>Effective pace after a speed request when the transport knows it synchronously.
    /// A story event or encounter may have kept the simulation paused.</summary>
    SimulationSpeed? EffectiveSimulationSpeed => null;

    /// <summary>
    /// Report the client's current tactical-map ActiveObjectId (hover) and
    /// SelectedObjectId (click) so the engine can hold them as authoritative state.
    /// Session-control — not a module command, not a ShipEngineCommandType. The
    /// caller always sends the full pair; the engine independently normalizes each
    /// id to null if it doesn't reference an object currently in the world.
    /// </summary>
    ValueTask SetObjectInteractionStateAsync(
        string? activeObjectId,
        string? selectedObjectId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Stream of authoritative snapshots from the engine to the client (~1 Hz).
    /// The client reads from this stream independently of the render loop.
    /// </summary>
    IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync(
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Capture the current authoritative world state and persist it to the given save
    /// slot. There is no matching LoadAsync — loading a save always goes through the
    /// session-factory bootstrap path, replacing the whole session/connection.
    /// Multiple independent slots are supported (see IGameSessionFactory.ListSaveSlots
    /// in the Client project); quicksave (F5/F9) is simply the reserved slot id the
    /// client always saves/loads through.
    /// </summary>
    ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default);

    /// <summary>Completes only after a continuation capture at or beyond this commit is atomically written.</summary>
    ValueTask RequestAutosaveAsync(long committedSequence, CancellationToken cancellationToken = default) =>
        ValueTask.FromException(new NotSupportedException("Campaign autosave is unavailable."));
}
