using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0007Tk0002Tests
{
    private static PlayerCommand Match => Order("match", new(FlightModes.MatchVelocity)) with { TargetObjectId = "OTHER" };

    [Fact]
    public void PartialSyncPreserved()
    {
        using var e = Contact(speed: 2000, heading: 180, playerSpeed: 1000);
        Send(e, new("speed", 1, "PLAYER", "motor", ShipEngineCommandTypes.SpeedSynchronization, TargetObjectId: "OTHER"));
        var pose = At(e, 100).Objects[0];
        Assert.Equal(2, pose.SpeedKmS, 7);
        Assert.Equal(0, pose.Direction, 7);
    }

    [Fact]
    public void MatchAtSameTime()
    {
        using var e = Contact(speed: 2000, heading: 180, playerSpeed: 1000, turn: 20);
        Send(e, Match);
        var mid = At(e, 1000);
        Assert.True(mid.Flight!.RelativeKmS > 0);
        var end = At(e, 12000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(0, end.Flight.RelativeKmS!.Value, 7);
        Assert.False(end.Objects[0].IsDocked);
    }

    [Fact]
    public void UnreachableNeverDocks()
    {
        using var e = Contact(speed: 5000);
        var result = Send(e, Match);
        Assert.Equal("target_fast", Assert.Single(result.CommandResults).ReasonCode);
        Assert.Null(result.Flight);
        Assert.False(result.Objects[0].IsDocked);
    }

    [Fact]
    public void TutorialModesEngine()
    {
        using var e = Contact(heading: 90, playerSpeed: 1000);
        Send(e, new("heading", 1, "PLAYER", "motor", ShipEngineCommandTypes.DirectionSynchronization, TargetObjectId: "OTHER"));
        var snap = At(e, 100);
        Assert.Equal(90, snap.Objects[0].Direction, 7);
        Assert.Equal(1, snap.Objects[0].SpeedKmS, 7);
        Assert.Null(snap.ActiveDialogue);
        Assert.Null(snap.Flight);
    }
}
