using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0004Tk0002Tests
{
    private static PlayerCommand Straight => Pass with { TargetWorldX = 0, TargetWorldY = -20 };
    private static AuthoritativeSnapshot At(SimulationEngine engine, long ms) => engine.CaptureSnapshotForTests(ms * 300, SimulationSpeed.Speed1, ms);

    [Fact]
    public void OrbitPassesOnce()
    {
        using var e = CreateEngine(4000);
        Send(e, Straight);
        Assert.Empty(At(e, 474).CommandResults);
        var at = At(e, 475);
        Assert.Equal(FlightStatus.Completed, at.Flight!.Status);
        Assert.Equal(CommandResultStatus.Executed, Assert.Single(at.CommandResults).Status);
        var later = At(e, 2000);
        Assert.Empty(later.CommandResults);
        Assert.Equal(-80, later.Objects[0].Y, 7);
        Assert.Equal(4, later.Objects[0].SpeedKmS, 7);
    }

    [Fact]
    public void RedirectFromPose()
    {
        using var e = CreateEngine(1000);
        Send(e, Pass with { TargetWorldX = 0, TargetWorldY = 5 });
        var pose = At(e, 500).Objects[0];
        e.ReceiveCommand(Straight with { CommandId = "redirect", TargetWorldY = -3000 });
        var redirected = At(e, 500);
        Assert.Equal("redirect", redirected.Flight!.Id);
        Assert.Equal(pose.Y, redirected.Objects[0].Y, 8);
        Assert.NotEqual("EscapeTurn", redirected.Objects[0].NavigationPhase);
    }

    [Fact]
    public void RestoreLegacyOrbit()
    {
        using var e = CreateEngine(1000);
        Send(e, Pass with { TargetWorldX = 0, TargetWorldY = 5 });
        var save = e.CaptureSaveState();
        using var copy = CreateEngine();
        copy.LoadScenario(save with { GameState = save.GameState with { Flight = null } }, true);
        var loaded = At(copy, 750);
        Assert.Equal(FlightFinal.Pass, loaded.Flight!.Request.FinalMode);
        Assert.Equal(5, loaded.Flight.Y);
        Assert.Equal(At(e, 750).Objects[0].Direction, loaded.Objects[0].Direction, 7);
    }

    [Fact]
    public void PassEntryParityEngine()
    {
        using var e = CreateEngine(4000);
        using var other = CreateEngine(4000);
        Send(e, Straight);
        Send(other, Straight);
        At(other, 250); At(other, 475);
        Assert.Equal(At(e, 3000).Objects[0].Y, At(other, 3000).Objects[0].Y, 8);
        using var rest = CreateEngine();
        Assert.Equal(CommandReasonCodes.NavigationRequiresMotion, Assert.Single(Send(rest, Straight).CommandResults).ReasonCode);
    }
}
