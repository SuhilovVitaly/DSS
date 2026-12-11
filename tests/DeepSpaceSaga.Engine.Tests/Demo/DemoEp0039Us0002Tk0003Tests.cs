using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using Flight = DeepSpaceSaga.Engine.Tests.Demo.DemoEp0034Us0005Tk0001Tests.Flight;

namespace DeepSpaceSaga.Engine.Tests.Demo;

public sealed class DemoEp0039Us0002Tk0003Tests
{
    internal static Flight FinishDangerous(SimulationEngine engine, Flight flight, bool detour)
    {
        var state = flight.Capture().DemoCampaign!;
        var job = Assert.IsType<DangerousStoryJobSnapshot>(state.Story!.DangerousJob);
        var first = state.Transport!.StationJobs!.Obligations.Single(o => o.ContractId == state.Story.FirstJob!.ContractId);
        Assert.True(job.Payout > first.Payout, $"{job.Payout} <= {first.Payout}");
        var routes = state.ThreatRoutes!;
        var direct = routes.Options.Single(o => o.RouteId == job.DirectRouteId);
        var safe = routes.Options.Single(o => o.RouteId == job.DetourRouteId);
        Assert.True(direct.KnownExposureWorldUnits > safe.KnownExposureWorldUnits);
        Assert.True(safe.EtaGameTimeMs > direct.EtaGameTimeMs);
        Assert.True(job.DeadlineGameTimeMs >= safe.EtaGameTimeMs + GameCalendar.DayMs);
        Assert.True(flight.Campaign((id, rev) => new AcceptStoryJobCommand(id, rev, job.OfferId!, CampaignStoryIds.DangerousJob)).Applied);
        var bound = flight.Capture().DemoCampaign!.Story!.DangerousJob!;
        Assert.Equal(job.DeadlineGameTimeMs, bound.DeadlineGameTimeMs);
        var save = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, true), true);
        flight = flight.Continue(engine);
        Assert.Equal(bound, flight.Snapshot.DemoCampaign!.Story!.DangerousJob);
        Assert.Contains(flight.Snapshot.DemoCampaign.Transport!.CargoContracts!.Contracts, c => c.ContractId == bound.ContractId);
        var option = detour ? safe : direct;
        var chosen = flight.Campaign((id, rev) => new SelectDemoRouteCommand(id, rev, option.RouteId, flight.Snapshot.DemoCampaign!.ThreatRoutes!.Revision));
        Assert.True(chosen.Applied, chosen.Reason);
        flight.Undock(job.DestinationStationId);
        flight.WaitUntil(() =>
        {
            var saved = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
            var travel = saved.GameState.VoyageState!.ThreatRoute!;
            Assert.False(travel.Suspended);
            return travel.NextWaypoint >= travel.Option.Waypoints.Length;
        }, "route waypoints", 30000);
        flight.Dock(job.DestinationStationId);
        flight.Confirm();
        var final = flight.Capture().DemoCampaign!;
        Assert.True(final.Story!.DangerousJob!.Status == StationJobStatuses.Completed, $"status {final.Story.DangerousJob.Status}, arrival {flight.GameTime}, ETA {option.EtaGameTimeMs}, deadline {bound.DeadlineGameTimeMs}");
        Assert.Equal(CampaignStoryIds.Captain, final.Story.Objective!.ObjectiveId);
        return flight;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BothQuotedRoutesDeliverSealedManifestBeforeDeadline(bool detour)
    {
        using var engine = DemoEp0039Us0001Tk0003Tests.Ready();
        var flight = DemoEp0039Us0001Tk0003Tests.FinishFirst(engine);
        FinishDangerous(engine, flight, detour);
    }

    [Fact]
    public void StoredDepartureSpeedSurvivesAnUnavailableDrive()
    {
        using var engine = DemoEp0039Us0001Tk0003Tests.Ready();
        var flight = DemoEp0039Us0001Tk0003Tests.FinishFirst(engine);
        var campaign = flight.Capture().DemoCampaign!;
        var selected = campaign.Story!.DangerousJob!.DirectRouteId!;
        Assert.True(flight.Campaign((id, rev) => new SelectDemoRouteCommand(id, rev, selected, campaign.ThreatRoutes!.Revision)).Applied);
        var save = engine.CaptureSaveStateForTests(flight.GameTime, SimulationSpeed.Speed0, flight.GameTime / 300);
        var world = save.GameState;
        var ship = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        var off = ship with { Modules = ship.Modules!.Select(m => m.ModuleId == "MOD-PLAYER-ENGINE-01" ? m with { PowerState = "Off" } : m).ToArray() };
        engine.LoadScenario(save with { GameState = world with { SpaceObjects = world.SpaceObjects.Select(o => o == ship ? off : o).ToArray() } }, true);
        var disabled = engine.CaptureSaveState();
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(disabled), true, true), true);
        Assert.Equal(selected, engine.CaptureSaveState().GameState.VoyageState!.ThreatRoute!.Option.RouteId);
        engine.LoadScenario(save, true);
        Assert.Null(engine.CaptureSnapshot().DemoCampaign!.ThreatRoutes!.Options.Single(o => o.RouteId == selected).UnavailableReason);
    }

    [Fact]
    public void CancelledManifestCreatesNewOfferWithoutPayingTwice()
    {
        using var engine = DemoEp0039Us0001Tk0003Tests.Ready();
        var flight = DemoEp0039Us0001Tk0003Tests.FinishFirst(engine);
        var job = flight.Capture().DemoCampaign!.Story!.DangerousJob!;
        Assert.True(flight.Campaign((id, rev) => new AcceptStoryJobCommand(id, rev, job.OfferId!, CampaignStoryIds.DangerousJob)).Applied);
        var contract = flight.Capture().DemoCampaign!.Story!.DangerousJob!.ContractId!;
        long credits = flight.Snapshot.PlayerCredits;
        Assert.True(flight.Campaign((id, rev) => new CancelTransportCommand(id, rev, contract)).Applied);
        var restored = flight.Capture();
        Assert.True(restored.PlayerCredits <= credits);
        Assert.NotEqual(job.OfferId, restored.DemoCampaign!.Story!.DangerousJob!.OfferId);
        Assert.Null(restored.DemoCampaign.Story.DangerousJob.ContractId);
        Assert.Equal(CampaignStoryIds.DangerousJob, restored.DemoCampaign.Story.Objective!.ObjectiveId);
    }
}
