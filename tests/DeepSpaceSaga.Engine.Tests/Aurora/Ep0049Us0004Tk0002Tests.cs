using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0004Tk0002Tests
{
    [Fact]
    public void LoadAfterTransfer()
    {

        using var e = AuroraFlow.Start();
        var cmd = AuroraFlow.Escape(e);
        AuroraFlow.Reload(e);
        e.ReceiveDialogueCommand(cmd);
        var saved = e.CaptureSaveState();
        Assert.NotNull(saved.GameState.DemoCampaign!.AuroraRescue);
        AuroraFlow.Reload(e);
        Assert.Equal("rescued", e.CaptureSnapshot().DemoCampaign!.Aurora!.Phase);
        var midway = e.CaptureSaveStateForTests(1500000, SimulationSpeed.Speed0, 5000);
        e.LoadScenario(midway, true);
        var fuel = e.CaptureSnapshot().RescueShuttle!.FuelKg; Assert.True(fuel < 125);
        e.ReceiveDialogueCommand(cmd); Assert.Equal(fuel, e.CaptureSnapshot().RescueShuttle!.FuelKg);
        var w = midway.GameState; var d = w.DemoCampaign!;
        foreach (var broken in new[] { d with { AuroraRescue = null }, d with { AuroraRescue = d.AuroraRescue! with { CaptainId = "other" } }, d with { LootSession = d.LootSession! with { Phase = LootPhases.Open } } })
            Assert.Throws<ScenarioException>(() => e.LoadScenario(midway with { GameState = w with { DemoCampaign = broken } }, true));
        Assert.Equal(fuel, e.CaptureSnapshot().RescueShuttle!.FuelKg);
    }
}
