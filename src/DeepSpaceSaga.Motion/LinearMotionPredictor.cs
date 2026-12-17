using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>
/// DSS-correct linear motion prediction.
/// Speed: km/s. Direction: degrees, 0° = up, clockwise.
/// 1 km/s = 10 world units/s (since 1 unit = 100 m).
///
/// For active Orbit cycles the predictor delegates turn decisions to
/// <see cref="NavigationWaypointMath.Step"/> so that client-side live prediction
/// matches the authoritative engine behaviour — including course-locking after
/// the ship aligns to the target bearing. Without this, the generic "turn every
/// interval" logic would keep rotating the ship between snapshots, producing the
/// visible "deviate → snap back" jitter.
/// </summary>
public sealed class LinearMotionPredictor : IMotionPredictor
{
    private const double UnitsPerKmS = 10.0; // 1 km/s → 10 world units/s

    /// <summary>Fractional straight motion, including negative offsets for integer-clock anchoring.</summary>
    public static (double X, double Y, double Direction) PredictStraightPose(double startX, double startY,
        double direction, double speedKmS, double elapsedMs)
    {
        if (!double.IsFinite(startX) || !double.IsFinite(startY) || !double.IsFinite(direction) ||
            !double.IsFinite(speedKmS) || speedKmS < 0 || !double.IsFinite(elapsedMs))
            throw new ArgumentOutOfRangeException(nameof(elapsedMs));
        double radians = Math.PI / 180;
        double seconds = elapsedMs / 1000, heading = direction * radians;
        double speed = speedKmS * 10;
        return (startX + speed * seconds * Math.Sin(heading),
            startY - speed * seconds * Math.Cos(heading), ((direction % 360) + 360) % 360);
    }

    /// <summary>Allocation-free coordinates for the common constant-velocity case.</summary>
    public static bool TryPredictLinearPosition(ObjectMotionSnapshot state, long elapsedMs, out double x, out double y)
    {
        x = state.X;
        y = state.Y;
        if (!IsLinear(state)) return false;
        AdvanceStraight(ref x, ref y, state.SpeedKmS, state.Direction, elapsedMs);
        return true;
    }

    public static bool IsLinear(ObjectMotionSnapshot state) =>
        state.SpeedHoldAccelerationKmS2 is null && state.TurnHoldRateDegPerSec is null &&
        state.Orbit is null && state.EngineManeuver is null &&
        state.ActiveEngineCommandType != ShipEngineCommandTypes.Orbit &&
        (state.TurnStepDegrees == 0 || state.TurnStepIntervalMs <= 0);

    public ObjectMotionSnapshot Predict(ObjectMotionSnapshot state, long elapsedMs)
    {
        if (state.SpeedHoldAccelerationKmS2 is not null || state.TurnHoldRateDegPerSec is not null)
            return CurrentManeuverForecast.Sample(state, elapsedMs);
        if (state.Orbit is { } orbit)
            return OrbitalMotionMath.At(state, orbit, checked((state.OrbitSampleSimulationTimeMs ?? orbit.EpochSimulationTimeMs) + elapsedMs));
        if (elapsedMs >= 0 && CurrentManeuverForecast.ValidEngineManeuver(state))
            return CurrentManeuverForecast.Sample(state, elapsedMs);

        // Navigation cycle with locked or lockable course — use shared step math.
        if (state.ActiveEngineCommandType == ShipEngineCommandTypes.Orbit &&
            state.NavigationTargetX is { } targetX &&
            state.NavigationTargetY is { } targetY &&
            state.NavigationAngularInertiaDegPerSec > 0)
        {
            return PredictNavigation(state, elapsedMs, targetX, targetY);
        }

        // Generic turn-step prediction (until-cancel turns, step turns).
        if (state.TurnStepDegrees == 0 || state.TurnStepIntervalMs <= 0)
            return PredictStraight(state, elapsedMs, state.Direction);
        if (elapsedMs < 0)
            return PredictBackwardTurnSteps(state, elapsedMs);
        if (elapsedMs == 0)
            return state;

        long untilNextTurnMs = state.TurnStepRemainingMs;
        double x = state.X;
        double y = state.Y;
        double direction = state.Direction;

        AdvanceTurnSteps(state, elapsedMs, ref x, ref y, ref direction, ref untilNextTurnMs);
        return state with { X = x, Y = y, Direction = direction, TurnStepRemainingMs = untilNextTurnMs };
    }

    /// <summary>
    /// Samples ordinary discrete turns in one forward pass, including t=0.
    /// Navigation commands retain their own projection semantics. The caller owns
    /// the output storage; only the terminal motion snapshot is materialized.
    /// </summary>
    public static bool TryPredictTurnPositions(ObjectMotionSnapshot state, long sampleIntervalMs,
        Span<(double X, double Y)> positions, out ObjectMotionSnapshot terminalState)
    {
        terminalState = state;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sampleIntervalMs);
        if (positions.IsEmpty || state.TurnStepDegrees == 0 || state.TurnStepIntervalMs <= 0 ||
            state.TurnStepRemainingMs < 0 ||
            state.ActiveEngineCommandType == ShipEngineCommandTypes.Orbit)
            return false;

        double x = state.X, y = state.Y, direction = state.Direction;
        long untilNextTurnMs = state.TurnStepRemainingMs;
        positions[0] = (x, y);
        for (int i = 1; i < positions.Length; i++)
        {
            AdvanceTurnSteps(state, sampleIntervalMs, ref x, ref y, ref direction, ref untilNextTurnMs);
            positions[i] = (x, y);
        }
        terminalState = state with { X = x, Y = y, Direction = direction, TurnStepRemainingMs = untilNextTurnMs };
        return true;
    }

    private static void AdvanceTurnSteps(ObjectMotionSnapshot state, long remainingMs,
        ref double x, ref double y, ref double direction, ref long untilNextTurnMs)
    {
        while (remainingMs > 0)
        {
            long segmentMs = Math.Min(remainingMs, untilNextTurnMs);
            AdvanceStraight(ref x, ref y, state.SpeedKmS, direction, segmentMs);
            remainingMs -= segmentMs;
            untilNextTurnMs -= segmentMs;

            if (untilNextTurnMs == 0)
            {
                direction = NormalizeDirection(direction + state.TurnStepDegrees);
                untilNextTurnMs = state.TurnStepIntervalMs;
            }
        }

    }

    private static ObjectMotionSnapshot PredictNavigation(
        ObjectMotionSnapshot state, long elapsedMs, double targetX, double targetY)
    {
        if (elapsedMs <= 0)
            return state;

        int turnStep = Math.Abs(state.TurnStepDegrees);
        if (turnStep == 0 || state.TurnStepIntervalMs <= 0)
            return PredictStraight(state, elapsedMs, state.Direction);

        long intervalMs = state.TurnStepIntervalMs;
        long remainingMs = elapsedMs;
        long untilNextTurnMs = state.TurnStepRemainingMs;
        double x = state.X;
        double y = state.Y;
        double direction = state.Direction;
        double? lockedCourse = state.NavigationLockedCourseDegrees;
        string? navigationPhase = state.NavigationPhase;
        double? escapeCourse = state.NavigationEscapeCourseDegrees;
        double? requiredDepartureDistance = state.NavigationRequiredDepartureDistance;

        // Combined phase + step loop: fly straight segments, call Step at each
        // turn boundary (even if the remaining time is less than a full interval —
        // the Engine always runs the turn decision at the boundary).
        while (remainingMs > 0 || untilNextTurnMs == 0)
        {
            // At a turn boundary, decide the turn via shared navigation math.
            // Must happen BEFORE flying the segment, matching Engine order (P1 fix).
            if (untilNextTurnMs == 0)
            {
                var navStep = NavigationWaypointMath.StagedStep(
                    x, y, direction, state.SpeedKmS,
                    targetX, targetY,
                    turnStep,
                    state.NavigationAngularInertiaDegPerSec,
                    stepTimeMs: intervalMs,
                    phase: navigationPhase,
                    lockedCourseDegrees: lockedCourse,
                    escapeCourseDegrees: escapeCourse,
                    requiredDepartureDistance: requiredDepartureDistance);

                direction = NormalizeDirection(direction + navStep.TurnDeltaDegrees);
                lockedCourse = navStep.LockedCourseDegrees ?? lockedCourse;
                navigationPhase = navStep.NextNavigationPhase ?? navigationPhase;
                escapeCourse = navStep.EscapeCourseDegrees ?? escapeCourse;
                requiredDepartureDistance = navStep.RequiredDepartureDistance ?? requiredDepartureDistance;
                if (navStep.NextNavigationPhase == "Approach")
                {
                    lockedCourse = null;
                }
                untilNextTurnMs = intervalMs;

                if (NavigationWaypointMath.FirstEntry(x, y, x, y, targetX, targetY) != null)
                {
                    AdvanceStraight(ref x, ref y, state.SpeedKmS, direction, remainingMs);
                    return ClearNavigation(state, x, y, direction, untilNextTurnMs);
                }
            }

            long segmentMs = Math.Min(remainingMs, untilNextTurnMs);
            double segStartX = x, segStartY = y;
            AdvanceStraight(ref x, ref y, state.SpeedKmS, direction, segmentMs);
            remainingMs -= segmentMs;
            untilNextTurnMs -= segmentMs;

            // Check segment arrival after this advance (catch pass-through).
            if (NavigationWaypointMath.FirstEntry(segStartX, segStartY, x, y, targetX, targetY) != null)
            {
                // The current segment has already been integrated, including its coast after entry.
                AdvanceStraight(ref x, ref y, state.SpeedKmS, direction, remainingMs);
                return ClearNavigation(state, x, y, direction, untilNextTurnMs);
            }
        }

        return state with
        {
            X = x,
            Y = y,
            Direction = direction,
            TurnStepRemainingMs = untilNextTurnMs, // real phase — P1 fix
            NavigationLockedCourseDegrees = lockedCourse,
            NavigationPhase = navigationPhase,
            NavigationEscapeCourseDegrees = escapeCourse,
            NavigationRequiredDepartureDistance = requiredDepartureDistance,
        };
    }

    private static ObjectMotionSnapshot PredictBackwardTurnSteps(ObjectMotionSnapshot state, long elapsedMs)
    {
        long remainingMs = -elapsedMs;
        long intervalMs = state.TurnStepIntervalMs;
        long currentCycleElapsedMs = intervalMs - Math.Clamp(state.TurnStepRemainingMs, 0, intervalMs);
        double x = state.X;
        double y = state.Y;
        double direction = state.Direction;

        if (currentCycleElapsedMs > 0)
        {
            long segmentMs = Math.Min(remainingMs, currentCycleElapsedMs);
            AdvanceStraight(ref x, ref y, state.SpeedKmS, direction, -segmentMs);
            remainingMs -= segmentMs;
        }

        while (remainingMs > 0)
        {
            direction = NormalizeDirection(direction - state.TurnStepDegrees);
            long segmentMs = Math.Min(remainingMs, intervalMs);
            AdvanceStraight(ref x, ref y, state.SpeedKmS, direction, -segmentMs);
            remainingMs -= segmentMs;
        }

        return state with { X = x, Y = y, Direction = direction };
    }

    /// <summary>Return state with navigation metadata cleared after arrival.</summary>
    private static ObjectMotionSnapshot ClearNavigation(
        ObjectMotionSnapshot state, double x, double y, double direction, long turnStepRemainingMs)
    {
        return state with
        {
            X = x,
            Y = y,
            Direction = direction,
            ActiveEngineCommandType = null,
            TurnStepDegrees = 0,
            TurnStepRemainingMs = turnStepRemainingMs,
            TurnStepIntervalMs = 0,
            NavigationTargetX = null,
            NavigationTargetY = null,
            NavigationAngularInertiaDegPerSec = 0,
            NavigationLockedCourseDegrees = null,
            NavigationPhase = null,
            NavigationEscapeCourseDegrees = null,
            NavigationRequiredDepartureDistance = null,
        };
    }

    private static ObjectMotionSnapshot PredictStraight(ObjectMotionSnapshot state, long elapsedMs, double direction)
    {
        if (elapsedMs == 0 || state.SpeedKmS == 0)
            return state;
        double x = state.X;
        double y = state.Y;
        AdvanceStraight(ref x, ref y, state.SpeedKmS, direction, elapsedMs);
        return state with { X = x, Y = y };
    }

    private static void AdvanceStraight(ref double x, ref double y, double speedKmS, double direction, long elapsedMs)
    {
        double distance = speedKmS * (elapsedMs / 1000.0) * UnitsPerKmS;
        double angleRad = direction * Math.PI / 180.0;
        x += distance * Math.Sin(angleRad);
        y -= distance * Math.Cos(angleRad);
    }

    private static double NormalizeDirection(double degrees)
    {
        double normalized = degrees % 360;
        return normalized < 0 ? normalized + 360 : normalized;
    }
}
