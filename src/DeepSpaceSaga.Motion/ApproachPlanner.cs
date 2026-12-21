using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Motion.ApproachKinematics;

namespace DeepSpaceSaga.Motion;

/// <summary>Find a bounded-turn pass through a moving pose with a prescribed speed history.</summary>
internal sealed class ApproachPlanner
{
    private readonly ObjectMotionSnapshot _ship;
    private readonly ObjectMotionSnapshot _target;
    private readonly ApproachKinematics _drive;
    private readonly int _turn;
    private readonly double _period;
    private readonly double _omega;
    private readonly ApproachTrack? _track;
    private readonly long _epoch;
    private readonly Pose _origin;
    private readonly double _vx, _vy;
    private ApproachRoute? _best;
    // Earlier saves store the exact switch times, including floating-point
    // rounding. Only validation of an existing save can request that search.
    private readonly bool _originalSearch;

    private ApproachPlanner(ObjectMotionSnapshot ship, ObjectMotionSnapshot target, int turn,
        ApproachKinematics drive, bool live, bool originalSearch)
    {
        _originalSearch = originalSearch;
        _ship = ship;
        _origin = new(ship.X, ship.Y, ship.Direction);
        _target = target;
        _turn = turn;
        _period = 360d / turn;
        _omega = turn * Math.PI / 180;
        _drive = drive;
        _epoch = target.OrbitSampleSimulationTimeMs ?? target.Orbit?.EpochSimulationTimeMs ?? 0;
        _track = live ? new(target.X, target.Y, target.SpeedKmS, target.Orbit is { } orbit
            ? new(orbit, _epoch, target.WorldOffsetX, target.WorldOffsetY) : null) : null;
        (_vx, _vy) = Velocity(target.Direction, target.SpeedKmS);
    }

    private static (double X, double Y) Velocity(double heading, double speed)
    {
        var (sin, cos) = Math.SinCos(heading * Math.PI / 180);
        return (10 * speed * sin, -10 * speed * cos);
    }

    private readonly record struct Goal(double X, double Y, double Heading, double Vx, double Vy, double Omega);

    // The orbit is evaluated on its own absolute clock. Interpolate the fractional
    // millisecond of contact so the residual and its derivative remain continuous.
    private Goal At(double seconds)
    {
        if (_target.Orbit is not { } o)
            return new(_target.X + _vx * seconds, _target.Y + _vy * seconds, _target.Direction, _vx, _vy, 0);
        long ms = (long)Math.Round(seconds * 1000);
        var p = OrbitalMotionMath.Sample(_target, o, _epoch + ms);
        var (vx, vy) = Velocity(p.Direction, p.SpeedKmS);
        double omega = Math.Tau * 1000 * SimulationSpeedExtensions.BaseGameSecondsPerRealSecond / o.OrbitalPeriodMs;
        double rate = omega * o.SemiMajorAxis * o.SemiMinorAxis * omega * omega / (vx * vx + vy * vy);
        if (o.OrbitDirection != "clockwise") rate = -rate;
        double dt = seconds - ms / 1000d;
        return new(p.X + vx * dt, p.Y + vy * dt,
            ArrivalPlan.Remainder360(p.Direction + rate * dt * 180 / Math.PI + 360), vx, vy, rate);
    }

    internal static ApproachRoute? Solve(ObjectMotionSnapshot ship, ObjectMotionSnapshot target,
        int turn, ApproachKinematics drive, bool live, bool originalSearch = false) =>
        new ApproachPlanner(ship, target, turn, drive, live, originalSearch).Search();

    private double Gap(double seconds)
    {
        var goal = At(seconds);
        return ArrivalPlan.Range(_ship, goal.X, goal.Y) - _drive.DistanceKm(seconds * 1000);
    }

    // A faster station can return to the ship even if its current tangent
    // points away. Advance by a lower bound on the time to the reachable
    // disk, without skipping an earlier crossing on the same orbit.
    private double? OrbitalCatch(double time, double limit, double maxTargetSpeed)
    {
        var orbit = _target.Orbit!;
        double radius = double.Hypot(_ship.X - _target.WorldOffsetX, _ship.Y - _target.WorldOffsetY);
        double gapToOrbit = Math.Max(radius - orbit.SemiMajorAxis, orbit.SemiMinorAxis - radius) / 10;
        if (gapToOrbit > _drive.DistanceKm(limit * 1000)) return double.PositiveInfinity;
        time = Math.Max(time, gapToOrbit / Math.Max(_drive.Initial, _drive.Cruise));
        double acceleration = Math.Tau * 1000 * SimulationSpeedExtensions.BaseGameSecondsPerRealSecond
            / orbit.OrbitalPeriodMs * maxTargetSpeed;
        for (int i = 0; i < 96 && time <= limit; i++)
        {
            var goal = At(time);
            double dx = goal.X - _ship.X, dy = goal.Y - _ship.Y;
            double range = double.Hypot(dx, dy);
            double gap = range / 10 - _drive.DistanceKm(time * 1000);
            if (gap <= 1e-8) return time;
            double speed = Math.Max(_drive.Speed(time * 1000), _drive.Cruise);
            // Project onto the current line of sight. Even at the largest
            // possible inward acceleration the gap cannot close before dt.
            double closing = speed - (dx * goal.Vx + dy * goal.Vy) / (10 * range);
            double root = Math.Sqrt(closing * closing + 2 * gap * acceleration);
            double dt = closing < 0 ? (root - closing) / acceleration : 2 * gap / (root + closing);
            double next = time + Math.Max(dt, gap / (speed + maxTargetSpeed));
            if (next > limit) return double.PositiveInfinity;
            if (next == time) return time;
            time = next;
        }
        return null;
    }

    private ApproachRoute? Search()
    {
        double distance = ArrivalPlan.Range(_ship, _target.X, _target.Y);
        double max = Math.Max(_drive.Initial, _drive.Cruise);
        if (max <= 0 || !double.IsFinite(distance)) return null;
        if (distance == 0 && ArrivalPlan.Delta(_ship.Direction, _target.Direction) == 0)
        {
            Accept("RSR", 0, 0, 0, At(0));
            return _best;
        }
        double closing = _drive.Cruise - _target.SpeedKmS;
        double dot = (_target.X - _ship.X) * _vx + (_target.Y - _ship.Y) * _vy;
        if (_target.Orbit == null && _target.SpeedKmS >= max && dot >= 0 && distance > 0) return null;

        // Seed the search near the first straight-line catch. The turn overhead
        // may be very long for almost equally fast receding targets.
        double maxTargetSpeed = _originalSearch ? _target.SpeedKmS : CoastIntercept.MaxTargetSpeed(_target);
        double min = distance / (max + maxTargetSpeed);
        double burn = _drive.BurnMs / 1000;
        double high = closing > 0
            ? burn + (distance + _target.SpeedKmS * burn) / closing
            : Math.Max(distance / max, burn);
        double limit = _drive.Cruise == 0 ? burn : 1e10;
        if (_target.Orbit != null) limit = Math.Min(limit, (long.MaxValue - _epoch) / 1000d - 1);
        if (min > limit || !double.IsFinite(high)) return null;
        high = Math.Min(high, limit);
        double low = min;
        if (!_originalSearch && _target.Orbit != null && _drive.Cruise > 0 && _drive.Cruise <= maxTargetSpeed &&
            OrbitalCatch(min, limit, maxTargetSpeed) is double catchTime)
        {
            if (catchTime > limit) return null;
            high = catchTime;
        }
        else if (Gap(high) <= 0)
        {
            for (int i = 0; i < 40; i++)
            {
                double middle = (low + high) / 2;
                if (Gap(middle) > 0) low = middle;
                else high = middle;
            }
        }
        else high = Math.Min(distance / max, limit);

        if (_target.Orbit == null && ArrivalPlan.Delta(_ship.Direction, _target.Direction) == 0)
        {
            Straight();
            if (_best != null) return _best;
        }

        // In a three-turn pass the middle arc can nearly close a circle.
        // Its feasible arrival window then shrinks around a single period,
        // easily missed by samples spaced from the straight-line catch.
        if (_period <= limit && min < 2 * _period)
        {
            var goal = At(_period);
            for (int sign = -1; sign <= 1; sign += 2)
            {
                double h = sign * ArrivalPlan.Delta(_ship.Direction, goal.Heading) / _turn;
                if (h > 0) h -= _period;
                for (int j = 1; j <= 3; j++)
                {
                    double width = (_period + h) * j / 4;
                    double t = 2 * width - h;
                    if (t > limit || _best != null && _best.DurationMs <= -h * 1000) continue;
                    var seed = At(t);
                    double turn = h + sign * ArrivalPlan.Delta(goal.Heading, seed.Heading) / _turn;
                    for (int i = 0; i < 4; i++)
                        Refine(sign < 0 ? "LRL" : "RLR", (t + turn) * (i + .5) / 8, t, turn, seed, limit);
                }
            }
        }

        // A target approaching faster than the initial ship can cross the
        // reachable disk twice before the eventual catch at cruise speed.
        if (min < _period && high > min + .05 * _period)
        {
            foreach (double fraction in (ReadOnlySpan<double>)[0, .03, .09, .2, .4])
            {
                double early = min + fraction * _period;
                if (early >= high) break;
                SearchAt(early, limit);
            }
        }

        // Very short straights become ill-conditioned near a pure turn.
        // Start just inside the angular lower bound for those families.
        if (_target.Orbit == null)
        {
            double angle = ArrivalPlan.Delta(_ship.Direction, _target.Direction) / _turn;
            for (int a = -1; a <= 1; a += 2)
            {
                double h = a * angle;
                if (h < 0) h += _period;
                double time = h + .02 * _period;
                if (time < min || time > limit || _best != null && _best.DurationMs <= h * 1000) continue;
                var seed = At(time);
                for (int i = 0; i < 5; i++)
                    Refine(a > 0 ? "RSR" : "LSL", h * (i + .5) / 5, time, h, seed, limit);
                Refine(a > 0 ? "RSL" : "LSR", h + (time - h) * .25, time, h, seed, limit);
                Refine(a > 0 ? "LSR" : "RSL", (time - h) * .25, time, -h, seed, limit);
            }
        }

        ReadOnlySpan<double> delays = [0, .05, .18, .4, .7, 1, 1.35, 1.8, 2.45];
        foreach (double delay in delays)
        {
            double time = Math.Min(limit, high + _period * delay);
            if (_best != null && time > _best.DurationMs / 1000 + _period * .25) break;
            SearchAt(time, limit);
            if (time >= limit) break;
        }
        if (_best == null && closing > 0 && closing < _drive.Cruise * .8)
            SearchAt(Math.Min(limit, high + _period * _drive.Cruise / closing), limit);
        return _best;
    }

    private void Straight()
    {
        var (x, y) = Velocity(_ship.Direction, .1);
        double dx = _target.X - _ship.X, dy = _target.Y - _ship.Y;
        if (Math.Abs(x * dy - y * dx) > 1e-7) return;
        double gap = (dx * x + dy * y) / 10;
        double speed = _drive.Initial - _target.SpeedKmS;
        double burn = _drive.BurnMs / 1000;
        double disc = speed * speed + 2 * _drive.Acceleration * gap;
        if (_drive.Acceleration != 0 && disc >= 0)
        {
            double root = Math.Sqrt(disc);
            Try((-speed + root) / _drive.Acceleration);
            Try((-speed - root) / _drive.Acceleration);
        }
        double closing = _drive.Cruise - _target.SpeedKmS;
        if (closing != 0)
        {
            double after = (gap - (speed + closing) * burn / 2) / closing;
            if (after >= 0) Accept("RSR", 0, burn + after, burn + after, At(burn + after));
        }

        void Try(double time)
        {
            if (time >= 0 && time <= burn) Accept("RSR", 0, time, time, At(time));
        }
    }

    private void SearchAt(double time, double limit)
    {
        var goal = At(time);
        double heading = ArrivalPlan.Delta(_ship.Direction, goal.Heading) / _turn;
        ReadOnlySpan<string> families = ["RSL", "LSR", "RSR", "LSL", "RLR", "LRL"];
        foreach (string type in families)
        {
            int sign = Sign(type[0]);
            bool opposite = type[0] != type[2];
            bool triple = type[1] != 'S';
            // h is the signed total turn measured in seconds of the first turn.
            for (int lap = -1; lap <= 2; lap++)
            {
                double h = sign * heading + lap * _period;
                if (opposite && Math.Abs(h) <= time + 1e-8 && time <= 2 * _period - Math.Abs(h))
                    RefineReverse(type, time, h, goal, limit);
                if (Math.Abs(h) > time + 1e-8) continue;
                double middle = (time - h) / (triple ? 2 : 1);
                if (triple && middle > _period + 1e-8) continue;
                double left = opposite ? Math.Max(0, h) : Math.Max(0, time - middle - _period);
                double right = opposite ? Math.Min((time + h) / 2, Math.Min(_period, _period + h))
                    : Math.Min(time - middle, _period);
                if (left > right + 1e-8) continue;
                if (triple && time < .3 * _period && right > left)
                {
                    Refine(type, left + .15 * (right - left), time, h, goal, limit);
                    Refine(type, left + .85 * (right - left), time, h, goal, limit);
                }
                int count = Math.Clamp((int)Math.Ceiling((right - left) * 6 / _period), 1, 6);
                for (int i = 0; i < count; i++)
                    Refine(type, left + (i + .5) * (right - left) / count, time, h, goal, limit);
            }
        }
    }

    // At a direct reversal (zero straight leg), the two switching
    // columns coincide. Fit arrival alone along that boundary.
    private void RefineReverse(string type, double t, double h, Goal initial, double limit)
    {
        int a = Sign(type[0]);
        double previous = double.PositiveInfinity;
        for (int i = 0; i < 10; i++)
        {
            if (!(t >= 0 && t <= limit) || _best != null && t > _best.DurationMs / 1000 + _period * .2) return;
            var goal = i == 0 ? initial : At(t);
            double x = (t + h + a * ArrivalPlan.Delta(initial.Heading, goal.Heading) / _turn) * .5;
            if (x < -1e-8 || x > t + 1e-8) return;
            x = Math.Clamp(x, 0, t);
            var p = _drive.Advance(_origin, 0, x * 1000, a * _turn);
            var end = _drive.Advance(p, x * 1000, t * 1000, -a * _turn);
            double rx = end.X - goal.X, ry = end.Y - goal.Y;
            double error = rx * rx + ry * ry;
            if (error <= 1e-14)
            {
                Accept(type, x, x, t, goal);
                return;
            }
            if (error >= previous) return;
            previous = error;
            var (vx, vy) = Velocity(goal.Heading, _drive.Speed(t * 1000));
            double bx = vx - goal.Vx - (end.Y - p.Y) * (goal.Omega + a * _omega);
            double by = vy - goal.Vy + (end.X - p.X) * (goal.Omega + a * _omega);
            double dt = -(rx * bx + ry * by) / (bx * bx + by * by);
            t = Math.Max(Math.Abs(h), t + dt);
        }
    }

    // Unknowns are the first switch x and arrival t. The final heading gives
    // the second switch y exactly. Moving a switch rotates everything after
    // it by the change in angular rate, giving both Jacobian columns directly.
    private void Refine(string type, double x, double t, double initialTurn, Goal initial, double limit)
    {
        int a = Sign(type[0]), b = Sign(type[1]), c = Sign(type[2]);
        double previous = double.PositiveInfinity;
        for (int iteration = 0; iteration < 16; iteration++)
        {
            if (!(t >= 0 && t <= limit && x >= -1e-8 && x <= t + 1e-8)) return;
            var goal = iteration == 0 ? initial : At(t);
            double turn = a * initialTurn + ArrivalPlan.Delta(initial.Heading, goal.Heading) / _turn;
            double y = (turn - c * t - (a - b) * x) / (b - c);
            if (y < x - 1e-8 || y > t + 1e-8) return;
            x = Math.Clamp(x, 0, t);
            y = Math.Clamp(y, x, t);
            var p = _drive.Advance(_origin, 0, x * 1000, a * _turn);
            var q = _drive.Advance(p, x * 1000, y * 1000, b * _turn);
            var end = _drive.Advance(q, y * 1000, t * 1000, c * _turn);
            double rx = end.X - goal.X, ry = end.Y - goal.Y;
            double error = rx * rx + ry * ry;
            // An ulp in the intermediate heading is magnified by the
            // whole straight leg. At solar-system scale that can exceed
            // the absolute 10 micrometre convergence threshold.
            double span = Math.Max(Math.Abs(q.X - p.X), Math.Abs(q.Y - p.Y));
            double tolerance = Math.Clamp(span * 5e-15, 1e-7, 1e-6);
            if (error <= (_originalSearch ? 1e-14 : tolerance * tolerance))
            {
                Accept(type, x, y, t, goal);
                return;
            }
            if (error >= previous * 1.2) return;
            previous = error;
            double ax = -(q.Y - p.Y) * (a - b) * _omega;
            double ay = (q.X - p.X) * (a - b) * _omega;
            var (vx, vy) = Velocity(goal.Heading, _drive.Speed(t * 1000));
            double bx = vx - goal.Vx - (end.Y - q.Y) * (goal.Omega - c * _omega);
            double by = vy - goal.Vy + (end.X - q.X) * (goal.Omega - c * _omega);
            double det = ax * by - ay * bx;
            if (Math.Abs(det) < 1e-12) return;
            double dx = (bx * ry - by * rx) / det;
            double dt = (ay * rx - ax * ry) / det;
            double dy = ((goal.Omega / _omega - c) * dt - (a - b) * dx) / (b - c);
            double scale = Math.Min(1, .22 * _period / Math.Max(Math.Abs(dx), Math.Abs(dt - dy)));
            if (dx < 0 && x > 1e-8) scale = Math.Min(scale, -x / dx);
            if (dy < dx && y - x > 1e-8) scale = Math.Min(scale, (y - x) / (dx - dy));
            if (dt < dy && t - y > 1e-8) scale = Math.Min(scale, (t - y) / (dy - dt));
            if (!(scale > 1e-10)) return;
            x += scale * dx;
            t += scale * dt;
            if (t > 0 && b == 0)
            {
                // A Newton step may point beyond a vanishing first or last
                // arc. Project it back onto the feasible switching interval.
                if (a == c) x = Math.Clamp(x, 0, Math.Max(0, a * turn));
                else x = Math.Clamp(x, Math.Max(0, a * turn), Math.Max(Math.Max(0, a * turn), (t + a * turn) / 2));
            }
        }
    }

    private void Accept(string type, double x, double y, double t, Goal goal)
    {
        if (!(t >= 0 && t <= 1e10)) return;
        double end = t * 1000;
        if (Math.Abs(end - Math.Round(end)) <= 1e-7) end = Math.Round(end);
        y = Math.Min(y, end / 1000);
        x = Math.Min(x, y);
        if (_best != null && end >= _best.DurationMs - .000001) return;
        double first = _drive.DistanceKm(x * 1000) * 10;
        double second = _drive.DistanceKm(y * 1000) * 10;
        _best = new(_ship.X, _ship.Y, _ship.Direction, _ship.SpeedKmS, _turn, type,
            first, second - first, _drive.DistanceKm(end) * 10 - second,
            goal.X, goal.Y, goal.Heading, Track: _track,
            Profile: new(_drive.Acceleration, _drive.Cruise, x * 1000, y * 1000, end));
    }
}
