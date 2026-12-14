using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0012Tk0004Tests
{
    [Fact]
    public void ReceiptAcceptance()
    {
        JobObligation job = new("c", "o", "cargo", "port", "", 1, 1000, 300, 0, 100, "active", "normal");
        Assert.False(AuroraShopScreen.CanDeliver(job));
        Assert.True(AuroraShopScreen.CanDeliver(job with { ContactAtMs = 100 }));
        Assert.False(AuroraShopScreen.CanDeliver(job with { ContactAtMs = 100, Status = "completed" }));
        Assert.False(AuroraShopScreen.CanDeliver(job with { ContactAtMs = 100, Type = "inspection" }));
    }
}
