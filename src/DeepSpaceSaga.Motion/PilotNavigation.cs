using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Guidance keeps the observed speed. Pilot throttle is independent of the navigation order.</summary>
public static class PilotNavigation
{
    public static bool Supports(FlightRequest request) => request.Mode is FlightModes.Route or FlightModes.AlignTo or
        FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject or FlightModes.AutoDock or FlightModes.Escape ||
        request.Mode == FlightModes.Intercept && request.InterceptKind is "Match" or FlightRequest.CoastIntercept;

    public static FlightStep Step(FlightFrame f)
    {
        var ship = f.Ship;
        double? held = ship.SpeedHoldAccelerationKmS2;
        double? wanted = held is double thrust ? thrust > 0 ? f.MaxSpeedKmS * 1000 : 0 : f.State.PilotTargetMps;
        if (wanted == null) return Guide(f);
        var plan = SpeedPlan.Create(ship.SpeedKmS, Math.Min(wanted.Value, f.MaxSpeedKmS * 1000),
            f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);
        ship = ship with { SpeedHoldAccelerationKmS2 = null, SpeedHoldLatched = false };
        long elapsed = 0;
        double distance = 0;
        var order = f.State;
        // Integrate the pilot's acceleration only during execution. Each steering sample
        // uses the speed actually travelled over that slice, never the requested preset.
        while (true)
        {
            long dt = Math.Min(f.DeltaMs - elapsed, 50 - (f.MotionTimeMs + elapsed) % 50);
            if (elapsed >= plan.DurationMs) dt = f.DeltaMs - elapsed;
            var next = plan.Sample(f.Ship, elapsed + dt);
            double mean = dt == 0 ? ship.SpeedKmS : (next.PathKm - distance) * 1000 / dt;
            bool changing = elapsed < plan.DurationMs;
            var frame = f with
            {
                Ship = ship with { SpeedKmS = changing ? Math.Clamp(mean, 0, f.MaxSpeedKmS) : ship.SpeedKmS },
                Target = f.Target == null ? null : MeetingPlan.TargetAt(f, elapsed),
                State = order with { PilotTargetMps = null }, DeltaMs = dt, MotionTimeMs = f.MotionTimeMs + elapsed
            };
            var step = Guide(frame, changing);
            bool reached = elapsed + dt >= plan.DurationMs;
            bool release = reached && f.Ship.SpeedHoldLatched;
            ship = step.Ship with
            {
                SpeedKmS = changing ? next.Ship.SpeedKmS : step.Ship.SpeedKmS,
                SpeedHoldAccelerationKmS2 = release ? null : held,
                SpeedHoldLatched = !release && f.Ship.SpeedHoldLatched
            };
            order = step.State with { PilotTargetMps = reached || step.State.Status != FlightStatus.Running ? null : f.State.PilotTargetMps };
            distance += step.DistanceKm;
            if (!reached && step.State.Status == FlightStatus.Completed && IsApproachTo(f.State.Request))
            {
                // A short pass can finish before the throttle reaches its setpoint.
                // Continue straight through the remainder of the tick and keep the speed order alive.
                long remaining = f.DeltaMs - elapsed - dt;
                if (held != null)
                    return new(HoldMotion.Sample(ship, remaining), order, plan.Sample(f.Ship, f.DeltaMs).PathKm, elapsed + step.UsedMs);
                var throttle = new FlightState(order.Id, order.ObjectId, order.ModuleId,
                    new(FlightModes.SetSpeed, SpeedMps: plan.TargetKmS * 1000), Axes: FlightAxes.Speed);
                var tail = FlightMotion.Step(f with { Ship = ship, State = throttle, DeltaMs = remaining })!;
                return tail with { DistanceKm = distance + tail.DistanceKm, UsedMs = f.DeltaMs };
            }
            if (step.State.Status != FlightStatus.Running || step.State.Phase == "PortReady" || elapsed + dt == f.DeltaMs)
                return new(ship, order, distance, elapsed + step.UsedMs);
            elapsed += dt;
        }
    }

    private static FlightStep Guide(FlightFrame f, bool changing = false)
    {
        var order = f.State;
        var request = order.Request;
        f = f with { State = order with { Reason = null } };
        if (request.Mode == FlightModes.AlignTo) return BearingPlan.Step(f);
        if (request.Mode == FlightModes.Route) return Route(f, changing);
        if (f.Target == null) return RangePlan.Lost(f, "target_lost");
        if (request.Mode == FlightModes.Intercept && request.InterceptKind == FlightRequest.CoastIntercept)
        {
            var step = CoastIntercept.Step(f);
            return step.State.Status == FlightStatus.Failed ? Wait(f, step.State.Reason!, "Intercept") : step;
        }
        if (request.Mode is FlightModes.Intercept or FlightModes.AutoDock) return Approach(f, changing);
        if (request.Mode == FlightModes.Escape)
            return f.Ship.SpeedKmS == 0 ? Wait(f, "need_speed", "Start") : EscapePlan.Step(f);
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
        if (IsApproachTo(request)) return DirectedPass(f);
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
        request is { Mode: FlightModes.Route, PilotSpeed: true, FinalMode: FlightFinal.Pass, HeadingDeg: >= 0 and < 360 } &&
        !request.Points.IsDefaultOrEmpty && request.Points.Length == 1 && request.Points[0].IsCoordinate;

    // Stay on the original curve. Solving again from a rounded position on the middle arc
    // can select a different tangent or even reverse the turn.
    public static ApproachRoute? PlanApproachTo(FlightFrame f)
    {
        var s = f.Ship;
        int turn = (int)f.TurnDegS;
        if (s.SpeedKmS <= 0 || turn <= 0 || !IsApproachTo(f.State.Request)) return null;
        var point = f.State.Request.Points[0];
        double x = point.X!.Value, y = point.Y!.Value, heading = f.State.Request.HeadingDeg!.Value;
        if (f.State.PassRoute is { } current && current.SpeedKmS == s.SpeedKmS && current.TurnRate == turn &&
            current.TargetX == x && current.TargetY == y && current.TargetDirection == heading)
        {
            // A route paused while the pilot manoeuvred needs a new origin on resume.
            var at = ApproachLineCaptureMath.PredictPose(current, current.ElapsedMs);
            if (Math.Abs(at.X - s.X) < 1e-6 && Math.Abs(at.Y - s.Y) < 1e-6 &&
                Math.Abs(ArrivalPlan.Delta(at.Direction, s.Direction)) < 1e-7) return current;
        }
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
                radius * degrees * Math.PI / 180, 0, 0, x, y, heading, 0, 0);
        }
        var path = ApproachPursuitMath.CreateFlyThroughPlan(s.X, s.Y, s.Direction, s.SpeedKmS, x, y, heading, turn);
        return new(s.X, s.Y, s.Direction, s.SpeedKmS, turn, path.Type, path.FirstRemainingUnits,
            path.SecondRemainingUnits, path.ThirdRemainingUnits, x, y, heading, 0, 0);
    }

    private static FlightStep DirectedPass(FlightFrame f)
    {
        if (PlanApproachTo(f) is not { } route)
            return Wait(f with { State = f.State with { PassRoute = null } }, "need_speed", "Leg");
        // PredictPose integrates any time left after crossing on the terminal heading.
        double elapsed = route.ElapsedMs + f.DeltaMs;
        var pose = ApproachLineCaptureMath.PredictPose(route, elapsed);
        var ship = f.Ship with { X = pose.X, Y = pose.Y, Direction = pose.Direction };
        bool done = elapsed + 1e-7 >= route.DurationMs;
        var state = f.State with
        {
            Phase = done ? "Completed" : "Leg",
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
        if (v == 0 && range > radius + .1) return Wait(f, "need_speed", phase);
        var target = new ObjectMotionSnapshot("point", x, y, 0, 0);
        var path = v == 0 || range <= radius + .000001 ? default(CoastIntercept.Path) :
            CoastIntercept.FindPath(f with { Target = target }, 0, long.MaxValue);
        if (path == null) return Wait(f, "horizon", phase);
        double km = Math.Max(0, (path.Value.ExactMs ?? path.Value.ArrivalMs) * v / 1000 - radius);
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
        if (done && stop) ship = ship with { SpeedKmS = 0 };
        if (done && !stop && state.Index == state.Request.Points.Length - 1)
        {
            ship = HoldMotion.Sample(ship, f.DeltaMs - used);
            travelled += v * (f.DeltaMs - used) / 1000;
        }
        return new(ship, state with
        {
            Status = done ? FlightStatus.Completed : FlightStatus.Running,
            Phase = done ? "Completed" : slowing > 0 && !near ? "Brake" : phase,
            Axes = done ? FlightAxes.None : FlightAxes.Both,
            ErrorKm = range - radius
        }, travelled, used);
    }

    private static FlightStep Approach(FlightFrame f, bool changing)
    {
        bool dock = f.State.Request.Mode == FlightModes.AutoDock;
        var target = f.Target!;
        double v = f.Ship.SpeedKmS;
        double relative = VelocityPlan.Relative(f.Ship, target);
        double radius = dock ? f.State.DockRangeKm :
            (f.State.Request.DistanceKm ?? 0) + Math.Max(.1, relative * relative / (2 * f.BrakeKmS2));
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
        var final = f with
        {
            Ship = ship, Target = MeetingPlan.TargetAt(f, used),
            MotionTimeMs = f.MotionTimeMs + used, DeltaMs = f.DeltaMs - used
        };
        var result = dock ? DockPlan.Step(final) : RendezvousPlan.Step(final);
        if (result.State.Status == FlightStatus.Failed) return Wait(f, result.State.Reason!, phase);
        return result with
        {
            State = result.State.Status == FlightStatus.Running && result.State.Phase != "PortReady"
                ? result.State with { Phase = "Matching" } : result.State,
            DistanceKm = v * used / 1000 + result.DistanceKm, UsedMs = used + result.UsedMs
        };
    }
}
