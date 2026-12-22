using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static partial class PilotNavigation
{
    internal readonly record struct MeetingChoice(long Ms, double Km, int Turns, ApproachRoute? Entry);

    internal static long MeetingDeadline(long fastest) => fastest + fastest / 100;

    // Compare against the absolute minimum, never against a successively relaxed winner.
    internal static MeetingChoice BestMeeting(ReadOnlySpan<MeetingChoice> choices)
    {
        long fastest = long.MaxValue;
        foreach (var choice in choices) fastest = Math.Min(fastest, choice.Ms);
        long deadline = MeetingDeadline(fastest);
        MeetingChoice? best = null;
        foreach (var choice in choices)
        {
            if (choice.Ms > deadline) continue;
            if (best is not { } prior || choice.Km < prior.Km - 1e-6 ||
                Math.Abs(choice.Km - prior.Km) <= 1e-6 &&
                (choice.Turns < prior.Turns || choice.Turns == prior.Turns && choice.Ms < prior.Ms))
                best = choice;
        }
        return best ?? throw new ArgumentException("No feasible meeting.", nameof(choices));
    }

    internal static int Turns(ApproachRoute route) =>
        (route.First > 0 ? 1 : 0) + (route.Type[1] != 'S' && route.Second > 0 ? 1 : 0) + (route.Third > 0 ? 1 : 0);

    // Approach the point behind the moving target where matching can start.
    // The offset is relative braking distance, not distance in the world frame.
    internal static ObjectMotionSnapshot BrakingPoint(ObjectMotionSnapshot target, double speed, double brake, double gap)
    {
        double relative = speed - target.SpeedKmS;
        double offset = 10 * (gap + relative * relative / (2 * brake));
        var (sin, cos) = Math.SinCos(target.Direction * Math.PI / 180);
        return target with { X = target.X - offset * sin, Y = target.Y + offset * cos };
    }

    private static FlightFrame PrepareMeeting(FlightFrame f)
    {
        var order = f.State;
        var ship = f.Ship;
        if (ship.SpeedHoldAccelerationKmS2 != null || f.Target is not { SpeedKmS: > 0 } target ||
            !LinearMotionPredictor.IsLinear(target) || order.Request.RadiusSource == "Objective" ||
            f.AccelerationKmS2 <= 0 || f.BrakeKmS2 <= 0 || f.TurnDegS < 1 || f.TurnDegS != (int)f.TurnDegS ||
            !HasTarget(f, order.TargetId) || order.Status != FlightStatus.Running)
            return f with { State = order with { PassRoute = null } };

        double gap = order.Request.DistanceKm ?? 0;
        if (order.PassRoute is { } current)
        {
            if (current.Profile is { } saved && current.TurnRate == f.TurnDegS &&
                SameDrive(current, Drive(f)) && OnCurve(ship, current) &&
                SameTrack(current, BrakingPoint(target, saved.CruiseKmS, f.BrakeKmS2, gap)))
                return f;
            order = order with { PassRoute = null };
            f = f with { State = order };
        }

        // Explicit braking, a manual stop and held thrust remain pilot commands.
        double cap = Math.Min(f.MaxSpeedKmS, order.SpeedLimitKmS ?? f.MaxSpeedKmS);
        if (order.PilotTargetMps is not double preset || ship.SpeedKmS >= Math.Min(cap, preset / 1000) ||
            target.SpeedKmS >= cap || order.TurnLock != null) return f;

        double cruise = Math.Min(cap, preset / 1000);
        if (cruise <= target.SpeedKmS) return f;
        // When even a straight burn followed by full braking cannot reach
        // the moving target, keep the pilot's existing steering and throttle.
        double v = ship.SpeedKmS, u = target.SpeedKmS;
        double burn = (cruise - v) / f.AccelerationKmS2;
        double brake = (cruise - u) / f.BrakeKmS2;
        if (burn + brake <= order.HorizonMs / 1000d)
        {
            var at = LinearMotionPredictor.PredictStraightPose(target.X, target.Y, target.Direction, u, (burn + brake) * 1000);
            double reach = (v + cruise) * burn / 2 + (cruise + u) * brake / 2;
            if (ArrivalPlan.Range(ship, at.X, at.Y) > reach + gap + .1) return f;
        }

        var clean = order with
        {
            Slice = null, PilotTargetMps = null, CoastCourse = null, TurnLock = null, Reason = null,
            RemainingMs = 0, LeaderHeading = null, MeetingX = null, MeetingY = null, MeetingMs = null
        };
        var origin = f with { State = clean };
        var choices = new MeetingChoice[4];
        int count = 0;
        long budget = Math.Min(600000, order.HorizonMs);
        if (v >= u) Evaluate(null, origin, 0, 0, 0);
        if (v > u) Approach(v);

        // For a straight chase this peak leaves exactly enough room to brake.
        // It is just a candidate: the curved path must also finish within budget.
        double range = Math.Max(0, ArrivalPlan.Range(ship, target.X, target.Y) - gap);
        double peak = u + Math.Sqrt((2 * range + (v - u) * (v - u) / f.AccelerationKmS2)
            / (1 / f.AccelerationKmS2 + 1 / f.BrakeKmS2));
        if (peak > Math.Max(v, u) + 1e-6 && peak < cruise - 1e-6) Approach(peak);
        Approach(cruise);
        if (count == 0) return f;
        var winner = BestMeeting(choices.AsSpan(0, count));
        var entry = winner.Entry;
        return f with { State = clean with
        {
            Phase = entry == null ? "Matching" : "Closing", PassRoute = entry,
            PilotTargetMps = entry?.Profile is { AccelerationKmS2: > 0 } profile ? profile.CruiseKmS * 1000 : null
        } };

        void Approach(double speed)
        {
            var drive = new ApproachKinematics(v, speed, speed == v ? 0 : f.AccelerationKmS2);
            if (drive.BurnMs + (speed - u) * 1000 / f.BrakeKmS2 > budget) return;
            var behind = BrakingPoint(target, speed, f.BrakeKmS2, gap);
            var route = ApproachPlanner.Solve(ship, behind, (int)f.TurnDegS, drive, true);
            if (route == null || route.DurationMs < drive.BurnMs - 1e-6 || route.DurationMs > budget) return;
            long ms = (long)Math.Ceiling(route.DurationMs - 1e-7);
            if (ms == 0 || ms > budget) return;
            var end = FollowPass(origin with { DeltaMs = ms }, route, true);
            var arrival = origin with { Ship = end.Ship, Target = MeetingPlan.TargetAt(origin, ms), MotionTimeMs = f.MotionTimeMs + ms };
            Evaluate(route, arrival, ms, end.DistanceKm, Turns(route));
        }

        void Evaluate(ApproachRoute? entry, FlightFrame arrival, long prefix, double distance, int turns)
        {
            if (RendezvousScore.CompletionMs(arrival with { DeltaMs = budget - prefix }, out var path, out int tailTurns, cruise) is not long tail)
                return;
            long time = prefix + tail;
            choices[count++] = new(time, distance + path, turns + tailTurns, entry);
            budget = Math.Min(budget, MeetingDeadline(time));
        }
    }

    private static FlightStep FlyMeetingEntry(FlightFrame f, ApproachRoute entry)
    {
        var step = FollowPass(f, entry, true);
        if (step.State.Status == FlightStatus.Running)
            return step with { State = step.State with { Phase = "Closing" } };
        var remaining = f with { State = f.State with { PassRoute = null, PilotTargetMps = null, Phase = "Matching" } };
        return FinishApproach(remaining, step.Ship, step.UsedMs, step.DistanceKm);
    }

    public static bool MatchesSavedMeeting(FlightFrame origin, ApproachRoute entry) =>
        origin.Target is { SpeedKmS: > 0 } target && entry.Track is { Orbit: null } &&
        entry.Profile is { AccelerationKmS2: >= 0 } profile && profile.CruiseKmS > target.SpeedKmS &&
        entry.DurationMs <= 600000 && entry.DurationMs >= ApproachKinematics.From(entry).BurnMs - 1e-6 &&
        entry.AlignmentMs == null &&
        ApproachPlanner.Solve(origin.Ship, target, entry.TurnRate, ApproachKinematics.From(entry), true)
            == entry with { ElapsedMs = 0 };
}
