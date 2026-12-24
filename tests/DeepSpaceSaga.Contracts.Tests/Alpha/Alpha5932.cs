using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class Alpha5932
{
    private static readonly AuroraShop Store = new("visit", 1, "ship", true, [], [], 10, 150, 8, 12, 2000, 1);

    [Fact]
    public void OldShopReadable()
    {
        var json = JsonSerializer.Serialize(Store);
        Assert.DoesNotContain("Goal", json);
        Assert.Null(JsonSerializer.Deserialize<AuroraShop>(json)!.Goal);
    }

    [Fact]
    public void StoredNotInstalled()
    {
        ChapterKit[] quotes = [new(0, 0, 0, false, null), new(1200, 350, 1550, false, "stockout")];
        foreach (var quote in quotes)
        {
            string json = JsonSerializer.Serialize(Store with { Goal = quote });
            Assert.Equal(quote, JsonSerializer.Deserialize<AuroraShop>(json)!.Goal);
        }
    }
}
