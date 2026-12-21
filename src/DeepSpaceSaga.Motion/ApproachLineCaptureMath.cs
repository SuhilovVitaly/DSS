using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class ApproachLineCaptureMath
{
    public static double BurnMs(ApproachRoute route) => ApproachKinematics.From(route).BurnMs;

    public static double RemainingKm(ApproachRoute route) =>
        Math.Max(0, route.Length / 10 - ApproachKinematics.From(route).DistanceKm(route.ElapsedMs));

    /// <summary>Allocation-free pose at absolute route time, shared by simulation and map previews.</summary>
    public static (double X, double Y, double Direction) PredictPose(ApproachRoute route, double elapsed)
    {
        if (route.Profile != null)
        {
            var pose = ApproachKinematics.From(route).Sample(route, elapsed);
            return (pose.X, pose.Y, pose.Direction);
        }
        double travel = elapsed / 1000 * route.SpeedKmS * 10;
        double x = route.X, y = route.Y, heading = route.Direction * Math.PI / 180;
        double radius = route.SpeedKmS * 10 / (route.TurnRate * Math.PI / 180);
        ReadOnlySpan<double> lengths = stackalloc double[] { route.First, route.Second, route.Third };
        for (int i = 0; i < 3; i++)
        {
            double distance = Math.Min(travel, lengths[i]);
            travel -= distance;
            int sign = route.Type[i] == 'L' ? -1 : route.Type[i] == 'R' ? 1 : 0;
            if (sign == 0)
            {
                x += distance * Math.Sin(heading);
                y -= distance * Math.Cos(heading);
            }
            else
            {
                double next = heading + sign * distance / radius;
                x += radius / sign * (Math.Cos(heading) - Math.Cos(next));
                y += radius / sign * (Math.Sin(heading) - Math.Sin(next));
                heading = next;
            }
        }
        x += travel * Math.Sin(heading);
        y -= travel * Math.Cos(heading);
        bool complete = elapsed >= route.DurationMs - 1e-7;
        return (x, y, complete ? route.TargetDirection : (heading * 180 / Math.PI % 360 + 360) % 360);
    }
}
