using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Station;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0016Tk0003Tests
{
    [Fact]
    public void LayoutAcceptance()
    {
        var slot = new AuroraSlot("platform-1", AuroraSlotKind.Equipment, "wreck");
        var ship = new AuroraShop("V", 1, "Swift", true, [], [slot], 120, 150, 4, 12, 2000, 1);
        Assert.Equal("Store.route", AuroraShopScreen.Route(ship));
        Assert.Equal("Store.needed", AuroraShopScreen.Route(ship with { Slots = [slot with { Operational = false }] }));
        var scanner = new ShopOffer("wreck", "key", "scanner", 350, 0, 0, 1, 1, true, null);
        Assert.Equal(ShopAction.Remove, AuroraShopScreen.ActionFor(scanner, slot));
        Assert.Equal(ShopAction.Replace, AuroraShopScreen.ActionFor(scanner, slot with { ItemId = "tank" }));
    }
}
