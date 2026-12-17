using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0022Tk0002Tests
{
    private static AuthoritativeSnapshot Fast(SimulationEngine game) => game.CaptureSnapshotForTests(18000000, SimulationSpeed.Speed4, 60000);
    [Fact]
    public void SlowdownOnce()
    {
        using var e = CreateEngine(4000, linearInertiaMps2: 1000);
        var request = new FlightRequest(FlightModes.Route, Points: [new(0, -400)], SlowOnArrival: true);
        Assert.Equal(SimulationSpeed.Speed0, Send(e, Order("slow", request)).CurrentSpeed);
        var first = Fast(e);
        Assert.Equal(SimulationSpeed.Speed1, first.CurrentSpeed); Assert.Equal(7000, first.MotionTimeMs);
        Assert.Equal("TimeSlow", first.Flight!.TimeReason);
        var saved = e.CaptureSaveStateForTests(2100000, SimulationSpeed.Speed1, 7000);
        e.LoadScenario(saved, true);
        Assert.Equal(60000, Fast(e).MotionTimeMs);
        using var off = CreateEngine(4000, linearInertiaMps2: 1000);
        Send(off, Order("off", request with { SlowOnArrival = false }));
        Assert.Equal(60000, Fast(off).MotionTimeMs);
    }

    [Fact]
    public void PauseInsideStep()
    {
        using var overshoot = CreateEngine(4000, linearInertiaMps2: 1000);
        Send(overshoot, Order("sweep", new(FlightModes.Route, Points: [new(0, -10)], PauseInZone: true)));
        var crossing = At(overshoot, 1000);
        Assert.Equal(232, crossing.MotionTimeMs);
        Assert.Equal(SimulationSpeed.Speed0, crossing.CurrentSpeed);
        Assert.InRange(crossing.Objects[0].SpeedKmS, 3.76, 3.77);
        overshoot.SetSpeed(SimulationSpeed.Speed1);
        Assert.Null(overshoot.CaptureSnapshot().Flight!.TimeReason);
        using var e = CreateEngine(4000, linearInertiaMps2: 1000);
        Send(e, Order("zone", new(FlightModes.Route, Points: [new(0, -400)], PauseInZone: true)));
        var at = Fast(e); Assert.Equal(SimulationSpeed.Speed0, at.CurrentSpeed);
        Assert.InRange(at.MotionTimeMs, 10000, 11999); Assert.True(at.Objects[0].SpeedKmS > 0);
        Assert.True(at.Flight!.ZoneHandled);
        Assert.Equal(at.MotionTimeMs * 300, at.GameTimeMs);
        var save = e.CaptureSaveState(); e.LoadScenario(save, true);
        var done = Fast(e);
        Assert.Equal(60000, done.MotionTimeMs); Assert.Equal(FlightStatus.Completed, done.Flight!.Status);
    }

    [Fact]
    public void MandatoryEventFirst()
    {
        using var e = Contact(0, 900);
        Send(e, Order("range", new(FlightModes.KeepDistance, DistanceKm: 5)) with { TargetObjectId = "OTHER" });
        var s = e.CaptureSaveState();
        e.LoadScenario(s with { GameState = s.GameState with { SpaceObjects = s.GameState.SpaceObjects.Take(1).ToArray() } }, true);
        var failed = Fast(e);
        Assert.Equal("TimeFailure", failed.Flight!.TimeReason); Assert.Equal(SimulationSpeed.Speed0, failed.CurrentSpeed);
        using var port = Ep0055Us0014Tk0002Tests.Port();
        var cmd = Ep0055Us0014Tk0002Tests.Auto;
        var call = Send(port, cmd with { Flight = cmd.Flight! with { PauseInZone = true, SlowOnArrival = true } });
        Assert.NotNull(call.ActiveDialogue); Assert.Null(call.Flight!.TimeReason);
    }
}
