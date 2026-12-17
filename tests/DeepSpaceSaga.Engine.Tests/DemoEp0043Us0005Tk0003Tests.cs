using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;

namespace DeepSpaceSaga.Engine.Tests;

public class DemoEp0043Us0005Tk0003Tests
{
    internal static SimulationEngine Reveal()
    {
        var engine = DemoEp0043Us0004Tk0002Tests.Interrogation();
        for (int i = 0; i < 3; i++) DialogueTests.Choose(engine, "continue");
        var revealed = DialogueTests.Choose(engine, "reveal-outpost");
        Assert.Equal("dialogue.demo-opening-refuel", revealed.ActiveDialogue?.DialogueDefinitionId);
        return engine;
    }

    [Fact]
    public void FuelToStationFitsButFuelToOutpostDoesNot()
    {
        using var engine = Reveal();
        var snapshot = engine.CaptureSnapshot();
        var goal = snapshot.DemoCampaign!.Story!.OpeningInvestigation!;
        var ship = snapshot.Objects.Single(o => o.ObjectId == snapshot.PlayerShipObjectId);
        var station = snapshot.Objects.Single(o => o.ObjectId == goal.RecommendedStationId);
        var runtime = engine.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == ship.ObjectId);
        long fuel = runtime.Modules.Sum(m => m.FuelAmountKg);
        long Required(double x, double y) => SimulationEngine.CalculateVoyageFuel(
            SimulationEngine.CaptureFuelDistance(Math.Sqrt(Math.Pow(ship.X - x, 2) + Math.Pow(ship.Y - y, 2)) / 10), 1000, 200);
        Assert.InRange(Required(station.X, station.Y), 0, fuel);
        Assert.True(Required(goal.OutpostX, goal.OutpostY) > fuel);
        Assert.Equal(goal.RecommendedStationName, snapshot.ActiveDialogue!.Parameters["stationName"]);
    }

    [Fact]
    public void ManualApproachDockAndRefuelUsesTheRecommendedStation()
    {
        using var engine = Reveal();
        var guidance = DialogueTests.Choose(engine, "continue");
        string station = guidance.DemoCampaign!.Story!.OpeningInvestigation!.RecommendedStationId;
        Assert.Null(guidance.Objects.Single(o => o.ObjectId == guidance.PlayerShipObjectId).ApproachRoute);
        string ship = guidance.PlayerShipObjectId!;
        const string drive = "MOD-PLAYER-ENGINE-01";
        long time = 0;
        AuthoritativeSnapshot At() => engine.CaptureSnapshotForTests(time * 300, SimulationSpeed.Speed0, time);
        void Send(string command, string module)
        {
            engine.ReceiveCommand(new("flight-" + command, 1, ship, module, command, TargetObjectId: station));
            At();
        }
        engine.ReceiveCommand(TestFlightRoute.To(At(), station));
        bool arrived = false;
        for (; time <= 3_000_000; time += 1000)
        {
            var state = At();
            var from = state.Objects.Single(o => o.ObjectId == ship);
            var to = state.Objects.Single(o => o.ObjectId == station);
            if (Math.Sqrt(Math.Pow(from.X - to.X, 2) + Math.Pow(from.Y - to.Y, 2)) < 100)
            { arrived = true; break; }
            if (state.Flight?.Status == FlightStatus.Completed) engine.ReceiveCommand(TestFlightRoute.To(state, station, $"leg-{time}"));
        }
        Assert.True(arrived, "The manually selected approach must reach docking range.");
        foreach (string command in new[] { ShipEngineCommandTypes.SpeedSynchronization, ShipEngineCommandTypes.DirectionSynchronization })
        {
            Send(command, drive);
            var cycle = engine.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == ship).Modules.Single(m => m.ModuleId == drive).ActiveCycle;
            time += Math.Max(1, cycle?.DurationMs ?? 1);
            At();
        }
        Send(NavigationComputerCommandTypes.Dock, "MOD-PLAYER-BRIDGE-01");
        foreach (string choice in new[] { "truthful_id", "accept_fee", "continue" })
        {
            var node = At().ActiveDialogue!;
            engine.ReceiveDialogueCommand(new("dock-" + choice, DialogueAction.Choose, node.InstanceId, node.Revision, choice));
            At();
        }
        Assert.True(At().Objects.Single(o => o.ObjectId == ship).IsDocked);
        var quote = engine.GetTradeQuote(new("opening-refuel", ship, drive, TradeCommandTypes.Refuel, "item.fuel", 1));
        Assert.Null(quote.DisabledReason);
        Assert.True(quote.TotalCredits > 0);
        var before = engine.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == ship).Modules.Single(m => m.ModuleId == drive).FuelAmountKg;
        engine.ReceiveCommand(new("buy-opening-fuel", 2, ship, drive, TradeCommandTypes.Refuel,
            ItemTypeId: "item.fuel", Quantity: 1, QuoteId: quote.QuoteId, MarketRevision: quote.MarketRevision));
        At();
        Assert.Equal(before + 1, engine.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == ship).Modules.Single(m => m.ModuleId == drive).FuelAmountKg);
    }

    [Fact]
    public void NearestEligibleStationUsesStableTieBreak()
    {
        Assert.Equal(new[] { "B", "A", "C" }, SimulationEngine.OrderOpeningStations([("C", 20), ("B", 10), ("A", 20)]).Select(s => s.Id));
    }

    [Fact]
    public void InvalidOpeningSavesAreRejectedBeforeReplacingWorld()
    {
        using var engine = Reveal();
        var save = engine.CaptureSaveState();
        var campaign = save.GameState.DemoCampaign!;
        var story = campaign.Story!;
        var target = story.OpeningInvestigation!;
        void Reject(DemoCampaignData changed)
        {
            Assert.Throws<ScenarioException>(() => engine.LoadScenario(save with { GameState = save.GameState with { DemoCampaign = changed } }, true));
            Assert.Equal(target, engine.CaptureSnapshot().DemoCampaign!.Story!.OpeningInvestigation);
        }
        Reject(campaign with { Opening = null });
        Reject(campaign with { Story = null });
        Reject(campaign with { OpeningPrisonerId = null });
        Reject(campaign with { Story = story with { OpeningInvestigation = target with { Stage = DemoOpeningPhase.Guidance } } });
        Reject(campaign with { Story = story with { OpeningInvestigation = target with { OutpostX = double.NaN } } });
        Reject(campaign with { Story = story with { OpeningInvestigation = target with { RecommendedStationId = save.GameState.PlayerShipObjectId } } });
    }

    [Fact]
    public void ContinueRestoresTargetAndEngineerState()
    {
        using var engine = Reveal();
        var first = engine.CaptureSnapshot();
        using var loaded = DemoEp0033Us0001Tk0003Tests.Demo();
        loaded.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()), true, true), true);
        var resumed = loaded.CaptureSnapshot();
        Assert.Equal(first.DemoCampaign!.Story, resumed.DemoCampaign!.Story);
        Assert.Equal(first.ActiveDialogue!.Parameters["stationName"], resumed.ActiveDialogue!.Parameters["stationName"]);
        Assert.Equal(DemoOpeningPhase.Guidance, DialogueTests.Choose(loaded, "continue").DemoCampaign!.Opening!.Phase);
    }
}
