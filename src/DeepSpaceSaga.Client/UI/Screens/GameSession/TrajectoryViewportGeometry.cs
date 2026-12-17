using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

/// <summary>Analytic continuation of straight motion; cost is independent of zoom and flight time.</summary>
internal static class TrajectoryViewportGeometry
{
    // Trim only when the projected path actually reaches the station ahead of the ship.
    internal static void StopAtStation(List<FutureTrajectoryPoint> points, double x, double y)
    {
        for (int i = 1; i < points.Count; i++)
        {
            var a = points[i - 1];
            var b = points[i];
            if ((x - a.X) * (b.X - a.X) + (y - a.Y) * (b.Y - a.Y) <= 0) continue;
            if (!NavigationWaypointMath.CheckSegmentArrival(a.X, a.Y, b.X, b.Y, x, y).IsArrived) continue;
            points[i] = new(x, y);
            points.RemoveRange(i + 1, points.Count - i - 1);
            return;
        }
    }

    internal static void ExtendToEdge(List<FutureTrajectoryPoint> points, double direction,
        CameraState camera, int width, int height)
    {
        if (points.Count == 0 || width <= 0 || height <= 0 || !double.IsFinite(direction)) return;
        var origin = points[^1];
        double angle = direction * Math.PI / 180;
        double dx = Math.Sin(angle), dy = -Math.Cos(angle);
        var min = camera.ScreenToWorld(0, 0, width, height);
        var max = camera.ScreenToWorld(width, height, width, height);
        double enter = 0, exit = double.PositiveInfinity;
        if (!ClipAxis(origin.X, dx, min.X, max.X, ref enter, ref exit) ||
            !ClipAxis(origin.Y, dy, min.Y, max.Y, ref enter, ref exit) ||
            !double.IsFinite(exit) || exit <= 0) return;
        points.Add(new(origin.X + exit * dx, origin.Y + exit * dy));
    }

    private static bool ClipAxis(double origin, double direction, double min, double max, ref double enter, ref double exit)
    {
        if (Math.Abs(direction) < 1e-12) return origin >= min && origin <= max;
        double a = (min - origin) / direction, b = (max - origin) / direction;
        enter = Math.Max(enter, Math.Min(a, b));
        exit = Math.Min(exit, Math.Max(a, b));
        return exit >= enter;
    }
}
