using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static partial class PilotNavigation
{
    private static CoastIntercept.Path? CoordinatePath(FlightFrame f, double x, double y, bool pass)
    {
        var point = new ObjectMotionSnapshot("point", x, y, 0, 0);
        var tangent = CoastIntercept.FindPath(f with { Target = point }, 0, long.MaxValue);
        // Inside the near turn circle a pair of opposite arcs can beat the
        // long outside tangent. Prefer a single turn within the 1% budget.
        if (!pass || tangent is not { } direct || direct.TurnMs * f.TurnDegS < 180000 ||
            f.TurnDegS != (int)f.TurnDegS) return tangent;
        var pair = ApproachPursuitMath.FreeHeadingCurve(f.Ship, point, (int)f.TurnDegS, direct.ArrivalMs);
        if (pair == null || pair.DurationMs * 1.01 >= direct.ExactMs) return tangent;
        double rate = pair.Type[0] == 'L' ? -f.TurnDegS : f.TurnDegS;
        return new(rate, pair.First * 100 / f.Ship.SpeedKmS, (long)Math.Ceiling(pair.DurationMs),
            pair.DurationMs, Reverse: true);
    }

    private static WaypointBrakeArc RemainingArc(CoastIntercept.Path path, double v, double km, double travelled)
    {
        double turn = Math.Min(km, path.TurnMs * v / 1000);
        double left = Math.Max(0, km - travelled);
        if (path.Reverse && travelled >= turn) return new(-path.Rate / v, left, left);
        return new(path.Rate / v, Math.Max(0, turn - travelled), left, path.Reverse);
    }

    // Rebuilding a tangent at every lower speed shrinks the turn circle
    // during braking. Keep the original curvature while the endpoint agrees.
    private static CoastIntercept.Path? ContinueStop(FlightFrame f, WaypointBrakeArc? arc, double radius)
    {
        double v = f.Ship.SpeedKmS;
        if (arc == null || v <= 0 || f.State.Phase is not ("Leg" or "Cruise" or "Brake" or "Closing") ||
            Math.Abs(arc.DegreesPerKm * v) > f.TurnDegS + 1e-9) return null;
        var path = new CoastIntercept.Path(arc.DegreesPerKm * v, arc.TurnKm * 1000 / v, 0, Reverse: arc.Reverse);
        var end = path.At(f.Ship, arc.DistanceKm * 1000 / v);
        double error = ArrivalPlan.Range(end, f.State.X!.Value, f.State.Y!.Value) - radius;
        bool accepted = radius > 0 && f.State.Request.FinalMode == FlightFinal.Near &&
            (f.State.Request.RadiusSource == "Manual" ? Math.Abs(error) <= RangePlan.Tolerance(radius) : error <= 0);
        return accepted || Math.Abs(error) <= .00001 ? path : null;
    }

    private static double WaypointDistance(ObjectMotionSnapshot ship, CoastIntercept.Path path,
        double x, double y, double radius)
    {
        double distance = (path.ExactMs ?? path.ArrivalMs) * ship.SpeedKmS / 1000 - radius;
        if (radius == 0 || distance >= path.TurnMs * ship.SpeedKmS / 1000 || path.TurnMs <= 0)
            return Math.Max(0, distance);

        // If the tangent starts inside the zone, subtracting its radius
        // from the total length stops at the wrong point on the arc.
        double lo = 0, hi = path.TurnMs;
        for (int i = 0; i < 42; i++)
        {
            double mid = (lo + hi) / 2;
            if (ArrivalPlan.Range(path.At(ship, mid), x, y) > radius) lo = mid;
            else hi = mid;
        }
        return hi * ship.SpeedKmS / 1000;
    }
}
