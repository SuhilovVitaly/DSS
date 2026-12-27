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

    private static bool PlatformReady(SpaceObjectRuntime ship, AuroraSlot slot) =>
        slot.Kind == AuroraSlotKind.Equipment && slot.ItemId != null && ship.Modules.Any(m =>
            m.ModuleId == slot.Id && !m.Destroyed && m.StructurePoints > 0 && m.PowerState == "On" && m.OperationalState == "Ready");

    private int ChapterTank(SpaceObjectRuntime ship, AuroraLedger ledger)
    {
        var hull = _demoDefinitions.Store!.Hull;
        return ship.ShipClassId == RescueClass ? (int)RescueModule(RescueEngine).FuelCapacityKg!.Value :
            hull.TankKg + hull.BonusTankKg * ledger.Slots.Count(s => s.ItemId == "tank" && PlatformReady(ship, s));
    }

    private AuroraShop? ProjectShop()
    {
        if (!ChapterServices || _demoDefinitions.Store is not { } store) return null;
        var ship = ChapterShip;
        var ledger = Ledger;
        bool carrier = OnLightCarrier;
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        decimal fuel = motor.FuelAmountKg - (ship.RescueFuelUsedFraction ?? 0);
        int tank = ChapterTank(ship, ledger);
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
                item.Category == "hire" && free < 1 ? "noCabin" :
                item.Category == "hire" && !CanBoardChapterPassenger(ship) ? "noFood" :
                item.Category == "drone" && !ledger.Slots.Any(s => s.Kind == AuroraSlotKind.Drone &&
                    IsHangarReady(s.Id) && ProjectMount(ship, s).ItemId == null) ? "noBay" :
                stock == 0 && stored == 0 ? "stockout" :
                item.Category == "fuel" && motor.FuelAmountKg >= tank || item.Category == "food" && ship.EmergencyRations >= 12 ? "full" :
                due > PlayerCredits ? "funds" : null;
            return new(item.Id, item.NameKey, item.Category, item.Price, trade, due, stock, stored, compatible, blocker);
        }
        var shop = new AuroraShop(ship.IsDocked ? VisitId : "", _demoCampaign.Revision, PlayerShipObjectId!, carrier,
            ship.IsDocked ? [.. store.Offers.Select(Quote)] : [],
            [.. ledger.Slots.Select(s => ProjectMount(ship, s))], fuel, tank, ship.EmergencyRations ?? 0,
            12, PlayerFreeHoldKg(ship), free, !carrier && ship.IsDocked && ledger.Trips > 0 && ledger.Visits >= ledger.NextBuyerVisit
                ? new(VisitId + "/buyer", ledger.BuyerNumber % 2 == 0 ? "buyers" : "collector",
                    ledger.BuyerNumber % 2 == 0 ? "AR-BUYER" : "AR-COLLECTOR") : null, store.DailyWage)
        {
            BeaconRange = ProjectBeaconRange(ship, fuel)
        };
        return ship.IsDocked && ship.DockedStationObjectId == AuroraRoute.StationId
            ? shop with { Goal = EquipmentGoal(shop, PlayerCredits) } : shop;
    }

    internal static ChapterKit? EquipmentGoal(AuroraShop shop, long balance)
    {
        var hull = shop.Offers.FirstOrDefault(i => i.Id == "hull");
        var scanner = shop.Offers.FirstOrDefault(i => i.Id == "wreck");
        if (hull == null || scanner == null) return null;
        bool installed = shop.Slots.Any(s => s is { Kind: AuroraSlotKind.Equipment, ItemId: "wreck", Operational: true });
        bool needsScanner = !installed && scanner.Stored == 0;
        long hullDue = shop.LightCarrier ? 0 : hull.Due;
        long scannerDue = needsScanner ? scanner.Due : 0;
        string? blocker = !shop.LightCarrier && hull.Blocker == "flight" ? "flight" :
            !shop.LightCarrier && hull.Stock <= 0 || needsScanner && scanner.Stock <= 0 ? "stockout" :
            shop.LightCarrier && !installed && !shop.Slots.Any(s => s.Kind == AuroraSlotKind.Equipment && s.ItemId == null)
                ? "slot" : null;
        return new(hullDue, scannerDue, Math.Max(0, hullDue + scannerDue - balance), installed, blocker);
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
    private const string LightEngine = "module.engine.aurora-light";

    private InstalledModuleRuntime LightModule(string id, string type, ImmutableArray<(int X, int Y)> cells)
    {
        var definition = RescueModule(type);
        return new(id, _registry.ModuleTypes.GetIndex(type), cells, "On", "Ready",
            definition.StructurePointsMax, null, [], AvailableCapacityKg: definition.CargoCapacityKg);
    }

    private static ImmutableArray<AuroraSlot> LightSlots(LightHull hull) =>
        [.. hull.EquipmentSlots.Select(id => new AuroraSlot(id, AuroraSlotKind.Equipment)),
         .. hull.DroneSlots.Select(id => new AuroraSlot(id, AuroraSlotKind.Drone))];

    private void ExchangeHull(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit)
    {
        var ship = ChapterShip;
        var hull = _demoDefinitions.Store!.Hull;
        string id = shop.ShipId + "-LIGHT";
        if (command.SlotId != null || ship.ShipClassId != RescueClass || ship.IsDestroyed ||
            candidate.AuroraRescue?.NewShipId != shop.ShipId || _objects.Any(o => o.InitialMotion.ObjectId == id) ||
            ship.Crew.Length + ship.Passengers.Length > hull.Cabins || shop.FuelKg > hull.TankKg ||
            ship.Modules.Any(m => m.ActiveCycle != null || m.Destroyed || m.AvailableCapacityKg < 0))
        {
            reason = "transfer";
            return;
        }

        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        var upgraded = motor with { ModuleTypeIndex = _registry.ModuleTypes.GetIndex(LightEngine) };
        var modules = ship.Modules.Replace(motor, upgraded)
            .Add(LightModule("rescue-c", "module.container.rescue", [(1, 2)]))
            .Add(LightModule("rescue-d", "module.container.rescue", [(2, 2)]))
            .Add(LightModule(hull.DroneSlots[0], "module.drone-bay.small", [(2, 0), (2, 1)]))
            .Add(LightModule(hull.DroneSlots[1], "module.drone-bay.small", [(3, 0), (3, 1)]));
        var replacement = ship with
        {
            InitialMotion = ship.InitialMotion with { ObjectId = id },
            ShipClassId = hull.Id,
            Name = hull.Name,
            Modules = modules,
            HullLayout = new(5, 3, Enumerable.Range(0, 15).Select(i => new HullCellCoordinate(i % 5, i / 5)).ToArray())
        };
        var seats = BuildCabinReservationProjection(replacement, candidate, id);
        if (seats.OccupiedCabins + seats.ReservedCabins > seats.TotalCabins ||
            Ledger.Seals.Any(s => !modules.Any(m => m.ModuleId == s.ModuleId && m.AvailableCapacityKg >= s.MassKg)))
        {
            reason = "transfer";
            return;
        }
        int index = _objects.IndexOf(ship);
        candidate = candidate with { Ledger = Purchase(Ledger, offer) with { Slots = LightSlots(hull) } };
        reason = null;
        commit = () =>
        {
            ClearCarrierState();
            _objects[index] = replacement;
            PlayerShipObjectId = id;
            _flight = null;
            PlayerCredits -= offer.Due;
            lock (_commandGate) _pendingCommands.RemoveAll(c => c.ObjectId == shop.ShipId);
        };
    }

    private void ValidateChapterShop(DemoCampaignData data, GameStateData world)
    {
        if (!_demoDefinitions.ChapterOne) return;
        var ship = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        var ledger = data.Ledger ?? new();
        var store = _demoDefinitions.Store!;
        bool light = ship.ShipClassId == LightCarrierClass;
        if (ledger.Purchased == null || ledger.Stored == null || ledger.Slots.IsDefault ||
            ledger.Visits <= ledger.Trips || ledger.BuyerNumber < 0 || ledger.NextBuyerVisit < 0 ||
            ledger.Purchased.Any(p => p.Value < 0 || !store.Offers.Any(o => o.Id == p.Key && p.Value <= o.Stock)) ||
            ledger.Purchased.GetValueOrDefault("hull") != (light ? 1 : 0) ||
            world.SpaceObjects.Any(o => o.ShipClassId is LightCarrierClass or RescueClass && o.ObjectId != ship.ObjectId) ||
            data.AuroraRescue is { } transfer && (ship.ObjectId != transfer.NewShipId + (light ? "-LIGHT" : "") ||
                !light && ship.ShipClassId != RescueClass) ||
            !light && !ledger.Slots.IsEmpty)
            throw new ScenarioException("Invalid Freeport ownership.");
        if (light)
        {
            var wing = ship.CarrierState?.OwnedDrones ?? [];
            bool hired = ledger.Purchased.GetValueOrDefault("pilot") == 1;
            if (hired != (data.Company?.Upkeep != null) || hired != data.Employment.Any(e =>
                    e.CrewId == ChapterPilot && e.DailyWage == store.DailyWage) ||
                hired != (ship.Crew!.Any(c => c.CrewId == ChapterPilot && c.Role == "Pilot") ||
                    data.PilotMemorial.Any(p => p.Pilot.Id == ChapterPilot)) ||
                ship.Crew!.Any(c => c.CrewId is not (ChapterPilot or LieutenantId)))
                throw new ScenarioException("Invalid Freeport crew.");
            if (ledger.Slots.Any(s => s.Kind == AuroraSlotKind.Drone && (s.ItemId != null || s.PilotId != null)) ||
                store.Offers.Where(o => o.Category == "drone").Any(o => wing.Count(d => d.FrameId == o.LayoutId) !=
                    ledger.Purchased.GetValueOrDefault(o.Id)) ||
                wing.Any(d => !store.Offers.Any(o => o.LayoutId == d.FrameId)))
                throw new ScenarioException("Invalid purchased wing.");
        }
        if (ledger.Stored.Any(s => s.Value < 0 || !store.Offers.Any(o => o.Id == s.Key && AuroraShopCatalog.IsEquipment(o.Category))) ||
            store.Offers.Where(o => AuroraShopCatalog.IsEquipment(o.Category)).Any(o =>
                ledger.Stored.GetValueOrDefault(o.Id) + ledger.Slots.Count(s => s.ItemId == o.Id) != ledger.Purchased.GetValueOrDefault(o.Id)))
            throw new ScenarioException("Unbalanced equipment inventory.");
        if (!light) return;
        var hull = store.Hull;
        foreach (var slot in ledger.Slots.Where(s => s.Kind == AuroraSlotKind.Equipment))
        {
            var module = ship.Modules?.SingleOrDefault(m => m.ModuleId == slot.Id);
            if (slot.PilotId != null || (slot.ItemId == null ? module != null :
                module?.ModuleTypeId != "module.aurora." + slot.ItemId ||
                !store.Offers.Any(o => o.Id == slot.ItemId && AuroraShopCatalog.IsEquipment(o.Category))))
                throw new ScenarioException("Invalid equipment slot.");
        }
        if (data.AuroraRescue == null || ledger.Trips < 1 || ship.Modules == null || ship.SpeedMps > hull.SpeedMps ||
            !ship.Modules.Any(m => m.ModuleId == "rescue-engine" && m.ModuleTypeId == DriveType(ledger.Slots) && m.FuelAmountKg != null) ||
            !LightSlots(hull).SequenceEqual(ledger.Slots.Select(s => s with { ItemId = null, PilotId = null })) ||
            hull.DroneSlots.Any(id => !ship.Modules.Any(m => m.ModuleId == id && m.ModuleTypeId == "module.drone-bay.small")) ||
            ship.Modules.Count(m => m.ModuleTypeId == "module.container.rescue") < 4)
            throw new ScenarioException("Invalid light carrier.");
    }

    private static string DriveType(ImmutableArray<AuroraSlot> slots) =>
        slots.Count(s => s.ItemId == "tank") is > 0 and var n ? LightEngine + "-" + n : LightEngine;

    private void Outfit(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit)
    {
        var slot = Ledger.Slots.SingleOrDefault(s => s.Kind == AuroraSlotKind.Equipment && s.Id == command.SlotId);
        bool remove = command.Action == ShopAction.Remove;
        if (slot == null || !AuroraShopCatalog.IsEquipment(offer.Category) ||
            (command.Action == ShopAction.Install) != (slot.ItemId == null) || remove != (slot.ItemId == offer.Id))
            return;

        var ship = ChapterShip;
        var ledger = Ledger;
        var modules = ship.Modules;
        if (slot.ItemId is { } old)
        {
            var outgoing = modules.Single(m => m.ModuleId == slot.Id);
            if (!outgoing.Cargo.IsDefaultOrEmpty || outgoing.ActiveCycle != null || outgoing.Destroyed ||
                ledger.Seals.Any(s => s.ModuleId == slot.Id)) { reason = "occupied"; return; }
            ledger = ledger with { Stored = ledger.Stored.SetItem(old, checked(ledger.Stored.GetValueOrDefault(old) + 1)) };
            modules = modules.Remove(outgoing);
        }
        if (!remove)
        {
            ledger = offer.Stored == 0 ? Purchase(ledger, offer) :
                ledger with { Stored = ledger.Stored.SetItem(offer.Id, offer.Stored - 1) };
            int row = _demoDefinitions.Store!.Hull.EquipmentSlots.IndexOf(slot.Id);
            modules = modules.Add(LightModule(slot.Id, "module.aurora." + offer.Id, [(4, row)]));
        }
        ledger = ledger with { Slots = ledger.Slots.Replace(slot, slot with { ItemId = remove ? null : offer.Id }) };
        var drive = modules.Single(m => m.ModuleId == "rescue-engine");
        string type = DriveType(ledger.Slots);
        if (drive.FuelAmountKg > ChapterTank(ship with { Modules = modules }, ledger)) { reason = "occupied"; return; }
        var result = ship with { Modules = modules.Replace(drive, drive with { ModuleTypeIndex = _registry.ModuleTypes.GetIndex(type) }) };
        var seats = BuildCabinReservationProjection(result);
        if (seats.OccupiedCabins + seats.ReservedCabins > seats.TotalCabins) { reason = "occupied"; return; }
        int index = _objects.IndexOf(ship);
        candidate = candidate with { Ledger = ledger };
        reason = null;
        commit = () =>
        {
            _objects[index] = result;
            if (!remove) PlayerCredits -= offer.Due;
        };
    }

    partial void FitWing(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate, ref string? reason, ref Action? commit);
    private void Refill(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit)
    {
        if (command.SlotId != null) return;
        var ship = ChapterShip;
        var motor = ship.Modules.Single(m => m.ModuleId == "rescue-engine");
        int quantity = command.Quantity;
        long price = checked(offer.Price * quantity);
        if (offer.Category == "fuel")
        {
            if (motor.Destroyed || quantity > shop.TankKg - motor.FuelAmountKg) { reason = "full"; return; }
            var charged = motor with
            {
                FuelAmountKg = motor.FuelAmountKg + quantity,
                FuelCostBasisCredits = checked(motor.FuelCostBasisCredits + price)
            };
            ship = ship with { Modules = ship.Modules.Replace(motor, charged) };
        }
        else
        {
            if (quantity > shop.FoodCapacity - shop.FoodDays) { reason = "full"; return; }
            ship = ship with { EmergencyRations = shop.FoodDays + quantity };
        }
        int index = _objects.IndexOf(ChapterShip);
        candidate = candidate with { Ledger = Purchase(Ledger, offer, quantity) };
        reason = null;
        commit = () => { _objects[index] = ship; PlayerCredits -= price; };
    }
}
