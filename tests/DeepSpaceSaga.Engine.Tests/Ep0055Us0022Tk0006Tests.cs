using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0022Tk0006Tests
{
    [Fact]
    public void FirstContactNotEndOfStep()
    {
        using var g = Contact(0, -100, playerSpeed: 1000);
        Send(g, Order("fast", new(FlightModes.Intercept, LimitMps: 1000, SlowOnArrival: true)) with { TargetObjectId = "OTHER" });
        var view = g.CaptureSnapshotForTests(6000000, SimulationSpeed.Speed4, 20000);
        Assert.Equal(SimulationSpeed.Speed1, view.CurrentSpeed);
        Assert.InRange(view.MotionTimeMs, 4900L, 4901L);
        Assert.Equal("TimeSlow", view.Flight!.TimeReason);
        Assert.Equal(FlightStatus.Running, view.Flight.Status);
    }

    [Fact]
    public void CoastAfterContact()
    {
        var state = new FlightState("i", "p", "m", new(FlightModes.Intercept), "other", SpeedLimitKmS: 1);
        var frame = new FlightFrame(state, new("p", 0, 0, 1, 0), new("other", 0, -100, 0, 0), 1, 1, 1, 30, 0, 20000);
        var step = MeetingPlan.Step(frame);
        Assert.InRange(step.UsedMs, 9900L, 9901L);
        Assert.Equal(-200, step.Ship.Y, 6);
        Assert.Equal(20, step.DistanceKm, 6);
        var initial = MeetingPlan.Step(frame with { Target = new("other", 0, 0, 0, 0) });
        Assert.Equal(0, initial.UsedMs);
        Assert.Equal(20, initial.DistanceKm, 6);
    }
}
