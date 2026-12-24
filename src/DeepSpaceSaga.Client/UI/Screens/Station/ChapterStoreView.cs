using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Screens.Station;

internal static class ChapterStoreView
{
    internal static bool Restricted(ShopOffer offer) => offer.Id is "trap" or "rig" or "kit" or "optical";

    internal static bool Allowed(ShopOffer offer, ShopAction action) =>
        !Restricted(offer) || offer.Stored > 0 || action == ShopAction.Remove;

    internal static ShopOffer[] Catalog(AuroraShop shop, bool alpha) =>
        [.. shop.Offers.Where(i => !alpha || !Restricted(i) || i.Stored > 0 || shop.Slots.Any(s => s.ItemId == i.Id))
            .OrderBy(i => i.Id switch { "hull" => 0, "wreck" => 1, _ => 2 })];

    internal static bool Matches(ShopCommand quote, string item, ShopAction action, string? slotId, int quantity) =>
        quote.OfferId == item && quote.Action == action && quote.SlotId == slotId && quote.Quantity == quantity;

    internal static bool Current(AuroraShop? shop, ShopCommand quote) =>
        shop != null && shop.VisitId == quote.VisitId && shop.Revision == quote.ExpectedRevision &&
        shop.Offers.Any(i => i.Id == quote.OfferId);

    internal static string[] Lines(AuroraShop shop, Func<string, string> translate)
    {
        if (shop.Goal is not { } goal || shop.Offers.FirstOrDefault(i => i.Id == "hull") is not { } hull) return [];
        string K(string key) => translate("Aurora.Alpha.kit." + key);
        string S(string key) => translate("Aurora.Store." + key);
        string hullText = shop.LightCarrier ? S("hull") + " · " + S("owned") :
            K("hull").Replace("{price}", hull.Price.ToString()) + " · " +
            K("trade").Replace("{trade}", hull.TradeIn.ToString()).Replace("{due}", goal.HullDue.ToString());
        string scanner = goal.Installed ? K("installed") : goal.ScannerDue == 0 ? K("owned") :
            K("scanner").Replace("{due}", goal.ScannerDue.ToString());
        string funds = goal.Missing == 0 ? K("enough") : K("missing").Replace("{tokens}", goal.Missing.ToString());
        string blocker = goal.Blocker switch
        {
            "slot" => K("slot"),
            "flight" or "stockout" => S(goal.Blocker),
            _ => ""
        };
        return [
            hullText + "  ·  " + scanner,
            funds + (blocker.Length == 0 ? "" : "  ·  " + blocker) + "  ·  " + K("reserves"),
            K("optical"),
            K("optional")
        ];
    }
}
