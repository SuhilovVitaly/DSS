using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using Xunit.Abstractions;
using Flight = DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.Flight;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0037Us0004Tk0001Tests(ITestOutputHelper output)
{
    internal const string Ship = "SPC-0001", Start = "SPC-0002", Mine = "SPC-0005", Alloy = "item.steel";

    internal static SimulationEngine Docked(bool lostWing = false, bool broke = false)
    {
        var engine = Ep0035Us5Tk2Tests.Docked();
        var save = engine.CaptureSaveState();
        var state = save.GameState;
        var ship = state.SpaceObjects.Single(o => o.ObjectId == Ship);
        if (lostWing)
        {
            var all = ship.CarrierState!.OwnedDrones!;
            string lost = all.First().CrewId;
            ship = ship with
            {
                Crew = ship.Crew!.Where(c => c.CrewId != lost).ToArray(),
                CarrierState = ship.CarrierState with
                {
                    OwnedDrones = all.Select(d => d with
                    { Destroyed = true, CurrentHull = 0, CrewId = "" }).ToArray()
                }
            };
        }
        if (broke) ship = ship with
        {
            Modules = ship.Modules!.Select(m => m.FuelAmountKg.HasValue
            ? m with { FuelAmountKg = 0, FuelCostBasisCredits = 0 } : m).ToArray()
        };
        engine.LoadScenario(save with
        {
            GameState = state with
            {
                DemoCampaign = state.DemoCampaign! with { Opening = null, StationJobs = null },
                DialogueState = null,
                PlayerTokens = broke ? 0 : state.PlayerTokens,
                SpaceObjects = state.SpaceObjects.Select(o => o.ObjectId == Ship ? ship : o).ToArray()
            }
        }, true);
        return engine;
    }

    internal static JobOffer? Passenger(Flight flight, string destination)
    {
        var jobs = flight.Snapshot.DemoCampaign!.Transport!.StationJobs!;
        return jobs.Offers.Where(o => o.DestinationStationId == destination && StationJobTypes.CarriesPassengers(o.Type) &&
            StationJobReasons.AcceptBlocker(jobs, o.Id) is null).OrderByDescending(o => o.Payout).FirstOrDefault();
    }

    internal static void Board(Flight flight, JobOffer offer)
    {
        var accepted = flight.Campaign((id, revision) => new AcceptJobOfferCommand(id, revision, offer.Id));
        Assert.True(accepted.Applied, accepted.Reason);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void PeacefulRoutes_NetAfterAllCosts(bool goods, bool passengers)
    {
        using var engine = Docked();
        var flight = new Flight(engine);
        long initial = flight.Snapshot.PlayerCredits;
        string destination = Mine;
        if (passengers)
        {
            var offer = Passenger(flight, Mine);
            Assert.NotNull(offer);
            Board(flight, offer!);
        }
        if (goods) flight.Trade(TradeCommandTypes.Buy, Alloy, 24);
        flight.Undock(destination);
        flight.Arrive(destination);
        if (goods) flight.Trade(TradeCommandTypes.Sell, Alloy, 24);
        var final = flight.Capture();
        var report = Assert.Single(final.VoyageFinances);
        output.WriteLine(JsonSerializer.Serialize(new
        {
            goods,
            passengers,
            initial,
            final.PlayerCredits,
            final.GameTimeMs,
            report.GrossSalesCredits,
            report.CostOfGoodsSoldCredits,
            report.RouteFuelCostCredits,
            report.PortFeesAssessedCredits,
            report.PassengerPayoutCredits,
            report.PassengerPenaltyCredits,
            report.NetProfitCredits,
            report.Profit
        }));
        Assert.True(report.NetProfitCredits > 0, $"net {report.NetProfitCredits}, fuel {report.RouteFuelCostCredits}, fee {report.PortFeesAssessedCredits}");
        Assert.Equal(0, report.Profit!.Debt);
        Assert.Equal(0, report.PassengerPenaltyCredits);
        Assert.Equal(goods, report.GrossSalesCredits > 0);
        Assert.Equal(passengers, report.PassengerPayoutCredits > 0);
        Assert.Empty(engine.CaptureSaveState().GameState.DemoCampaign!.BountyPayments);
    }

    [Fact]
    public void LostWing_CanRecoverWithoutBattle()
    {
        using var engine = Docked(lostWing: true);
        var flight = new Flight(engine);
        Assert.Equal(0, flight.Snapshot.DemoCampaign!.VoyageReadiness!.ReadyDrones);
        var offer = Passenger(flight, Mine);
        Assert.NotNull(offer);
        Board(flight, offer!);
        flight.Undock(Mine);
        flight.Arrive(Mine);
        Assert.True(flight.Snapshot.VoyageFinances.Last().PassengerPayoutCredits > 0);
        flight.Trade(TradeCommandTypes.Buy, "item.food-rations", 1);
        var quote = engine.GetTradeQuote(new("recovery-fuel", Ship, "MOD-PLAYER-ENGINE-01", TradeCommandTypes.Refuel, "item.fuel", 1));
        Assert.Null(quote.DisabledReason);
        engine.ReceiveCommand(new("refuel-recovery", 91, Ship, quote.ModuleId, TradeCommandTypes.Refuel,
            ItemTypeId: "item.fuel", Quantity: 1, QuoteId: quote.QuoteId, MarketRevision: quote.MarketRevision));
        Assert.Equal(CommandResultStatus.Executed, flight.Capture().CommandResults.Single(r => r.CommandId == "refuel-recovery").Status);
        flight.Undock(Start);
        flight.Arrive(Start);
        var company = flight.Snapshot.DemoCampaign!.Company!;
        var replacement = company.Replacement!.Offers.First(o => !o.Equipment && o.Stock > 0 && !o.CompatibleSlots.IsEmpty);
        var slot = replacement.CompatibleSlots[0];
        var bought = flight.Campaign((id, revision) => new PurchaseDroneCommand(id, revision, replacement.Id, slot.HangarModuleId, slot.SlotIndex));
        Assert.True(bought.Applied, bought.Reason);
        string drone = bought.Replacement!.LastDroneId!;
        var hire = flight.Capture().DemoCampaign!.Company!.Recruitment!.Offers.First();
        Assert.True(flight.Campaign((id, revision) => new HirePilotCommand(id, revision, hire.Id)).Applied);
        Assert.True(flight.Campaign((id, revision) => new AssignPilotCommand(id, revision, hire.CrewId, drone)).Applied);
        var beforeAmmo = flight.Capture();
        flight.Trade(TradeCommandTypes.Buy, "item.drone-torpedo.t1", 1);
        var afterAmmo = flight.Capture();
        long paid = beforeAmmo.PlayerCredits - afterAmmo.PlayerCredits;
        Assert.True(paid > 0);
        Assert.Equal(beforeAmmo.VoyageFinances.Last().NetProfitCredits - paid, afterAmmo.VoyageFinances.Last().NetProfitCredits);
        var rearm = engine.RearmDrone(new("recovery-rearm", Ship, drone, 2, flight.Capture().CarrierOperations!.Revision));
        Assert.True(rearm.Accepted, rearm.Reason);
        var final = flight.Capture();
        Assert.True(final.DemoCampaign!.VoyageReadiness!.ReadyDrones > 0);
        Assert.Equal(afterAmmo.VoyageFinances.Last().NetProfitCredits, final.VoyageFinances.Last().NetProfitCredits);
        Assert.Equal(4, final.DemoCampaign.VoyageReadiness.WingSize);
        Assert.Equal(2, final.CarrierOperations!.OwnedDrones.Single(d => d.Id == drone).AmmoCurrent);
        Assert.Contains(final.VoyageFinances.Last().Profit!.Postings, p => p.Kind == "ammo" && p.Credits > 0);
        var saved = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(saved), true, true), true);
        Assert.True(final.PlayerCredits >= 0);
        Assert.Empty(engine.CaptureSaveState().GameState.DemoCampaign!.BountyPayments);
        output.WriteLine(JsonSerializer.Serialize(new
        {
            final.PlayerCredits,
            final.GameTimeMs,
            drone,
            hire.Fee,
            replacement.Total,
            report = final.VoyageFinances.Last()
        }));
    }

    [Fact]
    public void AmmoExpenseSurvivesSaveAndIsNotDeductedAgainAtResale()
    {
        const string ammo = "item.drone-torpedo.t1";
        using var engine = Docked();
        var flight = new Flight(engine);
        flight.Undock(Mine);
        flight.Arrive(Mine);
        flight.Undock(Start);
        flight.Arrive(Start);
        var before = flight.Capture();
        flight.Trade(TradeCommandTypes.Buy, ammo, 2);
        var bought = flight.Capture();
        long paid = before.PlayerCredits - bought.PlayerCredits;
        Assert.Equal(paid, Assert.Single(bought.VoyageFinances.Last().Profit!.Postings, p => p.Kind == "ammo").Credits);
        var save = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        var stock = save.GameState.SpaceObjects.Single(o => o.ObjectId == Ship).Modules!
            .SelectMany(m => m.Cargo ?? []).Single(c => c.ItemTypeId == ammo && c.ExpensedAmmoCredits > 0);
        Assert.Equal(paid, stock.ExpensedAmmoCredits);
        flight.Trade(TradeCommandTypes.Sell, ammo, 1);
        var sold = flight.Capture();
        long sale = sold.PlayerCredits - bought.PlayerCredits;
        long? actualCost = SimulationEngine.AllocateFuelCostBasis(stock.Quantity, stock.CostBasisCredits!.Value, 1);
        long credited = SimulationEngine.AllocateFuelCostBasis(stock.Quantity, paid, 1);
        Assert.Equal(bought.VoyageFinances.Last().NetProfitCredits + sale - actualCost + credited, sold.VoyageFinances.Last().NetProfitCredits);
        Assert.Single(sold.VoyageFinances.Last().Profit!.Postings, p => p.Kind == "ammo");
    }

    [Fact]
    public void SalvageCollectedInFlightIsRecognizedOnceWhenSold()
    {
        const string ammo = "item.drone-torpedo.t1";
        using var engine = Docked();
        var initial = engine.CaptureSaveState();
        var ship = initial.GameState.SpaceObjects.Single(o => o.ObjectId == Ship);
        var empty = ship with { Modules = ship.Modules!.Select(m => m.Cargo is null ? m :
            m with { Cargo = m.Cargo.Where(c => c.ItemTypeId != ammo).ToArray() }).ToArray() };
        engine.LoadScenario(initial with { GameState = initial.GameState with { SpaceObjects = initial.GameState.SpaceObjects
            .Select(o => o.ObjectId == Ship ? empty : o).ToArray() } }, true);
        var flight = new Flight(engine);
        flight.Undock(Mine);
        flight.Arrive(Mine);
        flight.Undock(Start);
        Assert.DoesNotContain(flight.Capture().VoyageFinances.Last().UnsoldCargo, c => c.ItemTypeId == ammo);
        engine.LoadScenario(Ep0035Us3Tk2Tests.CapturedScenario(engine), true);
        var encounter = engine.CaptureSnapshot().DemoCampaign!;
        if (encounter.PendingSensorReport is { } report)
            Assert.True(engine.ExecuteDemoCampaign(new DismissSensorContactReportRequest("ack-contact", encounter.Revision, report.BatchId)).Applied);
        encounter = engine.CaptureSnapshot().DemoCampaign!;
        var start = engine.ExecuteDemoCampaign(new BeginEncounterBattleCommand("salvage-sortie", encounter.Revision, encounter.WorldEncounter!.Binding.EncounterId));
        Assert.True(start.Applied, start.Reason);
        var battle = engine.TacticalBattleSessionForTests!;
        var enemies = battle.Battle.Drones.Where(d => d.Side != battle.PlayerSide).ToArray();
        foreach (var drone in enemies.Skip(1)) drone.Status = DeepSpaceSaga.Engine.TacticalBattle.TacticalDroneStatus.Disabled;
        Assert.True(engine.DebugDestroyTacticalUnit(new("salvage-victory", battle.Id, battle.Revision, enemies[0].Id)).Accepted);
        var world = engine.CaptureSnapshot().DemoCampaign!;
        var loot = world.Rewards!.Loot!;
        var source = loot.Objects.First(s => s.Consumables.Any(c => c.ItemTypeId == ammo && c.Remaining > 0));
        var collect = new CollectLootConsumablesCommand("salvage-ammo", world.Revision, loot.BattleId, source.ObjectId, ammo, 1);
        var result = engine.ExecuteDemoCampaign(collect);
        Assert.True(result.Applied, result.Reason);
        var saved = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(saved), true, true), true);
        Assert.True(engine.ExecuteDemoCampaign(collect).Applied);
        var carried = Assert.Single(flight.Capture().VoyageFinances.Last().UnsoldCargo, c => c.ItemTypeId == ammo);
        Assert.Equal(1, carried.Quantity);
        Assert.Equal(0, carried.CostBasisCredits);
        Assert.True(flight.Campaign((id, rev) => new FinishBattleLootCommand(id, rev, loot.BattleId, true)).Applied);
        flight.Arrive(Start);
        var before = flight.Capture();
        flight.Trade(TradeCommandTypes.Sell, ammo, 1);
        var after = flight.Capture();
        Assert.True(after.PlayerCredits > before.PlayerCredits);
        Assert.Equal(before.VoyageFinances.Last().NetProfitCredits + after.PlayerCredits - before.PlayerCredits,
            after.VoyageFinances.Last().NetProfitCredits);
        Assert.DoesNotContain(after.VoyageFinances.Last().UnsoldCargo, c => c.ItemTypeId == ammo);
    }

    [Fact]
    public void SellingZeroCostAmmoFromOneHoldPreservesOtherHoldsActualBasis()
    {
        const string ammo = "item.drone-torpedo.t1";
        using var engine = Docked();
        var save = engine.CaptureSaveState();
        var ship = save.GameState.SpaceObjects.Single(o => o.ObjectId == Ship);
        var hold = ship.Modules!.Single(m => m.ModuleId == "MOD-PLAYER-CARGO-01");
        var free = hold with { Cargo = hold.Cargo!.Select(c => c.ItemTypeId == ammo
            ? c with { Quantity = 1, CostBasisCredits = 0, AcquisitionSources = ["salvaged"] } : c).ToArray() };
        var paid = hold with { ModuleId = "MOD-PLAYER-CARGO-02", OccupiedCells = [new(3, 2)],
            Cargo = [new CargoStackData(ammo, 1, 100, ["purchased"])] };
        var changed = ship with { Modules = ship.Modules!.Select(m => m == hold ? free : m).Append(paid).ToArray() };
        engine.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects
            .Select(o => o.ObjectId == Ship ? changed : o).ToArray() } }, true);
        var flight = new Flight(engine);
        flight.Undock(Mine);
        flight.Arrive(Mine);
        flight.Undock(Start);
        flight.Arrive(Start);
        flight.Trade(TradeCommandTypes.Sell, ammo, 1);
        var remaining = flight.Capture().VoyageFinances.Last().UnsoldCargo.Single(c => c.ItemTypeId == ammo);
        Assert.Equal(1, remaining.Quantity);
        Assert.Equal(100, remaining.CostBasisCredits);
    }

    [Fact]
    public void OfflineHangarIsExcludedFromPreflightReadiness()
    {
        using var engine = Docked();
        var save = engine.CaptureSaveState();
        var ship = save.GameState.SpaceObjects.Single(o => o.ObjectId == Ship);
        var hangars = ship.CarrierState!.OwnedDrones!.Select(d => d.HangarModuleId).ToHashSet();
        Assert.True(engine.CaptureSnapshot().DemoCampaign!.VoyageReadiness!.ReadyDrones > 0);
        var changed = ship with { Modules = ship.Modules!.Select(m => hangars.Contains(m.ModuleId)
            ? m with { PowerState = "Off" } : m).ToArray() };
        engine.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects
            .Select(o => o.ObjectId == Ship ? changed : o).ToArray() } }, true);
        Assert.Equal(0, engine.CaptureSnapshot().DemoCampaign!.VoyageReadiness!.ReadyDrones);
    }

    [Fact]
    public void LowCash_ExplainsAvailableRecoveryOrTerminalState()
    {
        using var engine = Docked(broke: true);
        var save = engine.CaptureSaveState();
        var port = save.GameState.SpaceObjects.Single(o => o.ObjectId == Start);
        var empty = port with { Inventory = port.Inventory!.Select(i => i.ItemTypeId == "item.fuel" ? i with { Quantity = 0 } : i).ToArray() };
        engine.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects
            .Select(o => o.ObjectId == Start ? empty : o).ToArray() } }, true);
        var flight = new Flight(engine);
        var ready = flight.Snapshot.DemoCampaign!.VoyageReadiness!;
        Assert.All(ready.Routes, route => Assert.False(route.CanDepart));
        Assert.Contains(ready.Routes, route => route.BlockReason == CommandReasonCodes.InsufficientVoyageFuel);
        Assert.NotNull(Passenger(flight, Mine));
        var cargo = flight.Snapshot.InstalledModules.Single(m => m.ModuleId == "MOD-PLAYER-CARGO-01");
        var sale = cargo.Cargo.Select(c => engine.GetTradeQuote(new("sell-" + c.ItemTypeId, Ship, cargo.ModuleId,
            TradeCommandTypes.Sell, c.ItemTypeId, 1))).First(q => q.ExecutableQuantity == 1);
        flight.Trade(TradeCommandTypes.Sell, sale.ItemTypeId, 1);
        Assert.True(flight.Snapshot.PlayerCredits > 0);
        var refuel = engine.GetTradeQuote(new("dry-port", Ship, "MOD-PLAYER-ENGINE-01", TradeCommandTypes.Refuel, "item.fuel", 1));
        Assert.Equal(0, refuel.ExecutableQuantity);
        Assert.Equal(CommandReasonCodes.InsufficientStationStock, refuel.DisabledReason);
        Assert.True(flight.Capture().DemoCampaign!.VoyageReadiness!.StrandedAtDryPort);
        Assert.All(flight.Capture().DemoCampaign!.VoyageReadiness!.Routes, route => Assert.False(route.CanDepart));
    }
}
