using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class FormationPlan
{
    public static FlightPoint Astern(ObjectMotionSnapshot target, double heading, double km)
    {
        double a = heading * Math.PI / 180;
        return new(target.X - 10 * km * Math.Sin(a), target.Y + 10 * km * Math.Cos(a));
    }

    public static FlightStep Step(FlightFrame f) => GuidanceSampling.Track(f, Integrate);

    private static FlightStep Integrate(FlightFrame f)
    {
        GuidanceSlice? slice = null;
        if (f.Target == null) return RangePlan.Lost(f, "target_lost");
        double km = f.State.Request.DistanceKm!.Value, path = 0;
        double? last = f.State.LeaderHeading;
        var ship = f.Ship;
        long elapsed = 0;
        while (true)
        {
            var t = MeetingPlan.TargetAt(f, elapsed);
            if (t.SpeedKmS > 0) last = t.Direction;
            if (last == null) return RangePlan.Lost(f, "no_heading");
            var point = Astern(t, last.Value, km);
            double x = point.X!.Value, y = point.Y!.Value, error = ArrivalPlan.Range(ship, x, y);
            bool correcting = error > RangePlan.Tolerance(km);
            if (!correcting && f.State.Request.PilotSpeed)
            {
                var leader = MeetingPlan.TargetAt(f, elapsed + 1000);
                var astern = Astern(leader, leader.SpeedKmS > 0 ? leader.Direction : last.Value, km);
                correcting = ArrivalPlan.Range(HoldMotion.Sample(ship, 1000), astern.X!.Value, astern.Y!.Value) >
                    RangePlan.Tolerance(km);
            }
            var s = f.State with
            {
                Slice = slice, LeaderHeading = last,
                Correcting = correcting,
                Phase = correcting ? "Joining" : "Holding",
                ErrorKm = error,
                RelativeKmS = VelocityPlan.Relative(ship, t)
            };
            if (t.SpeedKmS > (s.SpeedLimitKmS ?? f.MaxSpeedKmS) && t.Orbit == null) return RangePlan.Lost(f with { State = s }, "target_fast");
            if (elapsed == f.DeltaMs) return new(ship, s, path, elapsed);
            long interval = 100 - (f.MotionTimeMs + elapsed) % 100;
            long dt = Math.Min(interval, f.DeltaMs - elapsed);
            var step = RangePlan.Track(f with { Ship = ship, Target = t }, (x - ship.X) / 10, (y - ship.Y) / 10, dt, interval);
            slice = GuidanceSampling.Tail(f, elapsed, dt, interval, ship, t, step.Ship, step.PathKm, f.State.Correcting);
            ship = step.Ship; path += step.PathKm; elapsed += dt;
        }
    }
}
