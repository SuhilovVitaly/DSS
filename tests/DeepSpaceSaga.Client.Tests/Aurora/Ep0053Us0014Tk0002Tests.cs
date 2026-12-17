using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0014Tk0002Tests
{
    [Fact]
    public void StockAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var manifest = ScenarioContent.Load(Path.Combine(root, "scenario.json"), "aurora")!.Manifest;
        using var hull = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, manifest.LightCarrier!)));
        Assert.Equal(2000, hull.RootElement.GetProperty("holdKg").GetInt32());
        Assert.Equal(2, hull.RootElement.GetProperty("cabins").GetInt32());
        foreach (string key in new[] { "equipmentSlots", "droneSlots" })
            Assert.Equal(2, hull.RootElement.GetProperty(key).GetArrayLength());
        using var shop = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, manifest.Shop!)));
        var offers = shop.RootElement.GetProperty("offers").EnumerateArray().ToArray();
        Assert.Equal(2, offers.Count(o => o.GetProperty("category").GetString() == "drone"));
        Assert.All(offers, o => Assert.True(o.GetProperty("stock").GetInt32() > 0));
    }
}
