using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class Alpha5951
{
    private static readonly AuroraShop Store = new("visit", 1, "ship", true, [], [], 56, 150, 8, 12, 2000, 1);

    [Fact]
    public void OlderSnapshotUnknown()
    {
        var json = JsonSerializer.Serialize(Store);
        Assert.DoesNotContain("BeaconRange", json);
        Assert.Null(JsonSerializer.Deserialize<AuroraShop>(json)!.BeaconRange);
        var zero = Store with { BeaconRange = new(0, 53.2m, 56) };
        Assert.Equal(0, JsonSerializer.Deserialize<AuroraShop>(JsonSerializer.Serialize(zero))!.BeaconRange!.ToCenterKg);
    }

    [Fact]
    public void TwoLegPrecision()
    {
        var view = Store with { BeaconRange = new(53.2m, 106.4m, 55.9999m) };
        var root = JsonSerializer.SerializeToElement(view);
        Assert.Equal(new[] { "ToCenterKg", "ViaCenterToPortKg", "AvailableKg" },
            root.GetProperty("BeaconRange").EnumerateObject().Select(p => p.Name));
        Assert.Equal(view.BeaconRange, root.Deserialize<AuroraShop>()!.BeaconRange);
    }
}
