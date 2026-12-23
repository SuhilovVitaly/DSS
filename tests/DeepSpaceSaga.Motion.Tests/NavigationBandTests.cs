using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class NavigationBandTests
{
    [Theory]
    [InlineData(FlightModes.Follow)]
    [InlineData(FlightModes.KeepDistance)]
    public void CrossingAtIncompatibleSpeedIsNotHolding(string mode)
    {
        var f = new FlightFrame(new("a", "p", "m", new(mode, DistanceKm: 10, PilotSpeed: true), "t"),
            new("p", 0, 100, 3.917, 0), new("t", 0, 0, 1, 0), .04, .04, 6, 4, 0, 0);
        Assert.NotEqual("Holding", PilotNavigation.Step(f).State.Phase);
        Assert.Equal("Holding", PilotNavigation.Step(f with { Ship = f.Ship with { SpeedKmS = 1 } }).State.Phase);
    }

    [Theory]
    [InlineData(true, 90)]
    [InlineData(false, 270)]
    public void CirclingRequiresTheRequestedDirection(bool clockwise, double heading)
    {
        var f = new FlightFrame(new("a", "p", "m", new(FlightModes.OrbitObject, DistanceKm: 300,
            Clockwise: clockwise, PilotSpeed: true), "t"), new("p", 0, -3000, 3, 0),
            new("t", 0, 0, 0, 0), .04, .04, 6, 4, 0, 0);
        Assert.Equal("OrbitEntry", PilotNavigation.Step(f).State.Phase);
        Assert.Equal("Circling", PilotNavigation.Step(f with { Ship = f.Ship with { Direction = heading } }).State.Phase);
    }
}
