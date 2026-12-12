using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Screens.GameSession;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0004Tk0004Tests
{
    [Fact]
    public void FirstOrder()
    {
        var b = new SnapshotBuffer();
        var carrier = new AuthoritativeSnapshot(9, 750000, SimulationSpeed.Speed4, [], "carrier");
        b.Update(carrier);
        var fresh = carrier with { SnapshotSequence = 10, PlayerShipObjectId = "shuttle", InstalledModules = [new("rescue-engine", "module.engine.rescue", "", 50, [])], CurrentSpeed = SimulationSpeed.Speed0, DemoCampaign = new DemoCampaignSnapshot(1, 1) { Aurora = new("rescued", "SPC-0002") } };
        b.Update(fresh);
        foreach (ulong seq in new ulong[] { 9, 10, 11 }) b.Update(carrier with { SnapshotSequence = seq });
        Assert.Equal("shuttle", b.Latest!.Snapshot.PlayerShipObjectId);
        Assert.Equal(SimulationSpeed.Speed0, b.CurrentSpeed);
        Assert.Equal(0, b.LatestPrediction!.EffectivePredictionDeltaMs);
        var screen = new GameSessionScreen(b, new LinearMotionPredictor());
        Assert.Equal("rescue-engine", screen.PlayerEngineModuleId); Assert.True(screen.IsFocusAttachedToPlayer);
        Assert.Equal("SPC-0002", screen.SelectedObjectId);
        Assert.True(screen.TacticalBattleEntryBounds.IsEmpty);
        screen.OnRemoved();
    }
}
