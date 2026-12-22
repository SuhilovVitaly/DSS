using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class OrbitalInterceptTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(0.01)]
    [InlineData(359.99)]
    public void AReachableEllipseCrossingIsNotSkippedAtTheHeadingSeam(double heading)
    {
        var orbit = new OrbitalElements(2000, 1200, 4_000_000_000, 60, .12, 0, "clockwise");
        var target = OrbitalMotionMath.At(new("port", 0, 0, 0, 0), orbit, 13355);
        var goal = OrbitalMotionMath.At(target, orbit, 613355);
        // Almost the entire horizon, with the last turn very close to zero.
        var ship = new ObjectMotionSnapshot("ship", goal.X, goal.Y + 17999, 3, heading);
        var request = new FlightRequest(FlightModes.Intercept, PilotSpeed: true, InterceptKind: FlightRequest.CoastIntercept);
        var f = new FlightFrame(new("fly", "ship", "motor", request, "port"), ship, target, .04, .04, 6, 4, 13355, 0);
        var hit = MeetingPlan.Forecast(f);
        Assert.NotNull(hit.Hit);
        long ms = hit.Hit.Value.Ms;
        Assert.InRange(ms, 599800, 600000);
        var step = PilotNavigation.Step(f with { DeltaMs = ms });
        Assert.Equal(FlightStatus.Completed, step.State.Status);
        Assert.InRange(ArrivalPlan.Range(step.Ship, hit.Hit.Value.X, hit.Hit.Value.Y), 0, .100001);
        Assert.Equal(FlightStatus.Running, PilotNavigation.Step(f with { DeltaMs = ms - 1 }).State.Status);
    }
}
