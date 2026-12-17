using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0011Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0012Tk0002Tests
{
    private static PlayerCommand Follow => Escort(FlightModes.Follow, "aft");
    [Fact]
    public void LeaderChangesSpeed()
    {
        using var e = Contact(0, -100, 500, turn: 45);
        Send(e, Follow);
        var save = e.CaptureSaveStateForTests(3000000, SimulationSpeed.Speed1, 10000);
        e.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects.Select(o => o.ObjectId == "OTHER" ? o with { SpeedMps = 0, DirectionDegrees = 90 } : o).ToArray() } }, true);
        var end = At(e, 60000);
        Assert.Equal(0, end.Flight!.LeaderHeading);
        Assert.Equal(0, end.Objects[0].SpeedKmS, 6);
        var paused = e.CaptureSaveStateForTests(18000000, SimulationSpeed.Speed1, 60000);
        e.LoadScenario(paused, true);
        Assert.Equal(0, At(e, 61000).Flight!.LeaderHeading);
        e.LoadScenario(paused with { GameState = paused.GameState with { SpaceObjects = paused.GameState.SpaceObjects.Select(o => o.ObjectId == "OTHER" ? o with { SpeedMps = 1000, DirectionDegrees = 0 } : o).ToArray() } }, true);
        Assert.True(At(e, 100000).Flight!.ErrorKm < .25);
    }

    [Fact]
    public void MissingHeading()
    {
        using var e = Contact();
        Send(e, Escort());
        var result = Send(e, Follow);
        Assert.Equal("no_heading", Assert.Single(result.CommandResults).ReasonCode);
        Assert.Equal(FlightModes.KeepDistance, result.Flight!.Request.Mode);
    }

    [Fact]
    public void UnreachableAndManualCancel()
    {
        using var fast = Contact(speed: 5000);
        Assert.Equal("target_fast", Assert.Single(Send(fast, Follow).CommandResults).ReasonCode);
        using var e = Contact(speed: 500);
        Send(e, Follow);
        Send(e, new("manual", 3, "PLAYER", "motor", ShipEngineCommandTypes.MaintainCourse));
        var later = At(e, 5000);
        Assert.Equal(FlightStatus.Cancelled, later.Flight!.Status);
        Assert.False(later.Objects[0].IsDocked);
    }

    [Fact]
    public void AsternSwitchEngine()
    {
        using var e = Contact(50, 0, 1000);
        Send(e, Escort());
        var next = Send(e, Follow).Flight!;
        Assert.Equal("aft", next.Id);
        Assert.Equal("OTHER", next.TargetId);
        Assert.Equal(Math.Sqrt(50), next.ErrorKm!.Value, 7);
        var save = e.CaptureSaveState();
        e.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects.Take(1).ToArray() } }, true);
        Assert.Equal("target_lost", At(e, 100).Flight!.Reason);
    }
}
