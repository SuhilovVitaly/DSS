using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

internal static partial class CoastIntercept
{
    // A new plan can change the approach side or replace a tangent with an
    // aligned arrival. Crossing a segment boundary of the same plan cannot.
    internal static FlightStep AdvanceTurnLock(FlightState prior, FlightStep step, MeetingTurnLock? expired)
    {
        var held = prior.TurnLock;
        var from = prior.CoastCourse;
        double previousRate = from?.Rate ?? expired?.Direction ?? 0;
        string? previousType = from?.Curve?.Type ?? expired?.CurveType;
        if (held == null && previousRate != 0 && step.State.CoastCourse is { } to &&
            !ReferenceEquals(from, to) && to.Rate != 0 &&
            (previousRate * to.Rate < 0 || previousType != to.Curve?.Type))
            held = new(Math.Sign(to.Rate), to.Curve?.Type, MeetingTurnLock.DurationMs);
        if (held == null) return step;

        long remaining = held.RemainingMs - step.UsedMs;
        var next = remaining > 0 ? held with { RemainingMs = remaining } : null;
        return step with { State = step.State with { TurnLock = next } };
    }

    private static Path FromCurve(ApproachRoute curve)
    {
        double rate = curve.Type[0] == 'L' ? -curve.TurnRate : curve.TurnRate;
        return new(rate, curve.First * 100 / curve.SpeedKmS, (long)Math.Ceiling(curve.DurationMs), Curve: curve);
    }

    private static Path? FreeIntercept(FlightFrame f, long limit)
    {
        var curve = ApproachPursuitMath.FreeHeadingCurve(f.Ship, f.Target!, (int)f.TurnDegS, limit);
        if (curve == null) return null;
        var path = FromCurve(curve);
        long entry = FirstEntry(f, path, 1);
        return entry < limit ? path with { ArrivalMs = entry } : null;
    }

    private static long MatchingEntry(FlightFrame f, Path path, long hit, long limit)
    {
        if (path.Curve != null) return hit;
        var incoming = f with { Ship = path.At(f.Ship, hit), Target = MeetingPlan.TargetAt(f, hit) };
        return FirstEntry(f, path with { ArrivalMs = Math.Min(hit, limit) }, 10 * PilotNavigation.MatchingRadius(incoming));
    }

    private static Path? AlignedMeeting(FlightFrame f, Path current, MeetingPlan.Contact? hit, MeetingForecast.Batch? batch)
    {
        var held = f.State.TurnLock;
        if (held is { CurveType: null }) return null;
        var target = f.Target!;
        double relative = f.Ship.SpeedKmS - target.SpeedKmS;
        if (relative < 0 || f.BrakeKmS2 <= 0 || held == null && hit != null && current.TurnMs == 0) return null;

        // End the constant-speed part on the target's course. During braking the
        // ship closes the remaining gap at half the initial relative speed on average.
        var behind = PilotNavigation.BrakingPoint(target, f.Ship.SpeedKmS, f.BrakeKmS2, f.State.Request.DistanceKm ?? 0);
        var route = PilotNavigation.AlignedPass(f.Ship, behind, (int)f.TurnDegS, held?.CurveType);
        if (route == null || !(route.DurationMs > 0 && route.DurationMs <= f.State.HorizonMs)) return null;
        var candidate = FromCurve(route with { Track = null });
        if (held != null) return route.Type == held.CurveType ? candidate : null;
        if (batch != null)
        {
            batch.Submit(DeferredChoice(f, current, hit, candidate));
            return batch.PreferAligned ? candidate : null;
        }
        return SelectMeeting(f, current, hit, candidate);
    }

    // Keep closure allocation off the ordinary flight path.
    private static Func<bool> DeferredChoice(FlightFrame f, Path current, MeetingPlan.Contact? hit, Path candidate) =>
        () => SelectMeeting(f, current, hit, candidate) != null;

    private static Path? SelectMeeting(FlightFrame f, Path current, MeetingPlan.Contact? hit, Path candidate)
    {
        long horizon = f.State.HorizonMs;
        long alignedEntry = candidate.ArrivalMs;
        var aligned = Arrival(candidate, alignedEntry);
        var a = MeetingBounds.Estimate(aligned);
        if (hit is not { } contact)
            return a.Latest != long.MaxValue || Score(candidate, aligned, alignedEntry, a, horizon) != null
                ? candidate : null;

        long entry = MatchingEntry(f, current, contact.Ms, contact.Ms);
        var tangent = Arrival(current, entry);
        var t = MeetingBounds.Estimate(tangent);

        // A bound can settle the choice only outside the entire 1% window.
        // Otherwise compare actual path lengths through velocity match.
        if (t.Latest != long.MaxValue && PilotNavigation.MeetingDeadline(entry + t.Latest) < alignedEntry + a.Earliest) return null;
        if (a.Latest != long.MaxValue && PilotNavigation.MeetingDeadline(alignedEntry + a.Latest) < entry + t.Earliest) return candidate;
        long limit = a.Latest == long.MaxValue ? horizon : Math.Min(horizon, PilotNavigation.MeetingDeadline(alignedEntry + a.Latest));
        var direct = Score(current, tangent, entry, t, limit);
        if (direct == null)
            return a.Latest != long.MaxValue || Score(candidate, aligned, alignedEntry, a, horizon) != null
                ? candidate : null;
        var alternative = Score(candidate, aligned, alignedEntry, a, Math.Min(horizon, PilotNavigation.MeetingDeadline(direct.Value.Ms)));
        if (alternative == null) return null;
        return PilotNavigation.BestMeeting([direct.Value, alternative.Value]).Entry == candidate.Curve ? candidate : null;

        static PilotNavigation.MeetingChoice? Score(Path path, FlightFrame frame, long start, MeetingBounds bounds, long limit)
        {
            if (start + bounds.Earliest > limit) return null;
            if (RendezvousScore.CompletionMs(frame with { DeltaMs = limit - start }, out double km, out int turns) is not long tail)
                return null;
            turns += path.Curve != null ? PilotNavigation.Turns(path.Curve) : path.TurnMs > 0 && start > 0 ? 1 : 0;
            return new(start + tail, frame.Ship.SpeedKmS * start / 1000 + km, turns, path.Curve);
        }

        FlightFrame Arrival(Path path, long start) => f with
        {
            Ship = path.At(f.Ship, start), Target = MeetingPlan.TargetAt(f, start),
            MotionTimeMs = f.MotionTimeMs + start, DeltaMs = horizon - start
        };
    }
}
