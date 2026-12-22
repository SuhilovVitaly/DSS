using System.Diagnostics;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client;

public sealed record SnapshotPrediction(
    BufferedSnapshot BufferedSnapshot,
    long EffectivePredictionDeltaMs,
    SimulationSpeed CurrentSpeed,
    long ReconciliationForwardJumpMs,
    long TotalReconciliationForwardJumpMs = 0,
    long TotalReconciliationBackwardMs = 0);

/// <summary>
/// Thread-safe holder for the latest authoritative snapshot.
/// Snapshot and its local receipt timestamp are published atomically,
/// so renderer always reads a consistent pair.
/// Also tracks the client-side authoritative simulation speed
/// (updated immediately on speed changes, without waiting for the next snapshot).
/// </summary>
public sealed class SnapshotBuffer
{
    private readonly object _sync = new();
    private readonly NpcMotionObservationHistory _npcObservations = new();

    internal double GetNpcObservedTurnRate(string objectId)
    {
        lock (_sync) return _npcObservations.TurnRateDegPerSec(objectId);
    }

    internal bool HasStableNpcMotion(string objectId)
    {
        lock (_sync) return _npcObservations.HasStableMotion(objectId);
    }

    private void ObserveNpcScene(AuthoritativeSnapshot scene, double motionTimeMs)
    {
        var poses = scene.Objects.Where(o => o.RenderObjectType == SpaceObjectType.NpcShip && !o.IsDestroyed)
            .Select(o => new NpcMotionObservation(o.ObjectId, motionTimeMs, o.X, o.Y, o.SpeedKmS, o.Direction)).ToArray();
        _npcObservations.ObserveScene(null, motionTimeMs, poses);
    }
    private SessionEventHistory _events = new();
    public BufferedSnapshot? Presented => Latest;

    public CommandResult? FindCommandResult(string commandId)
    {
        lock (_sync) return _events.Find(commandId);
    }

    public ShipEvent[] ReadRecentShipEvents()
    {
        lock (_sync) return _events.ReadEvents();
    }
    private readonly Func<long> _timestampProvider;
    private BufferedSnapshot? _latest;
    private SimulationSpeed _currentSpeed = SimulationSpeed.Speed1;
    private SimulationSpeed? _pendingConfirmedSpeed;
    private long _predictionSegmentStartedAtTimestamp;
    private long _accumulatedPredictionGameTimeMs;
    private long _lastReconciliationForwardJumpMs;
    private long _totalReconciliationForwardJumpMs;
    private long _totalReconciliationBackwardMs;
    private bool _awaitingFirstSnapshotAfterResume;

    public SnapshotBuffer()
        : this(Stopwatch.GetTimestamp)
    {
    }

    internal SnapshotBuffer(Func<long> timestampProvider)
    {
        _timestampProvider = timestampProvider;
        _predictionSegmentStartedAtTimestamp = timestampProvider();
    }

    /// <summary>
    /// Client-side authoritative simulation speed.
    /// Updated immediately after a confirmed speed change so the renderer
    /// can gate prediction without waiting for the next 1 Hz snapshot.
    /// </summary>
    public SimulationSpeed CurrentSpeed
    {
        get
        {
            lock (_sync)
            {
                return _currentSpeed;
            }
        }
        set => SetCurrentSpeed(value);
    }

    /// <summary>Atomically replace the current snapshot with receipt timestamp.</summary>
    public void Update(AuthoritativeSnapshot snapshot)
    {
        long now = _timestampProvider();
        var value = new BufferedSnapshot(snapshot, now);

        lock (_sync)
        {
            // A command reply may arrive before an older snapshot already in transport.
            // Retain its events, but never rewind authoritative time or district state.
            bool changedShip = _latest != null && snapshot.PlayerShipObjectId != _latest.Snapshot.PlayerShipObjectId;
            if (_latest is not null && (snapshot.SnapshotSequence < _latest.Snapshot.SnapshotSequence ||
             changedShip && (snapshot.SnapshotSequence == _latest.Snapshot.SnapshotSequence || _latest.Snapshot.DemoCampaign?.Aurora?.Phase == "rescued" ||
             _latest.Snapshot.DemoCampaign?.Shop?.LightCarrier == true)))
            {
                _events.Receive(snapshot);
                return;
            }
            long previousPredictedGameTimeMs = snapshot.MotionTimeMs;
            if (changedShip)
            {
                _pendingConfirmedSpeed = null;
                _awaitingFirstSnapshotAfterResume = false;
                _totalReconciliationForwardJumpMs = 0;
                _totalReconciliationBackwardMs = 0;
            }
            else if (_latest is not null)
            {
                long previousPredictionDeltaMs = _accumulatedPredictionGameTimeMs
                                    + RealTicksToGameMs(now - _predictionSegmentStartedAtTimestamp, _currentSpeed);
                previousPredictedGameTimeMs = _latest.Snapshot.MotionTimeMs + previousPredictionDeltaMs;
            }

            // Docking sync may finish before a single running frame reaches the client.
            // A later stopped frame supersedes the requested speed and its prediction.
            bool dockStop = snapshot.CurrentSpeed == SimulationSpeed.Speed0 &&
                (snapshot.ActiveDialogue?.DialogueDefinitionId is "arrival" or "freeport" ||
                    snapshot.DemoCampaign?.Aurora is { Phase: "rescued", ArrivalReached: true } &&
                    snapshot.MotionTimeMs > _latest?.Snapshot.MotionTimeMs);
            if (dockStop)
            {
                _pendingConfirmedSpeed = null;
                previousPredictedGameTimeMs = snapshot.MotionTimeMs;
            }
            bool slowing = _latest != null && (int)snapshot.CurrentSpeed < (int)_latest.Snapshot.CurrentSpeed;
            _latest = value;
            ObserveNpcScene(snapshot, snapshot.MotionTimeMs);
            _events.Receive(snapshot);

            // An explicit stopped motion clock is authoritative. The renderer holds the
            // last visual pose and blends on resume. Do not carry packet latency into
            // future guidance. Legacy snapshots have only the display clock.
            if (snapshot.SimulationTimeMs.HasValue && (snapshot.CurrentSpeed == SimulationSpeed.Speed0 || slowing) &&
                (_pendingConfirmedSpeed == null || _pendingConfirmedSpeed == snapshot.CurrentSpeed) &&
                previousPredictedGameTimeMs > snapshot.MotionTimeMs)
            {
                _totalReconciliationBackwardMs += previousPredictedGameTimeMs - snapshot.MotionTimeMs;
                previousPredictedGameTimeMs = snapshot.MotionTimeMs;
            }

            long rawDeltaMs = previousPredictedGameTimeMs - snapshot.MotionTimeMs;
            _accumulatedPredictionGameTimeMs = Math.Max(0, rawDeltaMs);

            // The opposite case: the new snapshot's GameTimeMs lands AHEAD of what the
            // client had already predicted (e.g. the engine's real-time clock and the
            // client's prediction clock disagree by a few real ms — amplified by the
            // current speed multiplier). Unlike a rewind, a forward jump is not clamped
            // away here, so the renderer must know about it to smooth it visually instead
            // of snapping straight to it.
            _lastReconciliationForwardJumpMs = Math.Max(0, -rawDeltaMs);
            _totalReconciliationForwardJumpMs += _lastReconciliationForwardJumpMs;
            _predictionSegmentStartedAtTimestamp = now;

            if (_pendingConfirmedSpeed is { } pendingSpeed)
            {
                // A snapshot captured before the latest confirmed speed command may
                // still be queued. It must not roll the renderer back to stale speed.
                if (snapshot.CurrentSpeed == pendingSpeed)
                {
                    _currentSpeed = pendingSpeed;
                    _pendingConfirmedSpeed = null;
                }
            }
            else
            {
                _currentSpeed = snapshot.CurrentSpeed;
            }

            if (PauseResumeDiagnostics.Enabled)
            {
                PauseResumeDiagnostics.Write(
                    $"SNAPSHOT seq={snapshot.SnapshotSequence} gameTimeMs={snapshot.MotionTimeMs} " +
                    $"snapshotSpeed={snapshot.CurrentSpeed} rawDeltaMs={rawDeltaMs} " +
                    $"accumMs={_accumulatedPredictionGameTimeMs} fwdJumpMs={_lastReconciliationForwardJumpMs} " +
                    $"pendingConfirmedSpeed={_pendingConfirmedSpeed} -> currentSpeed={_currentSpeed}");

                if (_awaitingFirstSnapshotAfterResume)
                {
                    _awaitingFirstSnapshotAfterResume = false;
                    long effectiveDelta = _accumulatedPredictionGameTimeMs
                        + RealTicksToGameMs(now - _predictionSegmentStartedAtTimestamp, _currentSpeed);
                    PauseResumeDiagnostics.Write(
                        $"RESUME STATE: first snapshot after resume{Environment.NewLine}" +
                        FormatSnapshotState(snapshot, effectiveDelta, now));
                }
            }
        }
    }

    /// <summary>Get the latest buffered snapshot, or null if none received yet.</summary>
    public BufferedSnapshot? Latest
    {
        get
        {
            lock (_sync)
            {
                return _latest;
            }
        }
    }

    /// <summary>
    /// Get the latest snapshot plus the client-predicted game-time delta since it.
    /// The delta is accumulated in speed segments so changing speed between
    /// snapshots does not retroactively apply the new speed to old real time.
    /// </summary>
    public SnapshotPrediction? LatestPrediction
    {
        get
        {
            long now = _timestampProvider();

            lock (_sync)
            {
                if (_latest is null)
                    return null;

                long effectiveDelta = _accumulatedPredictionGameTimeMs
                    + RealTicksToGameMs(now - _predictionSegmentStartedAtTimestamp, _currentSpeed);

                return new SnapshotPrediction(_latest, effectiveDelta, _currentSpeed, _lastReconciliationForwardJumpMs,
                    _totalReconciliationForwardJumpMs, _totalReconciliationBackwardMs);
            }
        }
    }

    internal long EffectivePredictionDeltaMs
    {
        get
        {
            long now = _timestampProvider();

            lock (_sync)
            {
                return _accumulatedPredictionGameTimeMs
                    + RealTicksToGameMs(now - _predictionSegmentStartedAtTimestamp, _currentSpeed);
            }
        }
    }

    private void SetCurrentSpeed(SimulationSpeed speed)
    {
        long now = _timestampProvider();

        lock (_sync)
        {
            // A local reply can reach the receive loop before the sender returns.
            // A second confirmation would mask a subsequent automatic pause.
            if (speed == _currentSpeed)
            {
                if (PauseResumeDiagnostics.Enabled)
                    PauseResumeDiagnostics.Write($"SETSPEED requested={speed} (no-op, already current)");
                return;
            }

            _pendingConfirmedSpeed = speed;
            if (PauseResumeDiagnostics.Enabled)
            {
                long frozenAccumMs = _accumulatedPredictionGameTimeMs + RealTicksToGameMs(
                    now - _predictionSegmentStartedAtTimestamp,
                    _currentSpeed);
                PauseResumeDiagnostics.Write(
                    $"SETSPEED {_currentSpeed} -> {speed}  frozenAccumMs={frozenAccumMs} " +
                    $"baselineGameTimeMs={_latest?.Snapshot.MotionTimeMs}");

                if (speed == SimulationSpeed.Speed0 && _latest is not null)
                {
                    PauseResumeDiagnostics.Write(
                        $"PAUSE STATE: last snapshot at moment of pause{Environment.NewLine}" +
                        FormatSnapshotState(_latest.Snapshot, frozenAccumMs, now));
                }
                else if (_currentSpeed == SimulationSpeed.Speed0)
                {
                    // Resuming from pause — the interesting state is the FIRST snapshot
                    // received after this point, not this instant (nothing new has
                    // arrived yet). Update() logs it once that snapshot lands.
                    _awaitingFirstSnapshotAfterResume = true;
                }
            }

            _accumulatedPredictionGameTimeMs += RealTicksToGameMs(
                now - _predictionSegmentStartedAtTimestamp,
                _currentSpeed);

            _predictionSegmentStartedAtTimestamp = now;
            _currentSpeed = speed;
        }
    }

    private static string FormatSnapshotState(AuthoritativeSnapshot snapshot, long effectiveDeltaMs, long receiptTimestamp)
    {
        long predictedGameTimeMs = snapshot.MotionTimeMs + effectiveDeltaMs;
        var lines = new List<string>
        {
            $"  seq={snapshot.SnapshotSequence} gameTimeMs={snapshot.MotionTimeMs} speed={snapshot.CurrentSpeed} " +
            $"effectiveDeltaMs={effectiveDeltaMs} predictedGameTimeMs={predictedGameTimeMs} " +
            $"playerShipObjectId={snapshot.PlayerShipObjectId}"
        };

        foreach (var obj in snapshot.Objects)
        {
            lines.Add(
                $"  OBJ id={obj.ObjectId} X={obj.X:F3} Y={obj.Y:F3} speedKmS={obj.SpeedKmS:F3} " +
                $"direction={obj.Direction:F3} activeEngineCommand={obj.ActiveEngineCommandType} " +
                $"turnStepDeg={obj.TurnStepDegrees} turnStepRemainingMs={obj.TurnStepRemainingMs} " +
                $"turnStepIntervalMs={obj.TurnStepIntervalMs}");
        }

        return string.Join(Environment.NewLine, lines);
    }

    private static long RealTicksToGameMs(long elapsedTicks, SimulationSpeed speed)
    {
        if (elapsedTicks <= 0 || speed == SimulationSpeed.Speed0)
            return 0;

        // Scale high-resolution time first: truncating real milliseconds at x100
        // quantizes motion into 100 ms jumps even on an evenly paced display.
        return (long)(elapsedTicks * (1000.0 * speed.MotionTimeMultiplier() / Stopwatch.Frequency));
    }
}
