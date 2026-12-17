using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0013Tk0003Tests
{
    private static PlayerCommand Circle => Order("c", new(FlightModes.OrbitObject, DistanceKm: 5, Clockwise: true)) with { TargetObjectId = "OTHER" };
    [Fact]
    public void BrakeToMaximum()
    {
        using var e = Contact(0, -80, playerSpeed: 4000, turn: 30);
        var first = Send(e, Circle);
        Assert.True(first.Flight!.Slowed);
        var save = e.CaptureSaveStateForTests(30000, SimulationSpeed.Speed1, 100);
        Assert.Equal(3.9, save.GameState.SpaceObjects[0].SpeedMps / 1000d, 6);
        using var copy = Contact(turn: 30);
        copy.LoadScenario(save, true);
        var restored = At(copy, 60000);
        Assert.Equal(At(e, 60000).Objects[0].X, restored.Objects[0].X, 7);
        Assert.Equal(5 * Math.PI / 6, restored.Objects[0].SpeedKmS, 3);
    }

    [Fact]
    public void RecheckMidOrbit()
    {
        using var e = Contact(0, -80, turn: 30);
        Send(e, Circle);
        At(e, 60000);
        e.ReceiveCommand(Order("limit", new(FlightModes.EditLimit, ExpectedId: "c", LimitMps: 1000)));
        var edited = At(e, 60000);
        Assert.Equal(CommandResultStatus.Executed, Assert.Single(edited.CommandResults).Status);
        Assert.Equal(1, edited.Flight!.SpeedLimitKmS);
        Assert.True(edited.Flight.Slowed);
        Assert.Equal(5 * Math.PI / 6, edited.Objects[0].SpeedKmS, 3);
        var later = At(e, 120000);
        Assert.InRange(later.Objects[0].SpeedKmS, 0, 1.00001);
        Assert.Equal(5, later.Flight!.Request.DistanceKm);
        Assert.True(later.Flight.Request.Clockwise);
        Assert.True(Math.Abs(later.Flight.ErrorKm!.Value) < .25);
    }

    [Fact]
    public void StillCirclingAfterLap()
    {
        using var e = Contact(0, -20, turn: 30);
        Send(e, Circle);
        var after = At(e, 95000);
        Assert.Equal(FlightStatus.Running, after.Flight!.Status);
        Assert.InRange(Math.Abs(after.Flight.ErrorKm!.Value), 0, .25);
        Assert.True(after.Flight.TravelledKm > 2 * Math.PI * 5);
    }

    [Fact]
    public void ImpossibleOrLost()
    {
        using var e = Contact(speed: 4000);
        Assert.Equal("orbit_impossible", Assert.Single(Send(e, Circle).CommandResults).ReasonCode);
        using var ok = Contact();
        Send(ok, Circle);
        var s = ok.CaptureSaveState();
        ok.LoadScenario(s with { GameState = s.GameState with { SpaceObjects = s.GameState.SpaceObjects.Take(1).ToArray() } }, true);
        Assert.Equal("target_lost", At(ok, 100).Flight!.Reason);
    }

    [Fact]
    public void CircleModeEngine()
    {
        using var e = Contact();
        Send(e, Escort());
        var after = Send(e, Circle).Flight!;
        Assert.Equal("c", after.Id);
        Assert.True(after.Request.Clockwise);
        Assert.Equal(FlightStatus.Cancelled, Send(e, new("manual", 3, "PLAYER", "motor", ShipEngineCommandTypes.MaintainSpeed)).Flight!.Status);
    }
}
