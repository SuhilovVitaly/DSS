using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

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

    [Theory]
    [InlineData(0, "platform-1", ShopAction.Replace)]
    [InlineData(1, "platform-2", ShopAction.Install)]
    [InlineData(2, "platform-2", ShopAction.Install)]
    public async Task PlatformChangeInvalidatesReplaceUntilNextFrame(int clicksBeforeRender, string slot, ShopAction action)
    {
        using var locale = Localization.UseLocaleForTests("English", Alpha5811.Read("English"));
        var connection = new ShopScreenConnection();
        await using var session = new GameSessionHandle(connection, deferDebugTuningWrites: true);
        var shop = Store with
        {
            LightCarrier = true,
            Offers = [Offer("wreck") with { NameKey = "Aurora.Store.wreck", Category = "equipment" }],
            Slots = [new("platform-1", AuroraSlotKind.Equipment, "optical"), new("platform-2", AuroraSlotKind.Equipment)]
        };
        session.Buffer.Update(new(1, 0, SimulationSpeed.Speed0, [], PlayerCredits: 1000,
            DemoCampaign: new(2, 1) { Shop = shop }));
        var screen = new AuroraShopScreen(session, "shop", alpha: true);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        void Render() => screen.Render(canvas, bitmap.Width, bitmap.Height);
        void Click(float x, float y) =>
            Assert.Equal(ScreenEvent.None, screen.OnMouseDown(135 + x, 40 + y, MouseButton.Left));

        Render();
        Click(262, 256); // Open the scanner on the occupied first platform.
        Render();
        if (clicksBeforeRender > 0)
        {
            Click(748, 286); // Select the second platform.
            // The old Replace handler could create and then submit a quote for platform 1.
            for (int i = 0; i < clicksBeforeRender; i++) Click(740, 464);
            Assert.Empty(connection.Commands);
            Render();
            Assert.Null(screen.Message); // No stale quote was created and discarded on redraw.
        }

        Click(740, 464); // Quote for the rendered platform.
        Assert.Empty(connection.Commands);
        Render();
        Click(270, 464); // Confirm.
        var command = Assert.IsType<ShopCommand>(Assert.Single(connection.Commands));
        Assert.Equal("wreck", command.OfferId);
        Assert.Equal(slot, command.SlotId);
        Assert.Equal(action, command.Action);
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
