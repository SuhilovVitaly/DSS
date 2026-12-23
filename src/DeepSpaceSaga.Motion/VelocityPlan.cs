using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class VelocityPlan
{
    public static double Relative(ObjectMotionSnapshot a, ObjectMotionSnapshot b)
    {
        double difference = a.SpeedKmS - b.SpeedKmS;
        double half = Math.Sin((a.Direction - b.Direction) * Math.PI / 360);
        return Math.Sqrt(difference * difference + 4 * a.SpeedKmS * b.SpeedKmS * half * half);
    }

    public static bool Compatible(ObjectMotionSnapshot a, ObjectMotionSnapshot b) =>
        b.Orbit != null ? Math.Abs(a.SpeedKmS - b.SpeedKmS) <= 1e-6 && Relative(a, b) <= 1e-6 :
            CompatibleLinear(a.SpeedKmS, a.Direction, b);

    internal static bool CompatibleLinear(double speed, double direction, ObjectMotionSnapshot target) =>
        Math.Abs(speed - target.SpeedKmS) <= 1e-6 && Math.Abs(ArrivalPlan.Delta(direction, target.Direction)) <= 1e-6;

    public static FlightStep Step(FlightFrame frame)
    {
        var ship = frame.Ship;
        var state = frame.State;
        long elapsed = 0;
        double path = 0;
        var predictor = new LinearMotionPredictor();
        ObjectMotionSnapshot? At(long time) => frame.Target is not { } t ? null : t.Orbit is { } orbit ?
            OrbitalMotionMath.At(t, orbit, frame.MotionTimeMs + time) : predictor.Predict(t, time);
        FlightStep End(string? reason)
        {
            var spare = frame.DeltaMs - elapsed;
            double residual = At(elapsed) is { } target ? Relative(ship, target) : 0;
            return new(HoldMotion.Sample(ship, spare), state with
            {
                Status = reason == null ? FlightStatus.Completed : FlightStatus.Failed,
                Reason = reason,
                Phase = reason == null ? "Completed" : "Failed",
                Axes = FlightAxes.None,
                RelativeKmS = residual
            },
                path + spare * ship.SpeedKmS / 1000, elapsed);
        }
        while (true)
        {
            if (At(elapsed) is not { } target) return End("target_lost");
            if (target.SpeedKmS > frame.MaxSpeedKmS) return End("target_fast");
            if (Compatible(ship, target)) return End(null);
            if (elapsed == frame.DeltaMs)
                return new(ship, state with { RelativeKmS = Relative(ship, target), Phase = "Matching" }, path, elapsed);
            long dt = Math.Min(100 - (frame.MotionTimeMs + elapsed) % 100, frame.DeltaMs - elapsed);
            var next = At(elapsed + dt)!;
            if (next.SpeedKmS > frame.MaxSpeedKmS) return End("target_fast");
            double delta = ArrivalPlan.Delta(ship.Direction, next.Direction);
            var speed = SpeedPlan.Create(ship.SpeedKmS, next.SpeedKmS * 1000, frame.MaxSpeedKmS,
                frame.AccelerationKmS2, frame.BrakeKmS2);
            if (state.Request.Mode == FlightModes.MatchVelocity && LinearMotionPredictor.IsLinear(target))
            {
                // Both axes run concurrently. Stop at the first millisecond
                // when the slower axis is in tolerance, then coast the tail.
                double angleMs = Math.Max(0, Math.Abs(delta) - 1e-6) * 1000 / frame.TurnDegS;
                double speedMs = speed.Acceleration == 0 ? 0 :
                    speed.DurationMs - .001 / Math.Abs(speed.Acceleration);
                dt = Math.Min(dt, Math.Max(1, (long)Math.Ceiling(Math.Max(angleMs, speedMs))));
                // Turn at full authority up to the last millisecond, even
                // when the throttle needs several more seconds.
                long turn = (long)Math.Ceiling(Math.Abs(delta) * 1000 / frame.TurnDegS);
                if (turn > 1) dt = Math.Min(dt, turn - 1);
                else if (turn == 1) dt = 1;
            }
            double rate = Math.Clamp(delta * 1000 / dt, -frame.TurnDegS, frame.TurnDegS);
            var step = speed.Sample(ship with { TurnHoldRateDegPerSec = rate }, dt);
            path += step.PathKm;
            ship = step.Ship with { TurnHoldRateDegPerSec = null };
            elapsed += dt;
        }
    }
}
