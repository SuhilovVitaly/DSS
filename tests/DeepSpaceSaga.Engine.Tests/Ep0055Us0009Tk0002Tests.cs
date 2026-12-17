using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0009Tk0002Tests
{
    internal static PlayerCommand Fast => Order("fast", new(FlightModes.Intercept)) with { TargetObjectId = "OTHER" };

    [Fact]
    public void CrossAndSeparate()
    {
        using var e = Contact(0, -5, playerSpeed: 4000);
        Send(e, Fast);
        var save = e.CaptureSaveStateForTests(27000, SimulationSpeed.Speed1, 90);
        using var copy = CreateEngine(linearInertiaMps2: 1000);
        copy.LoadScenario(save, true);
        var end = At(copy, 3000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.Equal(At(e, 3000).Objects[0].Y, end.Objects[0].Y, 7);
        Assert.Equal(-120, end.Objects[0].Y, 6);
        Assert.Null(end.Flight.MeetingMs);
        Assert.False(end.Objects[0].IsDocked);
    }

    [Fact]
    public void ReplanOnTurn()
    {
        using var e = Contact(0, -300, turn: 60);
        var first = Send(e, Fast).Flight!;
        var saved = e.CaptureSaveState();
        e.LoadScenario(saved with
        {
            GameState = saved.GameState with
            {
                SpaceObjects = saved.GameState.SpaceObjects.Select(s => s.ObjectId == "OTHER" ? s with { SpeedMps = 500, DirectionDegrees = 90 } : s).ToArray()
            }
        }, true);
        var next = At(e, 100);
        Assert.True(next.Flight!.MeetingX > first.MeetingX);
    }

    [Fact]
    public void LossOrHorizonStops()
    {
        using var e = Contact(0, -50000);
        var lost = Send(e, Fast);
        Assert.Equal("horizon", lost.Flight!.Reason);
        Assert.Null(lost.Flight.MeetingX);
        Assert.Equal(FlightStatus.Failed, lost.Flight.Status);
        var reject = Send(e, Fast with { CommandId = "unknown", TargetObjectId = "lost" });
        Assert.Equal("target_lost", Assert.Single(reject.CommandResults).ReasonCode);
    }

    [Fact]
    public void EarlierContactEngine()
    {
        using var e = Demo.DemoEp0033Us0001Tk0003Tests.Demo();
        var save = Demo.DemoEp0035Us0010Tk0002Tests.ContactScenario(e);
        var gs = save.GameState;
        var group = gs.DemoCampaign!.PirateWorld!.Groups[0];
        var ship = gs.SpaceObjects.Single(o => o.ObjectId == gs.PlayerShipObjectId);
        var motor = ship.Modules!.First(m => m.ModuleTypeId.StartsWith("module.engine", StringComparison.Ordinal));
        e.LoadScenario(save with
        {
            GameState = gs with
            {
                Flight = new("fast", ship.ObjectId, motor.ModuleId, new(FlightModes.Intercept), group.GroupId),
                SpaceObjects = gs.SpaceObjects.Select(o => o.ObjectId == ship.ObjectId ? o with { PositionY = group.Y + 150 } : o).ToArray()
            }
        }, true);
        var at = At(e, 1000);
        Assert.Equal(group.GroupId, at.DemoCampaign!.WorldEncounter!.Binding.GroupId);
        Assert.Equal(0, e.CaptureSaveState().GameState.MotionTimeMs);
        Assert.Equal(FlightStatus.Cancelled, at.Flight!.Status);
        Assert.Equal("encounter_captured", at.Flight.Reason);
        Assert.Null(at.Flight.MeetingMs);
    }
}
