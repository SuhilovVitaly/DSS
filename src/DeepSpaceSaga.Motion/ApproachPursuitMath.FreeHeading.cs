using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static partial class ApproachPursuitMath
{
    // For a free arrival heading a turn can lead straight into an opposite
    // turn. The terminal arc can be shorter OR longer than half a revolution.
    internal static ApproachRoute? FreeHeadingCurve(ObjectMotionSnapshot ship, ObjectMotionSnapshot target,
        int turn, long limitMs)
    {
        double omega = turn * Math.PI / 180000;
        double radius = ship.SpeedKmS * .01 / omega;
        double heading = ship.Direction * Math.PI / 180;
        double dx = (target.X - ship.X) / radius, dy = (target.Y - ship.Y) / radius;
        double bearing = (target.Direction - ship.Direction) * Math.PI / 180;
        double ratio = target.SpeedKmS / ship.SpeedKmS;
        double upper = Math.Min(2 * Math.Tau, limitMs * omega);
        ApproachRoute? best = null;
        Search(-1);
        Search(1);
        return best;

        void Search(int side)
        {
            // Unit turn radius, time in radians. Relative to the first turn
            // centre the target must equal 2 exp(ia) - exp(i(a-b)).
            double x = 1 - side * (dx * Math.Cos(heading) + dy * Math.Sin(heading));
            double y = dx * Math.Sin(heading) - dy * Math.Cos(heading);
            double vx = -side * ratio * Math.Sin(bearing), vy = ratio * Math.Cos(bearing);
            double cross = x * vy - y * vx;
            Span<double> points = stackalloc double[16];
            int count = 0;
            points[count++] = 0;
            points[count++] = upper;
            if (ratio > 0)
            {
                double v2 = ratio * ratio;
                double center = -(x * vx + y * vy) / ratio;
                double normal = cross / ratio;
                // Domain boundaries at D=1,9 and the a=0 wrap on the other circle.
                AddCircleCrossings(points, ref count, center, normal, 1, 1 / ratio, 0, upper);
                AddCircleCrossings(points, ref count, center, normal, 3, 1 / ratio, 0, upper);
                AddCircleCrossings(points, ref count, center + 2 * vx / ratio, (cross - 2 * vy) / ratio,
                    1, 1 / ratio, 0, upper);

                // With D=x²+y²=5-4cos(b), (a+b)'=(cross+3*tan(b/2)*dot)/D.
                // Squaring (a+b)'=1 gives the following quadratic in D.
                double p = 9 + 2 * cross - 9 * v2;
                double q = 8 * cross * cross - 18 * cross + 9 * v2;
                double disc = p * p + 4 * q;
                if (disc >= 0)
                {
                    for (int sign = -1; sign <= 1; sign += 2)
                    {
                        double d = (p + sign * Math.Sqrt(disc)) / 2;
                        if (d is > 1 and < 9)
                            AddCircleCrossings(points, ref count, center, normal, Math.Sqrt(d), 1 / ratio, 0, upper);
                    }
                }
            }
            points[..count].Sort();
            for (int branch = -1; branch <= 1; branch += 2)
            {
                for (int i = 0; i < count; i++)
                {
                    Check(points[i], branch);
                    if (i == 0 || points[i] <= points[i - 1]) continue;
                    double lo = InsideBoundary(points[i - 1], points[i], 1);
                    double hi = InsideBoundary(points[i], points[i - 1], 1);
                    double left = Error(lo, branch, out _);
                    if (!(left * Error(hi, branch, out _) <= 0)) continue;
                    for (int n = 0; n < 55; n++)
                    {
                        double mid = (lo + hi) / 2;
                        if (mid == lo || mid == hi) break;
                        if (left * Error(mid, branch, out _) > 0) lo = mid;
                        else hi = mid;
                    }
                    Check((lo + hi) / 2, branch);
                }
            }

            double Error(double time, int branch, out double first)
            {
                double u = x + vx * time, v = y + vy * time;
                double cosine = (5 - u * u - v * v) / 4;
                first = 0;
                if (Math.Abs(cosine) > 1 + 1e-12) return double.NaN;
                double second = Math.Acos(Math.Clamp(cosine, -1, 1));
                if (branch < 0) second = Math.Tau - second;
                first = Mod2Pi(Math.Atan2(v, u) - Math.Atan2(Math.Sin(second), 2 - cosine));
                return first + second - time;
            }

            void Check(double time, int branch)
            {
                if (time <= 0 || time > upper || !(Math.Abs(Error(time, branch, out double first)) <= 1e-10)) return;
                double second = time - first;
                if (second < 0 || best != null && time / omega >= best.DurationMs) return;
                double final = Mod2Pi(heading + side * (first - second)) * 180 / Math.PI;
                var end = LinearMotionPredictor.PredictStraightPose(target.X, target.Y, target.Direction,
                    target.SpeedKmS, time / omega);
                best = new(ship.X, ship.Y, ship.Direction, ship.SpeedKmS, turn, side < 0 ? "LRL" : "RLR",
                    first * radius, second * radius, 0, end.X, end.Y, final);
            }
        }
    }
}
