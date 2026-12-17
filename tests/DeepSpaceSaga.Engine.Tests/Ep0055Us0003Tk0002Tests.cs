using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0003Tk0002Tests
{
    private static PlayerCommand Speed(int mps) => Order("speed", new(FlightModes.SetSpeed, SpeedMps: mps));

    [Fact]
    public void StopAtRestIsFree()
    {
        using var engine = CreateEngine();
        var snapshot = Send(engine, Speed(0));
        Assert.Equal(FlightStatus.Completed, snapshot.Flight!.Status);
        Assert.Equal(0, snapshot.Flight.TravelledKm);
        Assert.Null(snapshot.Objects[0].SpeedHoldAccelerationKmS2);
    }

    [Fact]
    public void SpeedKeepsTurn()
    {
        using var engine = CreateEngine(linearInertiaMps2: 200);
        Send(engine, new("left", 1, "PLAYER", "motor", ShipEngineCommandTypes.TurnHold, TurnDirection: TurnDirection.Left, Active: true));
        Send(engine, Speed(600));
        var at = engine.CaptureSnapshotForTests(1200000, SimulationSpeed.Speed1, 4000);
        Assert.Equal(.6, at.Objects[0].SpeedKmS, 8);
        Assert.Equal(344, at.Objects[0].Direction, 8);
        Assert.Equal(FlightStatus.Completed, at.Flight!.Status);
    }

    [Fact]
    public void PowerLossInterrupts()
    {
        using var engine = CreateEngine(1000, linearInertiaMps2: 200);
        Send(engine, Speed(0));
        var save = engine.CaptureSaveState();
        var gs = save.GameState;
        var objects = gs.SpaceObjects.Select(s => s with { Modules = s.Modules!.Select(m => m with { PowerState = "Off" }).ToArray() }).ToArray();
        engine.LoadScenario(save with { GameState = gs with { SpaceObjects = objects } }, true);
        var snap = engine.CaptureSnapshotForTests(300000, SimulationSpeed.Speed1, 1000);
        Assert.Equal(FlightStatus.Failed, snap.Flight!.Status);
        Assert.Equal(CommandReasonCodes.EngineDisabled, snap.Flight.Reason);
        Assert.Equal(1, snap.Objects[0].SpeedKmS, 8);
    }

    [Fact]
    public void StopMaxParityEngine()
    {
        foreach (int value in new[] { 0, 4000 })
        {
            using var engine = CreateEngine(1000, linearInertiaMps2: 1000);
            Send(engine, Speed(value));
            var bad = Send(engine, Order("bad", new(FlightModes.SetSpeed, SpeedMps: 4001)));
            Assert.Equal("speed_range", Assert.Single(bad.CommandResults).ReasonCode);
            var pose = engine.CaptureSnapshotForTests(1200000, SimulationSpeed.Speed1, 4000);
            Assert.Equal(value / 1000d, pose.Objects[0].SpeedKmS, 8);
            Assert.Equal(value == 0 ? .5 : 11.5, pose.Flight!.TravelledKm, 8);
        }
    }
}
