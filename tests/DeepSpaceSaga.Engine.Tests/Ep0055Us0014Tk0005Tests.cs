using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0014Tk0005Tests
{
    private static SimulationEngine Return()
    {
        var game = ChapterFlow.Start(); ChapterFlow.Freeport(game); ChapterFlow.Pier(game); return game;
    }
    private static void Request(SimulationEngine game)
    {
        game.ReceiveCommand(new("return", 1, game.PlayerShipObjectId!, "rescue-bridge", NavigationComputerCommandTypes.Dock, TargetObjectId: "SPC-0002"));
        var result = game.CaptureSnapshot();
        Assert.True(result.Flight?.Request.Mode == FlightModes.AutoDock, string.Join(", ", result.CommandResults));
    }
    [Fact]
    public void BoundaryReady()
    {
        using var game = Return();
        ChapterFlow.Advance(game, 120000);
        var before = game.CaptureSnapshot();
        Request(game);
        ChapterFlow.Advance(game, 200000);
        var arrived = game.CaptureSnapshot();
        Assert.Equal("freeport", arrived.ActiveDialogue?.DialogueDefinitionId);
        Assert.True(arrived.RescueShuttle!.FuelKg < before.RescueShuttle!.FuelKg);
        Assert.Equal("Permit", arrived.Flight!.Phase);
    }

    [Fact]
    public void LegacyAutoDockOnce()
    {
        using var game = Return();
        Request(game);
        var save = game.CaptureSaveState();
        Assert.True(save.GameState.ScenarioContext!.AutoDock);
        game.LoadScenario(save with { GameState = save.GameState with { Flight = null } }, true);
        Assert.Equal(FlightModes.AutoDock, game.CaptureSnapshot().Flight!.Request.Mode);
        ChapterFlow.Advance(game, 50000);
        Assert.Equal("freeport", game.CaptureSnapshot().ActiveDialogue?.DialogueDefinitionId);
        Assert.Null(ChapterFlow.Choose(game, "refuse_fee").ActiveDialogue);
        ChapterFlow.Advance(game, 5000);
        Assert.Null(game.CaptureSnapshot().ActiveDialogue);
    }

    [Fact]
    public void PermitAfterLoad()
    {
        using var game = Return();
        Request(game);
        ChapterFlow.Advance(game, 50000);
        var before = game.CaptureSnapshot();
        Assert.NotNull(before.ActiveDialogue);
        game.LoadScenario(game.CaptureSaveState(), true);
        var after = game.CaptureSnapshot();
        Assert.Equal(before.ActiveDialogue.InstanceId, after.ActiveDialogue!.InstanceId);
        Assert.Equal(before.Flight!.DockRequestId, after.Flight!.DockRequestId);
        Assert.False(game.RescueOrigin!.AutoDock);
        ChapterFlow.Choose(game, "accept_fee");
        Assert.Equal(FlightStatus.Completed, game.CaptureSnapshot().Flight!.Status);
    }

    [Fact]
    public void FirstManualThenAuto()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Fly(game);
        game.ReceiveCommand(new("early", 1, game.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder, TargetObjectId: "SPC-0002", Flight: new(FlightModes.AutoDock)));
        Assert.Contains(game.CaptureSnapshot().CommandResults, r => r.ReasonCode == "first_manual");
        ChapterFlow.Arrive(game);
        Assert.True(game.RescueOrigin!.FirstDocked);
    }
}
