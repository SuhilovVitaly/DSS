using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Stop at the first synchronized sample inside the port. Only Engine may request a permit.</summary>
public static class DockPlan
{
    public static FlightStep Step(FlightFrame f)
    {
        if (f.Target == null) return RangePlan.Lost(f, "target_lost");
        var state = f.State;
        var ship = f.Ship;
        double cap = state.SpeedLimitKmS ?? f.MaxSpeedKmS, path = 0;
        long elapsed = 0;
        ObjectMotionSnapshot Target(long ms) => f.Target.Orbit is { } orbit ?
            OrbitalMotionMath.At(f.Target, orbit, f.MotionTimeMs + ms) : MeetingPlan.TargetAt(f, ms);
        while (true)
        {
            var t = Target(elapsed);
            double distance = ArrivalPlan.Range(ship, t.X, t.Y);
            // FirstEntry measures world units (10 per km). Do not switch back to
            // acceleration on a rounding residual at the very same boundary.
            bool inside = distance <= state.DockRangeKm + CoastIntercept.EntryTolerance / 10;
            bool ready = inside && VelocityPlan.Compatible(ship, t);
            state = state with
            {
                Phase = ready ? "PortReady" : inside ? "Matching" : "PortApproach",
                ErrorKm = distance,
                RelativeKmS = VelocityPlan.Relative(ship, t),
                X = inside ? null : state.X,
                Y = inside ? null : state.Y
            };
            if (ready || elapsed == f.DeltaMs) return new(ship, state, path, elapsed);
            if (t.SpeedKmS > cap) return RangePlan.Lost(f with { State = state }, "target_fast");
            long interval = 100 - (f.MotionTimeMs + elapsed) % 100;
            long dt = Math.Min(f.DeltaMs - elapsed, interval);
            FlightStep next;
            if (inside)
            {
                next = VelocityPlan.Step(f with { State = state, Ship = ship, Target = t, MotionTimeMs = f.MotionTimeMs + elapsed, DeltaMs = dt, MaxSpeedKmS = cap });
            }
            else
            {
                // Freeze the lead point through acceleration and braking. Reacquire after a miss.
                if (state.X == null || state.Y == null)
                {
                    long lead = (long)Math.Min(86400000d, distance / cap * 1000);
                    var port = Target(elapsed + lead);
                    state = state with { X = port.X, Y = port.Y };
                }
                double closing = Math.Max(ship.SpeedKmS, cap) + 2 * t.SpeedKmS;
                dt = Math.Min(f.DeltaMs - elapsed, Math.Max(dt, (long)Math.Min(60000, (distance - state.DockRangeKm) * 1000 / closing)));
                next = ArrivalPlan.Step(f with { State = state, Ship = ship, Target = t, MotionTimeMs = f.MotionTimeMs + elapsed, DeltaMs = dt });
                if (next.State.Status == FlightStatus.Completed) state = state with { X = null, Y = null };
            }
            // An observation between controller samples must not trigger an
            // early change of mode or a permit before the verified sample.
            if (state.Request.PilotSpeed && dt < interval)
            {
                var slice = GuidanceSampling.Tail(f, elapsed, dt, interval, ship, t, next.Ship, next.DistanceKm, state.Correcting);
                return new(next.Ship, state with { Slice = slice }, path + next.DistanceKm, elapsed + dt);
            }
            ship = next.Ship;
            path += next.DistanceKm;
            elapsed += dt;
        }
    }
}
