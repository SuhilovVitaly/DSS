using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using Voyage = DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0033Us0005Tk0002Tests
{
    private const long Day = 86400000;

    [Fact]
    public void PassengerVoyageFeedsOccupiedCabinsAndPaysOnlyCrewAcrossSaveLoad()
    {
        const long calendarRatio = 300;
        string directory = Voyage.NewRun();
        try
        {
            using var engine = DemoEp0037Us0004Tk0001Tests.Docked();
            var flight = new Voyage.Flight(engine, Day / calendarRatio - 1);
            var before = flight.Snapshot;
            var crew = before.CarrierOperations!.Crew;
            var prior = before.DemoCampaign!.Company!.Upkeep!;
            var capacity = before.DemoCampaign.Transport!.PassengerCapacity!;
            Assert.Equal(crew.Length, prior.PeopleFed);
            var offer = DemoEp0037Us0004Tk0001Tests.Passenger(flight, DemoEp0037Us0004Tk0001Tests.Mine);
            Assert.NotNull(offer);
            DemoEp0037Us0004Tk0001Tests.Board(flight, offer);
            var aboard = flight.Capture().DemoCampaign!;
            int people = crew.Length + offer.Count;
            Assert.Equal(people, aboard.Company!.Upkeep!.PeopleFed);
            Assert.Equal(capacity.FreeCabins - offer.Count, aboard.Transport!.PassengerCapacity!.FreeCabins);
            flight.Undock(offer.DestinationStationId);
            using var restored = Voyage.RoundTrip(engine, directory, flight.GameTime, "passenger aboard");
            var resumed = flight.Continue(restored);
            Assert.Equal(aboard.Company.Upkeep, resumed.Snapshot.DemoCampaign!.Company!.Upkeep);
            long wages = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / calendarRatio)
                .GameState.DemoCampaign!.Employment.Where(e => crew.Any(c => c.Id == e.CrewId)).Sum(e => e.DailyWage);
            Assert.True(wages > 0);
            resumed.WaitUntil(() => resumed.GameTime >= Day, "first payroll and meal", motionStepMs: 1);
            var meal = resumed.Snapshot;
            var upkeep = meal.DemoCampaign!.Company!.Upkeep!;
            Assert.Equal(prior.Accrued + wages, upkeep.Accrued);
            Assert.Equal(prior.FoodRemaining - people, upkeep.FoodRemaining);
            Assert.Equal(upkeep.FoodRemaining, meal.InstalledModules.SelectMany(m => m.Cargo)
                .Where(c => c.ItemTypeId == "item.food-rations").Sum(c => c.Quantity));
            Assert.Equal(0, upkeep.MissingRations);

            resumed.Cruise();
            resumed.Dock(offer.DestinationStationId);
            Assert.Equal(people, resumed.Snapshot.DemoCampaign!.Company!.Upkeep!.PeopleFed);
            resumed.Confirm();
            var arrived = resumed.Capture();
            Assert.Equal(crew.Length, arrived.DemoCampaign!.Company!.Upkeep!.PeopleFed);
            Assert.Equal(capacity.FreeCabins, arrived.DemoCampaign.Transport!.PassengerCapacity!.FreeCabins);
            var receipt = Assert.Single(arrived.DemoCampaign.Transport.PassengerContracts!.Contracts);
            Assert.Equal(PassengerDeliveryStates.Delivered, receipt.DeliveryState);
            Assert.Equal(offer.Payout, receipt.PaidCredits);
            Assert.Equal(offer.Payout, Assert.Single(arrived.VoyageFinances).PassengerPayoutCredits);
            using var paid = Voyage.RoundTrip(restored, directory, resumed.GameTime, "passengers delivered");
            var again = resumed.Continue(paid).Capture();
            Assert.Equal(arrived.PlayerCredits, again.PlayerCredits);
            Assert.Equal(arrived.DemoCampaign.Company.Upkeep, again.DemoCampaign!.Company!.Upkeep);
            Assert.Equal(offer.Payout, Assert.Single(again.VoyageFinances).PassengerPayoutCredits);
        }
        finally { Directory.Delete(directory, true); }
    }
    private static void Credits(SimulationEngine engine, long credits)
    {
        var save = engine.CaptureSaveState();
        engine.LoadScenario(save with { GameState = save.GameState with { PlayerTokens = credits } }, isSave: true);
    }
    [Fact]
    public void CalendarBoundaryAndLoadDoNotDoubleCharge()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        Credits(engine, 5000);
        int crew = engine.CaptureSnapshot().CarrierOperations!.Crew.Length;
        var first = engine.CaptureSaveStateForTests(Day, SimulationSpeed.Speed0, simulationTimeMs: 0);
        var ledger = first.GameState.DemoCampaign!.Company!.Upkeep!;
        Assert.Equal(crew * 20, ledger.Accrued);
        Assert.Equal(ledger.Accrued, ledger.Paid);
        Assert.Equal(0, ledger.Outstanding);
        var repeat = engine.CaptureSaveStateForTests(Day, SimulationSpeed.Speed0, simulationTimeMs: 0);
        Assert.Equal(first.GameState.PlayerTokens, repeat.GameState.PlayerTokens);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(first), true, true), isSave: true);
        Assert.Equal(ledger.Accrued, engine.CaptureSnapshot().DemoCampaign!.Company!.Upkeep!.Accrued);
        Assert.Equal(ledger.Accrued, engine.CaptureSnapshot().DemoCampaign!.Company!.Upkeep!.Accrued);
    }
    [Fact]
    public void DebtPaymentIsExplicitAtomicAndIdempotent()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        Credits(engine, 1);
        var save = engine.CaptureSaveStateForTests(Day, SimulationSpeed.Speed0, simulationTimeMs: 0);
        var ledger = save.GameState.DemoCampaign!.Company!.Upkeep!;
        Assert.True(ledger.Outstanding > 20);
        Assert.Equal(1, ledger.Paid);
        engine.LoadScenario(save with { GameState = save.GameState with { PlayerTokens = 100 } }, isSave: true);
        long revision = engine.CaptureSnapshot().DemoCampaign!.Revision;
        var command = new PayCrewDebtCommand("pay", revision, 20);
        Assert.True(engine.ExecuteDemoCampaign(command).Applied);
        Assert.Equal(80, engine.PlayerCredits);
        engine.ExecuteDemoCampaign(command);
        Assert.Equal(80, engine.PlayerCredits);
        Assert.Equal(ledger.Outstanding - 20, engine.CaptureSnapshot().DemoCampaign!.Company!.Upkeep!.Outstanding);
        Assert.False(engine.ExecuteDemoCampaign(new PayCrewDebtCommand("too-much", revision + 1, long.MaxValue)).Applied);
        Assert.Equal(80, engine.PlayerCredits);
        for (int i = 0; i < 1030; i++) engine.ExecuteDemoCampaign(new PayCrewDebtCommand("rejected-" + i, revision + 1, long.MaxValue));
        Assert.Equal(DemoCampaignReasons.AlreadyApplied, engine.ExecuteDemoCampaign(command).Reason);
        Assert.Equal(DemoCampaignReasons.IdentityConflict, engine.ExecuteDemoCampaign(command with { ExpectedRevision = revision + 1 }).Reason);
        Assert.Equal(80, engine.PlayerCredits);
    }
    [Fact]
    public void AbsentCrewStopsAccruingAndOnlyActualPeopleNeedFood()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        DemoEp0033Us0004Tk0003Tests.MakeRoom(engine);
        var before = engine.CaptureSnapshot();
        int count = before.CarrierOperations!.Crew.Length;
        Assert.Equal(count, before.DemoCampaign!.Company!.Upkeep!.PeopleFed);
        var save = engine.CaptureSaveState();
        engine.LoadScenario(save with
        {
            GameState = save.GameState with
            {
                SpaceObjects = save.GameState.SpaceObjects.Select(s => s.ObjectId == save.GameState.PlayerShipObjectId
            ? s with { Passengers = [new ShipPassengerData("passenger", "Passenger")] } : s).ToArray()
            }
        }, isSave: true);
        Assert.Equal(count + 1, engine.CaptureSnapshot().DemoCampaign!.Company!.Upkeep!.PeopleFed);
        var after = engine.CaptureSaveStateForTests(Day, SimulationSpeed.Speed0, simulationTimeMs: 0);
        Assert.Equal(count * 20, after.GameState.DemoCampaign!.Company!.Upkeep!.Accrued);
        Assert.True(after.GameState.EconomyTime!.MissingRations >= 0);
    }
}
