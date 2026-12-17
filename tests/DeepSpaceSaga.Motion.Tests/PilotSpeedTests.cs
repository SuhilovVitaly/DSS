using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class PilotSpeedTests
{
    private static FlightFrame Frame(FlightRequest request, long ms = 4000) =>
        new(new("flight", "p", "m", request with { PilotSpeed = true }, "t"), new("p", 0, 0, 2, 0),
            new("t", 800, -900, .5, 40), .4, .4, 6, 12, 0, ms);

    [Theory]
    [InlineData(FlightModes.Follow)]
    [InlineData(FlightModes.KeepDistance)]
    [InlineData(FlightModes.OrbitObject)]
    [InlineData(FlightModes.Escape)]
    [InlineData(FlightModes.AlignTo)]
    [InlineData(FlightModes.AutoDock)]
    [InlineData(FlightModes.Intercept)]
    public void GuidanceKeepsCurrentSpeed(string mode)
    {
        var frame = Frame(new(mode, DistanceKm: 30, Clockwise: true, InterceptKind: mode == FlightModes.Intercept ? "Match" : null));
        frame = frame with { State = frame.State with { DockRangeKm = 1 } };
        var result = FlightMotion.Step(frame)!;
        Assert.Equal(2, result.Ship.SpeedKmS, 8);
        Assert.Equal(8, result.DistanceKm, 6);
        Assert.Equal(mode == FlightModes.AlignTo ? FlightStatus.Completed : FlightStatus.Running, result.State.Status);
        Assert.Null(result.State.Reason);
        Assert.NotEqual(0, result.Ship.Direction);
    }

    [Theory]
    [InlineData(FlightFinal.Pass)]
    [InlineData(FlightFinal.Stop)]
    [InlineData(FlightFinal.Near)]
    public void RouteTurnsWithoutBrakingUntilFinal(string finish)
    {
        var request = new FlightRequest(FlightModes.Route, Points: [new(400, 0), new(1000, 0)],
            FinalMode: finish, DistanceKm: finish == FlightFinal.Near ? 2 : null);
        var f = Frame(request);
        f = f with { State = RoutePlan.Select(f.State, 0), Target = null };
        var turn = PilotNavigation.Step(f);
        Assert.Equal(2, turn.Ship.SpeedKmS);
        Assert.Equal(48, turn.Ship.Direction, 6);
        var end = PilotNavigation.Step(f with { DeltaMs = 200000 });
        Assert.Equal(FlightStatus.Completed, end.State.Status);
        Assert.Equal(finish == FlightFinal.Pass ? 2 : 0, end.Ship.SpeedKmS);
        if (finish != FlightFinal.Pass)
            Assert.Equal(finish == FlightFinal.Near ? 2 : 0, ArrivalPlan.Range(end.Ship, 1000, 0), 5);
    }

    [Fact]
    public void SpeedChangeCanInvalidateAndRestoreAnOrbit()
    {
        var f = Frame(new(FlightModes.OrbitObject, DistanceKm: 12, Clockwise: true));
        f = f with { Target = new("t", 120, 0, 0, 0), Ship = f.Ship with { SpeedKmS = 4 } };
        var waiting = PilotNavigation.Step(f);
        Assert.Equal("orbit_impossible", waiting.State.Reason);
        Assert.Equal(FlightStatus.Running, waiting.State.Status);
        Assert.Equal("t", waiting.State.TargetId);
        var resumed = PilotNavigation.Step(f with
        {
            Ship = waiting.Ship with { SpeedKmS = 1 }, State = waiting.State, MotionTimeMs = 4000
        });
        Assert.Null(resumed.State.Reason);
        Assert.Equal(1, resumed.Ship.SpeedKmS);
        Assert.Equal("flight", resumed.State.Id);
    }

    [Fact]
    public void StopKeepsCruisingUntilBrakingDistanceAcrossTicks()
    {
        var f = Frame(new(FlightModes.Route, Points: [new(0, -600)], FinalMode: FlightFinal.Stop));
        f = f with { State = RoutePlan.Select(f.State, 0), Target = null, DeltaMs = 100 };
        for (int i = 1; i <= 325; i++)
        {
            var step = PilotNavigation.Step(f);
            Assert.Null(step.State.Reason);
            Assert.Equal(i <= 275 ? 2 : 2 - (i - 275) * .04, step.Ship.SpeedKmS, 5);
            f = f with { State = step.State, Ship = step.Ship, MotionTimeMs = i * 100 };
        }
        Assert.Equal(FlightStatus.Completed, f.State.Status);
        Assert.Equal(-600, f.Ship.Y, 5);
    }

    [Fact]
    public void ThrottleAtStopWaypointKeepsMovingAndRetainsOrder()
    {
        var f = Frame(new(FlightModes.Route, Points: [new(0, -.5)], FinalMode: FlightFinal.Stop), 50);
        f = f with { State = RoutePlan.Select(f.State, 0) with { PilotTargetMps = 4000 }, Target = null };
        var step = PilotNavigation.Step(f);
        Assert.Equal(2.02, step.Ship.SpeedKmS, 6);
        Assert.Equal(.1005, step.DistanceKm, 6);
        Assert.Equal(-1.005, step.Ship.Y, 6);
        Assert.Equal("braking_distance", step.State.Reason);
        Assert.Equal(FlightStatus.Running, step.State.Status);
        Assert.Equal(f.State.Request, step.State.Request);
        Assert.Equal(4000, step.State.PilotTargetMps);
    }

    [Fact]
    public void RendezvousAndDockSynchronizeOnlyAtDestination()
    {
        foreach (string mode in new[] { FlightModes.Intercept, FlightModes.AutoDock })
        {
            var f = Frame(new(mode, InterceptKind: mode == FlightModes.Intercept ? "Match" : null));
            f = f with { State = f.State with { DockRangeKm = 4 }, Target = new("t", 0, -400, 0, 0) };
            Assert.Equal(2, PilotNavigation.Step(f).Ship.SpeedKmS);
            var end = PilotNavigation.Step(f with { DeltaMs = 60000 });
            Assert.Equal(0, end.Ship.SpeedKmS, 6);
            Assert.Equal(mode == FlightModes.AutoDock ? "PortReady" : "Completed", end.State.Phase);
        }
    }
}
