namespace DeepSpaceSaga.Motion;

public static partial class ApproachPursuitMath
{
    internal readonly record struct ApproachInterceptSolution(
        bool HasIntercept,
        double TargetXAtIntercept,
        double TargetYAtIntercept,
        ApproachFlyThroughPlan Plan)
    {
        /// <summary>The canonical "no achievable rendezvous" result.</summary>
        public static readonly ApproachInterceptSolution None = new(false, 0, 0, default);
    }

    private readonly record struct CurveBranch(string Type, bool ShortMiddle = false);

    private static bool TryCreateLineCurvePlan(
        double along,
        double cross,
        double headingRadians,
        double turnRadius,
        double endpoint,
        CurveBranch branch,
        out ApproachFlyThroughPlan plan)
    {
        plan = default;
        // Stay in the target frame during the search. Roundoff from repeatedly
        // rotating almost-coincident world positions can otherwise create a loop.
        double dx = (endpoint - along) / turnRadius, dy = cross / turnRadius;
        if (Math.Abs(dy) < 1e-12)
            dy = 0;
        double normalizedDistance = Math.Sqrt(dx * dx + dy * dy);
        double theta = Mod2Pi(Math.Atan2(dy, dx));
        double alpha = Mod2Pi(headingRadians - theta);
        double beta = Mod2Pi(-theta);
        if (!TryEvaluateCurveType(branch.Type, alpha, beta, normalizedDistance,
                out double first, out double second, out double third, branch.ShortMiddle))
            return false;

        plan = new ApproachFlyThroughPlan(
            branch.Type,
            first * turnRadius,
            second * turnRadius,
            third * turnRadius);
        return true;
    }

    // Geometry is normalized by the turning radius. In the target frame +X is
    // forward, +Y is Cartesian left; cross is the screen-coordinate right offset.
    // A fixed family can change branch only when a tangent/arc vanishes, the two
    // turning circles coincide, or a tangent/three-arc construction becomes invalid.
    // Between these points the length formulas are smooth.
    private static int GetCurveBreakpoints(
        double along, double cross, double headingRadians, double radius,
        CurveBranch branch, double lower, double upper, double weight, Span<double> points)
    {
        string type = branch.Type;
        int count = 0;
        AddPoint(points, ref count, lower, lower, upper);
        AddPoint(points, ref count, upper, lower, upper);
        double a = along / radius, y = -cross / radius;
        double s = type[0] == 'L' ? 1 : -1;
        double e = type[2] == 'L' ? 1 : -1;
        double cx = a - s * Math.Sin(headingRadians);
        double cy = y + s * Math.Cos(headingRadians);
        double v = e - cy;
        AddPoint(points, ref count, cx * radius, lower, upper);

        if (type[1] == 'S')
        {
            double shift = e - s;
            AddCircleCrossings(points, ref count, cx, v, Math.Abs(shift), radius, lower, upper);
            // First/last turn wraps when the tangent heading equals the start/end heading.
            AddTangent(points, ref count, headingRadians, cx, v, shift, radius, lower, upper);
            AddTangent(points, ref count, 0, cx, v, shift, radius, lower, upper);
            // L'(x) = cos(tangent heading). Stationary points of weight*L(x)-x.
            if (weight > 1)
            {
                double phi = Math.Acos(1 / weight);
                AddTangent(points, ref count, phi, cx, v, shift, radius, lower, upper);
                AddTangent(points, ref count, -phi, cx, v, shift, radius, lower, upper);
            }
        }
        else
        {
            AddCircleCrossings(points, ref count, cx, v, 4, radius, lower, upper);
            // A zero first turn places the middle circle opposite the start circle.
            double mx = a + s * Math.Sin(headingRadians);
            double my = y - s * Math.Cos(headingRadians);
            AddCircleCrossings(points, ref count, mx, e - my, 2, radius, lower, upper);
            // A zero last turn places it opposite the end circle.
            AddCircleCrossings(points, ref count, cx, -e - cy, 2, radius, lower, upper);

            // With u=x-cx, d²=u²+v², L'=±4u/(d*sqrt(16-d²)).
            // weight*L'=1 requires u>0 for a short middle arc, u<0 for a long one.
            double v2 = v * v;
            if (v2 <= 16)
            {
                double b = 2 * v2 + 16 * (weight * weight - 1);
                double c = v2 * (v2 - 16);
                double discriminant = b * b - 4 * c;
                double sqrt = Math.Sqrt(Math.Max(0, discriminant));
                double z = b >= 0 && b + sqrt > 0 ? -2 * c / (b + sqrt) : (-b + sqrt) / 2;
                if (z >= 0)
                    AddPoint(points, ref count, (cx + (branch.ShortMiddle ? 1 : -1) * Math.Sqrt(z)) * radius, lower, upper);
            }
        }

        points[..count].Sort();
        int unique = 0;
        for (int i = 0; i < count; i++)
            if (unique == 0 || points[i] != points[unique - 1])
                points[unique++] = points[i];
        return unique;
    }

    private static void AddPoint(Span<double> points, ref int count, double x, double lower, double upper)
    {
        if (double.IsFinite(x) && x >= lower && x <= upper)
            points[count++] = x;
    }

    private static void AddCircleCrossings(Span<double> points, ref int count,
        double center, double vertical, double distance, double radius, double lower, double upper)
    {
        double squared = distance * distance - vertical * vertical;
        if (squared < 0)
            return;
        double offset = Math.Sqrt(squared);
        AddPoint(points, ref count, (center - offset) * radius, lower, upper);
        AddPoint(points, ref count, (center + offset) * radius, lower, upper);
    }

    private static void AddTangent(Span<double> points, ref int count,
        double phi, double cx, double v, double shift, double radius, double lower, double upper)
    {
        double sin = Math.Sin(phi), cos = Math.Cos(phi);
        if (Math.Abs(sin) <= 1e-14)
            return; // Collinear tangents have constant heading; cx already splits their domain.
        double straight = (v - shift * cos) / sin;
        if (straight >= 0)
            AddPoint(points, ref count, (cx + straight * cos - shift * sin) * radius, lower, upper);
    }

    // One-sided probes exclude angle wraps from root brackets. Their displacement
    // accounts for both turning radius and floating-point spacing at the boundary.
    private static double InsideBoundary(double boundary, double toward, double radius)
    {
        double step = Math.Min(Math.Abs(toward - boundary) / 4,
            Math.Max(radius * 1e-10, Math.Abs(boundary) * 2e-15));
        double candidate = boundary + Math.CopySign(step, toward - boundary);
        if (candidate == boundary)
            candidate = toward > boundary ? Math.BitIncrement(boundary) : Math.BitDecrement(boundary);
        return candidate;
    }

    /// <summary>
    /// Select the shortest positive rendezvous among all six Dubins families.
    /// At equal lengths, prefer the earliest sustained alignment, then family order.
    /// Each family is split at its domain boundaries, angle wraps and stationary
    /// residuals before solving, so close roots and tangent roots need no sample grid.
    /// Faster incoming targets are searched too; speed alone does not decide feasibility.
    /// </summary>
    internal static ApproachInterceptSolution SolveInterceptFlyThroughPlan(
        double shipX, double shipY, double shipDirectionDegrees, double shipSpeedKmS,
        double targetX, double targetY, double targetDirectionDegrees,
        double targetSpeedKmS, int angularInertiaDegPerSec, string? curveType = null)
    {
        if (shipSpeedKmS <= 0 || angularInertiaDegPerSec <= 0 || targetSpeedKmS <= 0)
            return ApproachInterceptSolution.None;

        double speed = shipSpeedKmS * UnitsPerKmS;
        double targetSpeed = targetSpeedKmS * UnitsPerKmS;
        double radius = speed / (angularInertiaDegPerSec * Math.PI / 180);
        double angle = targetDirectionDegrees * Math.PI / 180;
        double fx = Math.Sin(angle), fy = -Math.Cos(angle);
        double along = (shipX - targetX) * fx + (shipY - targetY) * fy;
        double cross = (shipX - targetX) * -fy + (shipY - targetY) * fx;
        double heading = (targetDirectionDegrees - shipDirectionDegrees) * Math.PI / 180;
        double ratio = targetSpeed / speed;
        // Straight-line reachability bounds every bounded-curvature rendezvous.
        double a = (speed - targetSpeed) * (speed + targetSpeed);
        double dot = -along * targetSpeed;
        double distanceSquared = along * along + cross * cross;
        double horizon;
        if (a > 0)
        {
            double radical = Math.Sqrt(dot * dot + a * distanceSquared);
            double lead = dot < 0 ? distanceSquared / (radical - dot) : (dot + radical) / a;
            horizon = Math.Max(5, 2 * lead + 6 * Math.PI * radius / (speed - targetSpeed));
        }
        else
        {
            if (along <= 0)
                return ApproachInterceptSolution.None;
            // Avoid subtracting two large along² terms near equal speeds.
            double discriminant = speed * speed * along * along + a * cross * cross;
            if (discriminant < 0)
                return ApproachInterceptSolution.None;
            horizon = a < 0 ? (-dot + Math.Sqrt(discriminant)) / -a : double.PositiveInfinity;
        }
        var best = ApproachInterceptSolution.None;
        const double tolerance = 1e-6;

        foreach (string type in AllCurveTypes)
        {
            if (curveType != null && type != curveType) continue;
            Search(new(type));
            // A moving target requires simultaneous arrival. The short middle arc
            // can meet that constraint even when a fixed-endpoint path arrives early.
            if (type[1] != 'S') Search(new(type, ShortMiddle: true));
        }
        return best;

        // At a root the travelled length is speed * time. Retain ties,
        // the residual tolerance and a generous margin for representable spacing.
        bool TooLate(double length) => best.HasIntercept &&
            length > best.Plan.RemainingUnits + Math.Max(.001, length * 1e-12);

        void Search(CurveBranch branch)
        {
            Span<double> points = stackalloc double[32];
            double upper = a == 0 ? EqualSpeedUpper(branch) : targetSpeed * horizon;
            int count = GetCurveBreakpoints(along, cross, heading, radius, branch, 0, upper, ratio, points);
            for (int i = 0; i < count; i++)
            {
                if (i > 0 && TooLate(speed * (points[i - 1] / targetSpeed))) break;
                Check(branch, points[i]);
                if (i == 0)
                    continue;
                double lo = InsideBoundary(points[i - 1], points[i], radius);
                double hi = InsideBoundary(points[i], points[i - 1], radius);
                bool hasLow = Curve(branch, lo, out var low);
                bool hasHigh = Curve(branch, hi, out var high);
                if (hasLow) CheckPlan(lo, low);
                if (hasHigh) CheckPlan(hi, high);
                if (!hasLow || !hasHigh) continue;
                double lowResidual = Residual(low, lo);
                double highResidual = Residual(high, hi);
                if (Math.Sign(lowResidual) == Math.Sign(highResidual))
                    continue;
                // On a straight middle segment |L'(x)| <= 1 between breakpoints.
                // Even closing at the sum of both speeds cannot beat this bound.
                if (branch.Type[1] == 'S' && lowResidual > 0 &&
                    TooLate(speed * (lo / targetSpeed + lowResidual / (speed + targetSpeed)))) continue;
                for (int iteration = 0; iteration < 100; iteration++)
                {
                    if (iteration == 5 && TooLate(speed * (lo / targetSpeed))) break;
                    double mid = lo + (hi - lo) / 2;
                    if (mid == lo || mid == hi || !Curve(branch, mid, out var candidate))
                        break;
                    double residual = Residual(candidate, mid);
                    // Near equal speeds amplify a small residual into a large
                    // time/length error. Refine the bracket to machine precision;
                    // the residual tolerance is only an acceptance check.
                    if (residual == 0)
                    {
                        Check(branch, mid);
                        break;
                    }
                    if (Math.Sign(residual) == Math.Sign(lowResidual))
                    {
                        lo = mid;
                        lowResidual = residual;
                    }
                    else
                        hi = mid;
                }
                Check(branch, lo + (hi - lo) / 2);
            }
        }

        bool Curve(CurveBranch branch, double x, out ApproachFlyThroughPlan plan) =>
            TryCreateLineCurvePlan(along, cross, heading, radius, x, branch, out plan);

        double EqualSpeedUpper(CurveBranch branch)
        {
            string type = branch.Type;
            // All finite domain/wrap boundaries are analytic. Beyond the last one,
            // a CSC residual L(x)-x decreases monotonically to its asymptote; CCC
            // curves have a bounded domain. No arbitrary flight-duration cap.
            Span<double> boundaries = stackalloc double[32];
            int count = GetCurveBreakpoints(along, cross, heading, radius, branch,
                0, double.MaxValue, 1, boundaries);
            double end = Math.Max(Math.Abs(along) + Math.Abs(cross) + 16 * radius,
                boundaries[count - 2] + radius);
            if (type[1] != 'S')
                return end;
            double s = type[0] == 'L' ? 1 : -1;
            double e = type[2] == 'L' ? 1 : -1;
            double cx = along - s * radius * Math.Sin(heading);
            double tangentSign = Math.Sign(cross / radius + s * (1 - Math.Cos(heading)));
            double first = Mod2Pi(-s * heading);
            if (first == 0 && s * tangentSign < 0)
                first = 2 * Math.PI;
            double last = e * tangentSign > 0 ? 2 * Math.PI : 0;
            double limit = radius * (first + last) - cx;
            if (limit >= 0)
                return end;
            while (Curve(branch, end, out var plan) && Residual(plan, end) > 0)
            {
                double next = end * 2;
                if (!double.IsFinite(next))
                    break;
                end = next;
            }
            return end;
        }

        // Bracketing, stopping and acceptance must use the same floating-point
        // expression. ratio*L-x can round to zero while L-speed*(x/targetSpeed)
        // differs by several ULPs on long, near-equal-speed rendezvous routes.
        double Residual(ApproachFlyThroughPlan plan, double x) =>
            plan.RemainingUnits - speed * (x / targetSpeed);

        void Check(CurveBranch branch, double x)
        {
            if (Curve(branch, x, out var plan)) CheckPlan(x, plan);
        }

        void CheckPlan(double x, ApproachFlyThroughPlan plan)
        {
            double time = x / targetSpeed;
            double travelled = speed * time;
            double length = plan.RemainingUnits;
            // At ~3e10 units a single double ULP exceeds 1e-6. Allow only the
            // rounding floor of these distances, not a broad relative tolerance.
            double roundingTolerance = 2 * Math.Max(
                Math.BitIncrement(length) - length, Math.BitIncrement(travelled) - travelled);
            if (Math.Abs(Residual(plan, x)) <= Math.Max(tolerance, roundingTolerance))
                Consider(x, plan, time);
        }

        void Consider(double x, ApproachFlyThroughPlan plan, double time)
        {
            if (time <= 0 || time > horizon || !double.IsFinite(plan.RemainingUnits))
                return;
            if (best.HasIntercept && !plan.IsPreferredTo(best.Plan)) return;
            best = new(true, targetX + x * fx, targetY + x * fy, plan);
        }
    }
}
