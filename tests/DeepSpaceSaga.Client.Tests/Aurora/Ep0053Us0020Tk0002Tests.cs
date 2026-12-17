using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0020Tk0002Tests
{
    [Fact]
    public void TuneAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var package = ScenarioContent.Load(Path.Combine(root, "scenario.json"), "aurora")!;
        var shop = AuroraShopCatalog.Read(package)!;
        var jobs = AuroraJobsCatalog.Read(package)!;
        var ordinary = jobs.Offers.Where(o => o.Type != "base").ToArray();
        int Price(string id) => shop.Offers.Single(o => o.Id == id).Price;
        var kit = Price("hull") / 10 * 3 + Price("wreck");
        Assert.True(shop.Hull.SpeedMps > 1000);
        Assert.True(shop.Hull.Efficiency > 10);
        Assert.True(1064m / shop.Hull.Efficiency < 1064m / 10);
        Assert.True(5 * (ordinary.Max(o => o.Payout) + 5) < kit);
        int conservativeCost = 3 * (22 * Price("fuel") + 2 * Price("food")) + 54 * Price("fuel");
        Assert.True(8 * ordinary.Min(o => o.Payout) >= kit + conservativeCost);
        var system = DeepSpaceSaga.Engine.Scenario.AuroraSystem.Create(320032);
        Assert.True(jobs.Targets.Select(system.Place).Where(t => t.Kind != "base").All(t =>
            Math.Sqrt(Math.Pow(t.X - system.StationX, 2) + Math.Pow(t.Y - system.StationY, 2)) / 10 * 2 <= 386));
    }
}
