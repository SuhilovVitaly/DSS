using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class TrackingBurnTests
{
    private static FlightFrame Start(string mode)
    {
        var request = new FlightRequest(mode, PilotSpeed: true, DistanceKm: mode == FlightModes.Escape ? null : 100,
            Clockwise: mode == FlightModes.OrbitObject ? true : null);
        return new(new("id", "p", "motor", request, "t", PilotTargetMps: 3000), new("p", 0, 0, 0, 0),
            new("t", 1000, -2500, .45, 135), .04, .04, 6, 4, 13355, 0);
    }

    [Theory]
    [InlineData(FlightModes.Follow)]
    [InlineData(FlightModes.KeepDistance)]
    [InlineData(FlightModes.OrbitObject)]
    [InlineData(FlightModes.Escape)]
    public void InheritedAccelerationFromRestContinuesPastTheInitialWait(string mode)
    {
        var f = Start(mode);
        var line = NavigationTrajectoryProjector.ProjectContact(f);
        Assert.True(line.Points.Count > 40);
        Assert.NotEqual("need_speed", line.Final.Reason);
        Assert.Null(line.Leg);
        var pilot = PilotNavigation.Step(f with { DeltaMs = 10000 });
        var at = line.Points[10000 / ManeuverThrottleForecast.SampleMs];
        Assert.InRange(ArrivalPlan.Range(pilot.Ship, at.X, at.Y), 0, .00001);
        if (mode == FlightModes.Escape)
        {
            Assert.Null(line.JoinMs);
            Assert.NotNull(line.Final.LeaderHeading);
            Assert.Equal(60000, line.Final.EscapeRemainingMs);
            Assert.Equal(1 + 60000 / ManeuverThrottleForecast.SampleMs, line.Points.Count);
        }
        else if (line.JoinMs is long join)
        {
            var joined = PilotNavigation.Step(f with { DeltaMs = join });
            Assert.InRange(ArrivalPlan.Range(joined.Ship, line.Points[^1].X, line.Points[^1].Y), 0, .00001);
            Assert.Equal(line.Final.Phase, joined.State.Phase);
        }
    }

    [Fact]
    public async Task CachedBurnCountsDownToTheSameJoinAndInvalidatesAfterReversingOrbit()
    {
        var f = Start(FlightModes.KeepDistance) with { Target = new("t", 0, -1500, 0, 0) };
        var expected = NavigationTrajectoryProjector.ProjectContact(f);
        Assert.NotNull(expected.JoinMs);
        var cache = new ManeuverForecastCache();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        var line = cache.Get(f);
        while (line.JoinMs == null)
        {
            await Task.Delay(5, timeout.Token);
            line = cache.Get(f);
        }
        var step = PilotNavigation.Step(f with { DeltaMs = 1000 });
        var remaining = cache.Get(f with { Ship = step.Ship, State = step.State, MotionTimeMs = f.MotionTimeMs + 1000 });
        Assert.Equal(expected.JoinMs - 1000, remaining.JoinMs);
        Assert.Equal(expected.Points[^1], remaining.Points[^1]);
        var orbit = Start(FlightModes.OrbitObject);
        while (cache.Get(orbit).Points.Count <= 2) await Task.Delay(5, timeout.Token);
        var reverse = orbit with { State = orbit.State with { Request = orbit.State.Request with { Clockwise = false } } };
        var newLine = cache.Get(reverse);
        Assert.False(newLine.Final.Request.Clockwise);
        Assert.Equal(2, newLine.Points.Count);
        cache.Clear();
    }

    [Fact]
    public void StoppedWithoutAPresetStillRequiresSpeed()
    {
        var f = Start(FlightModes.Follow);
        var line = NavigationTrajectoryProjector.ProjectContact(f with { State = f.State with { PilotTargetMps = null } });
        Assert.Equal("need_speed", line.Final.Reason);
        Assert.Single(line.Points);
    }
}
