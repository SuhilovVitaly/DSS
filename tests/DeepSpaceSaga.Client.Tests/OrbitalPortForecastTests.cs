using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class OrbitalPortForecastTests
{
    private static FlightFrame Start(double speed)
    {
        var ship = new ObjectMotionSnapshot("p", -3738220.6188383815, -41990071.66455408, speed, 0);
        var port = new ObjectMotionSnapshot("CLUSTER-1-STATION-10", -2124135.905771535, -42108581.42995221,
            .0060007105242601, 87.11220503188429, Orbit: new(42162122.61484358, 42162122.61484358,
                1324405309648328, 357, .11220394283708401, 0, "clockwise"), OrbitSampleSimulationTimeMs: 13355);
        var state = new FlightState("go", "p", "motor", new(FlightModes.AutoDock, PilotSpeed: true), port.ObjectId);
        return new(state, ship, port, .04, .04, 6, 4, 13355, 0);
    }

    [Fact]
    public void RepeatingTheCurrentPresetStillProjectsTheFullLeg()
    {
        var f = Start(3);
        var repeated = f with { State = f.State with { PilotTargetMps = 3000 } };
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        Assert.Equal(line.Leg, NavigationTrajectoryProjector.ProjectContact(repeated).Leg);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(.9066)]
    [InlineData(3)]
    [InlineData(6)]
    public void ForecastIncludesTheStationAndSynchronization(double speed)
    {
        var f = Start(speed);
        if (speed == 0)
        {
            f = f with { State = f.State with { PilotTargetMps = 6000 } };
            Assert.True(ManeuverThrottleForecast.Applies(f));
        }
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        var leg = Assert.IsType<FlightEstimatePlan.Leg>(line.Leg);
        var actual = PilotNavigation.Step(f with { DeltaMs = leg.Ms });
        Assert.Equal("PortReady", actual.State.Phase);
        Assert.Equal(leg.Ms, actual.UsedMs);
        Assert.Equal(leg.Km, actual.DistanceKm, 4);
        Assert.InRange(ArrivalPlan.Range(actual.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .001);
        Assert.InRange(line.Points.Count, 3, 1200);
    }
}
