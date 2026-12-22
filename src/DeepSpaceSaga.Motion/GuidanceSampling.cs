using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

// A caller can stop anywhere inside a physics sample. Re-evaluate just that
// unfinished sample from its original observations, never a nested flight order.
internal static class GuidanceSampling
{
    internal static bool Continuous(FlightRequest request) =>
        request.Mode is FlightModes.Follow or FlightModes.KeepDistance or FlightModes.OrbitObject;

    // An extra snapshot inside a control interval is an observation only.
    // Replaying the last fraction from the saved start preserves the cadence
    // of the controller and the previous distance-band hysteresis.
    internal static FlightStep Track(FlightFrame frame, Func<FlightFrame, FlightStep> step)
    {
        if (frame.State.Slice is not { } slice) return step(frame);
        frame = frame with { State = frame.State with { Slice = null } };
        if (Resume(frame, slice, null) is not { } origin) return step(frame);
        var result = step(origin);
        return result with
        {
            UsedMs = Math.Max(0, result.UsedMs - slice.ElapsedMs),
            DistanceKm = Math.Max(0, result.DistanceKm - slice.DistanceKm)
        };
    }

    internal static GuidanceSlice? Tail(FlightFrame frame, long elapsed, long dt, long interval,
        ObjectMotionSnapshot ship, ObjectMotionSnapshot target, ObjectMotionSnapshot end, double distance, bool correcting)
    {
        if (dt >= interval) return null;
        return Capture(frame with
        {
            MotionTimeMs = frame.MotionTimeMs + elapsed, DeltaMs = dt, Ship = ship, Target = target,
            State = frame.State with { Correcting = correcting }
        }, end, distance, null);
    }

    private static GuidancePose Pose(ObjectMotionSnapshot s) => new(s.X, s.Y, s.SpeedKmS, s.Direction);

    private static ObjectMotionSnapshot Restore(ObjectMotionSnapshot s, GuidancePose p) =>
        s with { X = p.X, Y = p.Y, SpeedKmS = p.Speed, Direction = p.Heading };

    internal static ObjectMotionSnapshot PartialPose(ObjectMotionSnapshot before, ObjectMotionSnapshot ship,
        FlightState order, double distance, double travelled, long dt, long interval)
    {
        // The turn uses the entire sample's mean speed. Scale the partial
        // displacement to the distance actually travelled under thrust.
        if (distance > 0)
        {
            double scale = travelled / distance;
            ship = ship with { X = before.X + (ship.X - before.X) * scale, Y = before.Y + (ship.Y - before.Y) * scale };
        }
        // A new three-arc solution can reverse inside every 50 ms sample.
        // Interpolate the committed heading change, keeping the curve's
        // position and terminal pose. Never smooth through contact.
        var curve = order.PassRoute ?? order.CoastCourse?.Curve;
        if (curve is { Type: "LRL" or "RLR" } && curve.DurationMs > interval &&
            curve.First * 100 < interval * curve.SpeedKmS && curve.X == before.X && curve.Y == before.Y)
        {
            double end = ApproachLineCaptureMath.PredictPose(curve, interval).Direction;
            double turn = ArrivalPlan.Delta(before.Direction, end);
            ship = ship with { Direction = (before.Direction + turn * dt / interval + 360) % 360 };
        }
        return ship;
    }

    internal static GuidanceSlice Capture(FlightFrame f, ObjectMotionSnapshot end, double distance, double? preset)
    {
        var state = f.State;
        var prior = PilotNavigation.IsDynamicMeeting(state.Request) ? state.CoastCourse : null;
        return new(f.MotionTimeMs, f.DeltaMs, distance, Pose(f.Ship), Pose(end),
            f.Target == null ? null : Pose(f.Target), preset, state.RemainingMs, state.LeaderHeading,
            state.TurnLock, prior == null || prior.Rate == 0 ? null : new(Math.Sign(prior.Rate), prior.Curve?.Type, 1),
            f.AccelerationKmS2, f.BrakeKmS2, f.MaxSpeedKmS, f.TurnDegS, state.Correcting);
    }

    internal static FlightFrame? Resume(FlightFrame f, GuidanceSlice slice, double? preset)
    {
        long ms = slice.ElapsedMs;
        bool matching = slice.PresetMps == null && PilotNavigation.IsDynamicMeeting(f.State.Request);
        int period = slice.PresetMps != null || f.State.Request.Mode == FlightModes.OrbitObject ? 50 : 100;
        if (ms <= 0 || ms >= period - slice.StartMs % period || f.MotionTimeMs - ms != slice.StartMs ||
            matching && f.State.Phase != "Matching" || preset != slice.PresetMps ||
            Pose(f.Ship) != slice.End || (f.Target == null) != (slice.Target == null) ||
            f.AccelerationKmS2 != slice.Acceleration || f.BrakeKmS2 != slice.Brake ||
            f.MaxSpeedKmS != slice.MaxSpeed || f.TurnDegS != slice.TurnRate) return null;

        var targetAtStart = slice.Target is { } saved ? Restore(f.Target!, saved) : null;
        if (targetAtStart?.Orbit is { } orbit)
        {
            long now = targetAtStart.OrbitSampleSimulationTimeMs ?? orbit.EpochSimulationTimeMs;
            if (now < ms) return null;
            targetAtStart = targetAtStart with { OrbitSampleSimulationTimeMs = now - ms };
        }
        var origin = f with
        {
            Ship = Restore(f.Ship, slice.Ship),
            Target = targetAtStart,
            MotionTimeMs = slice.StartMs, DeltaMs = ms + f.DeltaMs,
            State = f.State with
            {
                Correcting = slice.WasCorrecting,
                RemainingMs = slice.RemainingMs, LeaderHeading = slice.Bearing, TurnLock = slice.TurnLock,
                HorizonMs = f.State.HorizonMs + (slice.PresetMps == null &&
                    (f.State.Request is { Mode: FlightModes.Intercept, InterceptKind: "Match" } or
                        { Mode: FlightModes.Route, FinalMode: FlightFinal.Near }) ? ms : 0),
                EscapeRemainingMs = f.State.EscapeRemainingMs + (f.State.Request.Mode == FlightModes.Escape ? ms : 0),
                CoastCourse = null, PassRoute = null, MeetingMs = null, MeetingX = null, MeetingY = null
            }
        };
        if (f.Target is { } target)
        {
            var expected = MeetingPlan.TargetAt(origin, ms);
            if (Math.Abs(expected.SpeedKmS - target.SpeedKmS) > 1e-8 ||
                Math.Abs(ArrivalPlan.Delta(expected.Direction, target.Direction)) > 1e-6 ||
                ArrivalPlan.Range(target, expected.X, expected.Y) > 1e-6) return null;
        }
        return origin;
    }
}
