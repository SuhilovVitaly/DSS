using DeepSpaceSaga.Client.UI.Screens.Station;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0010Tk0004Tests
{
    [Fact]
    public void GuideAcceptance()
    {
        Assert.Null(AuroraShopScreen.Entry(new("security")));
        foreach (string target in new[] { "orders", "shop" })
            Assert.Equal(target, AuroraShopScreen.Entry(new("freeport", FreeportSection: target)));
        Assert.Null(AuroraShopScreen.Entry(new("freeport", FreeportSection: "unknown")));
    }
}
