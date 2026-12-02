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
        flight.Trade(TradeCommandTypes.Buy, "item.drone-torpedo.t1", 1);
        var rearm = engine.RearmDrone(new("recovery-rearm", Ship, drone, 2, flight.Capture().CarrierOperations!.Revision));
        Assert.True(rearm.Accepted, rearm.Reason);
        var final = flight.Capture();
        Assert.True(final.DemoCampaign!.VoyageReadiness!.ReadyDrones > 0);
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
    public void LowCash_ExplainsAvailableRecoveryOrTerminalState()
    {
        using var engine = Docked(broke: true);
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
    }
}
