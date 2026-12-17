using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0014Tk0001Tests
{
    private static FlightFrame Frame => new(new("a", "s", "m", new(FlightModes.AutoDock), "t"), new("s", 0, 0, 0, 0), new("t", 0, -2500, 0, 0), 1, 1, 4, 45, 0, 90000);
    [Fact]
    public void DepartFromRest()
    {
        var first = DockPlan.Step(Frame with { DeltaMs = 1000 });
        Assert.True(first.Ship.SpeedKmS > 0);
        Assert.Equal("PortApproach", first.State.Phase);
        var end = DockPlan.Step(Frame);
        Assert.Equal("PortReady", end.State.Phase);
        Assert.True(end.State.ErrorKm <= 200);
        Assert.Equal(0, end.Ship.SpeedKmS);
    }

    [Fact]
    public void InsideZoneSkipApproach()
    {
        var f = Frame with { Target = new("p", 0, -1000, 0, 90) };
        var start = DockPlan.Step(f with { DeltaMs = 0 });
        Assert.Equal("Matching", start.State.Phase);
        var end = DockPlan.Step(f);
        Assert.Equal(0, end.DistanceKm);
        Assert.Equal(90, end.Ship.Direction, 6);
    }

    [Fact]
    public void OrbitalArrival()
    {
        var orbit = new OrbitalElements(20, 20, 30000000, 0, 0, 0, "clockwise");
        var f = Frame with { Ship = new("s", 0, 2500, 0, 0), Target = new("t", 0, -20, 0, 0, Orbit: orbit) };
        var result = DockPlan.Step(f);
        Assert.Equal("PortReady", result.State.Phase);
        Assert.True(VelocityPlan.Compatible(result.Ship, OrbitalMotionMath.At(f.Target!, orbit, result.UsedMs)));
    }

    [Fact]
    public void OnePortRequestMotion()
    {
        var f = Frame with { Target = new("t", 0, -2000, 0, 0) };
        var result = DockPlan.Step(f);
        Assert.Equal(0, result.UsedMs);
        Assert.Equal("PortReady", result.State.Phase);
        Assert.Null(result.State.DockRequestId);
        Assert.False(result.Ship.IsDocked);
    }
}
