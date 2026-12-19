using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

/// <summary>Scalar target with independent steering. Time is physical, never calendar time.</summary>
public readonly record struct SpeedPlan(double TargetKmS, double Acceleration, double DurationMs, double DistanceKm)
{
    public static bool Valid(double? valueMps, double maximumKmS) =>
        valueMps is >= 0 and < double.PositiveInfinity && double.IsFinite(maximumKmS) &&
        maximumKmS > 0 && valueMps.Value <= maximumKmS * 1000;

    public static SpeedPlan Create(double currentKmS, double targetMps, double maximumKmS, double thrust, double brake)
    {
        if (!Valid(targetMps, maximumKmS) || !double.IsFinite(currentKmS) || currentKmS < 0 ||
            !double.IsFinite(thrust) || thrust <= 0 || !double.IsFinite(brake) || brake <= 0)
            throw new ArgumentOutOfRangeException(nameof(targetMps));
        double target = targetMps / 1000;
        double acceleration = target > currentKmS ? thrust : -brake;
        double seconds = Math.Abs((target - currentKmS) / acceleration);
        return new(target, seconds == 0 ? 0 : acceleration, seconds * 1000, (currentKmS + target) * seconds / 2);
    }

    public (ObjectMotionSnapshot Ship, double PathKm) Sample(ObjectMotionSnapshot start, double elapsedMs)
    {
        if (!double.IsFinite(elapsedMs) || elapsedMs < 0) throw new ArgumentOutOfRangeException(nameof(elapsedMs));
        var arc = SampleArc(start.X, start.Y, start.SpeedKmS, start.Direction,
            start.TurnHoldRateDegPerSec ?? 0, elapsedMs, out double path);
        return (start with
        {
            X = arc.X,
            Y = arc.Y,
            SpeedKmS = arc.SpeedKmS,
            Direction = arc.Direction,
            SpeedHoldLatched = false,
            SpeedHoldAccelerationKmS2 = null
        }, path);
    }

    internal (double X, double Y, double SpeedKmS, double Direction) SampleArc(
        double x, double y, double speed, double heading, double rate, double elapsedMs, out double path)
    {
        double ms = Math.Min(elapsedMs, DurationMs);
        var arc = HoldMotion.SampleArc(x, y, speed, heading, Acceleration, rate, ms);
        path = (arc.SpeedKmS + speed) * ms / 2000;
        if (elapsedMs < DurationMs) return arc;
        path = DistanceKm + TargetKmS * (elapsedMs - ms) / 1000;
        return HoldMotion.SampleArc(arc.X, arc.Y, TargetKmS, arc.Direction, 0, rate, elapsedMs - ms);
    }
}
