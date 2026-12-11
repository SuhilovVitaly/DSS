using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0001Tk0001Tests
{
    internal const string Start = "SPC-0002", Mining = "SPC-0005", Ship = "SPC-0001";
    internal const string Cargo = "MOD-PLAYER-CARGO-01", Drive = "MOD-PLAYER-ENGINE-01";
    internal const string Alloy = "item.steel";
    private static string Settings => Path.Combine(AppContext.BaseDirectory, "Settings.json");

    internal static SimulationEngine StartDemo()
    {
        var engine = EngineContentLoader.CreateEngineFromScenarioFile(Settings,
            Path.Combine(AppContext.BaseDirectory, "Scenarios", "Demo", "scenario.json"));
        engine.SetSpeed(SimulationSpeed.Speed0);
        return engine;
    }

    // A save at either dock isolates the actual market and custody of the purchased cargo.
    // The separate voyage corpus covers navigation and the arrival dialogue between these docks.
    internal static void AtDock(SimulationEngine engine, string stationId, long? budget = null)
    {
        var save = engine.CaptureSaveStateForTests(0, SimulationSpeed.Speed0, 0);
        var world = save.GameState;
        var station = world.SpaceObjects.Single(o => o.ObjectId == stationId);
        engine.LoadScenario(save with
        {
            GameState = world with
            {
                DemoCampaign = world.DemoCampaign! with { Opening = null },
                DialogueState = null,
                SpaceObjects = world.SpaceObjects.Select(o => o.ObjectId == Ship ? o with
                {
                    PositionX = station.PositionX,
                    PositionY = station.PositionY,
                    SpeedMps = 0,
                    IsDocked = true,
                    DockedStationObjectId = stationId,
                    FirstPortFeeGameTimeMs = 0,
                    NextPortFeeDueGameTimeMs = GameCalendar.DayMs
                } : o.ObjectId == stationId && budget.HasValue ? o with { MarketBudgetCredits = budget.Value } : o).ToArray()
            }
        }, isSave: true);
    }

    internal static TradeQuoteSnapshot Quote(SimulationEngine engine, string command, string item, long quantity) =>
        engine.GetTradeQuote(new(Guid.NewGuid().ToString("N"), Ship, command == TradeCommandTypes.Refuel ? Drive : Cargo, command, item, quantity));

    internal static AuthoritativeSnapshot Execute(SimulationEngine engine, TradeQuoteSnapshot quote, ulong sequence)
    {
        Assert.Null(quote.DisabledReason);
        string id = "trade-" + sequence;
        engine.ReceiveCommand(new(id, sequence, Ship, quote.ModuleId, quote.CommandType, ItemTypeId: quote.ItemTypeId,
            Quantity: quote.RequestedQuantity, QuoteId: quote.QuoteId, MarketRevision: quote.MarketRevision));
        var snapshot = engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0);
        Assert.Equal(CommandResultStatus.Executed, snapshot.CommandResults.Single(r => r.CommandId == id).Status);
        return snapshot;
    }

    [Fact]
    public void EightGoods_HaveSupplyAndDemand()
    {
        var definitions = DemoCampaignDefinitions.Load(AppContext.BaseDirectory);
        var registry = EngineContentLoader.LoadRegistryFromSettingsFile(Settings, out _, out _);
        var profiles = registry.StationMarketProfiles;
        var markets = Enumerable.Range(0, profiles.Count).Select(profiles.GetDefinition).ToArray();
        Assert.Equal(8, definitions.Trade!.CoreItemTypeIds.Length);
        foreach (var id in definitions.Trade.CoreItemTypeIds)
        {
            Assert.Contains(markets, market => market.SupplyItemTypeIds.Contains(id));
            Assert.Contains(markets, market => market.DemandItemTypeIds.Contains(id));
        }
    }

    [Fact]
    public void FirstVoyage_AffordableWithoutBounty()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        var source = engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0);
        var buy = Quote(engine, TradeCommandTypes.Buy, Alloy, 24);
        var bought = Execute(engine, buy, 1);
        Assert.Equal(source.PlayerCredits - buy.TotalCredits, bought.PlayerCredits);
        Assert.True(bought.PlayerCredits >= 100);
        AtDock(engine, Mining);
        var sell = Quote(engine, TradeCommandTypes.Sell, Alloy, 24);
        var sold = Execute(engine, sell, 2);
        Assert.Equal(bought.PlayerCredits + sell.TotalCredits, sold.PlayerCredits);
        Assert.True(sold.PlayerCredits > source.PlayerCredits + 100, $"buy {buy.TotalCredits}, sell {sell.TotalCredits}");
    }

    [Fact]
    public void FiniteBudget_PreventsInfiniteArbitrage()
    {
        using var engine = StartDemo();
        AtDock(engine, Start);
        Execute(engine, Quote(engine, TradeCommandTypes.Buy, Alloy, 24), 1);
        AtDock(engine, Mining, 1);
        var tooExpensive = Quote(engine, TradeCommandTypes.Sell, Alloy, 24);
        Assert.Equal(0, tooExpensive.ExecutableQuantity);
        Assert.Contains(CommandReasonCodes.StationBudgetExceeded, tooExpensive.LimitReasons.Append(tooExpensive.DisabledReason));
    }
}
