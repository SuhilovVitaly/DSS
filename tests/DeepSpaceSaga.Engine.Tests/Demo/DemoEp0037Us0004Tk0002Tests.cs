using System.Text.Json;
using DeepSpaceSaga.Contracts;
using Xunit.Abstractions;
using static DeepSpaceSaga.Engine.Tests.Demo.DemoEp0037Us0004Tk0001Tests;
using Flight = DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.Flight;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0037Us0004Tk0002Tests(ITestOutputHelper output)
{
    [Fact]
    public void RecoveryBudget_RemainsPositive()
    {
        using var engine = Docked(lostWing: true);
        var flight = new Flight(engine);
        var fare = Passenger(flight, Mine)!;
        var state = flight.Snapshot.DemoCampaign!.Company!;
        long expenses = state.Replacement!.Offers.First(o => !o.Equipment && o.Stock > 0).Total +
            state.Recruitment!.Offers.First().Fee;
        Assert.InRange(expenses, 1, flight.Snapshot.PlayerCredits + fare.Payout - 200);
        // Money is reserved for two port fees as well as replacing the drone and pilot.
        Assert.True(flight.Snapshot.PlayerCredits + fare.Payout > expenses + 200);
    }

    [Fact]
    public void UpgradeTarget_WithinTwoToThreeBaselineVoyages()
    {
        using var engine = Docked();
        var flight = new Flight(engine);
        var originOffer = flight.Snapshot.DemoCampaign!.Company!.Replacement!.Offers.Single(o => o.Id == "equipment.spear");
        Assert.True(originOffer.Total > flight.Snapshot.PlayerCredits);
        Board(flight, Passenger(flight, Mine)!);
        flight.Trade(TradeCommandTypes.Buy, Alloy, 24);
        flight.Undock(Mine);
        flight.Arrive(Mine);
        flight.Trade(TradeCommandTypes.Sell, Alloy, 24);
        var outbound = flight.Capture();
        Assert.True(outbound.VoyageFinances.Last().NetProfitCredits > 0);
        Assert.DoesNotContain(outbound.DemoCampaign!.Company!.Replacement!.Offers, o => o.Id == originOffer.Id);
        flight.Trade(TradeCommandTypes.Buy, "item.magnesium-ore", 24);
        var routes = flight.Capture().DemoCampaign!.ThreatRoutes!;
        var detour = routes.Options.Single(o => o.IsDetour && o.DestinationStationId == Start && o.UnavailableReason is null);
        var selected = flight.Campaign((id, rev) => new SelectDemoRouteCommand(id, rev, detour.RouteId, routes.Revision));
        Assert.True(selected.Applied, selected.Reason);
        flight.Undock(Start);
        flight.WaitUntil(() => engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300)
            .GameState.VoyageState!.ThreatRoute!.NavigationStarted, "detour maneuver");
        var departure = flight.Snapshot.Objects.Single(o => o.ObjectId == Ship);
        flight.WaitUntil(() =>
        {
            var current = flight.Snapshot.Objects.Single(o => o.ObjectId == Ship);
            return Math.Abs(current.X - departure.X) + Math.Abs(current.Y - departure.Y) >= 10;
        }, "carrier moves along the selected detour");
        // The captain cuts back to the station instead of paying weeks of upkeep on a long detour.
        flight.Cruise();
        Assert.True(engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300)
            .GameState.VoyageState!.ThreatRoute!.Suspended);
        flight.Dock(Start);
        flight.Confirm();
        flight.Trade(TradeCommandTypes.Sell, "item.magnesium-ore", 24);
        var returned = flight.Capture();
        output.WriteLine($"Arrival at {returned.GameTimeMs} ms, cash {returned.PlayerCredits}, debt {returned.VoyageFinances.Last().Profit!.Debt}.");
        Assert.Equal(2, returned.VoyageFinances.Length);
        var offer = returned.DemoCampaign!.Company!.Replacement!.Offers.Single(o => o.Id == originOffer.Id);
        string drone = offer.Comparisons.First(c => c.After is not null).DroneId;
        var equip = flight.Campaign((id, rev) => new EquipDroneCommand(id, rev, drone, offer.Id));
        Assert.True(equip.Applied, $"{equip.Reason}: available {returned.PlayerCredits}, wanted {offer.Total}, time {returned.GameTimeMs}");
        var done = flight.Capture();
        Assert.True(done.PlayerCredits >= 100, $"cash after upgrade: {done.PlayerCredits}");
        Assert.Equal(offer.CatalogId, done.CarrierOperations!.OwnedDrones.Single(d => d.Id == drone).WeaponId);
        var save = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        var encoded = DeepSpaceSaga.Engine.Scenario.ScenarioLoader.Serialize(save);
        engine.LoadScenario(DeepSpaceSaga.Engine.Scenario.ScenarioLoader.LoadFromJson(encoded, true, true), true);
        Assert.Equal(done.PlayerCredits, engine.PlayerCredits);
        if (Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") is { Length: > 0 } root)
            File.WriteAllText(Path.Combine(root, "economy-continuation.json"), encoded);
        output.WriteLine(JsonSerializer.Serialize(new
        {
            outbound.PlayerCredits,
            returnCash = returned.PlayerCredits,
            closingCash = done.PlayerCredits,
            offer.Total,
            detour.RouteId,
            done.GameTimeMs,
            first = outbound.VoyageFinances.Last().NetProfitCredits,
            second = returned.VoyageFinances.Last().NetProfitCredits
        }));
    }

    [Fact]
    public void NoRepeatClaim_InfiniteIncome()
    {
        using var engine = Docked();
        var flight = new Flight(engine);
        var fare = Passenger(flight, Mine)!;
        var accept = new AcceptJobOfferCommand("one-fare", flight.Capture().DemoCampaign!.Revision, fare.Id);
        Assert.True(engine.ExecuteDemoCampaign(accept).Applied);
        flight.Undock(Mine);
        flight.Arrive(Mine);
        var paid = flight.Capture();
        Assert.True(engine.ExecuteDemoCampaign(accept).Applied);
        var again = flight.Capture();
        Assert.Equal(paid.PlayerCredits, again.PlayerCredits);
        Assert.Equal(fare.Payout, again.VoyageFinances.Last().PassengerPayoutCredits);
        Assert.Single(again.VoyageFinances.Last().Profit!.Postings, p => p.Kind == "contract");
    }
}
