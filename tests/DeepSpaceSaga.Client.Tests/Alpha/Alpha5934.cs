using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5934
{
    private static ShopOffer Offer(string id) => new(id, id, id, 350, 0, 350, 2, 0, true, null);
    private static readonly AuroraShop Store = new("visit", 2, "ship", false,
        [Offer("optical"), Offer("wreck"), Offer("hull") with { Price = 4000, TradeIn = 2800, Due = 1200 },
         Offer("rig"), Offer("kit"), Offer("trap"), Offer("mukha"), Offer("pilot")], [], 10, 150, 8, 12, 2000, 1)
    { Goal = new(1200, 350, 1, false, null) };

    [Fact]
    public void DeclineThenBuy()
    {
        Assert.Null(Store.Invitation);
        foreach (var language in new[] { "Russian", "English" })
        {
            var text = Alpha5811.Read(language);
            var lines = ChapterStoreView.Lines(Store, k => text[k]);
            foreach (var price in new[] { "4000", "2800", "1200", "350" }) Assert.Contains(price, lines[0]);
            Assert.Contains("1 ₮", lines[1]);
            Assert.Contains(text["Aurora.Alpha.kit.reserves"], lines[1]);
            Assert.Empty(ChapterStoreView.Lines(Store with { Goal = null }, k => text[k]));
        }
    }

    [Fact]
    public void OpticsNotGoal()
    {
        var alpha = ChapterStoreView.Catalog(Store, true);
        Assert.Equal(new[] { "hull", "wreck", "mukha", "pilot" }, alpha.Select(i => i.Id));
        Assert.Equal(8, ChapterStoreView.Catalog(Store, false).Length);
        var full = Store with
        {
            LightCarrier = true,
            Goal = new(0, 350, 0, false, "slot"),
            Slots = [new("p1", AuroraSlotKind.Equipment, "optical"), new("p2", AuroraSlotKind.Equipment, "hold")]
        };
        Assert.Equal("Store.needed", AuroraShopScreen.Route(full));
        Assert.Contains("kit.slot", ChapterStoreView.Lines(full, k => k)[1]);
    }

    [Fact]
    public void OwnedEquipmentRemains()
    {
        var slot = new AuroraSlot("p1", AuroraSlotKind.Equipment, "optical");
        var optical = ChapterStoreView.Catalog(Store with { Slots = [slot] }, true).Single(i => i.Id == "optical");
        Assert.True(ChapterStoreView.Allowed(optical, AuroraShopScreen.ActionFor(optical, slot)));
        Assert.False(ChapterStoreView.Allowed(optical, ShopAction.Install));
        var stored = optical with { Stored = 1, Due = 0 };
        Assert.True(ChapterStoreView.Allowed(stored, ShopAction.Install));
        Assert.Equal(stored, Assert.Single(ChapterStoreView.Catalog(Store with { Offers = [stored] }, true)));
    }

    [Fact]
    public void DifferentPlatformRequiresNewQuote()
    {
        ShopCommand old = new("q", 2, "visit", "wreck", ShopAction.Replace, "platform-1");
        Assert.True(ChapterStoreView.Matches(old, "wreck", ShopAction.Replace, "platform-1", 1));
        Assert.False(ChapterStoreView.Matches(old, "wreck", ShopAction.Replace, "platform-2", 1));
        Assert.False(ChapterStoreView.Matches(old, "wreck", ShopAction.Install, "platform-1", 1));
        Assert.False(ChapterStoreView.Matches(old, "optical", ShopAction.Replace, "platform-1", 1));
        Assert.False(ChapterStoreView.Matches(old, "wreck", ShopAction.Replace, "platform-1", 2));
        Assert.Contains("ship computer", Alpha5811.Read("English")["Aurora.Alpha.kit.optical"]);
        Assert.Contains("бортового компьютера", Alpha5811.Read("Russian")["Aurora.Alpha.kit.optical"]);
    }

    [Fact]
    public void StaleVisit()
    {
        ShopCommand command = new("id", 2, "visit", "hull", ShopAction.Exchange);
        Assert.True(ChapterStoreView.Current(Store, command));
        Assert.False(ChapterStoreView.Current(Store with { VisitId = "next" }, command));
        Assert.False(ChapterStoreView.Current(Store with { Revision = 3 }, command));
        Assert.False(ChapterStoreView.Current(Store with { Offers = [] }, command));
    }
}
