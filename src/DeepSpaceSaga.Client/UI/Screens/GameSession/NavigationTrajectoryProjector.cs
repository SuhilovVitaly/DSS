using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

/// <summary>
/// Projects the future trajectory of an active navigation cycle
/// (engine.orbit) using EXACTLY the same deterministic math as the
/// engine: <see cref="NavigationWaypointMath.Step"/> for the turn decision and the
/// same straight-line advance formula as <see cref="LinearMotionPredictor"/>.
/// The cycle phase comes from the authoritative snapshot (TurnStepRemainingMs,
/// TurnStepIntervalMs, NavigationAngularInertiaDegPerSec), so the client-side line
/// matches the authoritative discrete motion (AC10).
/// Pure client-side — never touches the Engine.
/// </summary>
internal sealed class NavigationTrajectoryProjector
{
    private readonly LinearMotionPredictor _displayPredictor = new();
    /// <summary>Same horizon as the future trajectory — never longer than the engine can fly.</summary>
    public const int FutureTrajectoryHorizonMs = FutureTrajectoryProjector.FutureTrajectoryHorizonMs;

    /// <summary>
    /// Compute future world-coordinate trajectory points for an active navigation
    /// cycle, starting from the current predicted state. Empty when the snapshot does
    /// not carry an authoritative navigation target (no active navigate cycle).
    /// </summary>
    internal static MeetingPlan.Solution PredictMeeting(FlightFrame frame, bool danger) =>
        MeetingPlan.Forecast(frame, danger);

    internal static List<FutureTrajectoryPoint> PortPath(FlightFrame f)
    {
        var points = new List<FutureTrajectoryPoint>();
        if (f.State.Phase != "PortApproach" || f.Target == null || f.State.Status != FlightStatus.Running) return points;
        points.Add(new(f.Ship.X, f.Ship.Y));
        long stride = (long)Math.Clamp(ArrivalPlan.Range(f.Ship, f.Target.X, f.Target.Y) * 20 / (f.State.SpeedLimitKmS ?? f.MaxSpeedKmS), 250, 30000);
        for (int i = 0; i < 80; i++)
        {
            var step = DockPlan.Step(f with { DeltaMs = stride });
            points.Add(new(step.Ship.X, step.Ship.Y));
            if (step.State.Phase != "PortApproach") break;
            f = f with { State = step.State, Ship = step.Ship, Target = MeetingPlan.TargetAt(f, stride), MotionTimeMs = f.MotionTimeMs + stride };
        }
        return points;
    }

    // A new snapshot can rebuild ModuleHealth and survey resources without
    // changing any input to motion. Engine performance is supplied separately
    // by the frame. Keep the exact orbit, control cycles and world offsets.
    internal static bool SameMotion(ObjectMotionSnapshot? a, ObjectMotionSnapshot? b) =>
        ReferenceEquals(a, b) || a != null && b != null &&
        a.ObjectId == b.ObjectId && a.X == b.X && a.Y == b.Y &&
        a.SpeedKmS == b.SpeedKmS && a.Direction == b.Direction && a.MaxSpeedKmS == b.MaxSpeedKmS &&
        a.ObjectType == b.ObjectType && a.RenderObjectType == b.RenderObjectType &&
        a.IsDestroyed == b.IsDestroyed && a.IsMapOnly == b.IsMapOnly &&
        a.IsDocked == b.IsDocked && a.DockedStationObjectId == b.DockedStationObjectId &&
        a.DockingRangeKm == b.DockingRangeKm && a.ActiveEngineCommandType == b.ActiveEngineCommandType &&
        a.TurnStepDegrees == b.TurnStepDegrees && a.TurnStepRemainingMs == b.TurnStepRemainingMs &&
        a.TurnStepIntervalMs == b.TurnStepIntervalMs && a.EngineManeuver == b.EngineManeuver &&
        a.TurnHoldRateDegPerSec == b.TurnHoldRateDegPerSec &&
        a.SpeedHoldAccelerationKmS2 == b.SpeedHoldAccelerationKmS2 && a.SpeedHoldLatched == b.SpeedHoldLatched &&
        a.NavigationTargetX == b.NavigationTargetX && a.NavigationTargetY == b.NavigationTargetY &&
        a.NavigationAngularInertiaDegPerSec == b.NavigationAngularInertiaDegPerSec &&
        a.NavigationLockedCourseDegrees == b.NavigationLockedCourseDegrees && a.NavigationPhase == b.NavigationPhase &&
        a.NavigationEscapeCourseDegrees == b.NavigationEscapeCourseDegrees &&
        a.NavigationRequiredDepartureDistance == b.NavigationRequiredDepartureDistance &&
        a.Orbit == b.Orbit && a.OrbitSampleSimulationTimeMs == b.OrbitSampleSimulationTimeMs &&
        a.WorldOffsetX == b.WorldOffsetX && a.WorldOffsetY == b.WorldOffsetY;

    internal static bool SameObservation(FlightFrame a, FlightFrame b) =>
        ReferenceEquals(a, b) || a.MotionTimeMs == b.MotionTimeMs && a.DeltaMs == b.DeltaMs &&
        a.AccelerationKmS2 == b.AccelerationKmS2 && a.BrakeKmS2 == b.BrakeKmS2 &&
        a.MaxSpeedKmS == b.MaxSpeedKmS && a.TurnDegS == b.TurnDegS &&
        SameMotion(a.Ship, b.Ship) && SameMotion(a.Target, b.Target) &&
        (a.State == b.State || a.State.Request.Points != b.State.Request.Points &&
            a.State.Request.Points.AsSpan().SequenceEqual(b.State.Request.Points.AsSpan()) &&
            a.State.Request with { Points = b.State.Request.Points } == b.State.Request &&
            a.State with { Request = b.State.Request } == b.State);

    // A publication may replace the distance counter or horizon without
    // changing the committed curve. Validate both observations on that curve.
    internal static bool SameApproach(FlightFrame first, FlightFrame now)
    {
        long dt = now.MotionTimeMs - first.MotionTimeMs;
        var a = first.State;
        var b = now.State;
        return dt >= 0 && a.PassRoute is { } start && b.PassRoute is { } current &&
            a.Id == b.Id && a.ObjectId == b.ObjectId && a.ModuleId == b.ModuleId &&
            a.Status == FlightStatus.Running && b.Status == a.Status && a.TargetId == b.TargetId &&
            a.PilotTargetMps == b.PilotTargetMps && a.SpeedLimitKmS == b.SpeedLimitKmS &&
            first.AccelerationKmS2 == now.AccelerationKmS2 && first.BrakeKmS2 == now.BrakeKmS2 &&
            first.MaxSpeedKmS == now.MaxSpeedKmS && first.TurnDegS == now.TurnDegS &&
            first.Ship.SpeedHoldAccelerationKmS2 == now.Ship.SpeedHoldAccelerationKmS2 &&
            current.ElapsedMs == start.ElapsedMs + dt && current == start with { ElapsedMs = current.ElapsedMs } &&
            (a.Request == b.Request || a.Request.Points.AsSpan().SequenceEqual(b.Request.Points.AsSpan()) &&
                a.Request with { Points = b.Request.Points } == b.Request) &&
            PilotNavigation.CanContinueApproach(first, start) && PilotNavigation.CanContinueApproach(now, current);
    }

    internal sealed class ForecastCache(bool showDrift = false)
    {
        private (FlightFrame Frame, FlightFuelBasis? Fuel, ulong? Revision, ObjectMotionSnapshot? Port)? _key;
        private RouteLine? _line;
        internal int Calculations { get; private set; }
        private AuthoritativeSnapshot? _source;
        private double _startKm;
        internal void Clear() { _key = null; _line = null; _source = null; }

        // Consume a prefix only within a live snapshot or on a verified pass.
        // Walk in travel order so crossing one's own track cannot skip a turn.
        internal static RouteLine? Trim(RouteLine line, FlightFrame frame, long dt, double km)
        {
            if (dt <= 0 || km < 0 || line.Points.Count < 2 || line.Leg?.Ms <= dt || line.JoinMs <= dt ||
                line.Leg == null && line.JoinMs == null && frame.State.Request.Mode != FlightModes.Escape &&
                !(dt <= 1000 && frame.State.Request.Mode is FlightModes.Follow or FlightModes.KeepDistance or FlightModes.OrbitObject &&
                  line.Final.Reason == null))
                return null;

            var ship = frame.Ship;
            double remaining = km;
            int index = 1;
            for (; index < line.Points.Count; index++)
            {
                var a = line.Points[index - 1];
                var b = line.Points[index];
                double length = double.Hypot(b.X - a.X, b.Y - a.Y) / 10;
                if (length > remaining)
                {
                    // A chord can be shorter than the arc. If this pose is off
                    // the planned segment, rebuild instead of joining branches.
                    double u = remaining / length;
                    if (ArrivalPlan.Range(ship, a.X + u * (b.X - a.X), a.Y + u * (b.Y - a.Y)) > .05)
                        return null;
                    break;
                }
                remaining -= length;
            }
            // A pass includes a display-only extension beyond contact.
            if (index == line.Points.Count || index == line.Points.Count - 1 &&
                PilotNavigation.IsApproachTo(frame.State.Request)) return null;
            var points = new List<FutureTrajectoryPoint>(line.Points.Count - index + 1) { new(ship.X, ship.Y) };
            for (; index < line.Points.Count; index++) points.Add(line.Points[index]);
            return line with
            {
                Points = points,
                JoinMs = line.JoinMs - dt,
                Leg = line.Leg is { } leg ? leg with { Ms = leg.Ms - dt, Km = Math.Max(0, leg.Km - km) } : null,
                Final = line.Final.MeetingMs is long meet ? line.Final with { MeetingMs = Math.Max(0, meet - dt) } : line.Final
            };
        }

        // Before the next bearing decision the first point moves, while all
        // subsequent samples still belong to the same motion-time boundaries.
        private static bool SamePursuit(FlightFrame before, FlightFrame now)
        {
            long dt = now.MotionTimeMs - before.MotionTimeMs;
            var order = before.State;
            if (order is not { LeaderHeading: not null, PassRoute: null, PilotTargetMps: null, RemainingMs: > 0 and <= 1000 } ||
                !PilotNavigation.IsApproachTo(order.Request) || dt <= 0 || dt >= order.RemainingMs ||
                now.State != (order with { RemainingMs = order.RemainingMs - dt,
                    TravelledKm = now.State.TravelledKm, HorizonMs = now.State.HorizonMs }) ||
                before.Ship.SpeedHoldAccelerationKmS2 != null || now.Ship.SpeedHoldAccelerationKmS2 != null ||
                before.TurnDegS != now.TurnDegS || before.Ship.SpeedKmS != now.Ship.SpeedKmS ||
                before.Target is not { } target || now.Target is not { } contact ||
                !LinearMotionPredictor.IsLinear(target) || !LinearMotionPredictor.IsLinear(contact) ||
                target.ObjectId != contact.ObjectId || target.SpeedKmS != contact.SpeedKmS ||
                target.Direction != contact.Direction) return false;
            var expected = MeetingPlan.TargetAt(before, dt);
            if (ArrivalPlan.Range(contact, expected.X, expected.Y) > 1e-7) return false;
            var ship = PilotNavigation.ProjectGuidance(before with { DeltaMs = dt }).Ship;
            return ArrivalPlan.Range(now.Ship, ship.X, ship.Y) < 1e-7 &&
                Math.Abs(ArrivalPlan.Delta(now.Ship.Direction, ship.Direction)) < 1e-7;
        }

        internal RouteLine Get(FlightFrame frame, FlightFuelBasis? fuel, ulong? revision, ObjectMotionSnapshot? port = null,
            AuthoritativeSnapshot? source = null, double travelledKm = 0)
        {
            var key = (frame, fuel, revision, port);
            // A paused frame has no publication revision. A changing fuel quote
            // only affects geometry if the flight boundary itself moves.
            if (_key is { } saved && _line != null && saved.Revision == revision &&
                (revision == null ? saved.Fuel?.BoundaryKm == fuel?.BoundaryKm : saved.Fuel == fuel) &&
                SameMotion(saved.Port, port) && SameObservation(saved.Frame, frame))
                return _line;
            // A waiting orbit has no ETA to trim. Verify the live constraint
            // before extending the drift, including on a new publication.
            if (showDrift && _key is { } priorWait && _line is { Final.Reason: "orbit_impossible" or "target_fast",
                    Leg: null, JoinMs: null, Points.Count: 2 } waiting &&
                frame.State.Request.Mode is FlightModes.OrbitObject or FlightModes.Follow or FlightModes.KeepDistance &&
                frame.State.Request.PilotSpeed && frame.State.PilotTargetMps == null && frame.Ship.SpeedKmS > 0 &&
                frame.State.Status == FlightStatus.Running && frame.State.Id == priorWait.Frame.State.Id &&
                frame.State.Request == priorWait.Frame.State.Request && frame.State.TargetId == priorWait.Frame.State.TargetId &&
                PilotNavigation.ProjectGuidance(frame with { DeltaMs = 0 }).State is { Status: FlightStatus.Running } live &&
                live.Reason == waiting.Final.Reason)
            {
                _key = key;
                _source = source;
                _startKm = travelledKm;
                var drift = HoldMotion.Sample(frame.Ship, FutureTrajectoryHorizonMs);
                return _line = new([new(frame.Ship.X, frame.Ship.Y), new(drift.X, drift.Y)], null, live);
            }
            if (source != null && ReferenceEquals(source, _source) && _key is { } origin && _line != null &&
                origin.Frame.State.Id == frame.State.Id && origin.Frame.State.Request == frame.State.Request &&
                origin.Frame.State.PilotTargetMps == frame.State.PilotTargetMps &&
                Trim(_line, frame, frame.MotionTimeMs - origin.Frame.MotionTimeMs, travelledKm - _startKm) is { } trimmed)
                return trimmed;
            if (source != null && _source != null && _key is { } prior && _line != null &&
                prior.Fuel?.BoundaryKm == fuel?.BoundaryKm && SameMotion(prior.Port, port) &&
                SameApproach(prior.Frame, frame))
            {
                long dt = frame.MotionTimeMs - prior.Frame.MotionTimeMs;
                double km = ApproachLineCaptureMath.RemainingKm(prior.Frame.State.PassRoute!) -
                    ApproachLineCaptureMath.RemainingKm(frame.State.PassRoute!);
                var remaining = dt == 0 ? _line : Trim(_line, frame, dt, km);
                if (remaining != null)
                {
                    _source = source;
                    _startKm = travelledKm;
                    _key = key;
                    return _line = remaining;
                }
            }
            _source = source;
            _startKm = travelledKm;
            if (_key is { } previous && _line is { Leg: null, Final.Reason: "unreachable", Points.Count: > 1 } pursuit &&
                SamePursuit(previous.Frame, frame))
            {
                _key = key;
                return _line = pursuit with
                {
                    Points = new List<FutureTrajectoryPoint>(pursuit.Points) { [0] = new(frame.Ship.X, frame.Ship.Y) },
                    Final = frame.State with { Reason = "unreachable" }
                };
            }
            _key = key;
            Calculations++;
            var line = frame.State.Request.Mode == FlightModes.Route ?
                ProjectRoute(frame, port, fuel?.BoundaryKm ?? 0) : ProjectContact(frame);
            // A waiting order still moves. Cache its drift without inventing an arrival.
            if (showDrift && frame.State.Request.PilotSpeed && frame.Ship.SpeedKmS > 0 &&
                line is { Points.Count: 1, Final.Reason: not null, Final.Status: FlightStatus.Running })
            {
                var end = HoldMotion.Sample(frame.Ship, FutureTrajectoryHorizonMs);
                line = line with { Points = [line.Points[0], new(end.X, end.Y)] };
            }
            return _line = line;
        }
    }

    internal static RouteLine ProjectContact(FlightFrame f)
    {
        var points = new List<FutureTrajectoryPoint> { new(f.Ship.X, f.Ship.Y) };
        var start = f.State;
        if (start.Request is { PilotSpeed: true, Mode: FlightModes.AlignTo }) return ProjectPilotContact(f);
        if (f.Target == null) return new(points, null, start with { MeetingX = null, MeetingY = null, MeetingMs = null });
        if (ManeuverThrottleForecast.Applies(f)) return ManeuverThrottleForecast.Project(f);
        if (start.Request.PilotSpeed && start.Request.InterceptKind != FlightRequest.CoastIntercept)
            return ProjectPilotContact(f);
        if (start.Request.Mode == FlightModes.Escape)
        {
            var choice = EscapePlan.Step(f with { DeltaMs = 0 }).State;
            return new(EscapePath(f with { State = choice }), null, choice);
        }
        if (start.Request.Mode == FlightModes.Intercept && start.Request.InterceptKind != "Match")
        {
            long pursuitMs = 0;
            var meeting = MeetingPlan.Forecast(f, false, p => points.Add(new(p.X, p.Y)));
            if (meeting.Hit == null && PilotNavigation.IsDynamicIntercept(start.Request))
            {
                var current = TracePursuit(ref f, points, out pursuitMs);
                if (f.State.CoastCourse == null) return new(points, null, current);
                meeting = MeetingPlan.Forecast(f, false, p => points.Add(new(p.X, p.Y)));
            }
            if (meeting.Hit is not { } hit)
                return new(points, null, start with { Reason = meeting.Reason, MeetingX = null, MeetingY = null, MeetingMs = null });
            if (start.Request.InterceptKind == FlightRequest.CoastIntercept)
            {
                long arrivalMs = pursuitMs + hit.Ms;
                return new(points, null, start with { Reason = null, MeetingX = hit.X, MeetingY = hit.Y, MeetingMs = arrivalMs },
                    new(f.Ship.SpeedKmS * arrivalMs / 1000, arrivalMs));
            }
            points.Add(new(hit.X, hit.Y));
            var step = MeetingPlan.Step(f with { DeltaMs = hit.Ms });
            return new(points, null, step.State, new(step.DistanceKm, hit.Ms));
        }
        double distance = 0;
        long elapsed = 0;
        for (int i = 0; i < 600; i++)
        {
            var next = f with { DeltaMs = 1000 };
            var step = f.State.Request.Mode switch
            {
                FlightModes.Intercept => RendezvousPlan.Step(next),
                FlightModes.AutoDock => DockPlan.Step(next),
                FlightModes.MatchVelocity => VelocityPlan.Step(next),
                FlightModes.Follow => FormationPlan.Step(next),
                FlightModes.OrbitObject => OrbitPlan.Step(next),
                FlightModes.KeepDistance => RangePlan.Step(next),
                _ => null
            };
            if (step == null) break;
            if (step.State.Status is FlightStatus.Failed or FlightStatus.Cancelled) return new(points, null, step.State);
            if (step.State.Status == FlightStatus.Completed && step.UsedMs < 1000)
            {
                var final = next with { DeltaMs = step.UsedMs };
                step = start.Request.Mode == FlightModes.Intercept ? RendezvousPlan.Step(final) : VelocityPlan.Step(final);
            }
            distance += step.DistanceKm;
            elapsed += step.UsedMs;
            points.Add(new(step.Ship.X, step.Ship.Y));
            if (step.State.Status == FlightStatus.Completed || step.State.Phase == "PortReady")
                return new(points, null, step.State, new(distance, elapsed));
            if (step.State.Phase is "Holding" or "Circling")
                return new(points, elapsed, step.State);
            f = f with { Ship = step.Ship, State = step.State, Target = MeetingPlan.TargetAt(f, 1000), MotionTimeMs = f.MotionTimeMs + 1000 };
        }
        return new(points, null, f.State);
    }

    // Check physical samples only when the ship can reach the band during
    // this chord. Keep the map tessellation independent of the controller.
    internal static FlightStep? BandEntry(FlightFrame frame, long dt)
    {
        var order = frame.State;
        if (order.Request.Mode is not (FlightModes.Follow or FlightModes.KeepDistance or FlightModes.OrbitObject) ||
            frame.Target is not { } target || order.Request.DistanceKm is not double radius) return null;
        double gap = Math.Abs(ArrivalPlan.Range(frame.Ship, target.X, target.Y) - radius);
        if (target.Orbit == null && gap > RangePlan.Tolerance(radius) +
            (frame.MaxSpeedKmS + target.SpeedKmS) * dt / 1000) return null;
        long period = order.PilotTargetMps != null || order.Request.Mode == FlightModes.OrbitObject ? 50 : 100;
        long low = 0;
        while (low < dt)
        {
            long high = Math.Min(dt, low + period - (frame.MotionTimeMs + low) % period);
            var step = PilotNavigation.ProjectGuidance(frame with { DeltaMs = high });
            if (step.State.Phase is "Holding" or "Circling" && step.State.Reason == null)
            {
                while (high - low > 1)
                {
                    long mid = (low + high) / 2;
                    var sample = PilotNavigation.ProjectGuidance(frame with { DeltaMs = mid });
                    if (sample.State.Phase == step.State.Phase && sample.State.Reason == null)
                    {
                        high = mid;
                        step = sample;
                    }
                    else low = mid;
                }
                return step;
            }
            low = high;
        }
        return null;
    }

    internal static RouteLine ProjectPilotContact(FlightFrame frame, CancellationToken token = default)
    {
        var points = new List<FutureTrajectoryPoint> { new(frame.Ship.X, frame.Ship.Y) };
        long elapsed = 0;
        double distance = 0;
        if (PilotNavigation.ProjectPortEntry(frame, ship => points.Add(new(ship.X, ship.Y))) is { } entry)
        {
            elapsed = entry.UsedMs;
            distance = entry.DistanceKm;
            frame = frame with
            {
                Ship = entry.Ship, State = entry.State, Target = MeetingPlan.TargetAt(frame, elapsed),
                MotionTimeMs = frame.MotionTimeMs + elapsed
            };
        }
        var first = PilotNavigation.ProjectGuidance(frame with { DeltaMs = 0 }).State;
        frame = frame with { State = first };
        if (PilotNavigation.IsDynamicMeeting(first.Request) && first.LeaderHeading != null)
        {
            var pursuit = TracePursuit(ref frame, points, out elapsed);
            if (frame.State.LeaderHeading != null) return new(points, null, pursuit);
            distance = frame.Ship.SpeedKmS * elapsed / 1000;
        }
        // A committed entry uses quarter-second samples. Preserve the full ten-minute meeting horizon.
        bool meeting = PilotNavigation.IsDynamicMeeting(first.Request);
        int samples = meeting ? 600_000 / ManeuverThrottleForecast.SampleMs : 1200;
        for (int i = 0; i < samples; i++)
        {
            if (token.IsCancellationRequested || frame.State.Reason != null || frame.State.Status != FlightStatus.Running) break;
            long dt = frame.State.PassRoute != null ? ManeuverThrottleForecast.SampleMs : 500;
            if (frame.State.Request.Mode == FlightModes.AutoDock)
                dt = 1000 - frame.MotionTimeMs % 100;
            if (meeting) dt = Math.Min(dt, 600_000 - elapsed);
            if (dt <= 0) break;
            if (BandEntry(frame, dt) is { } joined)
            {
                points.Add(new(joined.Ship.X, joined.Ship.Y));
                return new(points, elapsed + joined.UsedMs, joined.State);
            }
            var step = PilotNavigation.ProjectGuidance(frame with { DeltaMs = dt });
            if (step.State.Reason != null && step.State.Status == FlightStatus.Running) return new(points, null, step.State);
            if (step.State.Status == FlightStatus.Completed && step.UsedMs < dt)
                step = PilotNavigation.ProjectGuidance(frame with { DeltaMs = step.UsedMs });
            distance += step.DistanceKm;
            elapsed += step.UsedMs;
            points.Add(new(step.Ship.X, step.Ship.Y));
            if (first.Request.Mode == FlightModes.Escape && step.State.Status != FlightStatus.Running)
                return new(points, null, first);
            if (step.State.Status == FlightStatus.Completed || step.State.Phase == "PortReady")
                return new(points, null, step.State, new(distance, elapsed));
            if (step.UsedMs <= 0) break;
            frame = frame with { State = step.State, Ship = step.Ship, Target = frame.Target == null ? null : MeetingPlan.TargetAt(frame, dt),
                MotionTimeMs = frame.MotionTimeMs + dt };
        }
        return new(points, null, frame.State);
    }

    internal sealed record RouteLine(List<FutureTrajectoryPoint> Points, long? JoinMs, FlightState Final, FlightEstimatePlan.Leg? Leg = null, bool Zone = false);

    // Tracking orders steer toward an unreachable contact at the displayed speed.
    // Sample the same checks as execution until a solution or the end of the preview.
    private static FlightState TracePursuit(ref FlightFrame frame, List<FutureTrajectoryPoint> points, out long elapsed)
    {
        elapsed = 0;
        frame = frame with
        {
            State = frame.State with { PilotTargetMps = null }, DeltaMs = 0,
            Ship = frame.Ship with { SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false }
        };
        var current = PilotNavigation.Step(frame).State;
        frame = frame with { State = current };
        while (frame.State.LeaderHeading != null && elapsed < FutureTrajectoryHorizonMs)
        {
            long dt = Math.Min(frame.State.RemainingMs, FutureTrajectoryHorizonMs - elapsed);
            if (dt <= 0) break;
            var step = PilotNavigation.Step(frame with { DeltaMs = dt });
            elapsed += dt;
            points.Add(new(step.Ship.X, step.Ship.Y));
            frame = frame with
            {
                State = step.State, Ship = step.Ship, Target = MeetingPlan.TargetAt(frame, dt),
                MotionTimeMs = frame.MotionTimeMs + dt
            };
        }
        return current;
    }

    internal static RouteLine ProjectRoute(FlightFrame frame, ObjectMotionSnapshot? port = null, double radius = 0)
    {
        if (ManeuverThrottleForecast.Applies(frame)) return ManeuverThrottleForecast.Project(frame);
        var points = new List<FutureTrajectoryPoint> { new(frame.Ship.X, frame.Ship.Y) };
        if (PilotNavigation.IsApproachTo(frame.State.Request))
        {
            long committed = PilotNavigation.CommittedApproachMs(frame);
            if (committed > 0)
            {
                var route = frame.State.PassRoute!;
                for (long ms = ManeuverThrottleForecast.SampleMs; ms < committed; ms += ManeuverThrottleForecast.SampleMs)
                {
                    var at = ApproachLineCaptureMath.PredictPose(route, route.ElapsedMs + ms);
                    points.Add(new(at.X, at.Y));
                }
                var step = PilotNavigation.ProjectGuidance(frame with { DeltaMs = committed });
                points.Add(new(step.Ship.X, step.Ship.Y));
                frame = frame with
                {
                    Ship = step.Ship, State = step.State, Target = MeetingPlan.TargetAt(frame, committed),
                    MotionTimeMs = frame.MotionTimeMs + committed
                };
            }
            var pass = PilotNavigation.PlanApproachTo(frame);
            long pursuitMs = 0;
            if (pass == null)
            {
                var current = TracePursuit(ref frame, points, out pursuitMs);
                pass = frame.State.PassRoute;
                if (pass == null) return new(points, null, current);
            }
            return ProjectPass(frame, pass, points, committed + pursuitMs);
        }
        if (CruiseLimit.FixedPass(frame.State.Request))
        {
            var ship = frame.Ship;
            if (ship.SpeedKmS <= 0 || frame.TurnDegS <= 0) return new(points, null, frame.State);
            var point = frame.State.Request.Points[0];
            double x = point.X!.Value, y = point.Y!.Value;
            if (frame.State.Phase != "Cycle")
            {
                int inertia = Math.Max(1, (int)frame.TurnDegS);
                long interval = (999L + inertia) / inertia;
                var escape = NavigationWaypointMath.InitialEscapeCourse(ship.X, ship.Y, ship.Direction, ship.SpeedKmS,
                    x, y, inertia, interval);
                ship = ship with
                {
                    NavigationPhase = escape.HasValue ? "EscapeTurn" : null, NavigationEscapeCourseDegrees = escape,
                    NavigationRequiredDepartureDistance = null, NavigationLockedCourseDegrees = null,
                    NavigationAngularInertiaDegPerSec = inertia, TurnStepIntervalMs = interval, TurnStepRemainingMs = interval
                };
            }
            points.Clear();
            long? arrival = TracePass(ship, x, y, points, 86400000, port, radius, out bool zone);
            var end = arrival != null && !zone ? frame.State with
                { Status = FlightStatus.Completed, Phase = "Completed", Axes = FlightAxes.None } : frame.State;
            return new(points, null, end, arrival is long ms ? new(ship.SpeedKmS * ms / 1000, ms) : null, zone);
        }
        static FlightStep Advance(FlightFrame f) => f.State.Request.PilotSpeed ? PilotNavigation.ProjectGuidance(f) : RoutePlan.Step(f);
        var initial = frame;
        double km = 0;
        for (int i = 0; i < 1200; i++)
        {
            var s = frame.State;
            if (s.Request.PilotSpeed && s.Request.FinalMode == FlightFinal.Follow && s.Request.Points[s.Index].IsObject)
            {
                var follow = PilotNavigation.ProjectGuidance(frame with { DeltaMs = 0 });
                if (follow.State.Request.Mode == FlightModes.Follow)
                {
                    var tail = ProjectContact(frame with { State = follow.State });
                    points.AddRange(tail.Points.Skip(1));
                    return tail with { Points = points, JoinMs = tail.JoinMs + (frame.MotionTimeMs - initial.MotionTimeMs) };
                }
            }
            double distance = s.X is double x && s.Y is double y ? ArrivalPlan.Range(frame.Ship, x, y) : 0;
            double angle = distance > 0 ? Math.Abs(ArrivalPlan.Delta(frame.Ship.Direction, ArrivalPlan.Bearing(s.X!.Value - frame.Ship.X, s.Y!.Value - frame.Ship.Y))) : 180;
            long dt = angle < .01 ? (long)Math.Clamp(100 * distance / frame.MaxSpeedKmS, 500, 60000) : 500;
            var f = frame with { DeltaMs = dt };
            var result = s.Request.PilotSpeed ? PilotNavigation.ProjectGuidance(f) : s.Request.Mode switch
            {
                FlightModes.Follow => FormationPlan.Step(f),
                FlightModes.AutoDock => DockPlan.Step(f),
                _ => RoutePlan.Step(f)
            };
            var next = result.State;
            if (s.Request.PilotSpeed && next.Reason is not (null or "braking_distance")) return new(points, null, next);
            long before = frame.MotionTimeMs - initial.MotionTimeMs;
            // Aurora's first boundary precedes both the station centre and the final stop.
            if (port != null && s.Request.Mode == FlightModes.Route && radius > 0 &&
                ArrivalPlan.Range(result.Ship, port.X, port.Y) <= radius + 1e-9)
            {
                long low = -1, high = dt;
                while (high - low > 1)
                {
                    long middle = (low + high) / 2;
                    var probe = Advance(f with { DeltaMs = middle });
                    if (ArrivalPlan.Range(probe.Ship, port.X, port.Y) <= radius + 1e-9) high = middle;
                    else low = middle;
                }
                var entry = Advance(f with { DeltaMs = high });
                points.Add(new(entry.Ship.X, entry.Ship.Y));
                return new(points, null, entry.State, new(km + entry.DistanceKm, before + high), true);
            }
            long used = result.UsedMs;
            if (next.Status == FlightStatus.Completed && used < dt)
                result = Advance(f with { DeltaMs = used });
            km += result.DistanceKm;
            points.Add(new(result.Ship.X, result.Ship.Y));
            if (next.Phase == "PortReady" || next.Status == FlightStatus.Completed)
                return new(points, null, next, new(km, before + used));
            if (next.Status != FlightStatus.Running) return new(points, null, next);
            if (next.Request.Mode == FlightModes.Follow && next.Phase == "Holding")
                return new(points, before + dt, next);
            frame = frame with
            {
                Ship = result.Ship,
                State = next,
                MotionTimeMs = frame.MotionTimeMs + dt,
                Target = frame.Target == null ? null : MeetingPlan.TargetAt(frame, dt)
            };
        }
        return new(points, null, frame.State);
    }

    internal static List<FutureTrajectoryPoint> EscapePath(FlightFrame frame)
    {
        var path = new List<FutureTrajectoryPoint>();
        if (frame.Target == null || frame.State.Status != FlightStatus.Running) return path;
        path.Add(new(frame.Ship.X, frame.Ship.Y));
        while (frame.State.EscapeRemainingMs > 0)
        {
            long delta = Math.Min(1000, frame.State.EscapeRemainingMs);
            var step = EscapePlan.Step(frame with { DeltaMs = delta });
            path.Add(new(step.Ship.X, step.Ship.Y));
            frame = frame with { Ship = step.Ship, State = step.State, Target = MeetingPlan.TargetAt(frame, delta), MotionTimeMs = frame.MotionTimeMs + delta };
        }
        return path;
    }

    internal static List<FutureTrajectoryPoint> OrbitPath(FlightFrame f)
    {
        var list = new List<FutureTrajectoryPoint>();
        if (f.State.Status != FlightStatus.Running || OrbitSpeedLimit.Solve(f).Reason != null) return list;
        list.Add(new(f.Ship.X, f.Ship.Y));
        for (int i = 0; i < 100; i++)
        {
            var step = OrbitPlan.Step(f with { DeltaMs = 250 });
            if (step.State.Status != FlightStatus.Running) break;
            list.Add(new(step.Ship.X, step.Ship.Y));
            f = f with { State = step.State, Ship = step.Ship, Target = MeetingPlan.TargetAt(f, 250), MotionTimeMs = f.MotionTimeMs + 250 };
        }
        return list;
    }

    internal static List<FutureTrajectoryPoint> StopPath(FlightFrame frame)
    {
        var list = new List<FutureTrajectoryPoint> { new(frame.Ship.X, frame.Ship.Y) };
        var end = ArrivalPlan.Step(frame with { DeltaMs = 86400000 });
        long stride = Math.Max(1, (end.UsedMs + 31) / 32);
        for (long t = stride; t < end.UsedMs; t += stride)
        {
            var pose = ArrivalPlan.Step(frame with { DeltaMs = t }).Ship;
            list.Add(new(pose.X, pose.Y));
        }
        list.Add(new(end.Ship.X, end.Ship.Y));
        return list;
    }

    public List<FutureTrajectoryPoint> Project(ObjectMotionSnapshot predicted) =>
        ProjectInto(predicted, new List<FutureTrajectoryPoint>(FutureTrajectoryProjector.MaxSamplePoints));

    internal List<FutureTrajectoryPoint> ProjectInto(ObjectMotionSnapshot predicted, List<FutureTrajectoryPoint> points)
    {
        points.Clear();

        if (predicted.NavigationTargetX is not { } targetX ||
            predicted.NavigationTargetY is not { } targetY)
        {
            return points;
        }

        TracePass(predicted, targetX, targetY, points, FutureTrajectoryHorizonMs, null, 0, out _);
        return points;
    }

    // The engine coasts up to each turn tick. Arrival belongs to the swept segment before that turn.
    private static long? TracePass(ObjectMotionSnapshot predicted, double targetX, double targetY,
        List<FutureTrajectoryPoint> points, long horizon, ObjectMotionSnapshot? port, double radius, out bool zone)
    {
        zone = false;
        double x = predicted.X, y = predicted.Y, direction = predicted.Direction;
        int degrees = Math.Max(1, predicted.TurnStepDegrees);
        long interval = Math.Max(1, predicted.TurnStepIntervalMs);
        long dt = Math.Max(1, predicted.TurnStepRemainingMs);
        double? locked = predicted.NavigationLockedCourseDegrees;
        string? phase = predicted.NavigationPhase;
        double? escape = predicted.NavigationEscapeCourseDegrees, reserve = predicted.NavigationRequiredDepartureDistance;
        points.Add(new(x, y));
        for (long elapsed = 0; elapsed < horizon && points.Count < 20000;)
        {
            var (nx, ny) = AdvanceStraight(x, y, direction, predicted.SpeedKmS, dt);
            double? entry = NavigationWaypointMath.FirstEntry(x, y, nx, ny, targetX, targetY);
            if (port != null && radius > 0 &&
                NavigationWaypointMath.FirstEntry(x, y, nx, ny, port.X, port.Y, radius * 10) is double boundary &&
                (entry == null || boundary <= entry))
            {
                entry = boundary;
                zone = true;
            }
            if (entry is double fraction)
            {
                points.Add(new(x + (nx - x) * fraction, y + (ny - y) * fraction));
                return elapsed + (long)Math.Ceiling(dt * fraction - 1e-10);
            }
            x = nx;
            y = ny;
            elapsed += dt;
            points.Add(new(x, y));
            var step = NavigationWaypointMath.StagedStep(x, y, direction, predicted.SpeedKmS, targetX, targetY,
                degrees, predicted.NavigationAngularInertiaDegPerSec, interval, phase, locked, escape, reserve);
            locked = step.NextNavigationPhase == "Approach" ? null : step.LockedCourseDegrees ?? locked;
            phase = step.NextNavigationPhase ?? phase;
            escape = step.EscapeCourseDegrees ?? escape;
            reserve = step.RequiredDepartureDistance ?? reserve;
            direction = NormalizeDirection(direction + step.TurnDeltaDegrees);
            dt = interval;
            if (locked != null && phase is null or "Approach" && horizon > FutureTrajectoryHorizonMs)
                dt = Math.Max(interval, horizon - elapsed);
        }
        return null;
    }

    internal static RouteLine ProjectPass(FlightFrame frame, ApproachRoute pass,
        List<FutureTrajectoryPoint> points, long pursuitMs = 0)
    {
        double distance = pass.SpeedKmS * pursuitMs / 1000 + AppendPass(points, pass);
        var exit = ApproachLineCaptureMath.PredictPose(pass, pass.DurationMs + 2000);
        points.Add(new(exit.X, exit.Y));
        var final = frame.State with
        {
            Status = FlightStatus.Completed, Phase = "Completed", Axes = FlightAxes.None,
            Reason = null, PassRoute = null, PilotTargetMps = null, LeaderHeading = null, RemainingMs = 0,
            Slice = null, MeetingX = pass.TargetX, MeetingY = pass.TargetY
        };
        double remainingMs = pursuitMs + pass.DurationMs - pass.ElapsedMs;
        return new(points, null, final, new(distance, (long)Math.Ceiling(remainingMs - 1e-7)));
    }

    private static double AppendPass(List<FutureTrajectoryPoint> points, ApproachRoute route)
    {
        double boundaryMs = 0;
        double sampledMs = route.ElapsedMs;
        if (route.Profile != null)
        {
            // Cached burn prefixes are indexed in equal motion-time intervals.
            double burn = ApproachLineCaptureMath.BurnMs(route);
            double prefix = Math.Min(route.DurationMs, Math.Min(Math.Ceiling(burn), route.ElapsedMs + FutureTrajectoryHorizonMs));
            while (sampledMs < prefix)
            {
                sampledMs = Math.Min(prefix, sampledMs + ManeuverThrottleForecast.SampleMs);
                if (sampledMs >= route.DurationMs) break;
                var sample = ApproachLineCaptureMath.PredictPose(route, sampledMs);
                points.Add(new(sample.X, sample.Y));
            }
        }
        // A full 200 s prefix still needs a separate budget for the turn at arrival.
        int start = points.Count;
        ReadOnlySpan<double> lengths = stackalloc double[] { route.First, route.Second, route.Third };

        for (int segment = 0; segment < 3 && points.Count - start < FutureTrajectoryProjector.MaxSamplePoints; segment++)
        {
            double segmentDurationMs = route.SpeedKmS > 0
                ? lengths[segment] / (route.SpeedKmS * 10) * 1000
                : 0;
            double endMs = route.Profile is { } p
                ? segment == 0 ? p.FirstEndMs : segment == 1 ? p.SecondEndMs : route.AlignmentMs ?? p.EndMs
                : Math.Min(route.DurationMs, boundaryMs + segmentDurationMs);
            boundaryMs = Math.Max(boundaryMs, sampledMs);
            if (endMs <= boundaryMs)
            {
                boundaryMs = endMs;
                continue;
            }

            // Keep each curved sample within two degrees of the previous heading.
            int count = route.Type[segment] == 'S'
                ? 1
                : Math.Max(1, (int)Math.Ceiling((endMs - boundaryMs) / 1000 * route.TurnRate / 2));
            count = Math.Min(count, FutureTrajectoryProjector.MaxSamplePoints - (points.Count - start));
            for (int i = 1; i <= count; i++)
            {
                double timeMs = boundaryMs + (endMs - boundaryMs) * i / count;
                if (timeMs <= sampledMs || timeMs >= route.DurationMs) continue;
                var pose = ApproachLineCaptureMath.PredictPose(route, timeMs);
                points.Add(new(pose.X, pose.Y));
            }

            boundaryMs = endMs;
        }

        var endpointPose = ApproachLineCaptureMath.PredictPose(route, route.DurationMs);
        points.Add(new(endpointPose.X, endpointPose.Y));
        return ApproachLineCaptureMath.RemainingKm(route);
    }

    /// <summary>
    /// Display continuation after the finite manoeuvre. The physical route and its
    /// completion marker remain intact; forward flight follows the terminal course.
    /// </summary>
    internal List<FutureTrajectoryPoint> ProjectPlayerInto(ObjectMotionSnapshot predicted,
        List<FutureTrajectoryPoint> points, CameraState camera, int width, int height)
    {
        points = ProjectInto(predicted, points);
        if (points.Count == 0) return points;

        if (predicted.SpeedKmS <= 0) return points;

        var terminal = _displayPredictor.Predict(predicted, FutureTrajectoryHorizonMs);
        if (LinearMotionPredictor.IsLinear(terminal) || terminal.NavigationLockedCourseDegrees is not null)
            TrajectoryViewportGeometry.ExtendToEdge(points, terminal.NavigationLockedCourseDegrees ?? terminal.Direction, camera, width, height);
        return points;
    }
    private static (double X, double Y) AdvanceStraight(
        double x, double y, double directionDegrees, double speedKmS, long elapsedMs)
    {
        // Mirror of LinearMotionPredictor.AdvanceStraight (1 km/s = 10 world units/s).
        double distance = speedKmS * (elapsedMs / 1000.0) * 10.0;
        double angleRad = directionDegrees * Math.PI / 180.0;
        return (x + distance * Math.Sin(angleRad), y - distance * Math.Cos(angleRad));
    }

    private static double NormalizeDirection(double degrees)
    {
        double normalized = degrees % 360;
        return normalized < 0 ? normalized + 360 : normalized;
    }
}
