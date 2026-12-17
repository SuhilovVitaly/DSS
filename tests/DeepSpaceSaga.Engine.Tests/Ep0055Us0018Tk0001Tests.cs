using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0018Tk0001Tests
{
    internal static readonly SimulationSpeed[] Paces = [SimulationSpeed.Speed1, SimulationSpeed.Speed4];
    private static void Auto(SimulationEngine game) => game.ReceiveCommand(new("auto", 1, game.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder, TargetObjectId: "SPC-0002", Flight: new(FlightModes.AutoDock, SlowOnArrival: false)));
    [Fact]
    public void AuroraArrivalClock()
    {
        foreach (var pace in Paces)
        {
            using var game = ChapterFlow.Start(); ChapterFlow.Fly(game);
            long wall = (long)(864000 / pace.MotionTimeMultiplier());
            long motion = (long)(wall * pace.MotionTimeMultiplier());
            var save = game.CaptureSaveStateForTests(wall * pace.GameTimeMultiplier(), pace, motion);
            var ctx = save.GameState.ScenarioContext!;
            Assert.Equal(864000L, ctx.ArrivalMotionMs);
            Assert.Equal(259200000L, ctx.ArrivalCalendarMs);
            Assert.Equal(pace == SimulationSpeed.Speed4 ? 34560L : 3456000L, wall);
            Assert.False(ctx.FirstDocked);
        }
    }

    [Fact]
    public void FuelAtBoundary()
    {
        foreach (var pace in Paces)
        {
            using var game = ChapterFlow.Start(); ChapterFlow.Fly(game);
            var initial = game.CaptureSnapshot();
            Assert.Equal(125m, initial.RescueShuttle!.FuelKg);
            Assert.Equal(1, initial.Objects.Single(o => o.ObjectId == initial.PlayerShipObjectId).SpeedKmS);
            var pause = game.CaptureSaveStateForTests(129600000, SimulationSpeed.Speed0, 432000);
            game.LoadScenario(pause, true);
            Assert.False(game.RescueOrigin!.ArrivalReached);
            var arrival = game.CaptureSaveStateForTests(270000000, pace, 900000);
            var ctx = arrival.GameState.ScenarioContext!;
            Assert.Equal(38.6m, ctx.ArrivalFuelKg); Assert.Equal(864000L, ctx.ArrivalMotionMs);
            Assert.Equal(864m, (125m - ctx.ArrivalFuelKg) * 10);
            game.LoadScenario(arrival, true);
            Assert.Equal("arrival", game.CaptureSnapshot().ActiveDialogue!.DialogueDefinitionId);
        }
    }

    [Fact]
    public void FirstDockOnlyAfterConsent()
    {
        using var game = ChapterFlow.Start(); ChapterFlow.Fly(game);
        Auto(game);
        Assert.Contains(game.CaptureSnapshot().CommandResults, r => r.ReasonCode == "first_manual");
        ChapterFlow.Arrive(game);
        var after = game.CaptureSaveState(); game.LoadScenario(after, true);
        Assert.True(game.RescueOrigin!.FirstDocked);
        Assert.Equal("security", game.CaptureSnapshot().ActiveDialogue!.DialogueDefinitionId);
    }

    [Fact]
    public void CampaignLimitsEngine()
    {
        using var game = ChapterFlow.Start(); ChapterFlow.Freeport(game); ChapterFlow.Pier(game);
        Auto(game);
        var state = game.CaptureSnapshot();
        Assert.Equal(FlightModes.AutoDock, state.Flight!.Request.Mode);
        Assert.False(state.Flight.Request.SlowOnArrival);
        ChapterFlow.Advance(game, 50000);
        var entered = game.CaptureSnapshot(); Assert.Equal("Permit", entered.Flight!.Phase);
        Assert.Equal("freeport", entered.ActiveDialogue!.DialogueDefinitionId);
        Assert.False(entered.Objects.Single(o => o.ObjectId == entered.PlayerShipObjectId).IsDocked);
    }
}
