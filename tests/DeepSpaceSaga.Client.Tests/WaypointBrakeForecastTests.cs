using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class WaypointBrakeForecastTests
{
    private static FlightFrame Start(double speed, double heading, double range, double radians, bool near)
    {
        var request = new FlightRequest(FlightModes.Route, PilotSpeed: true,
            Points: [new(range * 10 * Math.Sin(radians), -range * 10 * Math.Cos(radians))],
            DistanceKm: near ? 100 : null, RadiusSource: near ? "Manual" : null,
            FinalMode: near ? FlightFinal.Near : FlightFinal.Stop);
        var state = RoutePlan.Select(new("route", "p", "motor", request), 0);
        return new(state, new("p", 0, 0, speed, heading), null, .04, .04, 6, 4, 13355, 0);
    }

    [Theory]
    [InlineData(3.5275, 150.299, 281.506, .5415, true)]
    [InlineData(5.4489, 350.814, 492.352, 4.0463, true)]
    [InlineData(3.7043, 176.908, 96.31, 4.8922, false)]
    public void LineAndEtaReachTheActualStoppingPoint(double v, double heading, double km, double bearing, bool near)
    {
        var frame = Start(v, heading, km, bearing, near);
        var line = NavigationTrajectoryProjector.ProjectRoute(frame);
        var leg = Assert.IsType<FlightEstimatePlan.Leg>(line.Leg);
        var actual = PilotNavigation.Step(frame with { DeltaMs = leg.Ms });
        Assert.Equal(FlightStatus.Completed, actual.State.Status);
        Assert.Equal(0, actual.Ship.SpeedKmS);
        Assert.Equal(actual.DistanceKm, leg.Km, 5);
        Assert.InRange(ArrivalPlan.Range(actual.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .00001);
        var half = PilotNavigation.Step(frame with { DeltaMs = leg.Ms / 2 });
        var tail = NavigationTrajectoryProjector.ProjectRoute(frame with
        {
            Ship = half.Ship, State = half.State, MotionTimeMs = frame.MotionTimeMs + half.UsedMs
        });
        Assert.Equal(leg.Ms - half.UsedMs, tail.Leg!.Value.Ms);
    }
}
