using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0020Tk0002Tests
{
    private static PlayerCommand Escape => Order("escape", new(FlightModes.Escape)) with { TargetObjectId = "OTHER" };
    [Fact]
    public void VisibleInputsOnly()
    {
        using var e = Contact(0, 300, 1000, turn: 45);
        Assert.Equal("threat_lost", Assert.Single(Send(e, Escape with { CommandId = "hidden", TargetObjectId = "hidden" }).CommandResults).ReasonCode);
        Send(e, Escape);
        var s = e.CaptureSaveStateForTests(1500000, SimulationSpeed.Speed1, 5000);
        Assert.Equal(55000, s.GameState.Flight!.EscapeRemainingMs);
        e.LoadScenario(s with { GameState = s.GameState with { SpaceObjects = s.GameState.SpaceObjects.Take(1).ToArray() } }, true);
        Assert.Equal("threat_lost", At(e, 6000).Flight!.Reason);
    }

    [Fact]
    public void RouteSuspended()
    {
        using var e = Contact(0, 300, 500);
        Send(e, Go(0, -9000));
        Send(e, Escape);
        var s = e.CaptureSaveState();
        e.LoadScenario(s, true);
        var done = At(e, 61000);
        Assert.Equal("escape_timeout", done.Flight!.Reason);
        Assert.Equal(FlightStatus.Paused, done.Flight.SuspendedRoute!.Status);
        Assert.Equal(0, done.Flight.SuspendedRoute.Index);
        e.ReceiveCommand(Order("resume", new(FlightModes.Resume, ExpectedId: "go")));
        Assert.Equal("go", At(e, 61000).Flight!.Id);
    }

    [Fact]
    public void CaptureWins()
    {
        using var game = Demo.DemoEp0033Us0001Tk0003Tests.Demo();
        var save = Demo.DemoEp0035Us0010Tk0002Tests.ContactScenario(game);
        var gs = save.GameState;
        var group = gs.DemoCampaign!.PirateWorld!.Groups[0];
        var ship = gs.SpaceObjects.Single(o => o.ObjectId == gs.PlayerShipObjectId);
        var motor = ship.Modules!.First(m => m.ModuleTypeId.StartsWith("module.engine", StringComparison.Ordinal));
        game.LoadScenario(save with
        {
            GameState = gs with
            {
                Flight = new("escape", ship.ObjectId, motor.ModuleId, new(FlightModes.Escape), group.GroupId),
                SpaceObjects = gs.SpaceObjects.Select(o => o.ObjectId == ship.ObjectId ? o with { PositionY = group.Y + 150 } : o).ToArray()
            }
        }, true);
        var hit = game.CaptureSnapshotForTests(18000000, SimulationSpeed.Speed4, 60000);
        Assert.Equal("encounter_captured", hit.Flight!.Reason);
        var captured = game.CaptureSaveState();
        Assert.Throws<InvalidOperationException>(() => game.LoadScenario(captured, true));
        using var restored = Demo.DemoEp0033Us0001Tk0003Tests.Demo();
        restored.LoadScenario(captured, true);
        Assert.Equal("encounter_captured", restored.CaptureSnapshot().Flight!.Reason);
        Assert.Equal(hit.DemoCampaign!.WorldEncounter!.Binding, restored.CaptureSnapshot().DemoCampaign!.WorldEncounter!.Binding);
        Assert.Null(SimulationEngine.TrajectoryCircleEntry(t => new(0, 200), 10, 1, 200, t => 0));
        Assert.NotNull(SimulationEngine.TrajectoryCircleEntry(t => new(250 - 10 * t, 0), 50, 10, 200, t => 1));
    }
}
