using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0005Tk0005LegacyMarketTests
{
    [Fact]
    public void VerifyLegacyMarket()
    {
        var legacy = ScenarioLoader.LoadFromFile(Path.Combine(SaveFixturesTests.Fixtures, "Default-Save19.json"), true, true);
        using var engine = new SimulationEngine(SaveFixturesTests.Registry());
        engine.LoadScenario(legacy, true);
        var save = engine.CaptureSaveState();
        var stations = save.GameState.SpaceObjects.Where(o => o.MarketProfileId is "market.transit" or "market.industrial").ToArray();
        Assert.Equal(2, stations.Length);
        foreach (var station in stations)
            Assert.Equal(0, station.Inventory!.Single(i => i.ItemTypeId == LootCatalogCompatibility.ServiceStock).Quantity);
        engine.LoadScenario(save, true);
        Assert.Null(save.GameState.DemoCampaign!.GrossMarketSales);
        Assert.Null(engine.CaptureSaveState().GameState.DemoCampaign!.GrossMarketSales);
        var observations = legacy.GameState.MarketKnowledge!;
        foreach (var old in observations)
        {
            var current = save.GameState.MarketKnowledge!.Single(m => m.StationObjectId == old.StationObjectId);
            Assert.Equal(old.ObservedAtGameTimeMs, current.ObservedAtGameTimeMs);
            Assert.All(old.StockBands, band => Assert.Contains(band, current.StockBands));
        }
        var missing = observations.Select(o => o with { StockBands = o.StockBands.Skip(1).ToArray() }).ToArray();
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(legacy with
        { GameState = legacy.GameState with { MarketKnowledge = missing } }, true));
        var damaged = legacy.GameState.SpaceObjects.Select(o => o.MarketProfileId == "market.transit"
            ? o with { MarketProfileFingerprint = new string('A', 64) } : o).ToArray();
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(legacy with
        { GameState = legacy.GameState with { SpaceObjects = damaged } }, true));
    }
}
