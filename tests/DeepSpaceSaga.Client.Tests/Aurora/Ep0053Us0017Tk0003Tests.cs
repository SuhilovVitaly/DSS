using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Station;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0017Tk0003Tests
{
    [Fact]
    public void RosterAcceptance()
    {
        var empty = new AuroraSlot("bay-2", AuroraSlotKind.Drone);
        var store = new AuroraShop("V", 2, "S", true, [], [empty], 10, 150, 8, 12, 2000, 1);
        Assert.False(AuroraShopScreen.NeedsPilot(store));
        var unassigned = empty with { ItemId = "mukha", Operational = false };
        Assert.True(AuroraShopScreen.NeedsPilot(store with { Slots = [unassigned] }));
        Assert.False(AuroraShopScreen.NeedsPilot(store with { Slots = [unassigned with { PilotId = "P" }] }));
    }
}
