using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle.Content;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private ReplacementSnapshot? BuildReplacementProjection(DemoCampaignData state, ImmutableArray<OwnedDroneData>? replacement = null, string? lastId = null)
    {
        if (state.CatalogFingerprint is null || _demoDefinitions.Services is not { } services) return null;
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (ship is null || !ship.IsDocked || ship.DockedStationObjectId is not { } station)
            return new([], Reason: CompanyServiceReasons.NotDocked);
        var wing = replacement ?? GetOwnedWing(ship.InitialMotion.ObjectId);
        var slots = ImmutableArray.CreateBuilder<ReplacementSlot>();
        foreach (var module in ship.Modules)
        {
            int capacity = _registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex).DroneCapacity ?? 0;
            if (!IsHangarReady(module.ModuleId)) continue;
            for (int i = 0; i < capacity; i++)
                if (!wing.Any(d => !d.Destroyed && d.HangarModuleId == module.ModuleId && d.SlotIndex == i))
                    slots.Add(new(module.ModuleId, i));
        }
        var offers = ImmutableArray.CreateBuilder<ReplacementOffer>();
        foreach (var offer in services.DroneOffers.Concat(services.UpgradeOffers))
        {
            if (!offer.StationIds.Contains(station)) continue;
            bool equipment = services.UpgradeOffers.Contains(offer);
            int stock = Math.Max(0, offer.Stock - state.ServiceOfferUsage.GetValueOrDefault(station + "/" + offer.Id));
            var items = ImmutableArray.Create(offer.CatalogId);
            if (!equipment && _registry.TacticalBattle.Catalog is { } catalog)
            {
                var layout = catalog.Layouts[offer.CatalogId];
                items = new[] { layout.Class, layout.Armor, layout.Weapon, layout.Shield, layout.Module }
                    .Where(x => x is not null).Select(x => x!).Concat(layout.Engines).ToImmutableArray();
            }
            offers.Add(new(offer.Id, offer.CatalogId, equipment, offer.Price, stock, items,
                equipment ? [] : slots.ToImmutable(), stock == 0 || (!equipment && slots.Count == 0) ? CompanyServiceReasons.Unavailable : null)
            {
                Comparisons = equipment && _registry.TacticalBattle.Catalog is { } equipmentCatalog
                    ? wing.Where(d => !d.Destroyed).Select(d => CompareUpgrade(d, offer.CatalogId, equipmentCatalog)).ToImmutableArray() : []
            });
        }
        return new(offers.ToImmutable(), lastId);
    }

    private static OwnedDroneData? ApplyUpgrade(OwnedDroneData drone, string item, TacticalBattleCatalog catalog)
    {
        if (catalog.Weapons.Contains(item) && drone.WeaponId != item) return drone with { WeaponId = item };
        if (catalog.Armor.Contains(item) && drone.ArmorId != item)
        {
            int max = catalog.Armor[item].Armor;
            return drone with { ArmorId = item, Armor = Math.Max(0, max - (drone.MaxArmor - drone.Armor)), MaxArmor = max };
        }
        if (catalog.Shields.Contains(item) && drone.ShieldCount < drone.ShieldSlots && (drone.ShieldId is null || drone.ShieldId == item))
            return drone with { ShieldId = item, ShieldCount = drone.ShieldCount + 1 };
        return null;
    }

    private DroneUpgradeComparison CompareUpgrade(OwnedDroneData drone, string item, TacticalBattleCatalog catalog)
    {
        DroneUpgradeStats Stats(OwnedDroneData d)
        {
            var weapon = catalog.Weapons[d.WeaponId];
            int defense = d.ShieldId is { } id ? catalog.Shields[id].Defense * d.ShieldCount : 0;
            return new(ComputeOwnedDroneMassKg(d), weapon.Range, weapon.DamageMin, weapon.DamageMax, d.Armor, defense);
        }
        var before = Stats(drone);
        string kind = catalog.Weapons.Contains(item) ? "weapon" : catalog.Armor.Contains(item) ? "armor" : "shield";
        if (!IsHangarReady(drone.HangarModuleId)) return new(drone.DroneId, kind, before, null, CompanyServiceReasons.InvalidTarget);
        var after = ApplyUpgrade(drone, item, catalog);
        return new(drone.DroneId, kind, before, after is null ? null : Stats(after), after is null ? CompanyServiceReasons.Unavailable : null);
    }

    private void PrepareReplacement(DemoCampaignCommand command, ref DemoCampaignData candidate, ref string? reason, ref Action? commit)
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (ship is null || !ship.IsDocked || ship.DockedStationObjectId is not { } station)
        { reason = CompanyServiceReasons.NotDocked; return; }
        var catalog = _registry.TacticalBattle.Catalog;
        if (candidate.CatalogFingerprint is null || _demoDefinitions.Services is not { } services || catalog is null)
        { reason = CompanyServiceReasons.Unavailable; return; }
        bool purchase = command is PurchaseDroneCommand;
        string offerId = purchase ? ((PurchaseDroneCommand)command).OfferId : ((EquipDroneCommand)command).OfferId;
        var offer = (purchase ? services.DroneOffers : services.UpgradeOffers).FirstOrDefault(o => o.Id == offerId && o.StationIds.Contains(station));
        if (offer is null) { reason = CompanyServiceReasons.Unavailable; return; }
        string key = station + "/" + offerId;
        int used = candidate.ServiceOfferUsage.GetValueOrDefault(key);
        if (used >= offer.Stock) { reason = CompanyServiceReasons.Unavailable; return; }
        if (PlayerCredits < offer.Price) { reason = CompanyServiceReasons.InsufficientFunds; return; }
        string shipId = ship.InitialMotion.ObjectId;
        var wing = GetOwnedWing(shipId);
        OwnedDroneData drone;
        long nextId = candidate.NextDroneSequence;
        if (command is PurchaseDroneCommand buy)
        {
            var offered = BuildReplacementProjection(candidate)!.Offers.First(o => o.Id == offerId);
            if (!offered.CompatibleSlots.Contains(new(buy.HangarModuleId, buy.SlotIndex)))
            { reason = CompanyServiceReasons.Unavailable; return; }
            var layout = catalog.Layouts[offer.CatalogId];
            var frame = catalog.Frames[layout.Class];
            if (layout.Weapon is null) { reason = CompanyServiceReasons.Unavailable; return; }
            string id;
            do { id = "demo-drone-" + nextId++; } while (wing.Any(d => d.DroneId == id));
            int armor = catalog.Armor[layout.Armor].Armor;
            int hull = layout.Hull ?? frame.Hull;
            drone = new(id, buy.HangarModuleId, buy.SlotIndex, "", offer.CatalogId, layout.Weapon, layout.Armor,
                layout.Shield, layout.Shield is null ? 0 : layout.ShieldCount ?? 1, frame.ShieldSlots,
                layout.Module, layout.Module is null ? 0 : catalog.Decoys[layout.Module].Charges, 0,
                hull, hull, armor, armor, 0, frame.AmmoCapacity, EngineIds: layout.Engines.ToArray(),
                ReplacesDroneId: wing.FirstOrDefault(d => d.Destroyed && d.HangarModuleId == buy.HangarModuleId && d.SlotIndex == buy.SlotIndex) is { } lost
                    ? lost.ReplacesDroneId ?? lost.DroneId : null);
            wing = wing.Add(drone);
        }
        else
        {
            var equip = (EquipDroneCommand)command;
            int index = -1;
            for (int i = 0; i < wing.Length; i++) if (wing[i].DroneId == equip.DroneId) { index = i; break; }
            if (index < 0 || wing[index].Destroyed || !IsHangarReady(wing[index].HangarModuleId))
            { reason = CompanyServiceReasons.InvalidTarget; return; }
            drone = wing[index];
            var changed = ApplyUpgrade(drone, offer.CatalogId, catalog);
            if (changed is null) { reason = CompanyServiceReasons.Unavailable; return; }
            drone = changed;
            wing = wing.SetItem(index, drone);
        }
        try { OwnedWingValidator.Validate(ship, _registry, wing); }
        catch (ScenarioException) { reason = CompanyServiceReasons.Unavailable; return; }
        if (!double.IsFinite(ComputeOwnedDroneMassKg(drone)) || ComputeOwnedDroneMassKg(drone) <= 0)
        { reason = CompanyServiceReasons.Unavailable; return; }
        var repair = candidate.Company?.StationRepair ?? new(Postings: []);
        var postings = repair.Postings.IsDefault ? ImmutableArray<CompanyServicePosting>.Empty : repair.Postings;
        candidate = candidate with { NextDroneSequence = nextId, ServiceOfferUsage = candidate.ServiceOfferUsage.SetItem(key, used + 1) };
        candidate = candidate with
        {
            Company = (candidate.Company ?? new()) with
            {
                Replacement = BuildReplacementProjection(candidate, wing, drone.DroneId),
                StationRepair = repair with { Postings = postings.Add(new(command.CommandId, purchase ? "drone" : "equipment", drone.DroneId, _clock.GameTimeMs, offer.Price)) }
            }
        };
        long credits = checked(PlayerCredits - offer.Price);
        int revision = checked(GetCarrierRevision(shipId) + 1);
        int carrierHull = GetCarrierHullCurrent(shipId, GetCarrierHullMax(shipId));
        commit = () => { PlayerCredits = credits; _ownedWing[shipId] = wing; _carrierHull[shipId] = new(carrierHull, revision); };
    }

    private AuroraSlot ProjectMount(SpaceObjectRuntime ship, AuroraSlot slot)
    {
        if (slot.Kind == AuroraSlotKind.Equipment)
            return slot.ItemId == null ? slot : slot with { Operational = PlatformReady(ship, slot) };
        var drone = GetOwnedWing(ship.InitialMotion.ObjectId).SingleOrDefault(d => d.HangarModuleId == slot.Id && !d.Destroyed);
        return slot with
        {
            ItemId = drone == null ? null : _demoDefinitions.Store!.Offers.Single(o => o.LayoutId == drone.FrameId).Id,
            PilotId = string.IsNullOrEmpty(drone?.CrewId) ? null : drone.CrewId,
            Operational = drone == null ? IsHangarReady(slot.Id) : CanDeployDrone(ship, drone)
        };
    }

    partial void FitWing(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate, ref string? reason, ref Action? commit)
    {
        if (command.Action == ShopAction.Hire && offer.Category == "hire")
        {
            HireChapterPilot(command, shop, offer, ref candidate, ref reason, ref commit);
            return;
        }
        if (command.Action != ShopAction.BuyDrone || offer.Category != "drone" ||
            _registry.TacticalBattle.Catalog is not { } catalog) return;
        var slot = shop.Slots.FirstOrDefault(s => s.Kind == AuroraSlotKind.Drone && s.ItemId == null && s.Operational &&
            (command.SlotId == null || s.Id == command.SlotId));
        if (slot == null) { reason = "noBay"; return; }
        var wing = GetOwnedWing(shop.ShipId);
        string layoutId = _demoDefinitions.Store!.Offers.Single(o => o.Id == offer.Id).LayoutId!;
        if (!catalog.Layouts.Contains(layoutId)) return;
        var layout = catalog.Layouts[layoutId];
        if (layout.Weapon == null) return;
        var frame = catalog.Frames[layout.Class];
        int armor = catalog.Armor[layout.Armor].Armor;
        int hp = layout.Hull ?? frame.Hull;
        int charges = layout.Module == null ? 0 : catalog.Decoys[layout.Module].Charges;
        var lost = wing.FirstOrDefault(d => d.Destroyed && d.HangarModuleId == slot.Id);
        long next = candidate.NextDroneSequence;
        var drone = new OwnedDroneData($"ar-drone-{next}", slot.Id, 0, "", layoutId, layout.Weapon,
            layout.Armor, layout.Shield, layout.Shield == null ? 0 : layout.ShieldCount ?? 1, frame.ShieldSlots,
            layout.Module, charges, charges, hp, hp, armor, armor, frame.AmmoCapacity, frame.AmmoCapacity,
            EngineIds: layout.Engines.ToArray(), ReplacesDroneId: lost?.ReplacesDroneId ?? lost?.DroneId);
        wing = AssignChapterWing(ChapterShip, wing.Add(drone));
        OwnedWingValidator.Validate(ChapterShip, _registry, wing);
        candidate = candidate with { Ledger = Purchase(Ledger, offer), NextDroneSequence = checked(next + 1) };
        var hull = BuildCarrierOperationsProjection()!;
        reason = null;
        commit = () =>
        {
            _ownedWing[shop.ShipId] = wing;
            _carrierHull[shop.ShipId] = new(hull.HullCurrent, hull.Revision + 1);
            PlayerCredits -= offer.Due;
        };
    }

    partial void HireChapterPilot(ShopCommand command, AuroraShop shop, ShopOffer offer, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit);
}
