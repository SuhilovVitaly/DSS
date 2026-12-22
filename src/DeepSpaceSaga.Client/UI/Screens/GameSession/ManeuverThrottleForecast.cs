using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.NavigationTrajectoryProjector;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

// Only the changing-speed prefix needs numerical playback. After the preset
// is reached, continue the corresponding maneuver from the resulting pose.
internal static class ManeuverThrottleForecast
{
    internal const int SampleMs = FutureTrajectoryProjector.FutureTrajectorySampleIntervalMs;

    internal static bool Tracking(FlightRequest request) => request.PilotSpeed &&
        request.Mode is FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject or FlightModes.Escape;

    internal static bool Applies(FlightFrame f) =>
        f.State.PilotTargetMps is double preset && (PilotNavigation.PreservesThrottle(f.State.Request) || Tracking(f.State.Request)) &&
        f.AccelerationKmS2 > 0 && f.BrakeKmS2 > 0 && f.MaxSpeedKmS > 0 &&
        Math.Abs(f.Ship.SpeedKmS - Math.Min(f.MaxSpeedKmS, preset / 1000)) > 1e-10;

    internal static SpeedPlan Throttle(FlightFrame f) => SpeedPlan.Create(f.Ship.SpeedKmS,
        Math.Min(f.State.PilotTargetMps!.Value, f.MaxSpeedKmS * 1000), f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);

    internal static RouteLine Project(FlightFrame start, FlightStep? firstSample = null, Action<RouteLine>? publish = null) =>
        Project(start, CancellationToken.None, firstSample, publish)!;

    // Superseding an observation is routine, including on the first frame after
    // unpausing. Do not raise a first-chance exception in the debugger.
    internal static RouteLine? Project(FlightFrame start, CancellationToken token,
        FlightStep? firstSample = null, Action<RouteLine>? publish = null)
    {
        if (token.IsCancellationRequested) return null;
        var points = new List<FutureTrajectoryPoint> { new(start.Ship.X, start.Ship.Y) };
        bool approach = PilotNavigation.IsApproachTo(start.State.Request);
        if (approach)
        {
            var pass = firstSample?.State.PassRoute is { Profile: not null } next && next.ElapsedMs >= SampleMs
                ? next with { ElapsedMs = next.ElapsedMs - SampleMs }
                : firstSample == null || Passed(firstSample)
                    ? PilotNavigation.Step(start with { DeltaMs = 0 }).State.PassRoute : null;
            if (pass != null && PilotNavigation.CanContinueApproach(start, pass))
                return ProjectPass(start, pass, points);
        }
        // A meeting can release the preset immediately or commit a shorter burn.
        // Sample its actual guidance through synchronization, including the new speed profile.
        if (PilotNavigation.IsDynamicMeeting(start.State.Request))
        {
            var prepared = PilotNavigation.ProjectGuidance(start with { DeltaMs = 0 });
            if (prepared.State.PassRoute != null || prepared.State.PilotTargetMps == null)
            {
                var line = ProjectPilotContact(start with { State = prepared.State }, token);
                return token.IsCancellationRequested ? null : line;
            }
        }
        var plan = Throttle(start);
        var frame = start;
        bool tracking = Tracking(start.State.Request);
        bool escape = start.State.Request.Mode == FlightModes.Escape;
        FlightState? choice = null;
        long time = 0;
        long limit = (long)Math.Min(Math.Ceiling(plan.DurationMs), FutureTrajectoryHorizonMs);
        var meeting = PilotNavigation.IsDynamicMeeting(start.State.Request) &&
            start.Target is { SpeedKmS: > 0 } moving && LinearMotionPredictor.IsLinear(moving) &&
            start.State.Request.RadiusSource != "Objective" ? new MeetingForecast(start) : null;
        IReadOnlyList<FlightStep>? batch = null;
        int cursor = 0;
        while (time < limit)
        {
            if (token.IsCancellationRequested) return null;
            long dt = Math.Min(SampleMs, limit - time);
            if (escape) dt = Math.Min(dt, frame.State.EscapeRemainingMs);
            FlightStep step;
            if (time == 0 && dt == SampleMs && firstSample != null && (!escape || !Passed(firstSample)))
                step = firstSample;
            else if (meeting != null && dt == SampleMs)
            {
                if (batch == null || cursor == batch.Count)
                {
                    int count = (int)Math.Min(MeetingForecast.BatchSize, (limit - time) / SampleMs);
                    if (time == SampleMs && firstSample != null) count = Math.Min(count, MeetingForecast.BatchSize - 1);
                    batch = meeting.ProjectBatchOrNull(frame with { DeltaMs = dt }, count, token);
                    if (batch == null) return null;
                    cursor = 0;
                }
                step = batch[cursor++];
            }
            else step = escape ? PilotNavigation.ProjectGuidance(frame with { DeltaMs = dt }) :
                PilotNavigation.Step(frame with { DeltaMs = dt });
            if (token.IsCancellationRequested) return null;
            // An initially uncommitted burn can acquire a shorter entry on
            // a later guidance tick. The original throttle no longer predicts
            // either its duration or the distance to the meeting.
            if (meeting != null && (step.State.PassRoute != null ||
                step.State.PilotTargetMps == null && time + dt < limit))
            {
                // Continue from the accepted sample. The previous frame
                // can still say "unreachable" at its lower speed.
                if (step.State.Status == FlightStatus.Completed && step.UsedMs < dt)
                    step = PilotNavigation.ProjectGuidance(frame with { DeltaMs = step.UsedMs });
                double travelled = plan.Sample(start.Ship, time).PathKm + step.DistanceKm;
                time += step.UsedMs;
                points.Add(new(step.Ship.X, step.Ship.Y));
                if (step.State.Status == FlightStatus.Completed)
                    return new(points, null, step.State, new(travelled, time));
                var tail = ProjectPilotContact(frame with
                {
                    State = step.State, Ship = step.Ship, MotionTimeMs = start.MotionTimeMs + time,
                    Target = MeetingPlan.TargetAt(start, time)
                }, token);
                if (token.IsCancellationRequested) return null;
                points.AddRange(tail.Points.Skip(1));
                return tail with
                {
                    Points = points,
                    Final = tail.Final.MeetingMs is long matchTime ? tail.Final with { MeetingMs = time + matchTime } : tail.Final,
                    Leg = tail.Leg is { } part ? new(travelled + part.Km, time + part.Ms) : null
                };
            }
            if (escape)
            {
                // Escape has a timeout, not a meeting. The proposal describes
                // the initial evasive heading, even if propulsion continues.
                choice ??= step.State with { EscapeRemainingMs = start.State.EscapeRemainingMs };
                if (step.State.Status == FlightStatus.Completed || dt == 0)
                {
                    points.Add(new(step.Ship.X, step.Ship.Y));
                    return new(points, null, choice);
                }
            }
            else if (Passed(step))
            {
                // A pass can hand off to SetSpeed inside this sample. UsedMs
                // includes the throttle-only tail, so isolate the crossing.
                long lo = 0, hi = dt;
                while (hi - lo > 1)
                {
                    long mid = (lo + hi) / 2;
                    if (Passed(PilotNavigation.Step(frame with { DeltaMs = mid }))) hi = mid;
                    else lo = mid;
                }
                time += hi;
                var target = start.Target == null ? null : MeetingPlan.TargetAt(start, time);
                if (PilotNavigation.UsesInterceptCourse(start.State.Request))
                {
                    var contact = PilotNavigation.Step(frame with { DeltaMs = hi });
                    points.Add(new(contact.Ship.X, contact.Ship.Y));
                    var end = frame.State with
                    {
                        Status = FlightStatus.Completed, Phase = "Completed", Axes = FlightAxes.None,
                        Reason = null, CoastCourse = null, TurnLock = null, Slice = null,
                        LeaderHeading = null, RemainingMs = 0, MeetingX = target!.X, MeetingY = target.Y, MeetingMs = time
                    };
                    return new(points, null, end, new(plan.Sample(start.Ship, time).PathKm, time));
                }
                double x = target?.X ?? start.State.Request.Points[0].X!.Value;
                double y = target?.Y ?? start.State.Request.Points[0].Y!.Value;
                double heading = (target?.Direction ?? start.State.Request.HeadingDeg!.Value) * Math.PI / 180;
                double km = plan.Sample(start.Ship, time).PathKm;
                double exit = (plan.Sample(start.Ship, time + 2000).PathKm - km) * 10;
                points.Add(new(x, y));
                points.Add(new(x + exit * Math.Sin(heading), y - exit * Math.Cos(heading)));
                var final = frame.State with
                {
                    Status = FlightStatus.Completed, Phase = "Completed", Axes = FlightAxes.None,
                    Reason = null, PassRoute = null, Slice = null, LeaderHeading = null, RemainingMs = 0, MeetingX = x, MeetingY = y
                };
                return new(points, null, final, new(km, time));
            }
            time += dt;
            points.Add(new(step.Ship.X, step.Ship.Y));
            if (step.State.Status != FlightStatus.Running) return new(points, null, step.State);
            // A transient speed constraint during a burn can clear on the
            // next sample. Continue until acquisition or the settled preset.
            if (tracking && step.State.Reason == null &&
                (step.State.Phase == "Holding" || step.State.Phase == "Circling" && time >= 25000))
                return new(points, time, step.State);
            // Freeze a separate list. The UI can trim it while the next batch is being verified.
            if (publish != null && batch != null && cursor == batch.Count && dt == SampleMs)
            {
                publish(new([.. points], null, start.State));
            }
            frame = frame with
            {
                State = step.State, Ship = step.Ship, MotionTimeMs = start.MotionTimeMs + time,
                Target = start.Target == null ? null : MeetingPlan.TargetAt(start, time)
            };
            if (approach && frame.State.PassRoute is { Profile: not null } known &&
                PilotNavigation.CanContinueApproach(frame, known))
            {
                var tail = ProjectPass(frame, known, points);
                var remaining = tail.Leg!.Value;
                return tail with { Leg = new(plan.Sample(start.Ship, time).PathKm + remaining.Km, time + remaining.Ms) };
            }
        }
        if (token.IsCancellationRequested) return null;
        if (time < plan.DurationMs || frame.Ship.SpeedKmS == 0 && frame.State.Request.Mode != FlightModes.AutoDock)
            return new(points, null, choice ?? frame.State);
        frame = frame with { State = frame.State with { PilotTargetMps = null } };
        var rest = frame.State.Request.Mode == FlightModes.Route ? ProjectRoute(frame) : ProjectContact(frame);
        if (token.IsCancellationRequested) return null;
        points.AddRange(rest.Points.Skip(1));
        return rest with
        {
            Points = points,
            JoinMs = rest.JoinMs is long join ? time + join : null,
            Final = choice ?? (rest.Final.MeetingMs is long ms ? rest.Final with { MeetingMs = time + ms } : rest.Final),
            Leg = rest.Leg is { } leg ? new(plan.DistanceKm + leg.Km, time + leg.Ms) : null
        };
    }

    private static bool Passed(FlightStep step) =>
        step.State.Status == FlightStatus.Completed || step.State.Request.Mode == FlightModes.SetSpeed;
}
