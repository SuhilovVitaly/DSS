using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Constant-speed contact paths shared by the pilot and the map forecast.</summary>
internal static partial class CoastIntercept
{
    internal readonly record struct Path(double Rate, double TurnMs, long ArrivalMs, double? ExactMs = null,
        ApproachRoute? Curve = null, long ElapsedMs = 0, bool Reverse = false)
    {
        internal ObjectMotionSnapshot At(ObjectMotionSnapshot start, double ms)
        {
            if (Curve is { } curve)
            {
                var pose = ApproachLineCaptureMath.PredictPose(curve, ElapsedMs + ms);
                return start with { X = pose.X, Y = pose.Y, Direction = pose.Direction };
            }
            double turn = Math.Min(TurnMs, ms);
            var arc = HoldMotion.SampleArc(start.X, start.Y, start.SpeedKmS, start.Direction, 0, Rate, turn);
            var end = HoldMotion.SampleArc(arc.X, arc.Y, start.SpeedKmS, arc.Direction, 0, Reverse ? -Rate : 0, ms - turn);
            return start with { X = end.X, Y = end.Y, Direction = end.Direction };
        }
    }

    internal static MeetingPlan.Solution Forecast(FlightFrame f, bool danger, Action<ObjectMotionSnapshot>? trace)
    {
        var result = Plan(f, danger, out var path, out _);
        if (trace == null || result.Hit is not { } hit) return result;

        // Sample both turns at most one degree apart.
        double turn = path.Curve == null ? Math.Min(path.TurnMs, hit.Ms) : hit.Ms;
        int count = (int)Math.Ceiling(turn * Math.Abs(path.Rate) / 1000);
        for (int i = 1; i <= count; i++) trace(path.At(f.Ship, turn * i / count));
        if (hit.Ms > turn) trace(path.At(f.Ship, hit.Ms));
        return result;
    }

    internal static FlightStep Step(FlightFrame f, long? untilCheck = null, bool changing = false,
        long sampleMs = 0, MeetingForecast.Batch? batch = null)
    {
        if (untilCheck == null && PilotNavigation.UsesInterceptCourse(f.State.Request))
            return PilotNavigation.Step(f);
        var solution = Plan(f, false, out var path, out var course, batch);
        // A target can cross inside the committed turning circle during thrust.
        // Fly the short remaining turn at the live speed, without publishing
        // an obsolete contact or treating the opposite side as unreachable.
        if (f.State.TurnLock is { } held && untilCheck is long check &&
            (solution.Reason == "horizon" || held.CurveType != null && course?.Curve == null && solution.Hit?.Ms > 0))
        {
            var turn = new Path(held.Direction * f.TurnDegS, f.DeltaMs, f.DeltaMs);
            return new(turn.At(f.Ship, f.DeltaMs), f.State with
            {
                CoastCourse = null, MeetingMs = null, MeetingX = null, MeetingY = null,
                RemainingMs = check - f.DeltaMs, LeaderHeading = null, Phase = "Closing", Reason = null
            }, f.Ship.SpeedKmS * f.DeltaMs / 1000, f.DeltaMs);
        }
        if (solution.Hit is not { } hit)
        {
            if (untilCheck is long interval)
                return PilotNavigation.Pursue(f, interval, solution.Reason!);
            return RangePlan.Lost(f with
            {
                State = f.State with { MeetingMs = null, MeetingX = null, MeetingY = null }
            }, solution.Reason!);
        }
        bool meeting = PilotNavigation.IsDynamicMeeting(f.State.Request);
        if (meeting && untilCheck is long checkMs)
        {
            // A meeting ends with matched velocity. Hand off at the braking boundary,
            // even if it lies between two course checks. A pilot preset takes priority.
            if (changing && hit.Ms <= Math.Max(f.DeltaMs, Math.Min(sampleMs, checkMs)))
                return PilotNavigation.Pursue(f, checkMs, "unreachable");
            if (!changing)
            {
                // The incoming heading is fixed along the planned tangent. Using the
                // instantaneous heading mid-turn would make braking depend on tick size.
                long entry = MatchingEntry(f, path, hit.Ms, f.DeltaMs + 1);
                if (entry <= f.DeltaMs)
                    return new(path.At(f.Ship, entry), f.State with { Phase = "Matching" },
                        f.Ship.SpeedKmS * entry / 1000, entry);
            }
        }
        long used = Math.Min(hit.Ms, f.DeltaMs);
        bool done = used == hit.Ms;
        var pose = path.At(f.Ship, used);
        if (done) pose = HoldMotion.Sample(pose, f.DeltaMs - used);
        var state = f.State with
        {
            Status = done ? FlightStatus.Completed : FlightStatus.Running,
            Phase = done ? "Completed" : meeting ? "Closing" : "Intercept",
            Axes = done ? FlightAxes.None : FlightAxes.Both,
            MeetingX = done ? null : hit.X, MeetingY = done ? null : hit.Y,
            MeetingMs = done ? null : hit.Ms - used,
            Reason = null, CoastCourse = done ? null : course,
            RemainingMs = !done && untilCheck is long intervalMs ? intervalMs - used : 0,
            LeaderHeading = null,
            HorizonMs = untilCheck == null ? f.State.HorizonMs - used : f.State.HorizonMs
        };
        return new(pose, state, f.Ship.SpeedKmS * f.DeltaMs / 1000, used);
    }

    private static MeetingPlan.Solution Plan(FlightFrame f, bool danger, out Path path, out InterceptCourse? course,
        MeetingForecast.Batch? batch = null)
    {
        course = null;
        if (!PilotNavigation.UsesInterceptCourse(f.State.Request) || f.Target == null)
            return Solve(f, danger, out path);

        // The same turn survives tick splitting and save/load. Only the pilot's speed
        // or a changed turn limit invalidates the geometry between target checks.
        var state = f.State;
        if (state.LeaderHeading != null && state.RemainingMs > 0)
        {
            path = default;
            return new(null, null, state.Reason ?? "unreachable");
        }
        if (state.CoastCourse is { } cached && cached.SpeedKmS == f.Ship.SpeedKmS &&
            cached.TurnDegS == f.TurnDegS && state.MeetingMs is long ms &&
            state.MeetingX is double x && state.MeetingY is double y)
        {
            double turn = Math.Max(0, cached.TurnMs - (cached.ContactMs - ms));
            path = new(cached.Rate, turn, ms, Curve: cached.Curve, ElapsedMs: cached.ContactMs - ms);
            if (state.RemainingMs > 0 && ms > f.DeltaMs || StillOnCourse(f, cached, path, x, y))
            {
                course = cached;
                return new(new(x, y, ms), danger ? Warning(f, path) : null, null);
            }
        }

        if (batch != null && batch.TryReuse(f, out var previous))
        {
            path = previous.Path;
            course = previous.Course;
            return previous.Solution;
        }
        var solution = Solve(f, danger, out path);
        if (LinearMotionPredictor.IsLinear(f.Target) && f.TurnDegS is >= 1 and <= int.MaxValue &&
            f.TurnDegS == (int)f.TurnDegS && f.Ship.SpeedKmS > 0 && solution.Hit?.Ms != 0 &&
            solution.Reason != "unreachable")
        {
            var alternative = PilotNavigation.IsDynamicMeeting(state.Request)
                ? AlignedMeeting(f, path, solution.Hit, batch)
                : FreeIntercept(f, solution.Hit?.Ms ?? state.HorizonMs);
            if (alternative is { } shorter)
            {
                path = shorter;
                var at = MeetingPlan.TargetAt(f, path.ArrivalMs);
                solution = new(new(at.X, at.Y, path.ArrivalMs), danger ? Warning(f, path) : null, null);
            }
        }
        if (solution.Hit is { } hit)
            course = new(path.Rate, path.TurnMs, hit.Ms, f.Ship.SpeedKmS, f.TurnDegS,
                f.Target.Direction, f.Target.SpeedKmS, LinearMotionPredictor.IsLinear(f.Target), path.Curve);
        if (batch != null) batch.Previous = new(f, path, course, solution);
        return solution;
    }

    private static bool StillOnCourse(FlightFrame f, InterceptCourse course, Path path, double x, double y)
    {
        var target = f.Target!;
        if (course.LinearTarget != LinearMotionPredictor.IsLinear(target)) return false;
        if (course.LinearTarget && (Math.Abs(course.TargetSpeedKmS - target.SpeedKmS) > 1e-8 ||
            Math.Abs(ArrivalPlan.Delta(course.TargetDirection, target.Direction)) > 1e-6)) return false;
        var at = MeetingPlan.TargetAt(f, path.ArrivalMs);
        if (double.Hypot(at.X - x, at.Y - y) > 1e-5) return false;
        if (path.Curve != null)
        {
            var expected = path.At(f.Ship, 0);
            if (ArrivalPlan.Range(f.Ship, expected.X, expected.Y) > 1e-6 ||
                Math.Abs(ArrivalPlan.Delta(f.Ship.Direction, expected.Direction)) > 1e-6) return false;
            // The aligned curve ends behind the target, at the braking point.
            if (PilotNavigation.IsDynamicMeeting(f.State.Request)) return true;
        }
        // Never finish on an obsolete marker, even within the last check interval.
        return ArrivalPlan.Range(path.At(f.Ship, path.ArrivalMs), x, y) <= .100001;
    }

    private static MeetingPlan.Contact Warning(FlightFrame f, Path path)
    {
        long early = FirstEntry(f, path, 200);
        var at = path.At(f.Ship, early);
        return new(at.X, at.Y, early);
    }

    private static MeetingPlan.Solution Solve(FlightFrame f, bool danger, out Path path)
    {
        path = default;
        if (f.Target is not { } target) return new(null, null, "target_lost");
        var ship = f.Ship;
        if (ship.SpeedKmS <= 0) return new(null, null, "need_speed");
        if (f.TurnDegS <= 0) return new(null, null, "unreachable");
        long horizon = f.State.HorizonMs;
        double range = ArrivalPlan.Range(ship, target.X, target.Y);
        if (range > .1)
        {
            long first = 0;
            if (target.Orbit != null)
            {
                // A tangent cannot arrive before a head-on encounter at the
                // maximum closing speed. Preserve the original 250 ms grid.
                double earliest = (range - .1) * 1000 / (ship.SpeedKmS + MaxTargetSpeed(target));
                if (earliest > horizon) return new(null, null, "horizon");
                first = Math.Max(0, (long)(earliest / 250) - 1) * 250;
            }
            if (LinearMotionPredictor.IsLinear(target))
            {
                double a = target.Direction * Math.PI / 180;
                double dx = target.X - ship.X, dy = target.Y - ship.Y;
                double vx = target.SpeedKmS * Math.Sin(a), vy = -target.SpeedKmS * Math.Cos(a);
                var earliest = LineInterceptMath.Seconds(dx / 10, dy / 10, vx, vy, ship.SpeedKmS);
                if (earliest == null) return new(null, null, "unreachable");
                if (earliest * 1000 > horizon + 1e-5) return new(null, null, "horizon");

                first = (long)Math.Floor(1000 * earliest.Value);
                // A straight crossing sits on the wrap between a zero and a full turn.
                double h = ship.Direction * Math.PI / 180;
                double ex = dx + 10 * earliest.Value * (vx - ship.SpeedKmS * Math.Sin(h));
                double ey = dy + 10 * earliest.Value * (vy + ship.SpeedKmS * Math.Cos(h));
                if (double.Hypot(ex, ey) < 1e-6)
                    path = new(0, 0, Math.Min(horizon, (long)Math.Ceiling(earliest.Value * 1000)));
            }
            if (path.ArrivalMs == 0)
            {
                if (FindPath(f, first, horizon) is not { } course) return new(null, null, "horizon");
                path = course;
            }
        }

        long hitMs = FirstEntry(f, path, 1);
        var hit = MeetingPlan.TargetAt(f, hitMs);
        return new(new(hit.X, hit.Y, hitMs), danger ? Warning(f, path) : null, null);
    }

    // Advance by a lower bound on time to contact, including the target's motion.
    // One world unit is the same 100 m capture radius as a powered intercept.
    internal const double EntryTolerance = 1e-8;

    internal static long FirstEntry(FlightFrame f, Path path, double radius)
    {
        var observed = f.Target!;
        double closing = .01 * (f.Ship.SpeedKmS + MaxTargetSpeed(observed));
        // Once both headings are fixed, separation cannot decrease faster
        // than relative speed. Keep the general bound on arcs and orbits.
        bool straight = path.Curve == null && path.ArrivalMs <= 600_000 &&
            LinearMotionPredictor.IsLinear(observed) && observed.Direction is >= 0 and < 360 &&
            f.Ship.SpeedKmS is >= 0 and <= 6 && observed.SpeedKmS is >= 0 and <= 6 &&
            Math.Abs(f.Ship.X) <= 50_000_000 && Math.Abs(f.Ship.Y) <= 50_000_000 &&
            Math.Abs(observed.X) <= 50_000_000 && Math.Abs(observed.Y) <= 50_000_000;
        long ms = 0;
        while (ms < path.ArrivalMs)
        {
            var ship = path.At(f.Ship, ms);
            if (!LinearMotionPredictor.TryPredictLinearPosition(observed, ms, out double x, out double y))
            {
                var target = MeetingPlan.TargetAt(f, ms);
                (x, y) = (target.X, target.Y);
            }
            double gap = double.Hypot(ship.X - x, ship.Y - y) - radius;
            if (gap <= EntryTolerance) break;
            if (straight && ms >= path.TurnMs)
            {
                // Allow more than the contact tolerance plus coordinate roundoff
                // even for a single millisecond. Never enlarge the old bound.
                closing = Math.Min(closing, .01 * VelocityPlan.Relative(ship, observed) + 1e-6);
                straight = false;
            }
            ms += Math.Max(1, (long)Math.Floor(gap / closing));
        }
        return Math.Min(ms, path.ArrivalMs);
    }

    // Bound the derivative of both coordinates by the larger semi-axis.
    internal static double MaxTargetSpeed(ObjectMotionSnapshot target) =>
        target.Orbit is { } o ? Math.Max(target.SpeedKmS,
            Math.Tau * 100 * SimulationSpeedExtensions.BaseGameSecondsPerRealSecond * o.SemiMajorAxis / o.OrbitalPeriodMs)
            : target.SpeedKmS;

    internal static Path? FindPath(FlightFrame f, long first, long horizon)
    {
        int requiredSide = f.State.TurnLock?.Direction ?? 0;
        var s = f.Ship;
        double speed = s.SpeedKmS * .01; // world units per millisecond
        double omega = f.TurnDegS * Math.PI / 180000;
        double radius = speed / omega;
        double heading = s.Direction * Math.PI / 180;
        double nx = Math.Cos(heading), ny = Math.Sin(heading);
        Path? best = null;
        var target = f.Target!;
        bool linear = LinearMotionPredictor.IsLinear(target);
        double direction = target.Direction * Math.PI / 180;
        double vx = .01 * target.SpeedKmS * Math.Sin(direction), vy = -.01 * target.SpeedKmS * Math.Cos(direction);

        // At time t the ship must have travelled exactly speed*t. For each turn
        // direction, compute the tangent to the target at t, then solve for t.
        (double Error, double Turn) Evaluate(int side, double ms)
        {
            double dx = target.X - s.X + vx * ms, dy = target.Y - s.Y + vy * ms;
            if (!linear)
            {
                var t = MeetingPlan.TargetAt(f, (long)ms);
                dx = t.X - s.X;
                dy = t.Y - s.Y;
                if (ms != (long)ms)
                {
                    var next = MeetingPlan.TargetAt(f, (long)ms + 1);
                    dx += (next.X - t.X) * (ms - (long)ms);
                    dy += (next.Y - t.Y) * (ms - (long)ms);
                }
            }
            double forward = dx * ny - dy * nx;
            double outward = radius - side * (dx * nx + dy * ny);
            double tangent2 = forward * forward + outward * outward - radius * radius;
            if (tangent2 < -1e-8) return (double.NaN, 0);
            double tangent = Math.Sqrt(Math.Max(0, tangent2));
            double angle = Math.Atan2(forward, outward) - Math.Atan2(tangent, radius);
            if (angle < -1e-10) angle += Math.Tau;
            double turn = Math.Max(0, angle) / omega;
            return (turn + tangent / speed - ms, turn);
        }

        if (linear && target.SpeedKmS == 0)
        {
            foreach (int side in new[] { -1, 1 })
            {
                if (requiredSide != 0 && side != requiredSide) continue;
                var point = Evaluate(side, 0);
                if (!(point.Error >= 0 && point.Error <= horizon)) continue;
                if (f.State.Request.Mode == FlightModes.AlignTo && f.State is
                    { Phase: "Turn", LeaderHeading: double headingGoal, RemainingMs: > 0 } &&
                    Math.Abs(point.Turn - f.State.RemainingMs) <= 1.0001 &&
                    Math.Abs(ArrivalPlan.Delta(s.Direction + side * f.TurnDegS * point.Turn / 1000, headingGoal)) < 1e-5)
                    return new(side * f.TurnDegS, point.Turn, (long)Math.Ceiling(point.Error), point.Error);
                if (best is { } prior)
                {
                    // Alignment ends at tangency. Within 1% prefer the turn
                    // leaving less total travel to the point.
                    bool align = f.State.Request.Mode == FlightModes.AlignTo;
                    bool tied = align && Math.Max(point.Turn, prior.TurnMs) <= 1.01 * Math.Min(point.Turn, prior.TurnMs);
                    if (align && !tied ? point.Turn >= prior.TurnMs : point.Error >= prior.ExactMs) continue;
                }
                best = new(side * f.TurnDegS, point.Turn, (long)Math.Ceiling(point.Error), point.Error);
            }
            return best;
        }

        if (f.State.Request.Mode == FlightModes.AutoDock)
        {
            double distance = ArrivalPlan.Range(s, target.X, target.Y);
            double portSpeed = MaxTargetSpeed(target);
            if (distance > (s.SpeedKmS + portSpeed) * horizon / 1000 + 1e-6) return null;
            // For a slower station, the tangent travel time is a contraction
            // on each continuous branch. Verify the residual on both sides.
            if (s.SpeedKmS > 2 * portSpeed)
            {
                // Start at the straight-line interception time. Starting at
                // today's range can put an already aligned ship on the far
                // side of the 0/360 seam and add a spurious full circle.
                double seed = distance * 1000 / s.SpeedKmS;
                for (int i = 0; i < 24 && seed <= horizon; i++)
                {
                    var t0 = MeetingPlan.TargetAt(f, (long)seed);
                    var t1 = MeetingPlan.TargetAt(f, (long)seed + 1);
                    double u = seed - (long)seed;
                    double next = ArrivalPlan.Range(s, t0.X + (t1.X - t0.X) * u, t0.Y + (t1.Y - t0.Y) * u)
                        * 1000 / s.SpeedKmS;
                    if (Math.Abs(next - seed) < 1e-5) break;
                    seed = next;
                }
                for (int side = -1; side <= 1; side += 2)
                {
                    if (requiredSide != 0 && requiredSide != side) continue;
                    double t = seed;
                    for (int i = 0; i < 24 && t >= first && t <= horizon; i++)
                    {
                        var point = Evaluate(side, t);
                        if (Math.Abs(point.Error) < 1e-5)
                        {
                            if (best == null || t < best.Value.ExactMs)
                                best = new(side * f.TurnDegS, point.Turn, (long)Math.Ceiling(t), t);
                            break;
                        }
                        t += point.Error;
                    }
                }
                if (best != null) return best;
            }
        }

        // Along a continuous tangent the derivative of path length with respect
        // to the endpoint is its unit tangent. Thus the time residual changes
        // by at most (1 + target speed / ship speed) per millisecond. Stop before
        // crossing the turn circle or the 0/360 seam, and keep the original grid.
        double maxSpeed = MaxTargetSpeed(target);
        bool adaptive = (linear && PilotNavigation.IsDynamicMeeting(f.State.Request) || target.Orbit != null) &&
            horizon <= 1_000_000 && s.SpeedKmS is > .01 and <= 100 &&
            maxSpeed is > 0 and <= 100 && f.TurnDegS is >= 1 and <= 90 &&
            Math.Abs(target.X - s.X) < 100_000 && Math.Abs(target.Y - s.Y) < 100_000;
        double drift = .01 * maxSpeed;
        double normalSpeed = vx * nx + vy * ny;
        double residualRate = 1 + drift / speed;

        double SafeInterval(int side, long start, double error)
        {
            double dx = target.X - s.X + vx * start, dy = target.Y - s.Y + vy * start;
            if (!linear)
            {
                var sample = MeetingPlan.TargetAt(f, start);
                dx = sample.X - s.X;
                dy = sample.Y - s.Y;
            }
            double lateral = dx * nx + dy * ny, forward = dx * ny - dy * nx;
            double offset = radius - side * lateral;
            double center = Math.Sqrt(forward * forward + offset * offset);
            // Guard both the tangent² tolerance and the small negative angle
            // accepted at the seam. Inside the circle no tangent exists.
            const double guard = .001;
            double safe = (Math.Abs(center - radius) - guard) / drift;
            if (double.IsNaN(error)) return safe;
            if (Math.Abs(lateral) <= guard) return 0;
            if (!linear || lateral * normalSpeed < 0)
                safe = Math.Min(safe, (Math.Abs(lateral) - guard) / (linear ? Math.Abs(normalSpeed) : drift));
            return Math.Min(safe, (Math.Abs(error) - .01) / residualRate);
        }

        // Bound searches for remote ports. Intercepts retain the 250 ms bracket.
        long stride = Math.Max(250, horizon / 2400);
        double revolution = Math.Tau / omega;
        for (int side = -1; side <= 1; side += 2)
        {
            if (requiredSide != 0 && side != requiredSide) continue;
            var previous = Evaluate(side, first);
            for (long start = first; start < (best?.ArrivalMs ?? horizon); start += stride)
            {
                long limit = best?.ArrivalMs ?? horizon;
                if (adaptive && start + stride < limit)
                {
                    double safe = Math.Min(SafeInterval(side, start, previous.Error), limit - start - stride);
                    if (safe >= stride)
                    {
                        start += (long)(safe / stride) * stride;
                        previous = Evaluate(side, start);
                    }
                }
                long end = Math.Min(start + stride, limit);
                var current = Evaluate(side, end);
                // Across the tangent, 0 and 360 degrees are adjacent. Keep both
                // residuals continuous while bracketing, then reject negative turns.
                bool wraps = Math.Abs(previous.Turn - current.Turn) > revolution / 2;
                for (int branch = 0; branch <= (wraps ? 1 : 0); branch++)
                {
                    double Error((double Error, double Turn) sample) =>
                        branch == 1 && sample.Turn > revolution / 2 ? sample.Error - revolution : sample.Error;
                    double left = Error(previous);
                    if (!(left * Error(current) <= 0)) continue;
                    double lo = start, hi = end;
                    for (int i = 0; i < 32; i++)
                    {
                        double mid = (lo + hi) / 2;
                        if (Error(Evaluate(side, mid)) * left > 0) lo = mid;
                        else hi = mid;
                    }
                    var root = Evaluate(side, hi);
                    if (Math.Abs(root.Error) < 1e-4)
                    {
                        best = new(side * f.TurnDegS, root.Turn, (long)Math.Ceiling(hi));
                        break;
                    }
                }
                previous = current;
            }
        }
        return best;
    }
}
