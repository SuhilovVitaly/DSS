using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class BearingPlan
{
    public static double? Angle(double degrees) =>
        degrees is >= 0 and <= 360 ? degrees % 360 : null;

    public static double? Toward(ObjectMotionSnapshot ship, double x, double y) =>
        x == ship.X && y == ship.Y ? null : ArrivalPlan.Bearing(x - ship.X, y - ship.Y);

    public static FlightStep Step(FlightFrame frame)
    {
        var state = frame.State;
        var pose = frame.Ship;
        long elapsed = 0;
        double path = 0;
        void Move(long ms, double rate)
        {
            var segment = pose with { TurnHoldRateDegPerSec = rate };
            path += (double)FlightPathLength.Kilometres(segment, ms);
            pose = HoldMotion.Sample(segment, ms) with { TurnHoldRateDegPerSec = null };
            elapsed += ms;
        }
        FlightStep Finish(string? reason)
        {
            Move(frame.DeltaMs - elapsed, 0);
            return new(pose, state with
            {
                Status = reason == null ? FlightStatus.Completed : FlightStatus.Cancelled,
                Axes = FlightAxes.None,
                Phase = reason == null ? "Completed" : "Cancelled",
                Reason = reason
            }, path, elapsed);
        }
        var prediction = new LinearMotionPredictor();
        while (true)
        {
            var target = frame.Target == null ? null : prediction.Predict(frame.Target, elapsed);
            double? x = target?.X ?? state.X, y = target?.Y ?? state.Y;
            double? goal = state.Request.HeadingDeg;
            if (state.TargetId != null && target == null) return Finish("target_lost");
            if (goal == null && x != null && y != null) goal = Toward(pose, x.Value, y.Value);
            if (goal == null) return Finish("no_bearing");
            double delta = ArrivalPlan.Delta(pose.Direction, goal.Value);
            double ms = Math.Abs(delta) * 1000 / frame.TurnDegS;
            if (ms < 1e-7) return Finish(null);
            if (elapsed == frame.DeltaMs)
                return new(pose, state with { Phase = "Turn", RemainingMs = (long)Math.Ceiling(ms), LeaderHeading = goal }, path, elapsed);
            long tick = Math.Min(frame.DeltaMs - elapsed, 50 - (frame.MotionTimeMs + elapsed) % 50);
            long slice = Math.Min(tick, Math.Max(1, (long)Math.Ceiling(ms)));
            Move(slice, Math.Sign(delta) * Math.Min(frame.TurnDegS, Math.Abs(delta) * 1000 / slice));
            if (slice >= ms) return Finish(null);
        }
    }
}
