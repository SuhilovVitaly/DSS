using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Stop at a frozen coordinate. A missed approach brakes before turning back.</summary>
public static class ArrivalPlan
{
    public static double Range(ObjectMotionSnapshot ship, double x, double y) =>
        Math.Sqrt((x - ship.X) * (x - ship.X) + (y - ship.Y) * (y - ship.Y)) / 10;

    // In this range subtracting the whole turns is exact. Keep the signed
    // remainder for negative angles and arbitrary accumulated rotations.
    internal static double Remainder360(double angle) => angle is >= 0 and < 1080
        ? angle < 360 ? angle : angle < 720 ? angle - 360 : angle - 720
        : angle % 360;

    public static double Bearing(double dx, double dy) => Remainder360(Math.Atan2(dx, -dy) * 180 / Math.PI + 360);
    public static double Delta(double heading, double target) => Remainder360(target - heading + 540) - 180;

    public static bool GoAround(FlightFrame f) =>
        f.Ship.SpeedKmS * f.Ship.SpeedKmS / (2 * f.BrakeKmS2) > Range(f.Ship, f.State.X!.Value, f.State.Y!.Value) + 1e-9;

    public static FlightStep Step(FlightFrame f)
    {
        var s = f.Ship;
        double x = f.State.X!.Value, y = f.State.Y!.Value, remaining = f.DeltaMs, travelled = 0;
        double a = f.AccelerationKmS2, b = f.BrakeKmS2, cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        string phase = "Start";
        FlightStep Result(bool done) => new(s, f.State with
        {
            Status = done ? FlightStatus.Completed : FlightStatus.Running,
            Phase = done ? "Completed" : phase,
            Axes = done ? FlightAxes.None : FlightAxes.Both,
            ErrorKm = Range(s, x, y)
        }, travelled, (long)Math.Ceiling(f.DeltaMs - remaining));

        // Each iteration consumes one entire physical phase, or all remaining time.
        for (int k = 0; k < 12; k++)
        {
            double range = Range(s, x, y);
            if (s.SpeedKmS == 0 && range <= NavigationWaypointMath.ArrivalEpsilon / 10) return Result(true);
            double target = Bearing(x - s.X, y - s.Y);
            double angle = Delta(s.Direction, target);
            double stopping = s.SpeedKmS * s.SpeedKmS / (2 * b);
            bool missed = stopping > range + 1e-9;
            if (s.SpeedKmS == 0 && Math.Abs(angle) > 1e-7)
            {
                phase = "Turn";
                double turnTime = Math.Abs(angle) * 1000 / f.TurnDegS;
                double ms = Math.Min(remaining, turnTime);
                s = s with { Direction = (s.Direction + angle * ms / turnTime + 360) % 360 };
                remaining -= ms;
                if (ms < turnTime) return Result(false);
                continue;
            }

            double speed;
            if (missed || Math.Abs(angle) > 1e-7 || range <= stopping + 1e-9)
            {
                phase = missed || Math.Abs(angle) > 1e-7 ? "GoAround" : "Brake";
                speed = 0;
            }
            else
            {
                double peak = Math.Sqrt((2 * a * b * range + b * s.SpeedKmS * s.SpeedKmS) / (a + b));
                speed = Math.Min(peak, cap);
                if (Math.Abs(speed - s.SpeedKmS) < 1e-10)
                {
                    phase = "Cruise";
                    double duration = 1000 * (range - stopping) / s.SpeedKmS;
                    double ms = Math.Min(remaining, duration);
                    s = HoldMotion.Sample(s, ms);
                    remaining -= ms;
                    travelled += s.SpeedKmS * ms / 1000;
                    if (ms < duration) return Result(false);
                    continue;
                }
                phase = speed > s.SpeedKmS ? "Accelerate" : "Brake";
            }

            var plan = SpeedPlan.Create(s.SpeedKmS, speed * 1000, f.MaxSpeedKmS, a, b);
            double elapsed = Math.Min(remaining, plan.DurationMs);
            var leg = plan.Sample(s, elapsed);
            travelled += leg.PathKm;
            s = leg.Ship;
            remaining -= elapsed;
            if (elapsed < plan.DurationMs) return Result(false);
        }
        return Result(false);
    }
}
