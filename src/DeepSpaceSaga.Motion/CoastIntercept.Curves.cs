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
        double gap = (f.State.Request.DistanceKm ?? 0) + relative * relative / (2 * f.BrakeKmS2);
        double heading = target.Direction * Math.PI / 180;
        var behind = target with
        {
            X = target.X - 10 * gap * Math.Sin(heading),
            Y = target.Y + 10 * gap * Math.Cos(heading)
        };
        var route = PilotNavigation.AlignedPass(f.Ship, behind, (int)f.TurnDegS, held?.CurveType);
        if (route == null || !(route.DurationMs > 0 && route.DurationMs <= f.State.HorizonMs)) return null;
        var candidate = FromCurve(route with { Track = null });
        if (held != null) return route.Type == held.CurveType ? candidate : null;
        if (batch != null)
        {
            batch.Checks.Add(DeferredChoice(f, current, hit, candidate));
            return batch.PreferAligned ? candidate : null;
        }
        return SelectMeeting(f, current, hit, candidate);
    }

    // Keep closure allocation off the ordinary flight path.
    private static Func<bool> DeferredChoice(FlightFrame f, Path current, MeetingPlan.Contact? hit, Path candidate) =>
        () => SelectMeeting(f, current, hit, candidate) != null;

    private static Path? SelectMeeting(FlightFrame f, Path current, MeetingPlan.Contact? hit, Path candidate)
    {
        // A tangent may enter braking early and finish before the aligned path.
        // Compare actual synchronization times using the same controller as flight.
        long horizon = f.State.HorizonMs;
        if (hit is not { } contact)
            return Finish(candidate, candidate.ArrivalMs, horizon) < long.MaxValue ? candidate : null;

        long entry = MatchingEntry(f, current, contact.Ms, contact.Ms);
        // Score the aligned arrival first when the two braking windows are close.
        // This only orders the work. A tie always belongs to the tangent.
        if (candidate.ArrivalMs <= entry + 30000)
        {
            long aligned = Finish(candidate, candidate.ArrivalMs, horizon);
            if (aligned == long.MaxValue) return null;
            return entry > aligned || Finish(current, entry, aligned) > aligned ? candidate : null;
        }
        long best = Finish(current, entry, horizon);
        return candidate.ArrivalMs < best && Finish(candidate, candidate.ArrivalMs, Math.Min(best, horizon)) < best
            ? candidate : null;

        long Finish(Path path, long entry, long limit)
        {
            var arrival = f with
            {
                Ship = path.At(f.Ship, entry), Target = MeetingPlan.TargetAt(f, entry),
                MotionTimeMs = f.MotionTimeMs + entry, DeltaMs = limit - entry
            };
            return RendezvousScore.CompletionMs(arrival) is long ms ? entry + ms : long.MaxValue;
        }
    }
}
