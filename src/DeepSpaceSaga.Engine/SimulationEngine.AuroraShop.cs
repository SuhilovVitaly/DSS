using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private const string LightCarrierClass = "ship.aurora-light";
    private bool OnLightCarrier => ChapterShip.ShipClassId == LightCarrierClass;
    private string VisitId => $"{_scenarioContext!.CampaignRunId}/{Ledger.Visits}/{ChapterShip.FirstPortFeeGameTimeMs}/{PlayerShipObjectId}";

    private AuroraShop? ProjectShop()
    {
        if (!ChapterServices || _demoDefinitions.Store is not { } store) return null;
        var ship = ChapterShip;
        var ledger = Ledger;
        bool carrier = OnLightCarrier;
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        decimal fuel = motor.FuelAmountKg - (ship.RescueFuelUsedFraction ?? 0);
        int tank = (int)RescueModule(_registry.ModuleTypes.GetDefinition(motor.ModuleTypeIndex).TypeId).FuelCapacityKg!.Value;
        int free = BuildPassengerCapacityProjection()?.FreeCabins ?? 0;
        ShopOffer Quote(StoreItem item)
        {
            int stock = item.Stock - ledger.Purchased.GetValueOrDefault(item.Id);
            int stored = ledger.Stored.GetValueOrDefault(item.Id);
            bool exchange = item.Category == "hull";
            bool compatible = exchange ? !carrier : item.Category is "fuel" or "food" || carrier;
            long trade = exchange && !carrier ? item.Price / 10 * 7 : 0;
            long due = stored > 0 ? 0 : item.Price - trade;
            string? blocker = !compatible ? exchange ? "owned" : "carrier" :
                exchange && ledger.Trips < 1 ? "flight" :
                stock == 0 && stored == 0 ? "stockout" :
                item.Category == "fuel" && motor.FuelAmountKg >= tank || item.Category == "food" && ship.EmergencyRations >= 12 ? "full" :
                due > PlayerCredits ? "funds" : null;
            return new(item.Id, item.NameKey, item.Category, item.Price, trade, due, stock, stored, compatible, blocker);
        }
        return new(ship.IsDocked ? VisitId : "", _demoCampaign.Revision, PlayerShipObjectId!, carrier,
            ship.IsDocked ? [.. store.Offers.Select(Quote)] : [], ledger.Slots, fuel, tank, ship.EmergencyRations ?? 0,
            12, PlayerFreeHoldKg(ship), free, !carrier && ship.IsDocked && ledger.Trips > 0 && ledger.Visits >= ledger.NextBuyerVisit
                ? new(VisitId + "/buyer", ledger.BuyerNumber % 2 == 0 ? "buyers" : "collector",
                    ledger.BuyerNumber % 2 == 0 ? "AR-BUYER" : "AR-COLLECTOR") : null);
    }

    private void PrepareShop(ShopCommand command, ref DemoCampaignData candidate, ref string? reason, ref Action? commit)
    {
        if (ProjectShop() is not { } shop || !ChapterShip.IsDocked || ChapterShip.DockedStationObjectId != AuroraRoute.StationId ||
            shop.VisitId != command.VisitId || _dialogue.Active != null) { reason = "visit"; return; }
        reason = DemoCampaignReasons.Unsupported;
        if (command.Quantity <= 0 || command.Quantity != 1 && command.Action != ShopAction.Refill) return;
        if (command.Action == ShopAction.Defer)
        {
            DeferBuyer(command, shop, ref candidate, ref reason);
            return;
        }
        var offer = shop.Offers.SingleOrDefault(o => o.Id == command.OfferId);
        if (offer == null) return;
        if (command.Action != ShopAction.Remove)
        {
            if (offer.Blocker != null) { reason = offer.Blocker; return; }
            if (offer.Stored == 0 && offer.Stock < command.Quantity) { reason = "stockout"; return; }
            if (offer.Due * command.Quantity > PlayerCredits) { reason = "funds"; return; }
        }
        switch (command.Action)
        {
            case ShopAction.Exchange when offer.Category == "hull":
                ExchangeHull(command, shop, offer, ref candidate, ref reason, ref commit);
                break;
            case ShopAction.Install or ShopAction.Remove or ShopAction.Replace when shop.LightCarrier:
                Outfit(command, shop, offer, ref candidate, ref reason, ref commit);
                break;
            case ShopAction.BuyDrone or ShopAction.Hire when shop.LightCarrier:
                FitWing(command, shop, offer, ref candidate, ref reason, ref commit);
                break;
            case ShopAction.Refill when offer.Category is "fuel" or "food":
                Refill(command, shop, offer, ref candidate, ref reason, ref commit);
                break;
        }
    }

    private static AuroraLedger Purchase(AuroraLedger ledger, ShopOffer offer, int quantity = 1) =>
        ledger with { Purchased = ledger.Purchased.SetItem(offer.Id, checked(ledger.Purchased.GetValueOrDefault(offer.Id) + quantity)) };

    private void DeferBuyer(ShopCommand command, AuroraShop shop, ref DemoCampaignData candidate, ref string? reason)
    {
        if (shop.Invitation?.Id != command.OfferId || shop.Invitation == null) return;
        candidate = candidate with
        {
            Ledger = Ledger with
            {
                NextBuyerVisit = checked(Ledger.Visits + _demoDefinitions.Store!.BuyerInterval),
                BuyerNumber = checked(Ledger.BuyerNumber + 1)
            }
        };
        reason = null;
    }
    partial void ExchangeHull(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate, ref string? reason, ref Action? commit);
    partial void Outfit(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate, ref string? reason, ref Action? commit);
    partial void FitWing(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate, ref string? reason, ref Action? commit);
    partial void Refill(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate, ref string? reason, ref Action? commit);
}
