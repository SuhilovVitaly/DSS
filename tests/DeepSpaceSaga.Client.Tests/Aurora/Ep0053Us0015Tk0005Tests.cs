using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0015Tk0005Tests
{
    [Fact]
    public void ConfirmAcceptance()
    {
        var buffer = new SnapshotBuffer();
        var before = new AuthoritativeSnapshot(1, 5000, SimulationSpeed.Speed4, [], "shuttle");
        buffer.Update(before);
        var store = new AuroraShop("visit", 4, "new", true, [], [], 24, 150, 5, 12, 2000, 1);
        var current = before with
        {
            PlayerShipObjectId = store.ShipId,
            SnapshotSequence = 2,
            CurrentSpeed = SimulationSpeed.Speed0,
            DemoCampaign = new DemoCampaignSnapshot(4, 4) { Shop = store }
        };
        buffer.Update(current);
        buffer.Update(before with { SnapshotSequence = 3 });
        Assert.Equal(store.ShipId, buffer.Latest!.Snapshot.PlayerShipObjectId);
        Assert.Equal(0, buffer.LatestPrediction!.EffectivePredictionDeltaMs);
    }
}
