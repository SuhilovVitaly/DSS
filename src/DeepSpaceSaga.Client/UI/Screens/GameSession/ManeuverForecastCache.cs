using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.NavigationTrajectoryProjector;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

// Replaying a full burn can take thousands of guidance decisions. Run once
// off the draw thread and trim the flown prefix while observations agree.
internal sealed class ManeuverForecastCache
{
    // A cancelled worker can only write to its own detached progress slot.
    private sealed class Progress
    {
        internal RouteLine? Latest;
        internal void Publish(RouteLine line) => Volatile.Write(ref Latest, line);
    }

    private Progress? _progress;
    private FlightFrame? _origin;
    private CancellationTokenSource? _cancel;
    private Task<RouteLine?>? _pending;
    private FlightFrame? _previewFrame;
    private RouteLine? _preview;
    private (FlightFrame Frame, RouteLine Line)? _settled;
    private (FlightFrame Frame, RouteLine Line)? _fallback;

    internal void Clear()
    {
        _cancel?.Cancel();
        _cancel?.Dispose();
        _pending = null;
        _progress = null;
        _cancel = null;
        _origin = null;
        _previewFrame = null;
        _preview = null;
        _settled = null;
        _fallback = null;
    }

    internal RouteLine Get(FlightFrame frame)
    {
        // Pausing mid-burn can leave the origin several seconds behind.
        // Reuse the settled, already trimmed line only at the exact observation.
        if (_settled is { } last && (SameObservation(last.Frame, frame) ||
            last.Frame.MotionTimeMs == frame.MotionTimeMs && SameApproach(last.Frame, frame))) return last.Line;
        // The predicted frame and the server snapshot at pause can have
        // identical motion time but different accumulated distance. Check
        // both against the original timed path before scheduling another job.
        if (_origin != null && (_settled?.Frame.MotionTimeMs != frame.MotionTimeMs ||
            PilotNavigation.UsesInterceptCourse(frame.State.Request)) && SameBurn(_origin, frame))
        {
            if (_pending!.IsCompletedSuccessfully && _pending.Result is { } completed)
            {
                var line = _origin.MotionTimeMs == frame.MotionTimeMs ? completed : Remaining(_origin, frame, completed);
                if (line != null)
                {
                    _fallback = null;
                    _settled = (frame, line);
                    return line;
                }
            }
            else if (!_pending.IsCompleted)
            {
                if (CarryForward(frame) is { } carried) return carried;
                var prefix = Volatile.Read(ref _progress!.Latest);
                return prefix == null ? FirstStep(frame) : Remaining(_origin, frame, prefix) ?? FirstStep(frame);
            }
            else if (_pending.IsFaulted)
            {
                _ = _pending.Exception;
                return new([new(frame.Ship.X, frame.Ship.Y)], null, frame.State);
            }
        }
        var previous = CarryForward(frame);
        Clear();
        if (previous != null) _fallback = (frame, previous);
        _origin = frame;
        if (frame.State.PassRoute is { Profile: not null } route && PilotNavigation.CanContinueApproach(frame, route))
        {
            var known = ProjectPass(frame, route, [new(frame.Ship.X, frame.Ship.Y)]);
            _settled = (frame, known);
            _pending = Task.FromResult<RouteLine?>(known);
            return known;
        }
        var step = PilotNavigation.Step(frame with { DeltaMs = ManeuverThrottleForecast.SampleMs });
        _cancel = new();
        var token = _cancel.Token;
        var progress = _progress = new Progress();
        _pending = Task.Run(() => ManeuverThrottleForecast.Project(frame, token, step, progress.Publish));
        return previous ?? Remember(frame, step);
    }

    // While a fresh projection is being computed, keep the last complete
    // meeting only if the current observation still lies on that path.
    private RouteLine? CarryForward(FlightFrame frame)
    {
        if (!PilotNavigation.UsesInterceptCourse(frame.State.Request) ||
            (_settled ?? _fallback) is not { } prior || prior.Line.Leg == null ||
            !SameBurn(prior.Frame, frame)) return null;
        long dt = frame.MotionTimeMs - prior.Frame.MotionTimeMs;
        if (dt == 0) return prior.Line;
        var at = ManeuverThrottleForecast.Throttle(prior.Frame).Sample(prior.Frame.Ship, dt);
        if (Math.Abs(at.Ship.SpeedKmS - frame.Ship.SpeedKmS) > 1e-6 ||
            Math.Abs(ArrivalPlan.Delta(frame.Ship.Direction, prior.Frame.Ship.Direction)) >
                frame.TurnDegS * dt / 1000d + 1e-6) return null;
        return ForecastCache.Trim(prior.Line, frame, dt, at.PathKm);
    }

    internal RouteLine FirstStep(FlightFrame frame)
    {
        // SameBurn allows motion along the predicted track. A short preview
        // can only be reused at the very same pose, time and guidance state.
        if (_fallback is { } previous && SameObservation(previous.Frame, frame)) return previous.Line;
        if (_previewFrame != null && SameObservation(_previewFrame, frame)) return _preview!;
        return Remember(frame, PilotNavigation.Step(frame with { DeltaMs = ManeuverThrottleForecast.SampleMs }));
    }

    private RouteLine Remember(FlightFrame frame, FlightStep step)
    {
        _previewFrame = frame;
        return _preview = new([new(frame.Ship.X, frame.Ship.Y), new(step.Ship.X, step.Ship.Y)], null, frame.State);
    }

    private static bool SameBurn(FlightFrame first, FlightFrame now)
    {
        long dt = now.MotionTimeMs - first.MotionTimeMs;
        if (dt == 0)
        {
            if (SameObservation(first, now)) return true;
            // The authoritative distance counter can differ from the predicted
            // one at the same instant. Do not discard a verified intercept.
            return PilotNavigation.IsDynamicIntercept(first.State.Request) && SameObservation(first, now with
            {
                State = now.State with { TravelledKm = first.State.TravelledKm, HorizonMs = first.State.HorizonMs }
            });
        }
        if (dt < 0 || first.State.Id != now.State.Id || first.State.TargetId != now.State.TargetId ||
            first.State.PilotTargetMps != now.State.PilotTargetMps || first.State.Status != now.State.Status ||
            first.State.Request.Mode != now.State.Request.Mode ||
            first.State.Request.InterceptKind != now.State.Request.InterceptKind ||
            first.State.Request.DistanceKm != now.State.Request.DistanceKm ||
            first.State.Request.Clockwise != now.State.Request.Clockwise ||
            first.State.Request.Mode == FlightModes.Escape && first.State.EscapeRemainingMs - dt != now.State.EscapeRemainingMs ||
            first.State.SpeedLimitKmS != now.State.SpeedLimitKmS || first.State.DockRangeKm != now.State.DockRangeKm ||
            first.State.Request.Mode == FlightModes.Route && first.State.Request.Points[0] != now.State.Request.Points[0] ||
            first.State.Request.HeadingDeg != now.State.Request.HeadingDeg ||
            first.AccelerationKmS2 != now.AccelerationKmS2 || first.BrakeKmS2 != now.BrakeKmS2 ||
            first.MaxSpeedKmS != now.MaxSpeedKmS || first.TurnDegS != now.TurnDegS) return false;
        if (first.State.PassRoute is { } planned &&
            (now.State.PassRoute is not { } actual || actual.ElapsedMs != planned.ElapsedMs + dt ||
             actual != (planned with { ElapsedMs = actual.ElapsedMs }) ||
             PilotNavigation.IsDynamicMeeting(first.State.Request) &&
             Math.Max(0, first.State.RemainingMs - dt) != now.State.RemainingMs)) return false;
        if (first.Target == null || now.Target == null) return first.Target == now.Target;
        var target = MeetingPlan.TargetAt(first, dt);
        return target.ObjectId == now.Target.ObjectId && target.Orbit == now.Target.Orbit &&
            Math.Abs(target.SpeedKmS - now.Target.SpeedKmS) < 1e-8 &&
            Math.Abs(ArrivalPlan.Delta(target.Direction, now.Target.Direction)) < 1e-6 &&
            ArrivalPlan.Range(now.Target, target.X, target.Y) < .001;
    }

    private static RouteLine? Remaining(FlightFrame first, FlightFrame now, RouteLine line)
    {
        long dt = now.MotionTimeMs - first.MotionTimeMs;
        var throttle = ManeuverThrottleForecast.Throttle(first);
        var at = throttle.Sample(first.Ship, dt);
        if (Math.Abs(at.Ship.SpeedKmS - now.Ship.SpeedKmS) > 1e-6 || line.Leg?.Ms <= dt || line.JoinMs <= dt) return null;
        const int stride = ManeuverThrottleForecast.SampleMs;
        int i = (int)(dt / stride);
        if (i + 1 >= line.Points.Count) return null;
        var a = line.Points[i];
        var b = line.Points[i + 1];
        long end = Math.Min((long)Math.Ceiling(throttle.DurationMs), line.Leg?.Ms ?? long.MaxValue);
        long interval = Math.Min(stride, end - i * stride);
        if (dt >= end) return null;
        double u = (double)(dt % stride) / interval;
        // A quarter-second chord at 6 km/s and 4 deg/s departs from the arc
        // by at most 3.3 m. Invalidate instead of drawing a stale branch.
        if (ArrivalPlan.Range(now.Ship, a.X + (b.X - a.X) * u, a.Y + (b.Y - a.Y) * u) > .01 ||
            Math.Abs(ArrivalPlan.Delta(now.Ship.Direction, dt == 0 ? first.Ship.Direction :
                ArrivalPlan.Bearing(b.X - a.X, b.Y - a.Y))) >
                first.TurnDegS * stride / 1000 + .1) return null;
        if (dt == 0) return line;
        var points = new List<FutureTrajectoryPoint>(line.Points.Count - i) { new(now.Ship.X, now.Ship.Y) };
        points.AddRange(line.Points.Skip(i + 1));
        return line with
        {
            Points = points,
            JoinMs = line.JoinMs - dt,
            Final = now.State.Request.Mode == FlightModes.Escape ? now.State : line.Final,
            Leg = line.Leg is { } leg ? new(Math.Max(0, leg.Km - at.PathKm), leg.Ms - dt) : null
        };
    }
}
