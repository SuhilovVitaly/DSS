using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class NavigationRegressionTests
{
    private static FlightFrame Frame(FlightRequest request, long ms, double speed = 1)
    {
        var state = new FlightState("flight", "p", "m", request with { PilotSpeed = true });
        if (request.Mode == FlightModes.Route) state = RoutePlan.Select(state, 0);
        return new(state, new("p", 0, 0, speed, 0), null, .04, .04, 6, 4, 0, ms);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StopSurvivesShortManoeuvre(bool turn)
    {
        var f = Frame(turn ? new(FlightModes.AlignTo, HeadingDeg: 4) :
            new(FlightModes.Route, Points: [new(0, -5)], FinalMode: FlightFinal.Pass), 30000);
        f = f with { State = f.State with { PilotTargetMps = 0 } };
        var end = PilotNavigation.Step(f);
        Assert.Equal(0, end.Ship.SpeedKmS);
        Assert.Equal(12.5, end.DistanceKm, 6);
        var step = PilotNavigation.Step(f with { DeltaMs = 1000 });
        Assert.Equal(FlightModes.SetSpeed, step.State.Request.Mode);
        var tail = FlightMotion.Step(f with { State = step.State, Ship = step.Ship, MotionTimeMs = 1000, DeltaMs = 29000 })!;
        Assert.Equal(end.Ship.X, tail.Ship.X, 6);
        Assert.Equal(end.Ship.Y, tail.Ship.Y, 6);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(7.59, false)]
    [InlineData(7.6, true)]
    [InlineData(8.4, true)]
    [InlineData(8.41, false)]
    public void ManualDistanceIsAnAnnulus(double km, bool arrived)
    {
        var f = Frame(new(FlightModes.Route, Points: [new(0, -10 * km)], FinalMode: FlightFinal.Near,
            RadiusSource: "Manual", DistanceKm: 8), 100, 0);
        Assert.Equal(arrived, PilotNavigation.Step(f).State.Status == FlightStatus.Completed);
        if (km == 1)
        {
            var zone = f.State.Request with { RadiusSource = "Objective", ObjectiveId = "goal" };
            Assert.Equal(FlightStatus.Completed, PilotNavigation.Step(f with { State = f.State with { Request = zone } }).State.Status);
            var exit = PilotNavigation.Step(f with { Ship = f.Ship with { SpeedKmS = .4 }, DeltaMs = 60000 });
            Assert.Equal(FlightStatus.Completed, exit.State.Status);
            Assert.Equal(8, ArrivalPlan.Range(exit.Ship, 0, -10), 6);
        }
    }

    [Theory]
    [InlineData("Match")]
    [InlineData(FlightRequest.CoastIntercept)]
    [InlineData(null)]
    public void LostContactReleasesBothAxes(string? kind)
    {
        var f = Frame(kind == null ? new(FlightModes.Route, Points: [new(null, null, "t")], FinalMode: FlightFinal.Pass)
            : new(FlightModes.Intercept, InterceptKind: kind), 100);
        var lost = PilotNavigation.Step(f with { State = f.State with { TargetId = "t" } });
        Assert.Equal(FlightStatus.Cancelled, lost.State.Status);
        Assert.Equal("target_lost", lost.State.Reason);
        Assert.Equal(FlightAxes.None, lost.State.Axes);
    }

    [Fact]
    public void StoppingDoesNotSuspendEscapeTimer()
    {
        var f = Frame(new(FlightModes.Escape), 30000);
        f = f with { State = f.State with { PilotTargetMps = 0 }, Target = new("t", 0, 100, 0, 0) };
        var mid = PilotNavigation.Step(f);
        Assert.Equal(30000, mid.State.EscapeRemainingMs);
        Assert.Equal(0, mid.Ship.SpeedKmS);
        var end = PilotNavigation.Step(f with { Ship = mid.Ship, State = mid.State, MotionTimeMs = 30000 });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(0, end.State.EscapeRemainingMs);
    }
}
