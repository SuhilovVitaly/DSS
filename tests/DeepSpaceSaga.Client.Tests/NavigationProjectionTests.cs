using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class NavigationProjectionTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ImpossibleOrbitDriftsWithoutRebuildingUntilReachable(bool clockwise)
    {
        var f = new FlightFrame(new("o", "p", "m", new(FlightModes.OrbitObject, PilotSpeed: true,
            DistanceKm: 80, Clockwise: clockwise), "t"), new("p", 0, 0, 5.8, 0),
            new("t", 0, -1000, 1.3, 180), .04, .04, 6, 4, 0, 0);
        var cache = new NavigationTrajectoryProjector.ForecastCache(showDrift: true);
        for (int i = 0; i < 100; i++)
        {
            var frame = f with { Ship = HoldMotion.Sample(f.Ship, i * 10), MotionTimeMs = i * 10,
                Target = MeetingPlan.TargetAt(f, i * 10) };
            var line = cache.Get(frame, null, (ulong)i);
            Assert.Equal("orbit_impossible", line.Final.Reason);
            Assert.Null(line.JoinMs);
            Assert.Equal(frame.Ship.Y, line.Points[0].Y);
            Assert.Equal(2, line.Points.Count);
        }
        Assert.Equal(1, cache.Calculations);
        var available = cache.Get(f with { Ship = f.Ship with { SpeedKmS = 2 },
            Target = f.Target! with { SpeedKmS = .4 } }, null, 101);
        Assert.NotEqual("orbit_impossible", available.Final.Reason);
        Assert.Equal(2, cache.Calculations);
    }

    [Theory]
    [InlineData(FlightModes.KeepDistance)]
    [InlineData(FlightModes.Follow)]
    public void FastCrossingDoesNotCreateMomentaryJoin(string mode)
    {
        var f = new FlightFrame(new("a", "p", "m", new(mode, PilotSpeed: true, DistanceKm: 10), "t"),
            new("p", 0, 0, 3.917, 0), new("t", 13, -149, 1.0615609745534513, 338.9677702284597),
            .04, .04, 6, 4, 0, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        var step = PilotNavigation.Step(f with { DeltaMs = 32 });
        var paused = NavigationTrajectoryProjector.ProjectContact(f with { Ship = step.Ship, State = step.State,
            MotionTimeMs = 32, Target = MeetingPlan.TargetAt(f, 32) });
        Assert.Equal(line.JoinMs, paused.JoinMs + 32);
        if (mode == FlightModes.Follow) Assert.Null(line.JoinMs);
        Assert.NotEqual("Holding", PilotNavigation.Step(f with { DeltaMs = mode == FlightModes.Follow ? 125003 : 1612 }).State.Phase);
    }

    [Fact]
    public void OrbitPreviewSkipsFirstCrossingAndMatchesExecution()
    {
        var f = new FlightFrame(new("o", "p", "m", new(FlightModes.OrbitObject, PilotSpeed: true,
            DistanceKm: 300, Clockwise: true), "t"), new("p", 0, 0, 5.8, 0),
            new("t", 91, -203, 4.14233673773522, 291.96834736074857), .04, .04, 6, 4, 0, 0);
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        long join = line.JoinMs!.Value;
        Assert.InRange(join, 214000, 300000);
        Assert.Equal("Circling", PilotNavigation.Step(f with { DeltaMs = join }).State.Phase);
        Assert.NotEqual("Circling", PilotNavigation.Step(f with { DeltaMs = join - 1 }).State.Phase);
    }
}
