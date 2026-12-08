using DeepSpaceSaga.Client.UI.Screens.Trade;
using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0001Tk0002Tests
{
    [Fact]
    public void RemoteKnowledge_ShowsAge()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        AtDock(engine, Start);
        var world = engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0);
        var screen = new TradeScreen();
        screen.Model.Refresh(world with
        {
            GameTimeMs = 3_720_000,
            StationMarketKnowledge = [
            new(Mining, "mining", true, 3_600_000, 1, true, [new(Alloy, StationMarketStockState.Shortage)])]
        });
        screen.Model.Select(Alloy);
        var remote = screen.Model.RemoteMarketSummary();
        Assert.Contains("2 min ago", remote.Observation);
        Assert.Contains("Shortage", remote.Observation);
        Assert.Contains("Old observation", remote.Qualification);
    }

    [Fact]
    public void CurrentQuote_IsDistinguished()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        AtDock(engine, Start);
        var model = new TradeModel();
        model.Refresh(engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0));
        model.Select(Alloy);
        model.SelectModule(Cargo);
        var issued = Quote(engine, TradeCommandTypes.Buy, Alloy, 1);
        model.ApplyQuote(issued);
        Assert.Null(model.Quote.DisabledReason);
        Assert.Equal(issued.TotalCredits, model.Quote.Total);
        Assert.Contains("price may change", model.RemoteMarketSummary().Qualification);
        model.Refresh(engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0) with { StationMarketKnowledge = [] });
        Assert.Contains("Visit another market", model.RemoteMarketSummary().Observation);
    }

    [Fact]
    public void ShortStock_ShowsExecutableQuantity()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = StartDemo();
        AtDock(engine, Start);
        var screen = new TradeScreen();
        screen.Model.Refresh(engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0));
        screen.Model.Select(Alloy);
        screen.Model.SelectModule(Cargo);
        screen.Model.Quantity = 500;
        var denied = Quote(engine, TradeCommandTypes.Buy, Alloy, 500);
        screen.Model.ApplyQuote(denied);
        Assert.NotNull(denied.DisabledReason);
        Assert.True(denied.MaximumQuantity > 0);
        Assert.Contains(denied.MaximumQuantity.ToString(), screen.QuoteMessage);
        Assert.False(screen.CanConfirm);
    }
}
