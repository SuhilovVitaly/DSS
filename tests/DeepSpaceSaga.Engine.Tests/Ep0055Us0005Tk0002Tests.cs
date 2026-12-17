using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0005Tk0002Tests
{
    internal static PlayerCommand Go(double x, double y) => Order("go", new(FlightModes.Route, Points: [new(x, y)]));
    internal static AuthoritativeSnapshot At(SimulationEngine e, long ms) => e.CaptureSnapshotForTests(ms * 300, SimulationSpeed.Speed1, ms);
    private static SimulationEngine Shuttle(long fuel, double y)
    {
        var e = RescueFixture.Create();
        var s = RescueFixture.Ship(e, fuel) with { SpeedMps = 0 };
        e.LoadScenario(RescueFixture.World(s));
        Send(e, Go(0, y) with { ObjectId = s.ObjectId, ModuleId = "rescue-engine" });
        return e;
    }

    [Fact]
    public void StayStoppedForMinute()
    {
        using var e = CreateEngine(linearInertiaMps2: 1000);
        Send(e, Go(100, -100));
        var end = At(e, 50000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(0, end.Objects[0].SpeedKmS);
        var later = At(e, 110000);
        Assert.Equal(end.Objects[0].X, later.Objects[0].X, 8);
        Assert.Equal(end.Objects[0].Y, later.Objects[0].Y, 8);
        using var shuttle = Shuttle(20, -60);
        var stop = At(shuttle, 20000);
        Assert.Equal(FlightStatus.Completed, stop.Flight!.Status);
        Assert.Equal(-60, At(shuttle, 80000).Objects[0].Y, 6);
    }

    [Fact]
    public void HighSpeedPassIsNotArrival()
    {
        using var e = CreateEngine(4000, linearInertiaMps2: 1000);
        Send(e, Go(0, -10));
        var passing = At(e, 250);
        Assert.Equal(FlightStatus.Running, passing.Flight!.Status);
        Assert.True(passing.Objects[0].SpeedKmS > 0);
        var save = e.CaptureSaveStateForTests(300000, SimulationSpeed.Speed1, 1000);
        using var copy = CreateEngine(linearInertiaMps2: 1000);
        copy.LoadScenario(save, true);
        var end = At(copy, 80000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(At(e, 80000).Objects[0].Y, end.Objects[0].Y, 7);
    }

    [Fact]
    public void ShuttleRunsDry()
    {
        using var shuttle = Shuttle(1, -400);
        var end = At(shuttle, 60000);
        Assert.Equal(FlightStatus.Failed, end.Flight!.Status);
        Assert.Equal("rescue_out_of_fuel", end.Flight.Reason);
        Assert.True(end.Objects[0].SpeedKmS > 0);
    }

    [Fact]
    public void ExplicitCentreEngine()
    {
        using var e = CreateEngine();
        var order = Send(e, Go(0, 0)).Flight!;
        Assert.Null(order.TargetId);
        Assert.Equal(FlightStatus.Completed, order.Status);
        Assert.Equal(FlightFinal.Stop, order.Request.FinalMode);
    }
}
