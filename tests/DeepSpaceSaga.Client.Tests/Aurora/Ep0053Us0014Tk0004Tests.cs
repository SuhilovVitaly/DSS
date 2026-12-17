using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0014Tk0004Tests
{
    [Fact]
    public void ShopAcceptance()
    {
        ShopOffer hull = new("hull", "name", "hull", 4000, 2800, 1200, 1, 0, true, null);
        Assert.Equal(ShopAction.Exchange, AuroraShopScreen.ActionFor(hull, null));
        Assert.Equal(hull.Price - hull.TradeIn, hull.Due);
        Assert.Equal(ShopAction.BuyDrone, AuroraShopScreen.ActionFor(hull with { Category = "drone" }, null));
        Assert.Equal(ShopAction.Refill, AuroraShopScreen.ActionFor(hull with { Category = "fuel" }, null));
    }
}
