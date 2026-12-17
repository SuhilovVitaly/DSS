using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using K = DeepSpaceSaga.Contracts.ShipEngineCommandTypes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0002Tk0001Tests
{
    private static PlayerCommand Push => new("push", 1, "PLAYER", "motor", K.SpeedHold, SpeedDirection: SpeedDirection.Accelerate, Active: true);
    private static PlayerCommand Left => new("left", 2, "PLAYER", "motor", K.TurnHold, TurnDirection: TurnDirection.Left, Active: true);

    [Fact]
    public void FreezeCourseWhileAccelerating()
    {
        using var engine = CreateEngine(linearInertiaMps2: 1000);
        Send(engine, Push);
        Send(engine, Left);
        var frozen = Send(engine, new("keep", 3, "PLAYER", "motor", K.MaintainCourse));
        Assert.Null(frozen.Objects[0].TurnHoldRateDegPerSec);
        var pose = engine.CaptureSnapshotForTests(300000, SimulationSpeed.Speed1, 1000).Objects[0];
        Assert.Equal(1, pose.SpeedKmS, 7);
        Assert.Equal(0, pose.Direction, 7);
    }

    [Fact]
    public void FreezeSpeedWhileTurning()
    {
        using var engine = CreateEngine(1000);
        Send(engine, Left);
        Send(engine, Push);
        Send(engine, new("keep", 3, "PLAYER", "motor", K.MaintainSpeed));
        var pose = engine.CaptureSnapshotForTests(300000, SimulationSpeed.Speed1, 1000).Objects[0];
        Assert.Equal(1, pose.SpeedKmS, 7);
        Assert.Equal(356, pose.Direction, 7);
    }

    [Fact]
    public void StepAndRepeat()
    {
        using var engine = CreateEngine(1000);
        var step = Send(engine, new("step", 1, "PLAYER", "motor", K.TurnRightStep));
        Assert.Equal(0, step.Objects[0].Direction, 7);
        AuthoritativeSnapshot At(long ms) => engine.CaptureSnapshotForTests(ms * 300, SimulationSpeed.Speed1, ms);
        Assert.Equal(1, At(100).Objects[0].Direction, 7);
        engine.ReceiveCommand(new("repeat", 2, "PLAYER", "motor", K.TurnRightStep));
        Assert.Equal(CommandReasonCodes.TurnInertiaBlocked, Assert.Single(At(100).CommandResults).ReasonCode);
        engine.ReceiveCommand(new("hold", 3, "PLAYER", "motor", K.TurnLeftUntilCancel));
        Assert.Equal(1, At(100).Objects[0].Direction, 7);
        Assert.Equal(1, At(1099).Objects[0].Direction, 7);
        Assert.Equal(0, At(1100).Objects[0].Direction, 7);
        Assert.Equal(359, At(2100).Objects[0].Direction, 7);
    }

    [Fact]
    public void ReleaseAfterReplacement()
    {
        using var engine = CreateEngine();
        Send(engine, Push);
        Send(engine, Push with { CommandId = "replacement", ClientSequence = 5, Latched = true });
        var late = Send(engine, Push with { CommandId = "release", ClientSequence = 4, Active = false });
        Assert.True(late.Objects[0].SpeedHoldLatched);
        Assert.True(late.Objects[0].SpeedHoldAccelerationKmS2 > 0);
    }

    [Fact]
    public void AxesAfterFocusEngine()
    {
        using var engine = CreateEngine(1000);
        Send(engine, Pass);
        Send(engine, Left);
        Send(engine, Push);
        var released = Send(engine, Left with { CommandId = "keyup", Active = false, ClientSequence = 7 });
        Assert.Null(released.Objects[0].TurnHoldRateDegPerSec);
        Assert.NotNull(released.Objects[0].SpeedHoldAccelerationKmS2);
        Assert.Equal(FlightStatus.Paused, released.Flight!.Status);
        Assert.Equal("a", released.Flight.Id);
    }
}
