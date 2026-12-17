using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0053Us0014Tk0001Tests
{
    [Fact]
    public void QuoteAcceptance()
    {
        var request = new ShopCommand("id", 2, "visit", "hull", ShopAction.Exchange);
        var json = JsonSerializer.Serialize(request);
        Assert.DoesNotContain("Price", json);
        Assert.DoesNotContain("Due", json);
        Assert.Equal(request, JsonSerializer.Deserialize<ShopCommand>(json));
        Assert.NotEqual(AuroraSlotKind.Drone, AuroraSlotKind.Equipment);
        ShopOffer stored = new("item", "key", "scanner", 100, 0, 0, 3, 1, true, null);
        Assert.Equal(0, stored.ReinstallPrice);
        Assert.NotEqual(stored.Stock, stored.Stored);
    }
}
