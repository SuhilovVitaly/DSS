using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Guidance keeps the observed speed. Pilot throttle is independent of the navigation order.</summary>
public static class PilotNavigation
{
    public static bool Supports(FlightRequest request) => request.Mode is FlightModes.Route or FlightModes.AlignTo or
        FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject or FlightModes.AutoDock or FlightModes.Escape ||
        request.Mode == FlightModes.Intercept && request.InterceptKind is "Match" or FlightRequest.CoastIntercept;

    public static bool IsDynamicIntercept(FlightRequest request) =>
        request is { Mode: FlightModes.Intercept, PilotSpeed: true, InterceptKind: FlightRequest.CoastIntercept };

    public static bool IsDynamicMeeting(FlightRequest request) =>
        request is { Mode: FlightModes.Intercept, PilotSpeed: true, InterceptKind: "Match" };

    public static bool UsesInterceptCourse(FlightRequest request) => IsDynamicIntercept(request) || IsDynamicMeeting(request);

    public static bool PreservesThrottle(FlightRequest request) => IsApproachTo(request) || UsesInterceptCourse(request);

    // Steering orders share the pilot's throttle. Only moving-contact guidance
    // needs the resumable curve sampling used by PreservesThrottle above.
    public static double? InheritedThrottle(FlightState? previous, FlightState next)
    {
        if (!next.Request.PilotSpeed || previous is not { Status: FlightStatus.Running } ||
            previous.ObjectId != next.ObjectId || previous.ModuleId != next.ModuleId)
            return next.PilotTargetMps;
        return previous.Request.Mode == FlightModes.SetSpeed ? previous.Request.SpeedMps : previous.PilotTargetMps;
    }

    private static double? PilotPreset(FlightFrame f) => f.Ship.SpeedHoldAccelerationKmS2 is double thrust
        ? thrust > 0 ? f.MaxSpeedKmS * 1000 : 0 : f.State.PilotTargetMps;

    public static FlightStep Step(FlightFrame f) => Step(f, null);

    // A forecast of the leg ends at the waypoint, even if the pilot's speed
    // order continues afterwards. Execution also integrates the remaining time.
    public static FlightStep ProjectGuidance(FlightFrame f) => Step(f, null, guidanceOnly: true);

    internal static FlightStep Step(FlightFrame f, MeetingForecast.Batch? batch, bool guidanceOnly = false)
    {
        if (f.State.Slice is not { } slice) return Integrate(f, batch, guidanceOnly);
        if (f.DeltaMs == 0) return new(f.Ship, f.State, 0, 0);
        f = f with { State = f.State with { Slice = null } };
        if (!PreservesThrottle(f.State.Request) || GuidanceSampling.Resume(f, slice, PilotPreset(f)) is not { } origin)
            return Integrate(f, batch, guidanceOnly);
        var step = Integrate(origin, batch, guidanceOnly, slice.PreviousTurn);
        return step with
        {
            DistanceKm = Math.Max(0, step.DistanceKm - slice.DistanceKm),
            UsedMs = Math.Max(0, step.UsedMs - slice.ElapsedMs)
        };
    }

    private static FlightStep Integrate(FlightFrame f, MeetingForecast.Batch? batch, bool guidanceOnly, MeetingTurnLock? priorTurn = null)
    {
        var ship = f.Ship;
        double? held = ship.SpeedHoldAccelerationKmS2;
        double? wanted = PilotPreset(f);
        if (wanted == null) return Guide(f);
        var preset = Math.Min(wanted.Value, f.MaxSpeedKmS * 1000);
        var plan = SpeedPlan.Create(ship.SpeedKmS, preset,
            f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);
        ship = ship with { SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false };
        long elapsed = 0;
        double distance = 0;
        var order = f.State;
        bool tracking = PreservesThrottle(order.Request);
        // Keep burn boundaries and the steering speed independent of the caller's frame.
        while (true)
        {
            var sample = tracking && elapsed > 0 ? SpeedPlan.Create(ship.SpeedKmS, preset,
                f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2) : plan;
            long offset = tracking ? 0 : elapsed;
            bool changing = sample.DurationMs - offset > (tracking ? 1e-6 : 0);
            long interval = 50 - (f.MotionTimeMs + elapsed) % 50;
            if (tracking && changing) interval = Math.Min(interval, (long)Math.Ceiling(sample.DurationMs - 1e-6));
            long dt = changing ? Math.Min(f.DeltaMs - elapsed, interval) : f.DeltaMs - elapsed;
            var next = sample.Sample(tracking ? ship : f.Ship, offset + dt);
            double mean = dt == 0 ? ship.SpeedKmS : (next.PathKm - (tracking ? 0 : distance)) * 1000 / dt;
            bool partial = tracking && changing && dt > 0 && dt < interval;
            if (partial) mean = sample.Sample(ship, interval).PathKm * 1000 / interval;
            var frame = f with
            {
                Ship = ship with { SpeedKmS = changing ? Math.Clamp(mean, 0, f.MaxSpeedKmS) : ship.SpeedKmS },
                Target = f.Target == null ? null : MeetingPlan.TargetAt(f, elapsed),
                State = order with { PilotTargetMps = null }, DeltaMs = dt, MotionTimeMs = f.MotionTimeMs + elapsed
            };
            var step = Guide(frame, changing, priorTurn, partial ? interval : dt, batch);
            if (changing && plan.Acceleration > 0 && dt > 0 && IsApproachTo(order.Request) &&
                step.State.PassRoute is { Track: not null } pass && pass.ElapsedMs == dt)
                step = LeadPassTurn(frame, step, pass, plan);
            bool reached = offset + dt >= sample.DurationMs - (tracking ? 1e-6 : 0);
            bool release = reached && f.Ship.SpeedHoldLatched;
            var before = ship;
            var previous = order;
            ship = step.Ship with
            {
                SpeedKmS = changing ? (reached ? sample.TargetKmS : next.Ship.SpeedKmS) : step.Ship.SpeedKmS,
                SpeedHoldAccelerationKmS2 = release ? null : held,
                SpeedHoldLatched = !release && f.Ship.SpeedHoldLatched
            };
            order = step.State with { PilotTargetMps = reached || step.State.Status != FlightStatus.Running ? null : f.State.PilotTargetMps };
            if (partial)
            {
                ship = GuidanceSampling.PartialPose(before, ship, order, step.DistanceKm, next.PathKm, dt, interval);
                step = step with { DistanceKm = next.PathKm };
                if (order.Status == FlightStatus.Running)
                {
                    var slice = GuidanceSampling.Capture(frame with { Ship = before, State = previous }, ship, step.DistanceKm, wanted);
                    order = order with { Slice = priorTurn == null ? slice : slice with { PreviousTurn = priorTurn } };
                }
            }
            priorTurn = null;
            distance += step.DistanceKm;
            if (!guidanceOnly && !reached && step.State.Status == FlightStatus.Completed)
            {
                // A short pass can finish before the throttle reaches its setpoint.
                // Continue straight through the remainder of the tick and keep the speed order alive.
                long remaining = f.DeltaMs - elapsed - dt;
                if (held != null)
                    return new(HoldMotion.Sample(ship, remaining), order, plan.Sample(f.Ship, f.DeltaMs).PathKm, elapsed + step.UsedMs);
                var throttle = new FlightState(order.Id, order.ObjectId, order.ModuleId,
                    new(FlightModes.SetSpeed, SpeedMps: plan.TargetKmS * 1000), Axes: FlightAxes.Speed,
                    SuspendedRoute: order.SuspendedRoute);
                var tail = FlightMotion.Step(f with { Ship = ship, State = throttle, DeltaMs = remaining })!;
                return tail with { DistanceKm = distance + tail.DistanceKm, UsedMs = f.DeltaMs };
            }
            if (step.State.Status != FlightStatus.Running || step.State.Phase == "PortReady" || elapsed + dt == f.DeltaMs)
                return new(ship, order, distance, elapsed + step.UsedMs);
            elapsed += dt;
        }
    }

    private static FlightStep Guide(FlightFrame f, bool changing = false, MeetingTurnLock? previous = null,
        long sampleMs = 0, MeetingForecast.Batch? batch = null)
    {
        var order = f.State;
        var request = order.Request;
        if (UsesInterceptCourse(request)) return TrackContact(f, intercept: true, changing, previous, sampleMs, batch);
        f = f with { State = order with { Reason = null } };
        if (request.Mode == FlightModes.AlignTo) return BearingPlan.Step(f);
        if (request.Mode == FlightModes.Route) return Route(f, changing);
        if (f.Target == null) return RangePlan.Lost(f, "target_lost");
        if (request.Mode is FlightModes.Intercept or FlightModes.AutoDock) return Approach(f, changing);
        if (request.Mode == FlightModes.Escape)
            return EscapePlan.Step(f);
        if (request.Mode == FlightModes.Follow)
        {
            double heading = f.Target.SpeedKmS > 0 ? f.Target.Direction : order.LeaderHeading ?? f.Target.Direction;
            f = f with { State = f.State with { LeaderHeading = heading } };
        }
        string phase = request.Mode switch
        {
            FlightModes.Follow => "Joining",
            FlightModes.OrbitObject => "OrbitEntry",
            _ => "Correcting"
        };
        double v = f.Ship.SpeedKmS, c = f.Target.SpeedKmS;
        if (v == 0) return Wait(f, "need_speed", phase);
        if (request.Mode == FlightModes.OrbitObject)
        {
            double r = request.DistanceKm!.Value;
            if (v <= c || (v + c) * (v + c) > r * v * f.TurnDegS * Math.PI / 180 + 1e-9)
                return Wait(f, "orbit_impossible", phase);
            return OrbitPlan.Step(f);
        }
        double bearing = ArrivalPlan.Bearing(f.Target.X - f.Ship.X, f.Target.Y - f.Ship.Y);
        double recession = c * Math.Cos((f.Target.Direction - bearing) * Math.PI / 180);
        if (recession > v && f.Target.Orbit == null && ArrivalPlan.Range(f.Ship, f.Target.X, f.Target.Y) > request.DistanceKm)
            return Wait(f, "target_fast", phase);
        return request.Mode == FlightModes.Follow ? FormationPlan.Step(f) : RangePlan.Step(f);
    }

    private static FlightStep Wait(FlightFrame f, string reason, string phase) =>
        new(HoldMotion.Sample(f.Ship, f.DeltaMs), f.State with
        {
            Phase = phase, Reason = reason, MeetingMs = null, MeetingX = null, MeetingY = null,
            HorizonMs = 600000
        }, f.Ship.SpeedKmS * f.DeltaMs / 1000, f.DeltaMs);

    private static FlightStep Route(FlightFrame f, bool changing)
    {
        var request = f.State.Request;
        if (IsApproachTo(request)) return request.Points[0].IsObject ? TrackContact(f, intercept: false) : DirectedPass(f);
        if (request.Points[^1].IsObject && f.Target == null) return RangePlan.Lost(f, "target_lost");
        long elapsed = 0;
        double distance = 0;
        var leg = f;
        while (true)
        {
            var state = leg.State;
            bool last = state.Index == request.Points.Length - 1;
            var point = request.Points[state.Index];
            FlightStep step;
            if (point.IsObject)
            {
                if (request.FinalMode is FlightFinal.Follow or FlightFinal.Dock)
                {
                    var next = request with
                    {
                        Mode = request.FinalMode == FlightFinal.Dock ? FlightModes.AutoDock : FlightModes.Follow,
                        Points = default, FinalMode = null
                    };
                    step = Guide(leg with { State = state with { Index = 0, Request = next, Phase = "Start" } }, changing);
                }
                else step = Approach(leg, changing);
            }
            else step = Coordinate(leg, last && request.FinalMode != FlightFinal.Pass, changing);
            distance += step.DistanceKm;
            elapsed += step.UsedMs;
            if (last || step.State.Status != FlightStatus.Completed)
                return step with { DistanceKm = distance, UsedMs = elapsed };
            leg = f with
            {
                State = RoutePlan.Select(state, state.Index + 1), Ship = step.Ship,
                Target = f.Target == null ? null : MeetingPlan.TargetAt(f, elapsed),
                MotionTimeMs = f.MotionTimeMs + elapsed, DeltaMs = f.DeltaMs - elapsed
            };
        }
    }

    public static bool IsApproachTo(FlightRequest request) =>
        request is { Mode: FlightModes.Route, PilotSpeed: true, FinalMode: FlightFinal.Pass } &&
        !request.Points.IsDefaultOrEmpty && request.Points.Length == 1 &&
        (request.Points[0].IsObject ? request.HeadingDeg == null :
            request.Points[0].IsCoordinate && request.HeadingDeg is >= 0 and < 360);

    private const long PassCheckMs = 1000;

    // The target may change course between snapshots. Keep the same geometry when
    // its measured position still agrees with the original constant-velocity track.
    private static bool OnTrack(ApproachRoute route, ObjectMotionSnapshot target, long deltaMs)
    {
        if (route.Track is not { } track) return false;
        double sinceCheck = route.ElapsedMs % PassCheckMs;
        double sliceMs = Math.Min(deltaMs, PassCheckMs - sinceCheck);
        if (sinceCheck != 0 && route.ElapsedMs + sliceMs < route.DurationMs) return true;
        if (Math.Abs(track.SpeedKmS - target.SpeedKmS) > 1e-8 ||
            Math.Abs(ArrivalPlan.Delta(route.TargetDirection, target.Direction)) > 1e-6) return false;
        var at = LinearMotionPredictor.PredictStraightPose(track.X, track.Y, route.TargetDirection, track.SpeedKmS, route.ElapsedMs);
        return Math.Abs(at.X - target.X) < 1e-5 && Math.Abs(at.Y - target.Y) < 1e-5;
    }

    // When a pass is not yet possible, fly toward the contact without declaring
    // a meeting. Keep the bearing until the next motion second, even when the
    // throttle integrator splits a turn into much shorter slices.
    internal static FlightStep Pursue(FlightFrame f, long untilCheck, string reason = "unreachable")
    {
        var ship = f.Ship;
        var target = f.Target!;
        double bearing = f.State.LeaderHeading ?? BearingPlan.Toward(ship, target.X, target.Y) ?? ship.Direction;
        double rate = Math.Clamp(ArrivalPlan.Delta(ship.Direction, bearing) * 1000 / untilCheck, -f.TurnDegS, f.TurnDegS);
        if (f.State.TurnLock is { } held && rate * held.Direction < 0) rate = 0;
        var pose = HoldMotion.SampleArc(ship.X, ship.Y, ship.SpeedKmS, ship.Direction, 0, rate, f.DeltaMs);
        var state = f.State with
        {
            Phase = IsDynamicMeeting(f.State.Request) ? "Closing" : IsDynamicIntercept(f.State.Request) ? "Intercept" : "Leg",
            Reason = reason,
            PassRoute = null, CoastCourse = null, MeetingMs = null, MeetingX = null, MeetingY = null,
            RemainingMs = untilCheck - f.DeltaMs, LeaderHeading = untilCheck == f.DeltaMs ? null : bearing
        };
        return new(ship with { X = pose.X, Y = pose.Y, Direction = pose.Direction }, state,
            ship.SpeedKmS * f.DeltaMs / 1000, f.DeltaMs);
    }

    private static bool HasTarget(FlightFrame f, string? id) =>
        f.Target is { } t && t.ObjectId == id &&
        double.IsFinite(t.SpeedKmS) && t.SpeedKmS >= 0 && double.IsFinite(t.Direction) &&
        double.IsFinite(ArrivalPlan.Range(f.Ship, t.X, t.Y));

    private static FlightStep TrackContact(FlightFrame f, bool intercept, bool changing = false,
        MeetingTurnLock? expired = null, long sampleMs = 0, MeetingForecast.Batch? batch = null)
    {
        string? id = intercept ? f.State.TargetId : f.State.Request.Points[0].ObjectId;
        if (!HasTarget(f, id))
            return RangePlan.Lost(f with { State = f.State with
            {
                PassRoute = null, CoastCourse = null, LeaderHeading = null, RemainingMs = 0, TurnLock = null,
                MeetingMs = null, MeetingX = null, MeetingY = null
            } }, "target_lost");
        bool meeting = IsDynamicMeeting(f.State.Request);
        bool tooFast = meeting && f.Target is { Orbit: null } contact && contact.SpeedKmS > (f.State.SpeedLimitKmS ?? f.MaxSpeedKmS);
        if (meeting && !changing && !tooFast && (f.State.Phase == "Matching" ||
            ArrivalPlan.Range(f.Ship, f.Target!.X, f.Target.Y) <= (f.State.Request.DistanceKm ?? 0) + .1))
            return FinishApproach(f, f.Ship, 0);
        if (f.Ship.SpeedKmS <= 0 || f.TurnDegS < 1)
            return Wait(f with { State = f.State with
            {
                PassRoute = null, CoastCourse = null, LeaderHeading = null, RemainingMs = 0, TurnLock = null
            } }, "need_speed", meeting ? "Closing" : intercept ? "Intercept" : "Leg");

        // Split coarse ticks at physical seconds measured from the start of the
        // curve. A different snapshot cadence must not change the steering decisions.
        var frame = f;
        long spent = 0;
        while (true)
        {
            var route = intercept ? null : PlanApproachTo(frame);
            long untilCheck = route == null && frame.State.RemainingMs is > 0 and <= PassCheckMs
                ? frame.State.RemainingMs : PassCheckMs - (long)(route?.ElapsedMs ?? 0) % PassCheckMs;
            long dt = Math.Min(frame.DeltaMs, untilCheck);
            if (meeting && frame.State.TurnLock is { } held) dt = Math.Min(dt, held.RemainingMs);
            var slice = frame with { DeltaMs = dt };
            var step = tooFast ? Pursue(slice, untilCheck) :
                intercept ? CoastIntercept.Step(slice, untilCheck, changing, sampleMs - spent, batch) :
                route == null ? Pursue(slice, untilCheck) : FollowPass(slice, route);
            if (meeting && step.State.Phase == "Matching")
                return FinishApproach(f, step.Ship, spent + step.UsedMs);
            if (meeting) step = CoastIntercept.AdvanceTurnLock(frame.State, step, expired);
            if (step.State.Status == FlightStatus.Completed)
            {
                long tail = frame.DeltaMs - dt;
                return new(HoldMotion.Sample(step.Ship, tail), step.State,
                    f.Ship.SpeedKmS * f.DeltaMs / 1000, spent + step.UsedMs);
            }
            spent += dt;
            // Reconsider both sides exactly at expiry, including at the end of a
            // tick. Remember the old side even if the locked tangent disappeared.
            expired = frame.State.TurnLock is { } previous && previous.RemainingMs == dt ? previous : null;
            if (expired != null)
                step = step with { State = step.State with { CoastCourse = null, LeaderHeading = null } };
            if (expired == null && dt < untilCheck)
                return step with { DistanceKm = f.Ship.SpeedKmS * spent / 1000, UsedMs = spent };
            frame = f with
            {
                State = step.State, Ship = step.Ship, Target = MeetingPlan.TargetAt(f, spent),
                MotionTimeMs = f.MotionTimeMs + spent, DeltaMs = f.DeltaMs - spent
            };
        }
    }

    // Stay on the original curve. Solving again from a rounded position on the middle arc
    // can select a different tangent or even reverse the turn.
    public static ApproachRoute? PlanApproachTo(FlightFrame f)
    {
        var s = f.Ship;
        int turn = (int)f.TurnDegS;
        if (s.SpeedKmS <= 0 || turn <= 0 || !IsApproachTo(f.State.Request)) return null;
        var point = f.State.Request.Points[0];
        if (point.IsObject && f.State is { LeaderHeading: not null, RemainingMs: > 0 and <= PassCheckMs }) return null;
        if (point.IsObject && !HasTarget(f, point.ObjectId)) return null;
        if (f.State.PassRoute is { } current && current.SpeedKmS == s.SpeedKmS && current.TurnRate == turn &&
            (point.IsObject
                ? OnTrack(current, f.Target!, f.DeltaMs)
                : current.Track == null && current.TargetX == point.X && current.TargetY == point.Y &&
                    current.TargetDirection == f.State.Request.HeadingDeg))
        {
            // A route paused while the pilot manoeuvred needs a new origin on resume.
            var at = ApproachLineCaptureMath.PredictPose(current, current.ElapsedMs);
            if (Math.Abs(at.X - s.X) < 1e-6 && Math.Abs(at.Y - s.Y) < 1e-6 &&
                Math.Abs(ArrivalPlan.Delta(at.Direction, s.Direction)) < 1e-7) return current;
        }
        if (point.IsObject) return AlignedPass(s, f.Target!, turn);
        return FixedPass(s, turn, point.X!.Value, point.Y!.Value, f.State.Request.HeadingDeg!.Value);
    }

    internal static ApproachRoute? AlignedPass(ObjectMotionSnapshot s, ObjectMotionSnapshot t, int turn, string? curveType = null)
    {
        var track = new ApproachTrack(t.X, t.Y, t.SpeedKmS);
        if (t.SpeedKmS == 0)
            return FixedPass(s, turn, t.X, t.Y, t.Direction) with { Track = track };
        var solution = ApproachPursuitMath.SolveInterceptFlyThroughPlan(s.X, s.Y, s.Direction, s.SpeedKmS,
            t.X, t.Y, t.Direction, t.SpeedKmS, turn, curveType);
        if (!solution.HasIntercept) return null;
        var path = solution.Plan;
        return new(s.X, s.Y, s.Direction, s.SpeedKmS, turn, path.Type, path.FirstRemainingUnits,
            path.SecondRemainingUnits, path.ThirdRemainingUnits, solution.TargetXAtIntercept,
            solution.TargetYAtIntercept, t.Direction, Track: track);
    }

    private static ApproachRoute FixedPass(ObjectMotionSnapshot s, int turn, double x, double y, double heading)
    {
        // On the final arc the two turning circles coincide. Computing a tangent between
        // nearly identical centres can turn sub-millimetre roundoff into an extra lap.
        double radius = s.SpeedKmS * 10 * 180 / (Math.PI * turn);
        double from = s.Direction * Math.PI / 180, to = heading * Math.PI / 180;
        double dx = radius * (Math.Cos(from) - Math.Cos(to));
        double dy = radius * (Math.Sin(from) - Math.Sin(to));
        for (int sign = -1; sign <= 1; sign += 2)
        {
            if (Math.Abs(x - s.X - sign * dx) > 1e-6 || Math.Abs(y - s.Y - sign * dy) > 1e-6) continue;
            double degrees = (sign * (heading - s.Direction) + 360) % 360;
            return new(s.X, s.Y, s.Direction, s.SpeedKmS, turn, sign < 0 ? "LSL" : "RSR",
                radius * degrees * Math.PI / 180, 0, 0, x, y, heading);
        }
        var path = ApproachPursuitMath.CreateFlyThroughPlan(s.X, s.Y, s.Direction, s.SpeedKmS, x, y, heading, turn);
        return new(s.X, s.Y, s.Direction, s.SpeedKmS, turn, path.Type, path.FirstRemainingUnits,
            path.SecondRemainingUnits, path.ThirdRemainingUnits, x, y, heading);
    }

    // The radius grows under thrust. Following the instantaneous tangent until
    // the very last turn can leave no room to reach the target heading.
    private static FlightStep LeadPassTurn(FlightFrame f, FlightStep step, ApproachRoute pass, SpeedPlan throttle)
    {
        var target = f.Target!;
        var ship = f.Ship;
        // Only assist a final tangent within half a turn of contact. Once inside
        // the margin, follow the exact pass all the way through the crossing.
        const double marginMs = PassCheckMs / 2.0;
        double halfTurnMs = 180.0 / pass.TurnRate * 1000;
        if (pass.Type[1] != 'S' || pass.DurationMs <= marginMs || pass.DurationMs >= halfTurnMs ||
            target.SpeedKmS >= ship.SpeedKmS || target.SpeedKmS == 0) return step;

        // Aim to join the track half a check early at the projected turn radius.
        // This is only a steering reference. Leave the actual crossing, speed
        // and constant-speed preview to the ordinary pass solver.
        double speed = Math.Min(throttle.TargetKmS, ship.SpeedKmS + throttle.Acceleration * pass.DurationMs / 1000);
        double offset = (speed - target.SpeedKmS) * (marginMs / 1000) * 10;
        double heading = target.Direction * Math.PI / 180;
        var behind = target with
        {
            X = target.X - offset * Math.Sin(heading),
            Y = target.Y + offset * Math.Cos(heading)
        };
        var lead = AlignedPass(ship with { SpeedKmS = speed }, behind, pass.TurnRate);
        if (lead == null || lead.DurationMs >= pass.DurationMs || lead.DurationMs <= f.DeltaMs) return step;

        // Apply only the turn over this slice, travelling the true integrated
        // distance. Never persist the virtual target as an active pass.
        var pose = ApproachLineCaptureMath.PredictPose(lead, f.DeltaMs);
        double scale = ship.SpeedKmS / speed;
        return step with
        {
            Ship = ship with
            {
                X = ship.X + (pose.X - ship.X) * scale,
                Y = ship.Y + (pose.Y - ship.Y) * scale,
                Direction = pose.Direction
            },
            State = step.State with { PassRoute = null }
        };
    }

    private static FlightStep DirectedPass(FlightFrame f)
    {
        if (PlanApproachTo(f) is not { } route)
            return Wait(f with { State = f.State with { PassRoute = null } }, "need_speed", "Leg");
        return FollowPass(f, route);
    }

    private static FlightStep FollowPass(FlightFrame f, ApproachRoute route)
    {
        // PredictPose integrates any time left after crossing on the terminal heading.
        double elapsed = route.ElapsedMs + f.DeltaMs;
        var pose = ApproachLineCaptureMath.PredictPose(route, elapsed);
        var ship = f.Ship with { X = pose.X, Y = pose.Y, Direction = pose.Direction };
        bool done = elapsed + 1e-7 >= route.DurationMs;
        var state = f.State with
        {
            Phase = done ? "Completed" : "Leg", Reason = null,
            PassRoute = done ? null : route with { ElapsedMs = elapsed },
            Status = done ? FlightStatus.Completed : FlightStatus.Running,
            Axes = done ? FlightAxes.None : FlightAxes.Both
        };
        return new(ship, state, ship.SpeedKmS * f.DeltaMs / 1000,
            done ? (long)Math.Ceiling(route.DurationMs - route.ElapsedMs - 1e-7) : f.DeltaMs);
    }

    private static FlightStep Coordinate(FlightFrame f, bool stop, bool changing)
    {
        var s = f.Ship;
        var state = f.State;
        double x = state.X!.Value, y = state.Y!.Value;
        bool near = stop && state.Request.FinalMode == FlightFinal.Near;
        string phase = near ? "Closing" : stop ? "Cruise" : "Leg";
        double radius = near ? state.Request.DistanceKm!.Value : 0;
        double range = ArrivalPlan.Range(s, x, y);
        double v = s.SpeedKmS;
        bool manual = near && state.Request.RadiusSource == "Manual";
        bool inRange = manual ? Math.Abs(range - radius) <= RangePlan.Tolerance(radius) + 1e-9 : range <= radius + .1;
        if (v == 0 && !inRange) return Wait(f, "need_speed", phase);
        var target = new ObjectMotionSnapshot("point", x, y, 0, 0);
        var path = v == 0 || range <= radius + .000001 ? default(CoastIntercept.Path) :
            CoastIntercept.FindPath(f with { Target = target }, 0, long.MaxValue);
        if (path == null) return Wait(f, "horizon", phase);
        double km = Math.Max(0, (path.Value.ExactMs ?? path.Value.ArrivalMs) * v / 1000 - radius);
        if (manual && range < radius && v > 0)
        {
            // From inside the requested circle, coast to the forward intersection
            // of the current heading and the circle, braking before the exit.
            double angle = s.Direction * Math.PI / 180;
            double along = ((x - s.X) * Math.Sin(angle) - (y - s.Y) * Math.Cos(angle)) / 10;
            km = along + Math.Sqrt(along * along + (radius - range) * (radius + range));
        }
        double braking = stop && !changing ? v * v / (2 * f.BrakeKmS2) : 0;
        // Pilot thrust takes priority. Never pin a moving ship to a stop waypoint
        // or discard part of its travel while the throttle is changing.
        if (braking > km + .1 || stop && changing && v * f.DeltaMs / 1000 > km + 1e-9)
            return Wait(f, "braking_distance", phase);
        double coast = v == 0 ? 0 : 1000 * Math.Max(0, km - braking) / v;
        double brake = braking == 0 ? 0 : 1000 * v / f.BrakeKmS2;
        double duration = coast + brake;
        long used = Math.Min(f.DeltaMs, (long)Math.Ceiling(duration - 1e-7));
        double slowing = Math.Clamp(used - coast, 0, brake) / 1000;
        double travelled = v * Math.Min(used, duration) / 1000 - .5 * f.BrakeKmS2 * slowing * slowing;
        var ship = path.Value.At(s, v == 0 ? 0 : 1000 * travelled / v) with
        {
            SpeedKmS = slowing > 0 ? Math.Max(0, v - f.BrakeKmS2 * slowing) : v
        };
        bool done = used + 1e-7 >= duration && (!stop || !changing);
        if (done && stop)
        {
            ship = ship with { SpeedKmS = 0 };
            if (manual && Math.Abs(ArrivalPlan.Range(ship, x, y) - radius) > RangePlan.Tolerance(radius) + 1e-9)
                return new(ship, state with { Phase = phase, Reason = "need_speed" }, travelled, used);
        }
        if (done && !stop && state.Index == state.Request.Points.Length - 1)
        {
            double remainder = Math.Max(0, f.DeltaMs - duration);
            ship = HoldMotion.Sample(ship, remainder);
            travelled += v * remainder / 1000;
        }
        return new(ship, state with
        {
            Status = done ? FlightStatus.Completed : FlightStatus.Running,
            Phase = done ? "Completed" : slowing > 0 && !near ? "Brake" : phase,
            Axes = done ? FlightAxes.None : FlightAxes.Both,
            ErrorKm = range - radius
        }, travelled, used);
    }

    internal static double MatchingRadius(FlightFrame f)
    {
        double relative = VelocityPlan.Relative(f.Ship, f.Target!);
        return (f.State.Request.DistanceKm ?? 0) + Math.Max(.1, relative * relative / (2 * f.BrakeKmS2));
    }

    private static FlightStep Approach(FlightFrame f, bool changing)
    {
        bool dock = f.State.Request.Mode == FlightModes.AutoDock;
        var target = f.Target!;
        double v = f.Ship.SpeedKmS;
        double radius = dock ? f.State.DockRangeKm : MatchingRadius(f);
        string phase = dock ? "PortApproach" : "Closing";
        long used = 0;
        var ship = f.Ship;
        if (changing || f.State.Phase != "Matching" && ArrivalPlan.Range(ship, target.X, target.Y) > radius)
        {
            if (v == 0) return Wait(f, "need_speed", phase);
            long horizon = dock ? Math.Max(600000, (long)Math.Min(86400000, 3000 * ArrivalPlan.Range(ship, target.X, target.Y) / v)) : 600000;
            var path = CoastIntercept.FindPath(f, 0, horizon);
            if (path == null) return Wait(f, "unreachable", phase);
            long entry = changing ? long.MaxValue : CoastIntercept.FirstEntry(f, path.Value, 10 * radius);
            used = Math.Min(entry, f.DeltaMs);
            ship = path.Value.At(ship, used);
            if (used < entry) return new(ship, f.State with { Phase = phase }, v * used / 1000, used);
        }
        return FinishApproach(f, ship, used);
    }

    private static FlightStep FinishApproach(FlightFrame f, ObjectMotionSnapshot ship, long used)
    {
        bool dock = f.State.Request.Mode == FlightModes.AutoDock;
        if (IsDynamicMeeting(f.State.Request))
            f = f with { State = f.State with
            {
                Reason = null, CoastCourse = null, RemainingMs = 0, LeaderHeading = null, TurnLock = null,
                MeetingMs = null, MeetingX = null, MeetingY = null
            } };
        var final = f with
        {
            Ship = ship, Target = MeetingPlan.TargetAt(f, used),
            MotionTimeMs = f.MotionTimeMs + used, DeltaMs = f.DeltaMs - used
        };
        var result = dock ? DockPlan.Step(final) : RendezvousPlan.Step(final);
        if (result.State.Status == FlightStatus.Failed) return Wait(f, result.State.Reason!, dock ? "PortApproach" : "Closing");
        return result with
        {
            State = result.State.Status == FlightStatus.Running && result.State.Phase != "PortReady"
                ? result.State with { Phase = "Matching" } : result.State,
            DistanceKm = f.Ship.SpeedKmS * used / 1000 + result.DistanceKm, UsedMs = used + result.UsedMs
        };
    }
}
