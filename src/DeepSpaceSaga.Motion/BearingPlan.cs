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
            long used = elapsed;
            Move(frame.DeltaMs - elapsed, 0);
            return new(pose, state with
            {
                Status = reason == null ? FlightStatus.Completed : FlightStatus.Cancelled,
                Axes = FlightAxes.None,
                Phase = reason == null ? "Completed" : "Cancelled",
                Reason = reason
            }, path, used);
        }
        if (state.TargetId != null && frame.Target == null) return Finish("target_lost");
        if (state.Request.HeadingDeg == null && pose.SpeedKmS > 0 &&
            (frame.Target == null || frame.Target.SpeedKmS == 0 && LinearMotionPredictor.IsLinear(frame.Target)) &&
            (frame.Target?.X ?? state.X) is double px && (frame.Target?.Y ?? state.Y) is double py)
        {
            if (Toward(pose, px, py) == null) return Finish("no_bearing");
            var point = frame with { Target = new("point", px, py, 0, 0) };
            if (CoastIntercept.FindPath(point, 0, long.MaxValue) is not { } tangent) return Finish("no_bearing");
            long duration = (long)Math.Ceiling(tangent.TurnMs - 1e-7);
            long dt = Math.Min(frame.DeltaMs, duration);
            var end = tangent.At(pose, dt);
            path = pose.SpeedKmS * dt / 1000;
            elapsed = dt;
            pose = end;
            if (dt == duration) return Finish(null);
            return new(pose, state with { Phase = "Turn", RemainingMs = duration - dt,
                LeaderHeading = tangent.At(frame.Ship, tangent.TurnMs).Direction }, path, dt);
        }
        while (true)
        {
            var target = frame.Target == null ? null : MeetingPlan.TargetAt(frame, elapsed);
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
            if (state.Request.HeadingDeg != null || target == null)
            {
                long slice = Math.Min(tick, Math.Max(1, (long)Math.Ceiling(ms)));
                Move(slice, Math.Sign(delta) * Math.Min(frame.TurnDegS, Math.Abs(delta) * 1000 / slice));
                if (slice >= ms) return Finish(null);
                continue;
            }

            // A moving bearing may cross the bow before the original turn ends.
            // Reject a sign change across the opposite heading.
            double rate = Math.Sign(delta) * frame.TurnDegS;
            double Error(long dt)
            {
                var t = MeetingPlan.TargetAt(frame, elapsed + dt);
                var p = HoldMotion.Sample(pose with { TurnHoldRateDegPerSec = rate }, dt);
                return Toward(p, t.X, t.Y) is double angle ? ArrivalPlan.Delta(p.Direction, angle) : double.NaN;
            }
            double endError = Error(tick);
            if (delta * endError <= 0 && Math.Abs(delta - endError) < 180)
            {
                long low = 0, high = tick;
                while (high - low > 1)
                {
                    long mid = (low + high) / 2;
                    if (delta * Error(mid) <= 0) high = mid;
                    else low = mid;
                }
                // Only the final millisecond can be shortened. Slowing the
                // whole last render slice changes the path on pause/resume.
                double residual = Error(high);
                if (!double.IsFinite(residual) || Math.Abs(residual) > 90)
                {
                    Move(high, rate);
                    continue;
                }
                if (low > 0) Move(low, rate);
                double adjusted = rate + residual * 1000;
                if (Math.Abs(adjusted) <= frame.TurnDegS) Move(1, adjusted);
                else
                {
                    // A fast target can sweep across the bow in less than
                    // 1 ms. Resolve the crossing, then coast to the clock tick.
                    double before = Error(0);
                    double fraction = before / (before - residual);
                    var turn = pose with { TurnHoldRateDegPerSec = rate };
                    pose = HoldMotion.Sample(turn, fraction) with { TurnHoldRateDegPerSec = null };
                    path += fraction * pose.SpeedKmS / 1000;
                    pose = HoldMotion.Sample(pose, 1 - fraction);
                    path += (1 - fraction) * pose.SpeedKmS / 1000;
                    elapsed++;
                }
                return Finish(null);
            }
            else Move(tick, rate);
        }
    }
}
