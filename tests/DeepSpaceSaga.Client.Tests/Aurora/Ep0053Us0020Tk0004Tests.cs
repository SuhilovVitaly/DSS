using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Station;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0020Tk0004Tests
{
    [Fact]
    public void ProvisionsAcceptance()
    {
        var fuel = new ShopOffer("fuel", "", "fuel", 2, 0, 2, 300, 0, true, null);
        var ship = new AuroraShop("v", 1, "ship", false, [fuel], [], 45.8m, 150, 9, 12, 1000, 1);
        Assert.Equal(104, AuroraShopScreen.RefillLimit(ship, fuel, 2000));
        Assert.Equal(0, AuroraShopScreen.RefillLimit(ship, fuel, 1));
        Assert.Equal(0, AuroraShopScreen.RefillLimit(ship, fuel with { Stock = 0 }, 2000));
        Assert.Equal(0, AuroraShopScreen.RefillLimit(ship with { FuelKg = 150 }, fuel, 2000));
        Assert.Equal(3, AuroraShopScreen.RefillLimit(ship, fuel with { Category = "food", Price = 5 }, 15));
    }
}
