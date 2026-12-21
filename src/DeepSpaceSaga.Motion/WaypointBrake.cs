using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static partial class PilotNavigation
{
    // Rebuilding a tangent at every lower speed shrinks the turn circle
    // during braking. Keep the original curvature while the endpoint agrees.
    private static CoastIntercept.Path? ContinueStop(FlightFrame f, WaypointBrakeArc? arc, double radius)
    {
        double v = f.Ship.SpeedKmS;
        if (arc == null || v <= 0 || f.State.Phase is not ("Cruise" or "Brake" or "Closing") ||
            Math.Abs(arc.DegreesPerKm * v) > f.TurnDegS + 1e-9) return null;
        var path = new CoastIntercept.Path(arc.DegreesPerKm * v, arc.TurnKm * 1000 / v, 0);
        var end = path.At(f.Ship, arc.DistanceKm * 1000 / v);
        double error = ArrivalPlan.Range(end, f.State.X!.Value, f.State.Y!.Value) - radius;
        bool accepted = f.State.Request.FinalMode == FlightFinal.Near &&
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
