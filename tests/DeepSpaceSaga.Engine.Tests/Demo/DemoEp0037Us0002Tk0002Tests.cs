using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0037Us0002Tk0002Tests
{
    private static SimulationEngine Docked()
    {
        var engine = Ep0035Us5Tk2Tests.Docked();
        var save = engine.CaptureSaveState();
        engine.LoadScenario(save with
        {
            GameState = save.GameState with
            {
                DemoCampaign = save.GameState.DemoCampaign! with { Opening = null },
                DialogueState = null
            }
        }, true);
        return engine;
    }

    internal static AuthoritativeSnapshot Depart(SimulationEngine engine)
    {
        var route = engine.CaptureSnapshot().DemoCampaign!.VoyageReadiness!.Routes.First(r => r.CanDepart);
        engine.ReceiveCommand(new("depart-profit", 1, "SPC-0001", "MOD-PLAYER-BRIDGE-01",
            NavigationComputerCommandTypes.Undock, route.StationId));
        var snapshot = engine.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0);
        Assert.Equal(CommandResultStatus.Executed, snapshot.CommandResults.Single(r => r.CommandId == "depart-profit").Status);
        return snapshot;
    }

    [Fact]
    public void HappyPath_MatchesStory()
    {
        using var engine = Docked();
        var before = engine.CaptureSnapshot();
        var forecast = before.DemoCampaign!.VoyageReadiness!;
        Assert.True(forecast.FuelAboardKg > 0 && forecast.WingSize > 0 && forecast.FreeCabins > 0);
        var preview = forecast.Routes.First(r => r.CanDepart);
        Assert.True(preview.FuelRequiredKg is > 0 && preview.FuelCostCredits is >= 0);
        Assert.True(engine.ExecuteDemoCampaign(new SelectVoyageEstimateCommand("choose", before.DemoCampaign.Revision, preview.StationId)).Applied);
        var flying = Depart(engine);
        var actual = Assert.Single(flying.VoyageFinances);
        Assert.Equal(preview.FuelRequiredKg, flying.Voyage!.ReservedFuelKg);
        Assert.False(actual.Profit!.Estimated);
        Assert.Equal(0, actual.Profit.CashDelta);
        engine.RecordVoyageAmount("transport:receipt", SimulationEngine.VoyageAmountKind.PassengerPayout, 123);
        engine.RecordVoyageAmount("transport:receipt", SimulationEngine.VoyageAmountKind.PassengerPayout, 123);
        var report = Assert.Single(engine.CaptureSnapshot().VoyageFinances);
        Assert.Equal(123, report.NetProfitCredits);
        Assert.Single(report.Profit!.Postings, p => p.Id == "transport:receipt" && p.Credits == 123);
    }

    [Fact]
    public void InvalidOrDuplicate_NoPartialMutation()
    {
        using var engine = Docked();
        var snap = engine.CaptureSnapshot();
        var state = snap.DemoCampaign!;
        var invalid = engine.ExecuteDemoCampaign(new SelectVoyageEstimateCommand("unknown", state.Revision, "missing"));
        Assert.Equal(VoyageProfitReasons.RouteUnavailable, invalid.Reason);
        var route = state.VoyageReadiness!.Routes.Last();
        var choose = new SelectVoyageEstimateCommand("pick", state.Revision, route.StationId);
        Assert.True(engine.ExecuteDemoCampaign(choose).Applied);
        Assert.True(engine.ExecuteDemoCampaign(choose).Applied);
        Assert.Equal(state.Revision + 1, engine.CaptureSnapshot().DemoCampaign!.Revision);
        Assert.Equal(snap.PlayerCredits, engine.PlayerCredits);
    }

    [Fact]
    public void SaveLoad_PreservesOutcome()
    {
        using var engine = Docked();
        Depart(engine);
        var save = engine.CaptureSaveState();
        var before = JsonSerializer.Serialize(engine.CaptureSnapshot().VoyageFinances);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        Assert.Equal(before, JsonSerializer.Serialize(engine.CaptureSnapshot().VoyageFinances));
        var ledger = Assert.Single(save.GameState.VoyageLedgers!);
        var window = ledger.ProfitWindow!;
        var corrupt = ledger with { ProfitWindow = window with { Opening = window.Opening with { ServiceCount = int.MaxValue } } };
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(save with { GameState = save.GameState with { VoyageLedgers = [corrupt] } }, true));
        Assert.Equal(before, JsonSerializer.Serialize(engine.CaptureSnapshot().VoyageFinances));
    }
}
