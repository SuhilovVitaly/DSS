using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Screens.GameSession;

namespace DeepSpaceSaga.Client.Tests;

public sealed class OrbitalInterceptForecastTests
{
    [Theory]
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData("Match")]
    public void DistantOrbitProducesPursuitWithoutInventingAnArrival(string kind)
    {
        var orbit = new OrbitalElements(42162122, 42162122, 1324405309648328, 357, .1122, 0, "clockwise");
        var target = OrbitalMotionMath.At(new("port", 0, 0, 0, 0), orbit, 13355);
        var ship = new ObjectMotionSnapshot("ship", -3738220, -41990071, 3, 0);
        var request = new FlightRequest(FlightModes.Intercept, PilotSpeed: true, InterceptKind: kind);
        var f = new FlightFrame(new("fly", "ship", "motor", request, "port"), ship, target, .04, .04, 6, 4, 13355, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        Assert.Null(line.Leg);
        Assert.Null(line.Final.MeetingMs);
        Assert.Equal("horizon", line.Final.Reason);
        var actual = PilotNavigation.Step(f with { DeltaMs = NavigationTrajectoryProjector.FutureTrajectoryHorizonMs });
        Assert.Equal(FlightStatus.Running, actual.State.Status);
        Assert.InRange(ArrivalPlan.Range(actual.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .00001);
    }
}
