using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Guidance keeps the observed speed. Pilot throttle is independent of the navigation order.</summary>
public static partial class PilotNavigation
{
    public static bool Supports(FlightRequest request) => request.Mode is FlightModes.Route or FlightModes.AlignTo or
        FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject or FlightModes.AutoDock or FlightModes.Escape ||
        request.Mode == FlightModes.Intercept && request.InterceptKind is "Match" or FlightRequest.CoastIntercept;

    public static bool IsDynamicIntercept(FlightRequest request) =>
        request is { Mode: FlightModes.Intercept, PilotSpeed: true, InterceptKind: FlightRequest.CoastIntercept };

    public static bool IsDynamicMeeting(FlightRequest request) =>
        request is { Mode: FlightModes.Intercept, PilotSpeed: true, InterceptKind: "Match" };

    public static bool UsesInterceptCourse(FlightRequest request) => IsDynamicIntercept(request) || IsDynamicMeeting(request);

    public static bool PreservesThrottle(FlightRequest request) =>
        IsApproachTo(request) || UsesInterceptCourse(request) || request is { Mode: FlightModes.AutoDock or FlightModes.Escape, PilotSpeed: true };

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
        if (IsApproachTo(f.State.Request))
            return StepApproach(f.State.Slice == null ? f : f with { State = f.State with { Slice = null } }, guidanceOnly);
        if (IsDynamicMeeting(f.State.Request) && (f.State.PassRoute != null ||
            f.State.PilotTargetMps != null && (f.State.Phase == "Start" || f.MotionTimeMs % PassCheckMs == 0)))
        {
            f = PrepareMeeting(f);
            if (f.State.PassRoute is { } entry) return FlyMeetingEntry(f, entry);
        }
        if (f.State.Slice is not { } slice) return Integrate(f, batch, guidanceOnly);
        if (f.DeltaMs == 0) return new(f.Ship, f.State, 0, 0);
        f = f with { State = f.State with { Slice = null } };
        bool near = f.State.Request is { Mode: FlightModes.Route, FinalMode: FlightFinal.Near } &&
            f.State.Phase is "Matching" or "Closing" && slice.PresetMps == null;
        if (!(near || PreservesThrottle(f.State.Request) || GuidanceSampling.Continuous(f.State.Request)) ||
            GuidanceSampling.Resume(f, slice, PilotPreset(f)) is not { } origin)
            return Integrate(f, batch, guidanceOnly);
        // Closing samples precede the matching budget. Only matching consumes it.
        if (near && f.State.Phase == "Closing")
            origin = origin with { State = origin.State with { HorizonMs = f.State.HorizonMs } };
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
        bool tracking = PreservesThrottle(order.Request) || GuidanceSampling.Continuous(order.Request);
        // Keep burn boundaries and the steering speed independent of the caller's frame.
        while (true)
        {
            // Retry an uncommitted burn on the same physical seconds in a
            // single long update and across many short updates.
            if (elapsed > 0 && held == null && order.PilotTargetMps != null && IsDynamicMeeting(order.Request) &&
                (f.MotionTimeMs + elapsed) % PassCheckMs == 0 && f.Target != null)
            {
                var current = PrepareMeeting(f with
                {
                    State = order, Ship = ship, Target = MeetingPlan.TargetAt(f, elapsed),
                    MotionTimeMs = f.MotionTimeMs + elapsed, DeltaMs = f.DeltaMs - elapsed
                });
                if (current.State.PassRoute != null || current.State.PilotTargetMps == null)
                {
                    var tail = current.State.PassRoute is { } curve ? FlyMeetingEntry(current, curve) : Guide(current);
                    return tail with { UsedMs = elapsed + tail.UsedMs, DistanceKm = distance + tail.DistanceKm };
                }
            }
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
            order = step.State with
            {
                PilotTargetMps = reached || step.State.Status != FlightStatus.Running ? null : f.State.PilotTargetMps,
                // During a burn the 50 ms integrator owns the sample, including
                // a potentially shorter interval ending at the speed setpoint.
                Slice = changing && GuidanceSampling.Continuous(order.Request) ? null : step.State.Slice
            };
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
        if (UsesInterceptCourse(request)) return TrackContact(f, changing, previous, sampleMs, batch);
        if (request.Mode == FlightModes.Route) return Route(f, changing);
        f = f with { State = order with { Reason = null } };
        if (request.Mode == FlightModes.AlignTo) return BearingPlan.Step(f);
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
        if (c > v && f.Target.Orbit == null) return TrackFasterTarget(f, phase);
        return request.Mode == FlightModes.Follow ? FormationPlan.Step(f) : RangePlan.Step(f);
    }

    // Recession can change sign during a turn. Decide on controller boundaries
    // and replay a partial observation from the same starting pose.
    private static FlightStep TrackFasterTarget(FlightFrame f, string phase)
    {
        long elapsed = 0;
        double distance = 0;
        var current = f;
        while (true)
        {
            var t = current.Target!;
            var ship = current.Ship;
            double bearing = ArrivalPlan.Bearing(t.X - ship.X, t.Y - ship.Y);
            double recession = t.SpeedKmS * Math.Cos((t.Direction - bearing) * Math.PI / 180);
            long interval = 100 - current.MotionTimeMs % 100;
            long dt = Math.Min(interval, f.DeltaMs - elapsed);
            var sample = current with { DeltaMs = dt };
            var step = recession > ship.SpeedKmS && ArrivalPlan.Range(ship, t.X, t.Y) > f.State.Request.DistanceKm
                ? Wait(sample, "target_fast", phase)
                : f.State.Request.Mode == FlightModes.Follow ? FormationPlan.Step(sample) : RangePlan.Step(sample);
            distance += step.DistanceKm;
            elapsed += step.UsedMs;
            if (elapsed == f.DeltaMs || step.State.Status != FlightStatus.Running)
            {
                if (dt > 0 && dt < interval && step.State.Reason == "target_fast" && step.State.Status == FlightStatus.Running)
                    step = step with { State = step.State with { Slice = GuidanceSampling.Capture(sample, step.Ship, step.DistanceKm, null) } };
                return step with { UsedMs = elapsed, DistanceKm = distance };
            }
            current = current with { State = step.State with { Reason = null }, Ship = step.Ship,
                Target = MeetingPlan.TargetAt(f, elapsed), MotionTimeMs = f.MotionTimeMs + elapsed };
        }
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
                else step = ApproachRange(leg with { State = state with { Reason = null } }, changing);
            }
            else step = Coordinate(leg, last && request.FinalMode != FlightFinal.Pass, changing);
            distance += step.DistanceKm;
            elapsed += step.UsedMs;
            if (last || step.State.Status != FlightStatus.Completed)
                return step with { DistanceKm = distance, UsedMs = elapsed };
            leg = f with
            {
                State = RoutePlan.Select(state with { BrakeArc = null, Reason = null }, state.Index + 1), Ship = step.Ship,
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

    private static FlightStep TrackContact(FlightFrame f, bool changing = false,
        MeetingTurnLock? expired = null, long sampleMs = 0, MeetingForecast.Batch? batch = null)
    {
        string? id = f.State.TargetId;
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
            } }, "need_speed", meeting ? "Closing" : "Intercept");

        // Split coarse ticks at physical seconds measured from the start of the
        // curve. A different snapshot cadence must not change the steering decisions.
        var frame = f;
        long spent = 0;
        while (true)
        {
            long untilCheck = frame.State.RemainingMs is > 0 and <= PassCheckMs
                ? frame.State.RemainingMs : PassCheckMs;
            long dt = Math.Min(frame.DeltaMs, untilCheck);
            if (meeting && frame.State.TurnLock is { } held) dt = Math.Min(dt, held.RemainingMs);
            var slice = frame with { DeltaMs = dt };
            var step = tooFast ? Pursue(slice, untilCheck) :
                CoastIntercept.Step(slice, untilCheck, changing, sampleMs - spent, batch);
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

    private static FlightStep Coordinate(FlightFrame f, bool stop, bool changing)
    {
        // A missed braking point is temporary. Coast only until the next
        // physical check, even when a fast-forward frame spans many checks.
        long elapsed = 0;
        var current = f;
        while (true)
        {
            long interval = 100 - current.MotionTimeMs % 100;
            var sample = current with { State = current.State with { Reason = null } };
            bool waiting = !changing && current.State.Reason == "braking_distance" && interval < 100;
            var step = waiting ? Wait(sample, "braking_distance", current.State.Phase) : FlyCoordinate(sample, stop, changing);
            if (changing || step.State.Reason != "braking_distance" || current.DeltaMs <= interval)
                return step with { UsedMs = elapsed + step.UsedMs,
                    DistanceKm = f.Ship.SpeedKmS * elapsed / 1000 + step.DistanceKm };
            elapsed += interval;
            current = f with { Ship = HoldMotion.Sample(f.Ship, elapsed), State = step.State,
                MotionTimeMs = f.MotionTimeMs + elapsed, DeltaMs = f.DeltaMs - elapsed };
        }
    }

    private static FlightStep FlyCoordinate(FlightFrame f, bool stop, bool changing)
    {
        var s = f.Ship;
        var previous = f.State.BrakeArc;
        if (previous != null) f = f with { State = f.State with { BrakeArc = null } };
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
        double braking = stop && !changing ? v * v / (2 * f.BrakeKmS2) : 0;
        var arc = !changing ? ContinueStop(f, previous, radius) : null;
        var path = arc ?? (v == 0 || range <= radius + .000001 ? default(CoastIntercept.Path) :
            CoordinatePath(f, x, y, !stop && !changing));
        if (path == null) return Wait(f, "horizon", phase);
        double km = arc != null ? previous!.DistanceKm : WaypointDistance(s, path.Value, x, y, radius);
        if (arc == null && manual && range < radius && v > 0)
        {
            // From inside the requested circle, coast to the forward intersection
            // of the current heading and the circle, braking before the exit.
            double angle = s.Direction * Math.PI / 180;
            double along = ((x - s.X) * Math.Sin(angle) - (y - s.Y) * Math.Cos(angle)) / 10;
            km = along + Math.Sqrt(along * along + (radius - range) * (radius + range));
        }
        // A mission accepts the entire zone. The boundary may be too close
        // to stop on it while full braking still leaves us safely inside.
        if (near && braking > km)
        {
            var end = path.Value.At(s, 1000 * braking / v);
            double error = ArrivalPlan.Range(end, x, y) - radius;
            if (manual ? Math.Abs(error) <= RangePlan.Tolerance(radius) : error <= 0)
                km = braking;
        }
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
            ErrorKm = range - radius,
            BrakeArc = !done && !changing && v > 0 && (arc != null || path.Value.TurnMs > 0)
                ? RemainingArc(path.Value, v, km, travelled) : null
        }, travelled, used);
    }

    internal static double MatchingRadius(FlightFrame f)
    {
        double relative = VelocityPlan.Relative(f.Ship, f.Target!);
        return (f.State.Request.DistanceKm ?? 0) + Math.Max(.1, relative * relative / (2 * f.BrakeKmS2));
    }

    private static FlightStep ApproachRange(FlightFrame f, bool changing)
    {
        if (changing || f.State.Phase == "Matching") return Approach(f, changing);
        long elapsed = 0;
        double distance = 0;
        var current = f;
        while (true)
        {
            long interval = 100 - current.MotionTimeMs % 100;
            long dt = Math.Min(interval, f.DeltaMs - elapsed);
            var sample = current with { DeltaMs = dt };
            var step = Approach(sample, false);
            if (step.State.Reason != null || step.State.Phase != "Closing")
            {
                // Matching has its own sampling and uses the exact entry time.
                if (current.DeltaMs > dt) step = Approach(current, false);
                return step with { UsedMs = elapsed + step.UsedMs, DistanceKm = distance + step.DistanceKm };
            }
            distance += step.DistanceKm;
            elapsed += dt;
            if (elapsed == f.DeltaMs)
            {
                var slice = dt > 0 && dt < interval ? GuidanceSampling.Capture(sample, step.Ship, step.DistanceKm, null) : null;
                return step with { State = step.State with { Slice = slice }, UsedMs = elapsed, DistanceKm = distance };
            }
            current = f with { State = step.State, Ship = step.Ship, Target = MeetingPlan.TargetAt(f, elapsed),
                MotionTimeMs = f.MotionTimeMs + elapsed, DeltaMs = f.DeltaMs - elapsed };
        }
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
            long horizon = dock ? PortHorizonMs(f) : 600000;
            var path = CoastIntercept.FindPath(f, 0, horizon);
            if (path == null) return Wait(f, "unreachable", phase);
            long entry = changing ? long.MaxValue : CoastIntercept.FirstEntry(f, path.Value, 10 * radius);
            used = Math.Min(entry, f.DeltaMs);
            ship = path.Value.At(ship, used);
            if (used < entry) return new(ship, f.State with { Phase = phase }, v * used / 1000, used);
        }
        return FinishApproach(f, ship, used);
    }

    private static FlightStep FinishApproach(FlightFrame f, ObjectMotionSnapshot ship, long used, double? prefixKm = null)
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
            DistanceKm = (prefixKm ?? f.Ship.SpeedKmS * used / 1000) + result.DistanceKm, UsedMs = used + result.UsedMs
        };
    }
}
