using System.Collections.Immutable;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Rng;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private static int LootRoll(ulong seed, long draw) => RngStreamNames.CreateDeterministicRandom(
        RngStreamSeedDerivation.DeriveStreamSeed(seed, "battle-loot/v1/draw/" + draw.ToString(System.Globalization.CultureInfo.InvariantCulture))).Next(10000);

    private static long DroneLootScrapQuantity(DemoLootDefinitions definitions, string frameId, bool debugSortie) =>
        debugSortie && !definitions.DroneScrapQuantityByFrame.ContainsKey(frameId)
            ? definitions.DroneScrapQuantityByFrame["light"] : definitions.DroneScrapQuantityByFrame[frameId];

    internal BattleLootData InitializeBattleLoot(TacticalBattleSession session, bool debugSortie = false)
    {
        var definitions = _demoDefinitions.Loot ?? throw new ScenarioException("Missing loot content.");
        ulong seed = RngStreamSeedDerivation.DeriveStreamSeed(unchecked((ulong)session.Battle.Seed), "battle-loot/v1/" + session.Id);
        long draws = 0;
        int chance = 2500 + (int)Math.Round(GetAssignedEngineerBonusFraction() * 10000);
        var sources = ImmutableArray.CreateBuilder<LootSourceData>();
        var frozen = session.Capture();
        bool opening = _demoCampaign.Opening is { Phase: DemoOpeningPhase.Ambush } intro && intro.BattleId == session.Id;
        string? captivePortrait = null;
        if (opening && _demoDefinitions.ChapterOne)
        {
            captivePortrait = ChapterCaptivePortrait();
            if (ChapterSurvivor(frozen.Units.Where(u => u.Side != frozen.PlayerSide)) is { } survivor)
            {
                var build = survivor.Build! with { PilotName = ChapterPilotName(captivePortrait), PilotPortraitAssetId = captivePortrait };
                frozen = frozen with { Units = frozen.Units.Replace(survivor, survivor with { Build = build }) };
            }
        }
        bool scenarioSortie = debugSortie || opening;
        if (scenarioSortie) frozen = frozen with { SourceShipId = _tacticalBattleSourceShipId };
        var scenarioEnemy = scenarioSortie ? session.Battle.Catalog.Scenarios[session.Battle.ScenarioId].Sides
            .Single(s => s.Id != session.PlayerSide) : null;
        foreach (var drone in session.Battle.Drones.Where(d => d.Side != session.PlayerSide).OrderBy(d => d.Id, StringComparer.Ordinal))
        {
            if (drone.Status == TacticalDroneStatus.Air) continue;
            string layoutId = scenarioEnemy is not null ? scenarioEnemy.Drones.Single(d => d.Id == drone.Id).Layout
                : _demoCampaign.PirateCompositions.SelectMany(c => c.Drones).FirstOrDefault(d => d.DroneId == drone.Id)?.LayoutId
                    ?? session.Battle.Catalog.Layouts.Entries.First(p => p.Value == drone.Layout).Id;
            if (drone.Status == TacticalDroneStatus.Destroyed)
            {
                sources.Add(new(drone.Id, "DestroyedDrone", layoutId, drone.Pose.X, drone.Pose.Y, drone.Pose.Course, null, [],
                    new(definitions.ScrapItemTypeId, DroneLootScrapQuantity(definitions, drone.Frame.Id, scenarioSortie), chance), []));
                continue;
            }
            var consumables = ImmutableArray.CreateBuilder<LootConsumableData>();
            void Add(string category, string catalogId, long quantity)
            {
                if (quantity <= 0) return;
                var mapping = definitions.ConsumableItems.Single(m => m.Category == category && m.CatalogId == catalogId);
                bool destroyed = LootDestroyed(LootRoll(seed, draws++));
                consumables.Add(new(mapping.ItemTypeId, quantity, destroyed ? 0 : quantity, destroyed));
            }
            Add("ammo", "torpedo.t1", drone.AmmoCurrent);
            if (drone.Decoy is { } decoy) Add("decoy", decoy.Id, drone.DecoyCharges);
            var build = frozen.Units.Single(u => u.Id == drone.Id).Build!;
            var pilot = new LootPilotSnapshot(LootPilotIdentity(session.Id, drone.Id, build.PilotId), build.PilotName, build.PilotPortraitAssetId,
                true, null, Gender: build.PilotGender ?? CrewGender.Female);
            sources.Add(new(drone.Id, "DisabledDrone", layoutId, drone.Pose.X, drone.Pose.Y, drone.Pose.Course,
                pilot, consumables.ToImmutable(), null, InitializeLootModules(session.Id, drone, seed, ref draws, chance, scenarioSortie)));
        }
        foreach (var carrier in session.Battle.Carriers.Where(c => c.Side != session.PlayerSide && !c.IsActive).OrderBy(c => c.Id, StringComparer.Ordinal))
        {
            var composition = _demoCampaign.PirateCompositions.SingleOrDefault(c => c.CarrierId == carrier.Id);
            string layout = scenarioEnemy is not null ? scenarioEnemy.CarrierGroup.Single(c => c.Id == carrier.Id).Layout
                : composition is not null ? _demoDefinitions.Encounters!.Profiles.Single(p => p.SignatureTypeId == composition.SignatureTypeId).CarrierLayoutId
                    : "carrier.standard";
            sources.Add(new(carrier.Id, session.Battle.SelfDestructedCarrierIds.Contains(carrier.Id) ? "SelfDestructCarrier" : "Carrier", layout, carrier.Pose.X, carrier.Pose.Y, carrier.Pose.Course, null, [],
                new(definitions.ScrapItemTypeId, definitions.CarrierScrapQuantityByLayout[layout], chance), []));
        }
        if (opening && (_demoDefinitions.ChapterOne ? ChapterPod(frozen, captivePortrait!) : OpeningEscapePod(frozen)) is { } pod)
            sources.Add(pod);
        return new(session.Id, LootPhases.Open, definitions.Fingerprint, seed, draws, frozen, sources.ToImmutable()) { DebugSortie = debugSortie };
    }

    internal static LootSourceData? OpeningEscapePod(TacticalBattleSnapshot map)
    {
        var enemies = map.Units.Where(unit => unit.Side != map.PlayerSide && unit.Kind == TacticalUnitKind.Drone);
        if (enemies.Any(unit => unit.State == TacticalUnitState.Disabled && unit.Build is not null)) return null;
        var donor = enemies.Where(unit => unit.Build is not null).OrderBy(unit => unit.Id, StringComparer.Ordinal).FirstOrDefault();
        if (donor?.Build is not { } pilot) return null;
        string id = "escape-pod/" + donor.Id;
        return new(id, LootSourceKinds.EscapePod, "escape-pod", donor.Pose.X, donor.Pose.Y, donor.Pose.Course,
            new(LootPilotIdentity(map.BattleId, id, pilot.PilotId), pilot.PilotName, pilot.PilotPortraitAssetId,
                true, null, Gender: pilot.PilotGender ?? CrewGender.Female), [], null, []);
    }

    private bool TryPrepareLootCargo(string commandId, string itemId, long quantity, out Action? commit)
    {
        commit = null;
        int shipIndex = _objects.FindIndex(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (shipIndex < 0 || quantity <= 0 || !_registry.ItemTypes.Contains(itemId)) return false;
        var ship = _objects[shipIndex];
        if (ship.IsDestroyed) return false;
        int itemIndex = _registry.ItemTypes.GetIndex(itemId);
        long mass = _registry.ItemTypes.GetDefinition(itemIndex).UnitMassKg;
        if (mass <= 0 || quantity > long.MaxValue / mass) return false;
        long reserved = ContractCargoReservedKg(_demoCampaign), totalFree = 0;
        foreach (var module in ship.Modules.Where(m => !m.Destroyed && m.StructurePoints > 0))
            totalFree = checked(totalFree + Math.Max(0, module.AvailableCapacityKg ?? 0));
        if (quantity * mass > totalFree - reserved) return false;
        var modules = ship.Modules;
        long remaining = quantity;
        for (int i = 0; i < modules.Length && remaining > 0; i++)
        {
            var module = modules[i];
            if (module.Destroyed || module.StructurePoints <= 0) continue;
            long amount = Math.Min(remaining, Math.Max(0, module.AvailableCapacityKg ?? 0) / mass);
            if (amount == 0) continue;
            int stackIndex = FindCargoStackIndex(module.Cargo, itemIndex);
            var stack = AddCargoCost(stackIndex < 0 ? null : module.Cargo[stackIndex], itemIndex, amount, 0, "salvaged");
            var cargo = stackIndex < 0 ? module.Cargo.Add(stack) : module.Cargo.SetItem(stackIndex, stack);
            modules = modules.SetItem(i, module with
            {
                Cargo = cargo,
                AvailableCapacityKg = ComputeAvailableCapacityKg(_registry.ModuleTypes.GetDefinition(module.ModuleTypeIndex), cargo)
            });
            remaining -= amount;
        }
        if (remaining != 0) return false;
        var replacement = ship with { Modules = modules };
        var finance = PrepareVoyageLootGrant(commandId, itemId, quantity);
        commit = () =>
        {
            _objects[shipIndex] = replacement;
            _voyageLedgers = finance;
        };
        return true;
    }

    private long MaximumLootQuantity(string itemId, long requested)
    {
        var ship = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId && !o.IsDestroyed);
        long mass = LootItemDefinition(itemId)?.UnitMassKg ?? 0;
        if (ship is null || mass <= 0) return 0;
        long capped = Math.Min(requested, PlayerFreeHoldKg(ship) / mass);
        long unplaced = capped;
        foreach (var module in ship.Modules.Where(m => !m.Destroyed && m.StructurePoints > 0))
        {
            unplaced -= Math.Min(unplaced, Math.Max(0, module.AvailableCapacityKg ?? 0) / mass);
            if (unplaced == 0) break;
        }
        return capped - unplaced;
    }

    private static string ResolveLootAttempt(ref BattleLootData loot, int chance, bool fits)
    {
        bool success = LootAttemptSucceeded(LootRoll(loot.Seed, loot.DrawCount), chance);
        loot = loot with { DrawCount = checked(loot.DrawCount + 1) };
        return !success ? LootAttemptStates.Failed : fits ? LootAttemptStates.Collected : LootAttemptStates.ExtractedWaiting;
    }

    internal void PrepareBattleLootCommand(DemoCampaignCommand command, ref DemoCampaignData candidate,
        ref string? reason, ref Action? commit, bool completingOperation = false)
    {
        if (command is not ILootCampaignCommand lootCommand || candidate.LootSession is not { } loot || loot.BattleId != lootCommand.BattleId)
        { reason = BattleLootReasons.WrongBattle; return; }
        if (loot.Phase != LootPhases.Open) { reason = BattleLootReasons.LootClosed; return; }
        if (!completingOperation && _lootOperations.Count != 0) { reason = BattleLootReasons.OperationsRunning; return; }
        if (command is JettisonCargoCommand jettison) { PrepareJettisonCargo(jettison, ref candidate, ref reason, ref commit); return; }
        string? objectId = command switch
        {
            CollectLootConsumablesCommand c => c.ObjectId,
            AttemptScrapCommand c => c.ObjectId,
            AttemptModuleSalvageCommand c => c.ObjectId,
            _ => null
        };
        int index = -1;
        for (int i = 0; i < loot.Sources.Length; i++) if (loot.Sources[i].ObjectId == objectId) index = i;
        if (index < 0) { reason = BattleLootReasons.InvalidTarget; return; }
        var source = loot.Sources[index];
        if (command is CollectLootConsumablesCommand collect)
        {
            var item = source.Consumables.FirstOrDefault(c => c.ItemTypeId == collect.ItemTypeId && !c.Destroyed);
            if (item is null) { reason = BattleLootReasons.InvalidTarget; return; }
            if (collect.Quantity <= 0 || collect.Quantity > item.Remaining) { reason = BattleLootReasons.InvalidQuantity; return; }
            long quantity = completingOperation ? MaximumLootQuantity(item.ItemTypeId, collect.Quantity) : collect.Quantity;
            if (!TryPrepareLootCargo(command.CommandId, item.ItemTypeId, quantity, out commit)) { reason = BattleLootReasons.CargoFull; return; }
            source = source with { Consumables = source.Consumables.Replace(item, item with { Remaining = item.Remaining - quantity }) };
        }
        else if (command is AttemptScrapCommand)
        {
            if (source.Scrap is not { } scrap) { reason = BattleLootReasons.InvalidTarget; return; }
            if (scrap.State != LootAttemptStates.NotAttempted) { reason = BattleLootReasons.AlreadyAttempted; return; }
            bool fits = TryPrepareLootCargo(command.CommandId, scrap.ItemTypeId, scrap.Quantity, out var grant);
            if (!fits && !completingOperation) { reason = BattleLootReasons.CargoFull; return; }
            string state = ResolveLootAttempt(ref loot, scrap.ChanceBasisPoints, fits);
            source = source with { Scrap = scrap with { State = state } };
            commit = state == LootAttemptStates.Collected ? grant : null;
        }
        else if (command is AttemptModuleSalvageCommand salvage)
        {
            PrepareModuleSalvage(salvage, ref loot, ref source, ref reason, ref commit, completingOperation);
            if (reason is not null) return;
        }
        else { reason = DemoCampaignReasons.Unsupported; return; }
        candidate = candidate with { LootSession = loot with { Sources = loot.Sources.SetItem(index, source) } };
    }

    private LootSessionSnapshot? BuildBattleLootProjection()
    {
        if (_demoCampaign.LootSession is not { } loot) return null;
        bool open = loot.Phase == LootPhases.Open;
        var ship = _objects.FirstOrDefault(s => s.InitialMotion.ObjectId == PlayerShipObjectId && !s.IsDestroyed);
        long[] holds = ship?.Modules.Where(m => !m.Destroyed && m.StructurePoints > 0)
            .Select(m => Math.Max(0, m.AvailableCapacityKg ?? 0)).ToArray() ?? [];
        long freeMass = ship is null ? 0 : PlayerFreeHoldKg(ship);
        int freeCabins = ship is null ? 0 : GetAvailablePrisonerCabins(ship, _demoCampaign);
        bool CanFit(string itemId, long quantity)
        {
            if (ship is null || quantity <= 0 || !_registry.ItemTypes.Contains(itemId)) return false;
            long mass = _registry.ItemTypes.GetDefinition(_registry.ItemTypes.GetIndex(itemId)).UnitMassKg;
            if (mass <= 0 || quantity > freeMass / mass) return false;
            long remaining = quantity;
            foreach (long hold in holds)
            {
                remaining -= Math.Min(remaining, hold / mass);
                if (remaining == 0) return true;
            }
            return false;
        }
        var objects = loot.Sources.Select(s => new LootObjectSnapshot(s.ObjectId, s.Kind,
            s.Consumables.Where(c => !c.Destroyed).Select(c =>
            {
                string? reason = !open ? BattleLootReasons.LootClosed : c.Remaining == 0 ? BattleLootReasons.AlreadyAttempted :
                    !CanFit(c.ItemTypeId, 1) ? BattleLootReasons.CargoFull : null;
                return new LootConsumableSnapshot(c.ItemTypeId, c.Remaining, reason is null, reason, LootItemDefinition(c.ItemTypeId)?.UnitMassKg ?? 0) { OriginalQuantity = c.OriginalQuantity };
            }).ToImmutableArray(),
            s.Scrap is { } scrap ? ProjectScrap(scrap, open, CanFit) : null,
            s.Modules.Where(m => !m.Destroyed).Select(m => ProjectLootModule(m, open, CanFit)).ToImmutableArray(), ProjectLootPilot(loot, s, ship, freeCabins), s.X, s.Y, s.Direction)).ToImmutableArray();
        return new(loot.BattleId, loot.Phase, objects, open && objects.Any(s =>
            s.Consumables.Any(c => c.Remaining > 0) || IsUnclaimedAttempt(s.Scrap?.State) ||
            s.Modules.Any(m => IsUnclaimedAttempt(m.State)) || s.Pilot is { Alive: true, Captured: false }))
        {
            Cargo = BuildLootCargo(),
            FreeCargoKg = freeMass,
            FreePrisonerCabins = ship is null ? null : freeCabins,
            RequiresPrisonerBeforeExit = open && RequiresOpeningPrisoner(_demoCampaign, loot.BattleId),
            Operations = ProjectLootOperations()
        };
    }

    private static bool IsUnclaimedAttempt(string? state) =>
        state is LootAttemptStates.NotAttempted or LootAttemptStates.ExtractedWaiting;

    private ScrapLootSnapshot ProjectScrap(LootScrapData scrap, bool open, Func<string, long, bool> canFit)
    {
        string? reason = !open ? BattleLootReasons.LootClosed : scrap.State != LootAttemptStates.NotAttempted ? BattleLootReasons.AlreadyAttempted :
            !canFit(scrap.ItemTypeId, scrap.Quantity) ? BattleLootReasons.CargoFull : null;
        var item = LootItemDefinition(scrap.ItemTypeId);
        long mass = item?.UnitMassKg ?? 0;
        long? value = item?.BasePriceCredits;
        return new(scrap.ItemTypeId, scrap.Quantity, scrap.ChanceBasisPoints, scrap.State, reason is null, reason,
            mass > 0 && scrap.Quantity <= long.MaxValue / mass ? scrap.Quantity * mass : 0)
        {
            EstimatedValueTokens = value is > 0 && scrap.Quantity <= long.MaxValue / value ? scrap.Quantity * value : null,
            CanClaimExtracted = open && scrap.State == LootAttemptStates.ExtractedWaiting && canFit(scrap.ItemTypeId, scrap.Quantity)
        };
    }

    // Closed audit identities may outlive their content; quantities and outcomes remain visible.
    private Content.ItemTypeDefinition? LootItemDefinition(string id) => _registry.ItemTypes.Contains(id)
        ? _registry.ItemTypes.GetDefinition(_registry.ItemTypes.GetIndex(id)) : null;
}
