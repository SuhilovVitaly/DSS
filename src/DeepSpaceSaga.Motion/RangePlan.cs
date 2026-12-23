using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class RangePlan
{
    public static double Tolerance(double km) => Math.Max(.1, km * .05);
    public static bool Correct(double km, double error, bool active) => Math.Abs(error) > Tolerance(km) * (active ? .5 : 1);

    internal static FlightStep Lost(FlightFrame f, string reason) =>
        new(HoldMotion.Sample(f.Ship, f.DeltaMs), f.State with
        {
            Phase = "Failed",
            Reason = reason,
            Status = reason == "target_lost" ? FlightStatus.Cancelled : FlightStatus.Failed,
            Correcting = false,
            Axes = FlightAxes.None
        }, f.Ship.SpeedKmS * f.DeltaMs / 1000, f.DeltaMs);

    // Translate with the centre. Add only the radial correction needed to remove the error.
    internal static (ObjectMotionSnapshot Ship, double PathKm) Track(FlightFrame f, double dx, double dy, long dt, long? interval = null)
    {
        var t = f.Target!;
        double a = t.Direction * Math.PI / 180;
        var command = TrackingCommand(f.Ship.Direction, t.SpeedKmS * Math.Sin(a), -t.SpeedKmS * Math.Cos(a),
            dx, dy, Math.Min(f.AccelerationKmS2, f.BrakeKmS2));
        return MeetingPlan.Steer(f, command.Heading, command.Speed, dt, interval);
    }

    internal static (double Heading, double Speed) TrackingCommand(double direction, double vx, double vy,
        double dx, double dy, double acceleration)
    {
        double d = Math.Sqrt(dx * dx + dy * dy);
        double gain = d < 1e-10 ? 0 : Math.Min(.6, Math.Sqrt(acceleration / d));
        double x = vx + dx * gain, y = vy + dy * gain;
        double speed = Math.Sqrt(x * x + y * y);
        double heading = speed < 1e-9 ? direction : ArrivalPlan.Bearing(x, y);
        double angle = Math.Abs(ArrivalPlan.Delta(direction, heading));
        if (angle > 60) speed = 0;
        return (heading, speed);
    }

    public static FlightStep Step(FlightFrame f) => GuidanceSampling.Track(f, Integrate);

    private static FlightStep Integrate(FlightFrame f)
    {
        GuidanceSlice? slice = null;
        if (f.Target == null) return Lost(f, "target_lost");
        var ship = f.Ship;
        double wanted = f.State.Request.DistanceKm!.Value, path = 0;
        bool on = f.State.Correcting;
        long elapsed = 0;
        while (true)
        {
            var t = MeetingPlan.TargetAt(f, elapsed);
            double range = ArrivalPlan.Range(ship, t.X, t.Y);
            double error = range - wanted;
            on = Correct(wanted, error, on);
            // Passing through the band is not station keeping. Require the
            // relative drift over the next second to stay inside the band.
            bool holding = !on;
            if (holding && f.State.Request.PilotSpeed)
            {
                var nextShip = HoldMotion.Sample(ship, 1000);
                var nextTarget = MeetingPlan.TargetAt(f, elapsed + 1000);
                holding = Math.Abs(ArrivalPlan.Range(nextShip, nextTarget.X, nextTarget.Y) - wanted) <= Tolerance(wanted);
            }
            var state = f.State with { Slice = slice, Phase = holding ? "Holding" : "Correcting", Correcting = on,
                ErrorKm = error, RelativeKmS = VelocityPlan.Relative(ship, t) };
            if (t.Orbit == null && t.SpeedKmS > (f.State.SpeedLimitKmS ?? f.MaxSpeedKmS))
                return Lost(f with { State = state }, "target_fast");
            if (elapsed == f.DeltaMs) return new(ship, state, path, elapsed);
            long interval = 100 - (f.MotionTimeMs + elapsed) % 100;
            long dt = Math.Min(interval, f.DeltaMs - elapsed);
            double bearing = (range < 1e-9 ? ship.Direction + 180 : ArrivalPlan.Bearing(t.X - ship.X, t.Y - ship.Y)) * Math.PI / 180;
            var next = Track(f with { Ship = ship, Target = t }, on ? error * Math.Sin(bearing) : 0, on ? -error * Math.Cos(bearing) : 0, dt, interval);
            slice = GuidanceSampling.Tail(f, elapsed, dt, interval, ship, t, next.Ship, next.PathKm, on);
            path += next.PathKm; ship = next.Ship; elapsed += dt;
        }
    }
}
