using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5952
{
    [Fact]
    public void TwoLegExample()
    {
        var quote = SimulationEngine.EstimateBeaconRange(1064, 1064, 20, 56.125m, false);
        Assert.Equal(new ChapterBeaconRange(53.2m, 106.4m, 56.125m), quote);
        Assert.Equal(53.2m, SimulationEngine.EstimateBeaconRange(0, 1064, 20, 56, false)!.ViaCenterToPortKg);
    }

    [Theory]
    [InlineData(1e30, 1064)]
    [InlineData(1064, 1e30)]
    [InlineData(4e28, 4e28)]
    public void OutOfRangeLegOrSumHasNoEstimate(double toCenter, double toPort)
    {
        Assert.Null(SimulationEngine.EstimateBeaconRange(toCenter, toPort, 20, 56m, false));
    }

    [Fact]
    public void MovingStart()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        var start = ChapterFlow.Store(game).BeaconRange!;
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedHold);
        ChapterFlow.Advance(game, 10000);
        var world = game.CaptureSnapshot();
        var ship = world.Objects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        var beacon = world.DemoCampaign!.Survey!.LocalBeacon;
        var shop = world.DemoCampaign.Shop!;
        var moving = shop.BeaconRange!;
        Assert.NotEqual(start.ToCenterKg, moving.ToCenterKg);
        Assert.Equal(double.Hypot(ship.X - beacon.X, ship.Y - beacon.Y) / 200, (double)moving.ToCenterKg, 8);
        Assert.Equal(53.2m, moving.ViaCenterToPortKg - moving.ToCenterKg, 8);
        Assert.Equal(shop.FuelKg, moving.AvailableKg);
        Assert.True(moving.AvailableKg < start.AvailableKg);
    }

    [Fact]
    public void UnknownAndReserved()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        Assert.Null(ChapterFlow.Store(game).BeaconRange);
        Assert.Null(SimulationEngine.EstimateBeaconRange(1064, 1064, 20, 110, true));
        Assert.Null(SimulationEngine.EstimateBeaconRange(double.NaN, 1064, 20, 110, false));
        Assert.Null(SimulationEngine.EstimateBeaconRange(1064, 1064, 0, 110, false));
    }

    [Fact]
    public void LoadKeepsEstimate()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedHold);
        ChapterFlow.Advance(game, 5000);
        var before = ChapterFlow.Store(game);
        Assert.NotNull(before.BeaconRange);
        AuroraFlow.Reload(game);
        Assert.Equal(before.BeaconRange, ChapterFlow.Store(game).BeaconRange);
        Assert.Equal(before.FuelKg, ChapterFlow.Store(game).FuelKg);
    }
}
