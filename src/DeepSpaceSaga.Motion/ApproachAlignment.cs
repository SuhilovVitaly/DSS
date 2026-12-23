using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Motion.ApproachKinematics;

namespace DeepSpaceSaga.Motion;

/// <summary>Turn onto a crossing course, turn back, then overtake on the target's line.</summary>
internal static class ApproachAlignment
{
    private const double MaxTimeFactor = 1.01;
    private const double Rad = Math.PI / 180;
    private readonly record struct Join(double FirstMs, double SecondMs, double Course, double Along);

    internal static ApproachRoute Prefer(ApproachRoute fastest, ApproachKinematics drive, bool legacy = false)
    {
        var fallback = fastest with { AlignmentMs = fastest.DurationMs };
        if (Math.Max(drive.Initial, drive.Cruise) <= fastest.Track!.SpeedKmS ||
            fastest.Type[1] == 'S' && fastest.Third <= 1e-7) return fallback;

        double heading = ArrivalPlan.Delta(fastest.TargetDirection, fastest.Direction);
        double minimum = fastest.DurationMs;
        var best = Find(fastest, drive, heading, Deadline(minimum)) ?? fallback;
        minimum = Math.Min(minimum, best.DurationMs);

        // A nearby target inside the turning circle may require a full
        // revolution even when the initial courses are almost parallel.
        // The old search is retained only for validating existing saves.
        double revolution = Math.CopySign(360, heading);
        if (!legacy || Math.Abs(heading) > 90) Consider(heading - revolution);
        if (!legacy) Consider(heading + revolution);
        return best;

        void Consider(double angle)
        {
            var candidate = Find(fastest, drive, angle, Deadline(minimum));
            if (candidate == null) return;
            minimum = Math.Min(minimum, candidate.DurationMs);
            if (best.DurationMs > Deadline(minimum) || candidate.AlignmentMs < best.AlignmentMs ||
                candidate.AlignmentMs == best.AlignmentMs && candidate.DurationMs < best.DurationMs)
                best = candidate;
        }
    }

    private static double Deadline(double ms)
    {
        // Respect both continuous contact time and the whole millisecond
        // charged to the simulation, including very short passes.
        double ticks = Math.Ceiling(ms - 1e-7);
        return Math.Min(1e13, Math.Min(ms * MaxTimeFactor, Math.Floor(ticks * MaxTimeFactor)));
    }

    private static ApproachRoute? Find(ApproachRoute fastest, ApproachKinematics drive, double heading, double limit)
    {
        var track = fastest.Track!;
        double speed = track.SpeedKmS;
        // When braking below target speed, the closing distance peaks before the deadline.
        if (drive.Cruise < speed && drive.Acceleration < 0)
            limit = Math.Min(limit, (speed - drive.Initial) * 1000 / drive.Acceleration);

        var (sin, cos) = Math.SinCos(fastest.TargetDirection * Rad);
        double dx = (track.X - fastest.X) / 10, dy = (track.Y - fastest.Y) / 10;
        double along = dx * sin - dy * cos, cross = dx * cos + dy * sin;
        int rate = fastest.TurnRate;
        double earliest = Math.Abs(heading) * 1000 / rate;
        double latest = Math.Min(limit, fastest.DurationMs);
        if (latest <= earliest) return null;

        // After joining, every kilometre travelled contributes to down-track
        // progress. The loss incurred before joining must fit the ETA budget.
        double Surplus(double ms) => drive.DistanceKm(ms) - speed * ms / 1000 - along;
        double budget = Surplus(limit);
        if (budget < 0) return null;
        bool Fits(double ms, out Join join) =>
            TryJoin(drive, rate, heading, cross, ms, out join) && drive.DistanceKm(ms) - join.Along <= budget;

        if (!Fits(latest, out var best)) return null;
        // A feasible join can always be extended by flying straight. Search
        // for the earliest one, independently of the simulation tick size.
        for (int i = 0; i < 56 && latest - earliest > .00001; i++)
        {
            double mid = (earliest + latest) / 2;
            if (Fits(mid, out var candidate))
            {
                latest = mid;
                best = candidate;
            }
            else earliest = mid;
        }

        double loss = drive.DistanceKm(latest) - best.Along;
        if (Surplus(latest) >= loss || latest >= fastest.DurationMs - .001) return null;
        double low = latest;
        for (int i = 0; i < 64 && limit - low > .000001; i++)
        {
            double mid = (low + limit) / 2;
            if (Surplus(mid) >= loss) limit = mid;
            else low = mid;
        }

        double first = drive.DistanceKm(best.FirstMs) * 10;
        double second = drive.DistanceKm(best.SecondMs) * 10;
        var target = LinearMotionPredictor.PredictStraightPose(track.X, track.Y, fastest.TargetDirection, speed, limit);
        return fastest with
        {
            Type = (best.Course < heading ? "LS" : "RS") + (best.Course > 0 ? "L" : "R"),
            First = first, Second = second - first, Third = drive.DistanceKm(limit) * 10 - second,
            TargetX = target.X, TargetY = target.Y, AlignmentMs = latest,
            Profile = new(drive.Acceleration, drive.Cruise, best.FirstMs, best.SecondMs, limit)
        };
    }

    // In the target frame, north is the desired heading and east is cross-track.
    // The first turn starts at zero, the last ends at ms. The intervening
    // course is bounded by the available steering time and forward hemisphere.
    private static bool TryJoin(ApproachKinematics drive, int rate, double heading, double cross, double ms, out Join join)
    {
        double slack = Math.Max(0, ms * rate / 1000 - Math.Abs(heading)) / 2;
        double left = Math.Max(-90, Math.Min(heading, 0) - slack);
        double right = Math.Min(90, Math.Max(heading, 0) + slack);
        double course = 0;
        join = default;
        for (int i = 0; i < 48; i++)
        {
            double a = Math.Abs(course - heading) * 1000 / rate;
            double b = Math.Max(a, ms - Math.Abs(course) * 1000 / rate);
            var pose = drive.Advance(new(0, 0, heading), 0, a, Math.Sign(course - heading) * rate);
            pose = drive.Advance(pose, a, b, 0);
            pose = drive.Advance(pose, b, ms, -Math.Sign(course) * rate);
            double error = pose.X / 10 - cross;
            if (Math.Abs(error) < 1e-9)
            {
                join = new(a, b, course, -pose.Y / 10);
                return true;
            }
            if (error > 0) right = course;
            else left = course;
            if (right - left < 1e-12) return false;

            // The arcs are anchored at opposite ends. Only the straight
            // interval contributes to the derivative with respect to course.
            double slope = (drive.DistanceKm(b) - drive.DistanceKm(a)) * Math.Cos(course * Rad) * Rad;
            double next = slope > 0 ? course - error / slope : course;
            // At either extreme a residual pointing farther out is unreachable.
            if (next < left && course != left) course = left;
            else if (next > right && course != right) course = right;
            else course = next > left && next < right ? next : (left + right) / 2;
        }
        return false;
    }
}
