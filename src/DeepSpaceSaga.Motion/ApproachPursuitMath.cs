namespace DeepSpaceSaga.Motion;

public readonly record struct ApproachFlyThroughPlan(
    string Type,
    double FirstRemainingUnits,
    double SecondRemainingUnits,
    double ThirdRemainingUnits)
{
    public double RemainingUnits =>
        FirstRemainingUnits + SecondRemainingUnits + ThirdRemainingUnits;

    // A heading crossed in the middle of a turn is not a sustained alignment.
    // A Dubins path has a straight finish only when its last arc vanishes.
    private double FinalStraightUnits =>
        Type[1] == 'S' && ThirdRemainingUnits == 0 ? SecondRemainingUnits : 0;

    public bool IsPreferredTo(ApproachFlyThroughPlan other)
    {
        double length = RemainingUnits, previous = other.RemainingUnits;
        // Equivalent families can differ by a few representable doubles after
        // rotation and scaling. No gameplay distance allowance is applied.
        double scale = Math.Max(length, previous);
        double roundoff = 32 * (Math.BitIncrement(scale) - scale);
        if (Math.Abs(length - previous) > roundoff) return length < previous;
        return FinalStraightUnits > other.FinalStraightUnits + roundoff;
    }
}

public static partial class ApproachPursuitMath
{
    private const double UnitsPerKmS = 10.0; // 1 km/s → 10 world units/s.

    public static ApproachFlyThroughPlan CreateFlyThroughPlan(
        double shipX,
        double shipY,
        double shipDirectionDegrees,
        double shipSpeedKmS,
        double targetX,
        double targetY,
        double targetDirectionDegrees,
        int angularInertiaDegPerSec)
    {
        double directDistance = Math.Sqrt(
            (targetX - shipX) * (targetX - shipX) +
            (targetY - shipY) * (targetY - shipY));
        if (shipSpeedKmS <= 0 || angularInertiaDegPerSec <= 0)
            return new ApproachFlyThroughPlan("SSS", 0, directDistance, 0);

        double angularVelocityRadPerSec = angularInertiaDegPerSec * Math.PI / 180.0;
        double turnRadius = shipSpeedKmS * UnitsPerKmS / angularVelocityRadPerSec;

        // Convert screen coordinates/headings to Cartesian coordinates/yaw.
        double dx = targetX - shipX;
        double dy = -(targetY - shipY);
        double normalizedDistance = directDistance / turnRadius;
        double theta = Mod2Pi(Math.Atan2(dy, dx));
        double alpha = Mod2Pi((90.0 - shipDirectionDegrees) * Math.PI / 180.0 - theta);
        double beta = Mod2Pi((90.0 - targetDirectionDegrees) * Math.PI / 180.0 - theta);

        ApproachFlyThroughPlan? shortest = null;
        foreach (string type in AllCurveTypes)
        {
            if (!TryEvaluateCurveType(type, alpha, beta, normalizedDistance, out double first, out double second, out double third))
                continue;
            var plan = new ApproachFlyThroughPlan(type, first * turnRadius, second * turnRadius, third * turnRadius);
            if (double.IsFinite(plan.RemainingUnits) && (shortest == null || plan.IsPreferredTo(shortest.Value)))
                shortest = plan;
        }
        return shortest ?? new ApproachFlyThroughPlan("SSS", 0, directDistance, 0);
    }

    private static readonly string[] AllCurveTypes = { "LSL", "RSR", "LSR", "RSL", "RLR", "LRL" };

    private static bool TryEvaluateCurveType(
        string curveType, double alpha, double beta, double normalizedDistance,
        out double first, out double second, out double third, bool shortMiddle = false)
    {
        var candidate = curveType switch
        {
            "LSL" => EvaluateLsl(alpha, beta, normalizedDistance),
            "RSR" => EvaluateRsr(alpha, beta, normalizedDistance),
            "LSR" => EvaluateLsr(alpha, beta, normalizedDistance),
            "RSL" => EvaluateRsl(alpha, beta, normalizedDistance),
            "RLR" => EvaluateRlr(alpha, beta, normalizedDistance, shortMiddle),
            "LRL" => EvaluateLrl(alpha, beta, normalizedDistance, shortMiddle),
            _ => throw new ArgumentOutOfRangeException(nameof(curveType), curveType, "Unknown Dubins curve type.")
        };
        if (candidate is null)
        {
            first = second = third = 0;
            return false;
        }

        (first, second, third) = candidate.Value;
        return true;
    }

    private static (double First, double Second, double Third)? EvaluateLsl(double a, double b, double d)
    {
        // Squared circle-center distance avoids cancellation to a negative number
        // when the centers nearly coincide; same-turn tangents always exist.
        double dx = d + Math.Sin(a) - Math.Sin(b), dy = Math.Cos(b) - Math.Cos(a);
        double p2 = dx * dx + dy * dy;
        double x = Math.Atan2(dy, dx);
        return (Mod2Pi(-a + x), Math.Sqrt(p2), Mod2Pi(b - x));
    }

    private static (double First, double Second, double Third)? EvaluateRsr(double a, double b, double d)
    {
        double dx = d - Math.Sin(a) + Math.Sin(b), dy = Math.Cos(a) - Math.Cos(b);
        double p2 = dx * dx + dy * dy;
        double x = Math.Atan2(dy, dx);
        return (Mod2Pi(a - x), Math.Sqrt(p2), Mod2Pi(-b + x));
    }

    private static (double First, double Second, double Third)? EvaluateLsr(double a, double b, double d)
    {
        double p2 = -2 + d * d + 2 * Math.Cos(a - b) + 2 * d * (Math.Sin(a) + Math.Sin(b));
        if (p2 < 0) return null;
        double p = Math.Sqrt(p2);
        double x = Math.Atan2(-Math.Cos(a) - Math.Cos(b), d + Math.Sin(a) + Math.Sin(b)) - Math.Atan2(-2, p);
        return (Mod2Pi(-a + x), p, Mod2Pi(-Mod2Pi(b) + x));
    }

    private static (double First, double Second, double Third)? EvaluateRsl(double a, double b, double d)
    {
        double p2 = d * d - 2 + 2 * Math.Cos(a - b) - 2 * d * (Math.Sin(a) + Math.Sin(b));
        if (p2 < 0) return null;
        double p = Math.Sqrt(p2);
        double x = Math.Atan2(Math.Cos(a) + Math.Cos(b), d - Math.Sin(a) - Math.Sin(b)) - Math.Atan2(2, p);
        return (Mod2Pi(a - x), p, Mod2Pi(b - x));
    }

    private static double MiddleArc(double distance, bool shortMiddle)
    {
        // The two possible middle-circle centres give complementary sweeps.
        // asin retains the small angle near coincident circles.
        double angle = 2 * Math.Asin(Math.Min(1, distance / 4));
        return Mod2Pi(shortMiddle ? angle : 2 * Math.PI - angle);
    }

    private static (double First, double Second, double Third)? EvaluateRlr(double a, double b, double d, bool shortMiddle)
    {
        double dx = d - Math.Sin(a) + Math.Sin(b), dy = Math.Cos(a) - Math.Cos(b);
        double distance = Math.Sqrt(dx * dx + dy * dy);
        if (distance > 4 + 1e-12) return null;
        double p = MiddleArc(distance, shortMiddle);
        double t = Mod2Pi(a - Math.Atan2(Math.Cos(a) - Math.Cos(b), d - Math.Sin(a) + Math.Sin(b)) + p / 2);
        return (t, p, Mod2Pi(a - b - t + p));
    }

    private static (double First, double Second, double Third)? EvaluateLrl(double a, double b, double d, bool shortMiddle)
    {
        double dx = d + Math.Sin(a) - Math.Sin(b), dy = Math.Cos(b) - Math.Cos(a);
        double distance = Math.Sqrt(dx * dx + dy * dy);
        if (distance > 4 + 1e-12) return null;
        double p = MiddleArc(distance, shortMiddle);
        double t = Mod2Pi(-a - Math.Atan2(Math.Cos(a) - Math.Cos(b), d + Math.Sin(a) - Math.Sin(b)) + p / 2);
        return (t, p, Mod2Pi(Mod2Pi(b) - a - t + Mod2Pi(p)));
    }

    private static double Mod2Pi(double value)
    {
        double result = value % (2 * Math.PI);
        if (result < 0)
            result += 2 * Math.PI;
        // At a zero-turn boundary, trig roundoff must not manufacture a full loop
        // and defeat the canonical family tie-break (e.g. an exactly straight LSL).
        return result < 1e-12 || 2 * Math.PI - result < 1e-12 ? 0 : result;
    }
}
