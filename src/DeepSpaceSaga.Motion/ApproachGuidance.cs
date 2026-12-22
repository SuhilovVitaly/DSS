using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static partial class PilotNavigation
{
    private static ApproachKinematics Drive(FlightFrame f)
    {
        double speed = f.Ship.SpeedKmS;
        if (PilotPreset(f) is not double preset) return new(speed, speed, 0);
        double cruise = Math.Clamp(preset / 1000, 0, f.MaxSpeedKmS);
        double thrust = cruise > speed ? f.AccelerationKmS2 : -f.BrakeKmS2;
        return speed == cruise || thrust == 0 ? new(speed, speed, 0) : new(speed, cruise, thrust);
    }

    private static bool SameDrive(ApproachRoute route, ApproachKinematics drive)
    {
        var saved = ApproachKinematics.From(route);
        return Math.Abs(saved.Cruise - drive.Cruise) < 1e-10 &&
            Math.Abs(saved.Speed(route.ElapsedMs) - drive.Initial) < 1e-9 &&
            (route.ElapsedMs >= saved.BurnMs || saved.Acceleration == drive.Acceleration);
    }

    private static bool SameTrack(ApproachRoute route, ObjectMotionSnapshot target)
    {
        if (route.Track is not { } track) return false;
        if (track.Orbit is not { } orbit)
        {
            if (target.Orbit != null || Math.Abs(track.SpeedKmS - target.SpeedKmS) > 1e-8 ||
                Math.Abs(ArrivalPlan.Delta(route.TargetDirection, target.Direction)) > 1e-6) return false;
            var at = LinearMotionPredictor.PredictStraightPose(track.X, track.Y, route.TargetDirection, track.SpeedKmS, route.ElapsedMs);
            return Math.Abs(at.X - target.X) < 1e-5 && Math.Abs(at.Y - target.Y) < 1e-5;
        }
        long time = orbit.SampleMs + (long)route.ElapsedMs;
        if (orbit.Elements != target.Orbit || orbit.OffsetX != target.WorldOffsetX || orbit.OffsetY != target.WorldOffsetY ||
            time != (target.OrbitSampleSimulationTimeMs ?? orbit.Elements.EpochSimulationTimeMs)) return false;
        var expected = OrbitalMotionMath.Sample(target, orbit.Elements, time);
        return Math.Abs(expected.X - target.X) < 1e-5 && Math.Abs(expected.Y - target.Y) < 1e-5 &&
            Math.Abs(expected.SpeedKmS - target.SpeedKmS) < 1e-8 &&
            Math.Abs(ArrivalPlan.Delta(expected.Direction, target.Direction)) < 1e-6;
    }

    public static bool CanContinueApproach(FlightFrame f, ApproachRoute current)
    {
        var request = f.State.Request;
        if (!IsApproachTo(request) || current.TurnRate != (int)f.TurnDegS || !SameDrive(current, Drive(f))) return false;
        var point = request.Points[0];
        if (point.IsObject ? !HasTarget(f, point.ObjectId) || !SameTrack(current, f.Target!) :
            current.Track != null || current.TargetX != point.X || current.TargetY != point.Y ||
                current.TargetDirection != request.HeadingDeg) return false;
        // Reconsider a pre-alignment save once from the current pose. Never
        // spend another one percent of the remaining time on successive ticks.
        if (current is { AlignmentMs: null, Track: { Orbit: null, SpeedKmS: > 0 } }) return false;
        return OnCurve(f.Ship, current);
    }

    private static bool OnCurve(ObjectMotionSnapshot ship, ApproachRoute route)
    {
        var at = ApproachLineCaptureMath.PredictPose(route, route.ElapsedMs);
        return Math.Abs(at.X - ship.X) < 1e-6 && Math.Abs(at.Y - ship.Y) < 1e-6 &&
            Math.Abs(ArrivalPlan.Delta(at.Direction, ship.Direction)) < 1e-7;
    }

    // Preserve the switches from the original solution across ticks, speed
    // saturation and save/load. Never continue a curve after a manual manoeuvre.
    public static ApproachRoute? PlanApproachTo(FlightFrame f) => PlanApproachTo(f, originalSearch: false);

    private static ApproachRoute? PlanApproachTo(FlightFrame f, bool originalSearch, bool align = true)
    {
        var s = f.Ship;
        int turn = (int)f.TurnDegS;
        var request = f.State.Request;
        if (turn <= 0 || !IsApproachTo(request)) return null;
        var point = request.Points[0];
        if (point.IsObject && !HasTarget(f, point.ObjectId)) return null;
        var drive = Drive(f);
        if (drive.Initial == 0 && drive.Cruise == 0) return null;
        if (f.State is { LeaderHeading: not null, RemainingMs: > 0 and <= PassCheckMs }) return null;
        var target = point.IsObject ? f.Target! :
            new ObjectMotionSnapshot("point", point.X!.Value, point.Y!.Value, 0, request.HeadingDeg!.Value);
        if (f.State.PassRoute is { } current && CanContinueApproach(f, current)) return current;
        var fastest = drive.Acceleration != 0 || target.Orbit != null
            ? ApproachPlanner.Solve(s, target, turn, drive, point.IsObject, originalSearch)
            : point.IsObject ? AlignedPass(s, target, turn) : FixedPass(s, turn, target.X, target.Y, target.Direction);
        return align && fastest?.Track is { Orbit: null, SpeedKmS: > 0 }
            ? ApproachAlignment.Prefer(fastest, drive) : fastest;
    }

    public static bool MatchesSavedApproach(FlightFrame origin, ApproachRoute pass)
    {
        var saved = pass with { ElapsedMs = 0 };
        origin = origin with { State = origin.State with { PassRoute = null } };
        var fastest = PlanApproachTo(origin, originalSearch: false, align: false);
        if (pass.AlignmentMs == null)
            return fastest == saved || pass.Profile != null &&
                PlanApproachTo(origin, originalSearch: true, align: false) == saved;
        if (fastest?.Track is not { Orbit: null, SpeedKmS: > 0 }) return false;
        var drive = Drive(origin);
        return ApproachAlignment.Prefer(fastest, drive) == saved ||
            ApproachAlignment.Prefer(fastest, drive, legacy: true) == saved;
    }

    // A changed track takes effect at the next guidance check. If the
    // crossing would happen first, the new track must be used immediately.
    public static long CommittedApproachMs(FlightFrame frame)
    {
        if (frame.State.PassRoute is not { } old || old.ElapsedMs % PassCheckMs == 0 ||
            !IsApproachTo(frame.State.Request) || frame.State.Request.Points[0] is not { IsObject: true } point ||
            !HasTarget(frame, point.ObjectId) || old.TurnRate != (int)frame.TurnDegS) return 0;
        long boundary = PassCheckMs - (long)old.ElapsedMs % PassCheckMs;
        return old.ElapsedMs + boundary < old.DurationMs && SameDrive(old, Drive(frame)) &&
            !SameTrack(old, frame.Target!) && OnCurve(frame.Ship, old) ? boundary : 0;
    }

    private static FlightStep StepApproach(FlightFrame f, bool guidanceOnly)
    {
        var point = f.State.Request.Points[0];
        if (point.IsObject && !HasTarget(f, point.ObjectId))
            return RangePlan.Lost(f with { State = f.State with
            {
                PassRoute = null, LeaderHeading = null, RemainingMs = 0, PilotTargetMps = null
            } }, "target_lost");
        long spent = 0;
        double distance = 0;
        var frame = f;
        while (true)
        {
            var drive = Drive(frame);
            if ((drive.Initial == 0 && drive.Cruise == 0) || frame.TurnDegS < 1)
                return Wait(frame with { State = frame.State with
                {
                    PassRoute = null, LeaderHeading = null, RemainingMs = 0, PilotTargetMps = null
                } }, "need_speed", "Leg") with { DistanceKm = distance, UsedMs = f.DeltaMs };

            // Recheck a changed track on the next motion second, or before
            // crossing if sooner. Unchanged tracks need no per-second loop.
            long dt = frame.DeltaMs;
            ApproachRoute? route;
            long boundary = CommittedApproachMs(frame);
            if (boundary > 0)
            {
                dt = Math.Min(dt, boundary);
                route = frame.State.PassRoute!;
                if (dt < boundary)
                {
                    var prefix = FollowPass(frame, route, guidanceOnly);
                    return prefix with { DistanceKm = distance + prefix.DistanceKm, UsedMs = spent + prefix.UsedMs };
                }
            }
            else if ((route = PlanApproachTo(frame)) != null)
            {
                var leg = FollowPass(frame, route, guidanceOnly);
                return leg with { DistanceKm = distance + leg.DistanceKm, UsedMs = spent + leg.UsedMs };
            }

            FlightStep step;
            if (route != null) step = FollowPass(frame with { DeltaMs = dt }, route, guidanceOnly);
            else
            {
                long check = frame.State.RemainingMs is > 0 and <= PassCheckMs ? frame.State.RemainingMs : PassCheckMs;
                dt = Math.Min(dt, check);
                var target = point.IsObject ? frame.Target! : new ObjectMotionSnapshot("point", point.X!.Value, point.Y!.Value, 0, 0);
                var pursuit = Pursue(frame with { Target = target, DeltaMs = dt }, check);
                double angle = ArrivalPlan.Delta(frame.Ship.Direction, pursuit.Ship.Direction);
                var pose = drive.Advance(new(frame.Ship.X, frame.Ship.Y, frame.Ship.Direction), 0, dt, dt > 0 ? angle * 1000 / dt : 0);
                var ship = Throttle(frame.Ship, drive, dt) with { X = pose.X, Y = pose.Y, Direction = pose.Direction };
                step = new(ship, pursuit.State with { PilotTargetMps = dt >= drive.BurnMs ? null : frame.State.PilotTargetMps },
                    drive.DistanceKm(dt), dt);
                if (dt < check) return step with { DistanceKm = distance + step.DistanceKm, UsedMs = spent + dt };
            }
            spent += dt;
            distance += step.DistanceKm;
            frame = f with
            {
                State = step.State, Ship = step.Ship, Target = point.IsObject ? MeetingPlan.TargetAt(f, spent) : null,
                MotionTimeMs = f.MotionTimeMs + spent, DeltaMs = f.DeltaMs - spent
            };
        }
    }

    private static ObjectMotionSnapshot Throttle(ObjectMotionSnapshot ship, ApproachKinematics drive, double elapsed)
    {
        bool release = ship.SpeedHoldLatched && elapsed >= drive.BurnMs;
        return ship with
        {
            SpeedKmS = drive.Speed(elapsed),
            SpeedHoldAccelerationKmS2 = release ? null : ship.SpeedHoldAccelerationKmS2,
            SpeedHoldLatched = !release && ship.SpeedHoldLatched
        };
    }

    private static FlightStep FollowPass(FlightFrame f, ApproachRoute route, bool guidanceOnly)
    {
        var drive = ApproachKinematics.From(route);
        double elapsed = route.ElapsedMs + f.DeltaMs;
        bool done = elapsed + 1e-7 >= route.DurationMs;
        long used = done ? Math.Max(0, (long)Math.Ceiling(route.DurationMs - route.ElapsedMs - 1e-7)) : f.DeltaMs;
        if (guidanceOnly) elapsed = route.ElapsedMs + used;
        var pose = ApproachLineCaptureMath.PredictPose(route, elapsed);
        var ship = Throttle(f.Ship, drive, elapsed) with { X = pose.X, Y = pose.Y, Direction = pose.Direction };
        var state = f.State with
        {
            Phase = done ? "Completed" : "Leg", Reason = null, LeaderHeading = null, RemainingMs = 0,
            PassRoute = done ? null : route with { ElapsedMs = elapsed },
            PilotTargetMps = done || elapsed >= drive.BurnMs ? null : f.State.PilotTargetMps,
            Status = done ? FlightStatus.Completed : FlightStatus.Running,
            Axes = done ? FlightAxes.None : FlightAxes.Both
        };
        if (done && !guidanceOnly && elapsed < drive.BurnMs && f.Ship.SpeedHoldAccelerationKmS2 == null)
        {
            state = new(state.Id, state.ObjectId, state.ModuleId,
                new(FlightModes.SetSpeed, SpeedMps: drive.Cruise * 1000), Axes: FlightAxes.Speed,
                Phase: drive.Acceleration > 0 ? "Accelerate" : "Brake",
                RemainingMs: (long)Math.Ceiling(drive.BurnMs - elapsed), SuspendedRoute: state.SuspendedRoute);
            used = f.DeltaMs;
        }
        return new(ship, state, drive.DistanceKm(elapsed) - drive.DistanceKm(route.ElapsedMs), used);
    }
}
