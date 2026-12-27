using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5912
{
    [Fact]
    public void TwoOrdersOneRefill()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var p = ChapterFlow.Accept(game, "passenger");
        var single = ChapterFlow.Board(game).TripEstimate!;
        var c = ChapterFlow.Accept(game, "cargo");
        var board = ChapterFlow.Board(game);
        var both = board.TripEstimate!;
        Assert.Equal(single with { Gross = single.Gross + c.Payout, Net = single.Net + c.Payout }, both);
        Assert.Equal(p.Payout + c.Payout - both.Refill, both.Net);
        AuroraFlow.Reload(game);
        var loaded = ChapterFlow.Board(game);
        Assert.Equal(board.ObservedAtGameTimeMs, loaded.ObservedAtGameTimeMs);
        Assert.Equal(board.Offers.Select(o => o.Payout), loaded.Offers.Select(o => o.Payout));
        Assert.Equal(both, loaded.TripEstimate);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        Assert.Null(ChapterFlow.Board(game).TripEstimate);
    }

    [Fact]
    public void OnePassengerOut()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        ChapterFlow.Accept(game, "cargo");
        var cargo = ChapterFlow.Board(game).TripEstimate!;
        ChapterFlow.Accept(game, "passenger");
        var pair = ChapterFlow.Board(game).TripEstimate!;
        Assert.Equal(cargo.FuelKg, pair.FuelKg);
        Assert.Equal(cargo.PersonDays!.Value * 1.5m, pair.PersonDays!.Value, 12);
        Assert.Equal(2 * decimal.Ceiling(pair.FuelKg!.Value) + 5 * decimal.Ceiling(pair.PersonDays.Value), pair.Refill!.Value);
    }

    [Fact]
    public void MixedOrEmpty()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        Assert.Null(ChapterFlow.Board(game).TripEstimate);
        ChapterFlow.Accept(game, "cargo");
        ChapterFlow.Accept(game, "passenger", "relay");
        Assert.Equal(new ChapterTripEstimate(null, null, null, null, null, null, null, "mixed"), ChapterFlow.Board(game).TripEstimate);
    }

    [Fact]
    public void FractionalMeal()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var save = game.CaptureSaveState();
        var world = save.GameState;
        game.LoadScenario(save with
        {
            GameState = world with
            {
                SpaceObjects = world.SpaceObjects.Select(o => o.ObjectId == world.PlayerShipObjectId
                    ? o with { EmergencyRations = 1 } : o).ToArray(),
                DemoCampaign = world.DemoCampaign! with { RationUsageMs = 8640000 }
            }
        }, true);
        var cargo = ChapterFlow.Board(game).Offers.Single(o => o.Type == "cargo" && o.ObjectiveId == "pier");
        Assert.Null(cargo.Budget!.UnavailableReason);
        ChapterFlow.Accept(game, "cargo");
        var quote = ChapterFlow.Board(game).TripEstimate!;
        Assert.InRange(quote.PersonDays!.Value, 0.5m, 0.9m);
        Assert.Null(quote.Reason);
    }

    [Fact]
    public void DebtAndFraction()
    {
        ChapterTripEstimate Quote(decimal kg, decimal food, long debt = 25) =>
            SimulationEngine.QuoteTrip("pier", 600, debt, 19.1m, 1.2m, 2, 5, kg, food);
        Assert.Equal(new ChapterTripEstimate("pier", 600, 25, 19.1m, 1.2m, 50, 525, null), Quote(19.1m, 1.2m));
        Assert.Equal("fuel", Quote(19.099m, 1).Reason);
        Assert.Equal("food", Quote(20, 1.199m).Reason);
        Assert.Equal(-50, Quote(20, 2, 700).Net);
    }
}
