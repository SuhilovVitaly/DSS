using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class OrbitPlan
{
    public static FlightStep Step(FlightFrame f) => GuidanceSampling.Track(f, Integrate);

    private static FlightStep Integrate(FlightFrame f)
    {
        GuidanceSlice? slice = null;
        bool pilot = f.State.Request.PilotSpeed;
        var limit = pilot ? new OrbitSpeedLimit.Solution(f.Ship.SpeedKmS, 0, null) : OrbitSpeedLimit.Solve(f);
        if (limit.Reason != null) return RangePlan.Lost(f, limit.Reason);
        double r = f.State.Request.DistanceKm!.Value, sign = f.State.Request.Clockwise == true ? 1 : -1;
        double path = 0;
        var ship = f.Ship;
        long elapsed = 0;
        while (true)
        {
            var t = MeetingPlan.TargetAt(f, elapsed);
            double distance = ArrivalPlan.Range(ship, t.X, t.Y), error = distance - r;
            double relative = VelocityPlan.Relative(ship, t);
            double v = limit.SpeedKmS;
            bool brake = !pilot && relative > v + 1e-5;
            bool entering = Math.Abs(error) > RangePlan.Tolerance(r);

            long interval = 50 - (f.MotionTimeMs + elapsed) % 50;
            long dt = Math.Min(interval, f.DeltaMs - elapsed);
            double radial = distance < 1e-9 ? ship.Direction : ArrivalPlan.Bearing(ship.X - t.X, ship.Y - t.Y);
            // Aim across the radial error. Leave turn authority during acquisition and
            // advance the tangent by one physical step to avoid cutting a steady circle.
            double slip = Math.Atan2(2 * error, r);
            double speed = v / (1 + 3 * Math.Abs(slip));
            double lead = interval * .001 * speed * Math.Cos(slip) / Math.Max(.2 * r, distance);
            double angle = radial * Math.PI / 180 + sign * (Math.PI / 2 + slip + lead);
            double a = t.Direction * Math.PI / 180;
            if (pilot)
            {
                // Choose the relative tangential velocity whose sum with the
                // centre's velocity has exactly the pilot's absolute speed.
                double along = t.SpeedKmS * Math.Cos(a - angle);
                speed = Math.Sqrt(Math.Max(0, v * v - t.SpeedKmS * t.SpeedKmS + along * along)) - along;
            }
            double x = t.SpeedKmS * Math.Sin(a) + speed * Math.Sin(angle);
            double y = -t.SpeedKmS * Math.Cos(a) - speed * Math.Cos(angle);
            double heading = ArrivalPlan.Bearing(x, y);
            double misalignment = Math.Abs(ArrivalPlan.Delta(ship.Direction, heading));
            // A radial crossing only counts once the ship can track the
            // requested tangent and sense of rotation within a control tick.
            entering |= pilot && misalignment > f.TurnDegS * .05 + 1e-6;
            if (elapsed == f.DeltaMs) return new(ship, f.State with
            {
                Slice = slice, Phase = brake ? "OrbitBrake" : entering ? "OrbitEntry" : "Circling",
                Correcting = entering,
                ErrorKm = error,
                RelativeKmS = relative,
                Slowed = brake
            }, path, elapsed);
            double desired = Math.Sqrt(x * x + y * y);
            if (misalignment > 15) desired *= Math.Clamp((55 - misalignment) / 40, 0, 1);
            var next = MeetingPlan.Steer(f with { Ship = ship }, heading, desired, dt, interval);
            slice = GuidanceSampling.Tail(f, elapsed, dt, interval, ship, t, next.Ship, next.PathKm, f.State.Correcting);
            ship = next.Ship;
            path += next.PathKm;
            elapsed += dt;
        }
    }
}
