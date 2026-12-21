using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

// All samples are evaluated from the same origin, including after a speed cap
// in the middle of an arc. The solver and execution use this same integral.
internal readonly record struct ApproachKinematics(double Initial, double Cruise, double Acceleration, double BurnMs)
{
    internal ApproachKinematics(double initial, double cruise, double acceleration)
        : this(initial, cruise, acceleration, acceleration == 0 ? 0 : (cruise - initial) * 1000 / acceleration) { }

    internal static ApproachKinematics From(ApproachRoute route) =>
        route.Profile is { } p ? new(route.SpeedKmS, p.CruiseKmS, p.AccelerationKmS2) :
            new(route.SpeedKmS, route.SpeedKmS, 0);

    internal double Speed(double ms) => ms >= BurnMs ? Cruise : Initial + Acceleration * ms / 1000;

    internal double DistanceKm(double ms)
    {
        double t = Math.Min(ms, BurnMs);
        return ((Initial + Speed(t)) * .5 * t + Cruise * (ms - t)) / 1000;
    }

    internal readonly record struct Pose(double X, double Y, double Direction);

    internal Pose Advance(Pose pose, double from, double until, double rate)
    {
        if (until <= from) return pose;
        if (from < BurnMs)
        {
            double boundary = Math.Min(BurnMs, until);
            var a = HoldMotion.SampleArc(pose.X, pose.Y, Speed(from), pose.Direction, Acceleration, rate, boundary - from);
            pose = new(a.X, a.Y, a.Direction);
            from = boundary;
        }
        if (until <= from) return pose;
        var b = HoldMotion.SampleArc(pose.X, pose.Y, Cruise, pose.Direction, 0, rate, until - from);
        return new(b.X, b.Y, b.Direction);
    }

    internal static int Sign(char c) => c == 'R' ? 1 : c == 'L' ? -1 : 0;

    internal Pose Sample(ApproachRoute route, double elapsed)
    {
        var p = route.Profile!;
        var pose = new Pose(route.X, route.Y, route.Direction);
        pose = Advance(pose, 0, Math.Min(p.FirstEndMs, elapsed), Sign(route.Type[0]) * route.TurnRate);
        pose = Advance(pose, p.FirstEndMs, Math.Min(p.SecondEndMs, elapsed), Sign(route.Type[1]) * route.TurnRate);
        double aligned = route.AlignmentMs ?? p.EndMs;
        pose = Advance(pose, p.SecondEndMs, Math.Min(aligned, elapsed), Sign(route.Type[2]) * route.TurnRate);
        return Advance(pose, aligned, elapsed, 0);
    }
}
