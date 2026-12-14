using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0009Tk0002Tests
{
    [Fact]
    public void SuppliesAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Fly(game);
        Assert.Equal(12, game.CaptureSnapshot().RescueShuttle!.EmergencyRations);
        var half = game.CaptureSaveStateForTests(43200000, SimulationSpeed.Speed0, 144000);
        Assert.Equal(43200000, half.GameState.DemoCampaign!.RationUsageMs);
        var json = ScenarioLoader.Serialize(half);
        Assert.Contains("rationUsageMs", json);
        Assert.Contains("knowledge", json);
        game.LoadScenario(ScenarioLoader.LoadFromJson(json, true, true), true);
        var arrival = game.CaptureSnapshotForTests(259200000, SimulationSpeed.Speed0, 864000);
        Assert.Equal(9, arrival.RescueShuttle!.EmergencyRations);
        Assert.Equal(38.6m, arrival.RescueShuttle.FuelKg);
        Assert.Equal(386m, arrival.RescueShuttle.RangeKm);
        Assert.Equal((6, 0L, 0L), SimulationEngine.UsePersonDays(12, 0, 2, 259200000));
        Assert.Equal(0, SimulationEngine.UsePersonDays(1, 0, 2, 259200000).Days);
        var empty = game.CaptureSnapshotForTests(390000000, SimulationSpeed.Speed0, 1300000);
        Assert.False(empty.RescueShuttle!.HasThrust);
        Assert.Equal(0m, empty.RescueShuttle.FuelKg);
    }
}
