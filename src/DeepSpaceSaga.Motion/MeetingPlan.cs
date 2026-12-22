using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Open-loop forecast from observed motion. Only elapsed flight can confirm a meeting.</summary>
public static class MeetingPlan
{
    public readonly record struct Contact(double X, double Y, long Ms);
    public readonly record struct Solution(Contact? Hit, Contact? Warning, string? Reason);
    private static readonly LinearMotionPredictor Prediction = new();

    public static ObjectMotionSnapshot TargetAt(FlightFrame f, long elapsed) =>
        Prediction.Predict(f.Target!, elapsed);

    public static (ObjectMotionSnapshot Ship, double PathKm) Steer(FlightFrame f, double heading, double speed, double ms, long? interval = null)
    {
        double angle = ArrivalPlan.Delta(f.Ship.Direction, heading);
        double rate = ms > 0 ? Math.Clamp(angle * 1000 / (interval ?? ms), -f.TurnDegS, f.TurnDegS) : 0;
        double cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        if (f.State.Request.PilotSpeed && f.State.Request.Mode is
            FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject or FlightModes.Escape)
            speed = f.Ship.SpeedKmS;
        var plan = SpeedPlan.Create(f.Ship.SpeedKmS, Math.Clamp(speed, 0, cap) * 1000,
            f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);
        var result = plan.Sample(f.Ship with { TurnHoldRateDegPerSec = rate }, ms);
        return (result.Ship with { TurnHoldRateDegPerSec = null }, result.PathKm);
    }

    private static (double Angle, double Speed) Aim(FlightFrame f)
    {
        var s = f.Ship; var t = f.Target!;
        double cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        double a = t.Direction * Math.PI / 180;
        double dx = t.X - s.X, dy = t.Y - s.Y;
        double seconds = LineInterceptMath.Seconds(dx, dy, 10 * t.SpeedKmS * Math.Sin(a), -10 * t.SpeedKmS * Math.Cos(a), cap * 10)
            ?? ArrivalPlan.Range(s, t.X, t.Y) / cap;
        double angle = s.Direction;
        for (int i = 0; i < 3; i++)
        {
            var at = TargetAt(f, (long)(1000 * Math.Clamp(seconds, 0, 600)));
            angle = ArrivalPlan.Bearing(at.X - s.X, at.Y - s.Y);
            double turn = Math.Abs(ArrivalPlan.Delta(s.Direction, angle)) / f.TurnDegS;
            double length = ArrivalPlan.Range(s, at.X, at.Y);
            double ramp = Math.Max(0, (cap - s.SpeedKmS) / f.AccelerationKmS2);
            double travel = length < ramp * (cap + s.SpeedKmS) / 2 ?
                (Math.Sqrt(s.SpeedKmS * s.SpeedKmS + 2 * f.AccelerationKmS2 * length) - s.SpeedKmS) / f.AccelerationKmS2 :
                length / cap + ramp * (cap - s.SpeedKmS) / (2 * cap);
            seconds = travel + turn;
        }
        double error = Math.Abs(ArrivalPlan.Delta(s.Direction, angle));
        return (angle, error > 20 ? 0 : cap);
    }

    // Use the actual accelerating arc on both sides of a possible crossing.
    private static double? Entry(FlightFrame f, double angle, double speed, long ms, double radius)
    {
        var start = f.Ship; var target = f.Target!;
        double turn = Math.Clamp(ArrivalPlan.Delta(start.Direction, angle) * 1000 / ms, -f.TurnDegS, f.TurnDegS);
        var plan = SpeedPlan.Create(start.SpeedKmS, speed * 1000, f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);
        var pose = start with { TurnHoldRateDegPerSec = turn };
        double bound = .01 * (Math.Max(start.SpeedKmS, f.MaxSpeedKmS) + target.SpeedKmS * 2);
        double Gap(double at)
        {
            var t = TargetAt(f, (long)at);
            var u = TargetAt(f, (long)at + 1);
            double part = at - (long)at;
            return ArrivalPlan.Range(plan.Sample(pose, at).Ship, t.X + (u.X - t.X) * part, t.Y + (u.Y - t.Y) * part) * 10 - radius;
        }
        double? Search(double lo, double hi, double left, double right, int depth)
        {
            if (left <= 1e-8) return lo;
            if (Math.Max(left, right) > (hi - lo) * bound + 1e-8) return null;
            if (depth >= 18) return right <= 1e-6 ? hi : null;
            double mid = (lo + hi) / 2, gap = Gap(mid);
            return Search(lo, mid, left, gap, depth + 1) ?? Search(mid, hi, gap, right, depth + 1);
        }
        double initial = ArrivalPlan.Range(start, target.X, target.Y) * 10 - radius;
        if (initial > ms * bound) return null;
        if (turn == 0 && plan.DurationMs == 0 && target.Orbit == null)
        {
            var end = plan.Sample(pose, ms).Ship; var last = TargetAt(f, ms);
            return NavigationWaypointMath.FirstEntry(start.X - target.X, start.Y - target.Y, end.X - last.X, end.Y - last.Y, 0, 0, radius) * ms;
        }
        return Search(0, ms, initial, Gap(ms), 0);
    }

    public static Solution Forecast(FlightFrame f, bool danger = false, Action<ObjectMotionSnapshot>? trace = null)
    {
        if (f.State.Request.InterceptKind == FlightRequest.CoastIntercept)
            return CoastIntercept.Forecast(f, danger, trace);
        if (f.Target is not { } t) return new(null, null, "target_lost");
        double cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        double range = ArrivalPlan.Range(f.Ship, t.X, t.Y);
        if (range <= .1) return new(new(t.X, t.Y, 0), null, null);
        if (t.Orbit == null && t.SpeedKmS > Math.Max(cap, f.Ship.SpeedKmS) &&
            Math.Abs(ArrivalPlan.Delta(ArrivalPlan.Bearing(t.X - f.Ship.X, t.Y - f.Ship.Y), t.Direction)) < 1e-8)
            return new(null, null, "unreachable");
        if (range - .1 > (Math.Max(cap, f.Ship.SpeedKmS) + 2 * t.SpeedKmS) * f.State.HorizonMs / 1000)
            return new(null, null, "horizon");
        var (_, hit, warning) = Run(f, f.State.HorizonMs, danger, trace);
        return new(hit, warning, hit == null ? "horizon" : null);
    }

    private static (FlightStep Step, Contact? Hit, Contact? Warning) Run(FlightFrame f, long duration, bool danger, Action<ObjectMotionSnapshot>? trace = null)
    {
        var pose = f.Ship;
        long elapsed = 0;
        double distance = 0;
        Contact? hit = null, warning = null;
        // Save the command sampled at the control boundary across snapshots and saves.
        double? heldAngle = f.State.InterceptHeading, heldSpeed = f.State.InterceptSpeedKmS;
        if (ArrivalPlan.Range(pose, f.Target!.X, f.Target.Y) <= .1)
            return (new(HoldMotion.Sample(pose, duration), f.State, pose.SpeedKmS * duration / 1000, 0), new(f.Target.X, f.Target.Y, 0), null);
        while (elapsed < duration && hit == null)
        {
            var current = f with { Ship = pose, Target = TargetAt(f, elapsed), MotionTimeMs = f.MotionTimeMs + elapsed };
            long remaining = 250 - current.MotionTimeMs % 250;
            long ms = Math.Min(duration - elapsed, remaining);
            var (goal, speed) = heldAngle is double a && heldSpeed is double v ? (a, v) : Aim(current);
            heldAngle = ms < remaining ? goal : null;
            speed = Math.Min(speed, f.State.SpeedLimitKmS ?? f.MaxSpeedKmS);
            heldSpeed = ms < remaining ? speed : null;
            double angle = pose.Direction + ArrivalPlan.Delta(pose.Direction, goal) * ms / remaining;
            if (danger && warning == null && Entry(current, angle, speed, ms, 200) is double early)
                warning = new(pose.X, pose.Y, elapsed + (long)Math.Ceiling(early));
            if (Entry(current, angle, speed, ms, 1) is double contact)
            {
                var intercept = TargetAt(current, (long)Math.Ceiling(contact));
                hit = new(intercept.X, intercept.Y, elapsed + (long)Math.Ceiling(contact));
                double rate = Math.Clamp(ArrivalPlan.Delta(pose.Direction, angle) * 1000 / ms, -f.TurnDegS, f.TurnDegS);
                var plan = SpeedPlan.Create(pose.SpeedKmS, speed * 1000, f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);
                var leg = plan.Sample(pose with { TurnHoldRateDegPerSec = rate }, contact);
                double spare = duration - elapsed - contact;
                pose = HoldMotion.Sample(leg.Ship with { TurnHoldRateDegPerSec = null }, spare);
                distance += leg.PathKm + pose.SpeedKmS * spare / 1000;
                break;
            }
            var next = Steer(current, angle, speed, ms);
            pose = next.Ship; distance += next.PathKm; elapsed += ms;
            trace?.Invoke(pose);
        }

        // Distance and pose include coasting, but the completion event is the crossing.
        var state = f.State with
        {
            InterceptHeading = hit == null ? heldAngle : null,
            InterceptSpeedKmS = hit == null ? heldSpeed : null
        };
        return (new(pose, state, distance, hit?.Ms ?? duration), hit, warning);
    }

    // Rendering an already confirmed intercept needs only the elapsed portion, not a new horizon search.
    internal static FlightStep Predict(FlightFrame frame) =>
        frame.State.Request.InterceptKind == FlightRequest.CoastIntercept ? CoastIntercept.Step(frame) :
        frame.Target == null
        ? RangePlan.Lost(frame, "target_lost") : Run(frame, frame.DeltaMs, false).Step;

    public static FlightStep Step(FlightFrame frame)
    {
        if (frame.State.Request.InterceptKind == FlightRequest.CoastIntercept) return CoastIntercept.Step(frame);
        var solution = Forecast(frame);
        if (solution.Hit is not { } hit)
            return new(HoldMotion.Sample(frame.Ship, frame.DeltaMs), frame.State with
            {
                Status = solution.Reason == "target_lost" ? FlightStatus.Cancelled : FlightStatus.Failed,
                Phase = "Failed",
                Reason = solution.Reason,
                Axes = FlightAxes.None,
                MeetingX = null,
                MeetingY = null,
                MeetingMs = null
            },
                frame.DeltaMs * frame.Ship.SpeedKmS / 1000, frame.DeltaMs);
        var (step, actual, _) = Run(frame, frame.DeltaMs, false);
        bool done = actual != null;
        return step with
        {
            State = step.State with
            {
                Status = done ? FlightStatus.Completed : FlightStatus.Running,
                Phase = done ? "Completed" : "Intercept",
                Axes = done ? FlightAxes.None : FlightAxes.Both,
                MeetingX = done ? null : hit.X,
                MeetingY = done ? null : hit.Y,
                MeetingMs = done ? null : Math.Max(0, hit.Ms - frame.DeltaMs),
                HorizonMs = Math.Max(0, frame.State.HorizonMs - frame.DeltaMs)
            }
        };
    }
}
