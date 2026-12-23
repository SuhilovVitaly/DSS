using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

// Score time, distance and changes of turn direction through synchronization.
// Keep the same physical clock and controller without materializing a ship,
// target and flight state for every trial tick.
internal static class RendezvousScore
{
    internal static long? CompletionMs(FlightFrame f) => CompletionMs(f, out _, out _);

    internal static long? CompletionMs(FlightFrame f, out double distanceKm, out int turns, double speedLimit = double.PositiveInfinity)
    {
        distanceKm = 0;
        turns = 0;
        int side = 0;
        if (f.Target is not { SpeedKmS: > 0 } target || !LinearMotionPredictor.IsLinear(target) ||
            f.State.TargetId == null || f.State.Request.RadiusSource == "Objective" ||
            !PilotNavigation.IsDynamicMeeting(f.State.Request))
        {
            var result = RendezvousPlan.Step(f);
            // Step coasts after completion when the caller gave it spare time.
            distanceKm = result.DistanceKm - (f.DeltaMs - result.UsedMs) * result.Ship.SpeedKmS / 1000;
            return result.State.Status == FlightStatus.Completed ? result.UsedMs : null;
        }

        double cap = f.State.SpeedLimitKmS ?? f.MaxSpeedKmS;
        if (target.SpeedKmS > cap) return null;
        double km = f.State.Request.DistanceKm ?? 0;
        double margin = RangePlan.Tolerance(km), inner = Math.Max(0, km - margin), outer = km + margin;
        long budget = f.State.HorizonMs, limit = Math.Min(f.DeltaMs, budget);
        double theta = target.Direction * Math.PI / 180;
        double sin = Math.Sin(theta), cos = Math.Cos(theta);
        double vx = target.SpeedKmS * sin, vy = -target.SpeedKmS * cos;
        double gainLimit = Math.Min(f.AccelerationKmS2, f.BrakeKmS2);
        double x = f.Ship.X, y = f.Ship.Y, v = f.Ship.SpeedKmS, heading = f.Ship.Direction;
        bool canSaturate = km == 0 && gainLimit > 0 && cap <= f.MaxSpeedKmS && cap <= 100 &&
            f.TurnDegS is >= 1 and <= 90 && f.AccelerationKmS2 <= 100 && f.BrakeKmS2 <= 100;
        bool tryLimit = canSaturate;
        long elapsed = 0;
        while (true)
        {
            if (v > speedLimit + 1e-9) return null;
            // Same multiplication order as LinearMotionPredictor.AdvanceStraight.
            double distance = target.SpeedKmS * (elapsed / 1000d) * 10;
            double dx = (target.X + distance * sin) - x, dy = (target.Y - distance * cos) - y;
            double range = Math.Sqrt(dx * dx + dy * dy) / 10;
            bool inside = range >= inner && range <= outer;
            long now = f.MotionTimeMs + elapsed;
            // A caller's partial last sample is not a synchronization boundary.
            if (inside && (elapsed == 0 || now % 100 == 0 || elapsed == budget) &&
                VelocityPlan.CompatibleLinear(v, heading, target)) return elapsed;
            if (elapsed >= limit || range - outer > (Math.Max(v, cap) + 2 * target.SpeedKmS) * (budget - elapsed) / 1000)
                return null;
            if ((elapsed == 0 || now % 1000 == 0) &&
                CannotFinish(f, target, v, heading, dx, dy, vx, vy, outer, limit - elapsed)) return null;

            long dt = Math.Min(limit - elapsed, 100 - now % 100);
            if (canSaturate && !inside && dt == 100 && (tryLimit || now % 1000 == 0))
            {
                tryLimit = AtLimits(f, heading, v, dx, dy, vx, vy, range, gainLimit, cap,
                    out double thrust, out double turn);
                if (tryLimit)
                {
                    if (Math.Sign(turn) != side) turns++;
                    side = Math.Sign(turn);
                    distanceKm += (v + thrust * dt / 2000) * dt / 1000;
                    (x, y, v, heading) = HoldMotion.SampleArc(x, y, v, heading, thrust, turn, dt);
                    elapsed += dt;
                    continue;
                }
            }
            double desired = target.SpeedKmS, course = target.Direction;
            if (!inside)
            {
                double a = (range < 1e-10 ? heading + 180 : ArrivalPlan.Bearing(dx, dy)) * Math.PI / 180;
                double d = range - km;
                (course, desired) = RangePlan.TrackingCommand(heading, vx, vy, d * Math.Sin(a), -d * Math.Cos(a), gainLimit);
                desired = Math.Clamp(desired, 0, cap);
            }
            double rate = Math.Clamp(ArrivalPlan.Delta(heading, course) * 1000 / dt, -f.TurnDegS, f.TurnDegS);
            var speed = SpeedPlan.Create(v, desired * 1000, inside ? cap : f.MaxSpeedKmS, f.AccelerationKmS2, f.BrakeKmS2);
            int direction = Math.Abs(rate) < 1e-7 ? 0 : Math.Sign(rate);
            if (direction != 0 && direction != side) turns++;
            side = direction;
            (x, y, v, heading) = speed.SampleArc(x, y, v, heading, rate, dt, out double path);
            distanceKm += path;
            elapsed += dt;
        }
    }

    // For a zero stand-off distance TrackingCommand's correction vector
    // is collinear with the displacement. Use it only to prove both controls
    // saturate for the entire 100 ms. Near any threshold use the normal path.
    private static bool AtLimits(FlightFrame f, double heading, double speed, double dx, double dy,
        double vx, double vy, double range, double gainLimit, double cap, out double thrust, out double turn)
    {
        thrust = turn = 0;
        if (range >= 100_000 || speed <= 0 || heading is < 0 or >= 360) return false;
        double gain = .1 * Math.Min(.6, Math.Sqrt(gainLimit / range));
        double sx = vx + dx * gain, sy = vy + dy * gain;
        double length = Math.Sqrt(sx * sx + sy * sy);
        double angle = heading * Math.PI / 180;
        double sin = Math.Sin(angle), cos = Math.Cos(angle);
        double dot = sin * sx - cos * sy, cross = sin * sy + cos * sx;
        // |sin(delta)| <= |delta| in radians. The dot product tests the
        // controller's 60 degree cut-off. Leave room for polar round trips.
        const double guard = 1e-7;
        if (Math.Abs(cross) <= length * (f.TurnDegS * Math.PI / 1800) + guard ||
            Math.Abs(dot - .5 * length) <= guard) return false;
        double wanted = dot < .5 * length ? 0 : Math.Min(length, cap);
        thrust = wanted < speed ? -f.BrakeKmS2 : f.AccelerationKmS2;
        turn = Math.CopySign(f.TurnDegS, cross);
        return Math.Abs(wanted - speed) > .1 * Math.Abs(thrust) + guard;
    }

    private static bool CannotFinish(FlightFrame f, ObjectMotionSnapshot target, double speed, double heading,
        double dx, double dy, double vx, double vy, double outer, long remainingMs)
    {
        double seconds = remainingMs / 1000d;
        double a = Math.Max(f.AccelerationKmS2, f.BrakeKmS2);
        // Allow the controller's matching tolerance plus roundoff. Equality can win a tie.
        const double tolerance = 2e-6;
        if (Math.Abs(speed - target.SpeedKmS) > a * seconds + tolerance ||
            Math.Abs(ArrivalPlan.Delta(heading, target.Direction)) > f.TurnDegS * seconds + tolerance)
            return true;

        // A ship arriving early could coast with the target until the deadline.
        // Bound travel from the start on the first half and backwards from
        // matched speed on the second. Ignore turns and the speed cap.
        double travel = (speed + target.SpeedKmS) * seconds / 2 + a * seconds * seconds / 4;
        double reach = travel + outer + tolerance * seconds + .01;
        double ex = dx + vx * seconds * 10, ey = dy + vy * seconds * 10;
        return ex * ex + ey * ey > 100 * reach * reach;
    }
}
