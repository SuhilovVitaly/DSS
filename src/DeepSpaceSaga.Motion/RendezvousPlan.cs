using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>One-shot entry into a zone or a band with matched velocity.</summary>
public static class RendezvousPlan
{
    public static FlightStep Step(FlightFrame f) => GuidanceSampling.Track(f, Integrate);

    private static FlightStep Integrate(FlightFrame f)
    {
        var request = f.State.Request;
        var coordinate = f.State.TargetId == null;
        if (!coordinate && f.Target == null) return RangePlan.Lost(f, "target_lost");
        var target = coordinate ? new ObjectMotionSnapshot("point", f.State.X!.Value, f.State.Y!.Value, 0, 0) : f.Target!;
        f = f with { Target = target };
        double km = request.DistanceKm ?? 0, cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        bool zone = request.RadiusSource == "Objective";
        double margin = RangePlan.Tolerance(km);
        double outer = zone ? km : km + margin;
        double inner = zone ? 0 : Math.Max(0, km - margin);
        if (!coordinate && target.SpeedKmS > cap && target.Orbit == null) return RangePlan.Lost(f, "unreachable");
        long elapsed = 0, budget = coordinate ? long.MaxValue : f.State.HorizonMs;
        var ship = f.Ship;
        double path = 0;
        GuidanceSlice? slice = null;
        // Finish the same 100 ms control interval after a publication, including
        // legacy matching orders and a route's final live-object range leg.
        bool sampled = !coordinate && (request.Mode == FlightModes.Intercept ||
            request is { Mode: FlightModes.Route, FinalMode: FlightFinal.Near });
        while (true)
        {
            var t = MeetingPlan.TargetAt(f, elapsed);
            double range = ArrivalPlan.Range(ship, t.X, t.Y);
            bool inside = range >= inner && range <= outer;
            double relative = VelocityPlan.Relative(ship, t);
            bool matched = coordinate ? ship.SpeedKmS == 0 : VelocityPlan.Compatible(ship, t);
            bool done = inside && matched && slice == null;
            bool late = !done && (elapsed >= budget || (range - outer) > (Math.Max(ship.SpeedKmS, cap) + 2 * t.SpeedKmS) * (budget - elapsed) / 1000);
            if (done || late || elapsed == f.DeltaMs)
            {
                long spare = f.DeltaMs - elapsed;
                return new(HoldMotion.Sample(ship, spare), f.State with
                {
                    Status = done ? FlightStatus.Completed : late ? FlightStatus.Failed : FlightStatus.Running,
                    Reason = late ? "horizon" : null,
                    Phase = done ? "Completed" : late ? "Failed" : inside ? "Matching" : "Closing",
                    Axes = done || late ? FlightAxes.None : FlightAxes.Both,
                    ErrorKm = range - km,
                    RelativeKmS = relative,
                    HorizonMs = coordinate ? f.State.HorizonMs : budget - elapsed,
                    Slice = late ? null : slice
                },
                    path + spare * ship.SpeedKmS / 1000, elapsed);
            }
            long dt = Math.Min(Math.Min(budget, f.DeltaMs) - elapsed, 100 - (f.MotionTimeMs + elapsed) % 100);
            var current = f with { Ship = ship, Target = t, DeltaMs = dt, MotionTimeMs = f.MotionTimeMs + elapsed };
            double before = path;
            if (inside)
            {
                if (coordinate) current = current with { Target = t with { Direction = ship.Direction } };
                var sync = VelocityPlan.Step(current with { MaxSpeedKmS = cap });
                ship = sync.Ship; path += sync.DistanceKm;
            }
            else
            {
                double a = (range < 1e-10 ? ship.Direction + 180 : ArrivalPlan.Bearing(t.X - ship.X, t.Y - ship.Y)) * Math.PI / 180;
                double d = range - (zone ? km * .95 : km);
                if (t.SpeedKmS == 0)
                {
                    var point = f.State with { X = ship.X + 10 * d * Math.Sin(a), Y = ship.Y - 10 * d * Math.Cos(a) };
                    var leg = ArrivalPlan.Step(current with { State = point });
                    ship = leg.Ship; path += leg.DistanceKm;
                }
                else
                {
                    var leg = RangePlan.Track(current, d * Math.Sin(a), -d * Math.Cos(a), dt);
                    ship = leg.Ship; path += leg.PathKm;
                }
            }
            if (sampled && dt < 100 - current.MotionTimeMs % 100 && elapsed + dt < budget)
                slice = GuidanceSampling.Capture(current, ship, path - before, null);
            elapsed += dt;
        }
    }
}
