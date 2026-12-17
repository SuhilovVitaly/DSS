using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class RoutePlan
{
    public static FlightState Select(FlightState state, int index)
    {
        var p = state.Request.Points[index];
        return state with { Index = index, X = p.X, Y = p.Y, TargetId = p.ObjectId, Phase = "Leg", Axes = FlightAxes.Both };
    }

    public static FlightStep Step(FlightFrame f)
    {
        var order = f.State;
        var request = order.Request;
        if (!request.HasValidRoute() || order.Index < 0 || order.Index >= request.Points.Length) return RangePlan.Lost(f, "flight_route");
        if (request.Points[^1].IsObject && f.Target == null) return RangePlan.Lost(f, "target_lost");
        var pose = f.Ship;
        long elapsed = 0;
        double path = 0, cap = order.SpeedLimitKmS ?? f.MaxSpeedKmS;
        while (true)
        {
            bool last = order.Index == request.Points.Length - 1;
            var leg = f with { State = order, Ship = pose, MotionTimeMs = f.MotionTimeMs + elapsed, DeltaMs = f.DeltaMs - elapsed };
            if (last && request.FinalMode != FlightFinal.Pass)
            {
                if (f.Target != null) leg = leg with { Target = MeetingPlan.TargetAt(f, elapsed) };
                if (request.FinalMode is FlightFinal.Follow or FlightFinal.Dock)
                {
                    var transition = request with
                    {
                        Mode = request.FinalMode == FlightFinal.Dock ? FlightModes.AutoDock : FlightModes.Follow,
                        Points = default,
                        FinalMode = null
                    };
                    leg = leg with { State = order with { Index = 0, Request = transition, Phase = "Start" } };
                }
                var end = request.FinalMode switch
                {
                    FlightFinal.Near => RendezvousPlan.Step(leg),
                    FlightFinal.Follow => FormationPlan.Step(leg),
                    FlightFinal.Dock => DockPlan.Step(leg),
                    _ => ArrivalPlan.Step(leg)
                };
                return end with { DistanceKm = path + end.DistanceKm, UsedMs = elapsed + end.UsedMs };
            }
            var p = request.Points[order.Index];
            double x = p.X!.Value, y = p.Y!.Value;
            double distance = ArrivalPlan.Range(pose, x, y);
            bool entered = distance <= .1;
            if (!entered)
            {
                if (elapsed == f.DeltaMs) return new(pose, order with { ErrorKm = distance, Phase = "Leg" }, path, elapsed);
                double angle = ArrivalPlan.Bearing(x - pose.X, y - pose.Y);
                double error = Math.Abs(ArrivalPlan.Delta(pose.Direction, angle));
                double speed = CruiseLimit.FixedPass(request) ? pose.SpeedKmS : error > 20 ? 0 : Math.Min(cap, Math.Sqrt(2 * f.BrakeKmS2 * distance) + .1);
                if (error < 1e-7) speed = CruiseLimit.FixedPass(request) ? pose.SpeedKmS : cap;
                long dt = Math.Min(leg.DeltaMs, 100 - leg.MotionTimeMs % 100);
                if (error < 1e-7 && distance > .2)
                    dt = Math.Min(leg.DeltaMs, Math.Max(dt, (long)Math.Min(600000, (distance - .1) * 1000 / Math.Max(pose.SpeedKmS, cap))));
                var step = MeetingPlan.Steer(leg, angle, speed, dt);
                if (NavigationWaypointMath.FirstEntry(pose.X, pose.Y, step.Ship.X, step.Ship.Y, x, y) is double fraction)
                {
                    // First consumed millisecond, using the same acceleration and rate as the full step.
                    long lo = 0, hi = dt;
                    double rate = Math.Clamp(ArrivalPlan.Delta(pose.Direction, angle) * 1000 / dt, -f.TurnDegS, f.TurnDegS);
                    var plan = SpeedPlan.Create(pose.SpeedKmS, speed * 1000, f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);
                    while (hi - lo > 1)
                    {
                        long middle = (lo + hi) / 2;
                        if (plan.Sample(pose, middle).PathKm >= step.PathKm * fraction) hi = middle; else lo = middle;
                    }
                    var hit = plan.Sample(pose with { TurnHoldRateDegPerSec = rate }, hi);
                    step = (hit.Ship with { TurnHoldRateDegPerSec = null }, hit.PathKm); dt = hi; entered = true;
                }
                pose = step.Ship; path += step.PathKm; elapsed += dt;
            }
            if (!entered) continue;
            if (last)
            {
                long spare = f.DeltaMs - elapsed;
                return new(HoldMotion.Sample(pose, spare), order with { Status = FlightStatus.Completed, Phase = "Completed", Axes = FlightAxes.None },
                    path + pose.SpeedKmS * spare / 1000, elapsed);
            }
            order = Select(order, order.Index + 1);
        }
    }
}
