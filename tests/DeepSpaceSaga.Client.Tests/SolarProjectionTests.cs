using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class SolarProjectionTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(20)]
    [InlineData(100)]
    public void TrimLiveCourseAndRebuildOnNewObservation(int speed)
    {
        var ship = new ObjectMotionSnapshot("p", 0, 0, 1.8, 0);
        var order = new FlightState("match", "p", "drive", new(FlightModes.MatchVelocity), "target");
        var f = new FlightFrame(order, ship, new("target", 850, -4200, 1, 22), .04, .04, 4, 4, 0, 0);
        var world = new AuthoritativeSnapshot(1, 0, (SimulationSpeed)speed, [ship], Flight: order);
        var cache = new NavigationTrajectoryProjector.ForecastCache();
        var line = cache.Get(f, null, 1, source: world);
        Assert.Equal(20000, line.Leg?.Ms);
        for (int i = 1; i <= 60; i++)
        {
            long dt = i * speed * 250 / 60;
            if (dt >= 20000) break;
            var step = VelocityPlan.Step(f with { DeltaMs = dt });
            var next = f with { Ship = step.Ship, State = step.State, MotionTimeMs = dt };
            var remaining = cache.Get(next, null, 1, source: world, travelledKm: step.DistanceKm);
            Assert.Equal(20000 - dt, remaining.Leg?.Ms);
            Assert.Equal(step.Ship.Y, remaining.Points[0].Y);
            Assert.Equal(line.Points[^1], remaining.Points[^1]);
        }
        Assert.Equal(1, cache.Calculations);
        cache.Get(f, null, 2, source: world with { SnapshotSequence = 2 });
        Assert.Equal(2, cache.Calculations);
    }

    [Fact]
    public void TurnEtaEndsOnTheActualMillisecond()
    {
        var order = new FlightState("align", "p", "drive", new(FlightModes.AlignTo, HeadingDeg: 11, PilotSpeed: true));
        var f = new FlightFrame(order, new("p", 0, 0, 1, 0), null, .04, .04, 4, 4, 0, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        Assert.Equal(2750, line.Leg?.Ms);
    }
}
