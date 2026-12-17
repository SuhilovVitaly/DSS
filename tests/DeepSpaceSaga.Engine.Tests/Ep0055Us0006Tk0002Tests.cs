using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0006Tk0002Tests
{
    private static PlayerCommand Align => Order("align", new(FlightModes.AlignTo));
    internal static SimulationEngine Contact(double x = 100, double y = 0, double speed = 0, double heading = 0,
        int playerSpeed = 0, int turn = 4, int thrust = 1000)
    {
        var e = CreateEngine(playerSpeed, angularInertiaDegPerSec: turn, linearInertiaMps2: thrust);
        var file = e.CaptureSaveState();
        var objects = file.GameState.SpaceObjects.Select(o => o.ObjectId == "OTHER" ? o with
        {
            PositionX = x,
            PositionY = y,
            SpeedMps = speed,
            DirectionDegrees = heading,
            MovementType = "Linear",
            IsKnown = true
        } : o).ToArray();
        e.LoadScenario(file with { GameState = file.GameState with { SpaceObjects = objects } }, true);
        return e;
    }

    [Fact]
    public void AlignWithoutThrust()
    {
        using var e = CreateEngine();
        Send(e, Align with { TargetWorldX = 100, TargetWorldY = 0 });
        var done = At(e, 30000);
        Assert.Equal(90, done.Objects[0].Direction, 7);
        Assert.Equal(0, done.Objects[0].X);
        Assert.Equal(0, done.Objects[0].Y);
        Assert.Equal(FlightStatus.Completed, done.Flight!.Status);
    }

    [Fact]
    public void TargetMovesDuringTurn()
    {
        using var e = Contact(100, 0, 1000);
        Send(e, Align with { TargetObjectId = "OTHER" });
        var done = At(e, 30000);
        Assert.Equal(FlightStatus.Completed, done.Flight!.Status);
        Assert.InRange(done.Objects[0].Direction, 20, 75);
        Assert.Equal(done.Objects[0].Direction, At(e, 90000).Objects[0].Direction, 7);
    }

    [Fact]
    public void LostOrCoincidentTarget()
    {
        using var e = Contact();
        Assert.Equal("no_bearing", Assert.Single(Send(e, Align with { TargetWorldX = 0, TargetWorldY = 0 }).CommandResults).ReasonCode);
        Send(e, Align with { CommandId = "turn", TargetObjectId = "OTHER" });
        var saved = e.CaptureSaveStateForTests(300000, SimulationSpeed.Speed1, 1000);
        e.LoadScenario(saved with { GameState = saved.GameState with { SpaceObjects = saved.GameState.SpaceObjects.Where(o => o.ObjectId != "OTHER").ToArray() } }, true);
        var lost = At(e, 3000);
        Assert.Equal(FlightStatus.Cancelled, lost.Flight!.Status);
        Assert.Equal("target_lost", lost.Flight.Reason);
    }

    [Fact]
    public void AngleInputEngine()
    {
        using var e = CreateEngine();
        var right = Order("angle", new(FlightModes.AlignTo, HeadingDeg: 270));
        Assert.Equal("bearing_source", Assert.Single(Send(e, right with { CommandId = "both", TargetObjectId = "OTHER" }).CommandResults).ReasonCode);
        Send(e, right);
        Assert.Equal(270, At(e, 30000).Objects[0].Direction, 7);
    }
}
