using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

// Times relative to the start of synchronization, on the controller's clock.
// An unknown upper bound must never be treated as a successful arrival.
internal readonly record struct MeetingBounds(long Earliest, long Latest)
{
    internal static MeetingBounds Estimate(FlightFrame f)
    {
        var s = f.Ship;
        var t = f.Target!;
        double cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        if (f.State.TargetId == null || f.State.Request.RadiusSource == "Objective" ||
            !PilotNavigation.IsDynamicMeeting(f.State.Request) || !LinearMotionPredictor.IsLinear(t) ||
            t.SpeedKmS <= 0 || t.SpeedKmS > cap || f.MotionTimeMs < 0 ||
            f.State.HorizonMs is < 0 or > 1_000_000 || f.TurnDegS is < 1 or > 90 ||
            f.AccelerationKmS2 is < .001 or > 100 || f.BrakeKmS2 is < .001 or > 100 ||
            s.SpeedKmS > 100 || cap > 100)
            return new(0, long.MaxValue);

        double angle = Math.Abs(ArrivalPlan.Delta(s.Direction, t.Direction));
        double excess = s.SpeedKmS - t.SpeedKmS;
        double acceleration = excess >= 0 ? f.BrakeKmS2 : f.AccelerationKmS2;
        // Allow the velocity and heading tolerances plus numerical slack.
        const double guard = 2e-6;
        double speedTime = (Math.Abs(excess) - guard) / acceleration;
        double turnTime = (angle - guard) / f.TurnDegS;
        long earliest = Boundary(f, Math.Max(speedTime, turnTime));
        // A truncated horizon is itself a possible last synchronization tick.
        earliest = Math.Min(earliest, f.State.HorizonMs);
        var unknown = new MeetingBounds(earliest, long.MaxValue);

        if ((f.State.Request.DistanceKm ?? 0) != 0 || f.State.HorizonMs > 600_000 ||
            Math.Abs(s.X) > 50_000_000 || Math.Abs(s.Y) > 50_000_000 ||
            Math.Abs(t.X) > 50_000_000 || Math.Abs(t.Y) > 50_000_000 ||
            s.SpeedKmS > 6 || t.SpeedKmS > 6 || t.Direction is < 0 or >= 360 ||
            s.Direction is < 0 or >= 360) return unknown;

        double seconds = Math.Max(Math.Abs(excess) / acceleration, angle / f.TurnDegS);
        long latest = Boundary(f, seconds + 1e-7);
        if (latest > f.DeltaMs || latest > f.State.HorizonMs) return unknown;

        // Within the capture disk both errors decrease monotonically. Integrate
        // their triangular envelopes to bound total drift before velocity match.
        double range = ArrivalPlan.Range(s, t.X, t.Y);
        double drift = excess * excess / (2 * acceleration) +
            Math.Max(s.SpeedKmS, t.SpeedKmS) * (angle * Math.PI / 180) * angle / (2 * f.TurnDegS);
        if (range + drift < RangePlan.Tolerance(0) - .001 ||
            IsBrakingLine(f, t, excess))
            return new(earliest, latest);
        return unknown;
    }

    private static long Boundary(FlightFrame f, double seconds)
    {
        if (seconds <= 0) return 0;
        long offset = f.MotionTimeMs % 100;
        return (long)Math.Ceiling((seconds * 1000 + offset) / 100) * 100 - offset;
    }

    private static bool IsBrakingLine(FlightFrame f, ObjectMotionSnapshot target, double excess)
    {
        var ship = f.Ship;
        if (ship.Direction != target.Direction || target.SpeedKmS < .7 || excess <= 0 ||
            f.BrakeKmS2 is < .01 or > .1) return false;

        double theta = target.Direction * Math.PI / 180;
        double dx = (target.X - ship.X) / 10, dy = (target.Y - ship.Y) / 10;
        double along = dx * Math.Sin(theta) - dy * Math.Cos(theta);
        double across = dx * Math.Cos(theta) + dy * Math.Sin(theta);

        // At full braking the ideal gap D = excess² / (2b) is invariant up
        // to the shrinking excess. Allow 6.1 m for the rounded entry time.
        // With lateral error <= .00075 km and target speed >= .7 km/s
        // the correction is <= .6 * .00075 / .7 < .00065 rad outside the disk
        // (positive along gap). Even a reversal fits one full tick at 1 deg/s.
        // At a crossing allow one tick at that angle, then at most half
        // the lateral travel as the heading ramps back to zero or beyond.
        // 1.5 * .6 * .00065 + .0001 (roundoff over 6001 ticks) < .00075 km.
        // Along-track loss <= 3600 * .00065² / 2 km keeps range within .01 of D.
        // Outside .1 km, D >= .09 and requested excess <= sqrt(b*(D+.01))
        // < .75 * excess. The speed gap exceeds b*.1, hence braking stays
        // saturated. Inside, the controller directly matches velocity.
        return Math.Abs(across) <= 1e-6 &&
            Math.Abs(along - excess * excess / (2 * f.BrakeKmS2)) <= .0061;
    }
}
