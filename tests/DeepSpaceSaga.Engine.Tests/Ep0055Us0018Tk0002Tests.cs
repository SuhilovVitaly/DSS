using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0018Tk0001Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0018Tk0002Tests
{
    private static void Exchange(SimulationEngine g)
    {
        ChapterFlow.Funds(g, 5000);
        var result = g.ExecuteDemoCampaign(ChapterFlow.Order(g, "hull", ShopAction.Exchange));
        Assert.True(result.Applied, result.Reason);
    }
    private static EngineMotionLimitsSnapshot Drive(AuthoritativeSnapshot s) => s.InstalledModules.Single(m => m.ModuleId == "rescue-engine").EngineMotion!;
    private static void Launch(SimulationEngine g) => ChapterFlow.Send(g, "rescue-bridge", NavigationComputerCommandTypes.Undock);
    private static FlightState Visit(SimulationEngine g, string id, double x, double y, double? percent = null)
    {
        string key = Guid.NewGuid().ToString("N");
        g.ReceiveCommand(new(key, 1, g.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder,
            Flight: new(FlightModes.Route, Points: [new(x, y)], FinalMode: FlightFinal.Near, RadiusSource: "Objective", ObjectiveId: id, LimitPercent: percent)));
        var state = g.CaptureSnapshot();
        Assert.True(state.Flight?.Id == key, string.Join(", ", state.CommandResults));
        return state.Flight!;
    }
    private static void Travel(SimulationEngine g, SimulationSpeed pace, long ms)
    {
        var s = g.CaptureSnapshot();
        var save = g.CaptureSaveStateForTests(s.GameTimeMs + ms * 300, pace, s.MotionTimeMs + ms);
        g.LoadScenario(save with { GameState = save.GameState with { CurrentSpeed = "Speed0" } }, true);
    }
    private static void DeliverBoth(SimulationEngine g, SimulationSpeed pace)
    {
        var people = ChapterFlow.Accept(g, "passenger");
        var cargo = ChapterFlow.Accept(g, "cargo");
        Launch(g);
        var at = people.Target!;
        Visit(g, "pier", at.X, at.Y);
        Travel(g, pace, 40000); Travel(g, pace, 140000);
        Assert.Equal(FlightStatus.Completed, g.CaptureSnapshot().Flight!.Status);
        int count = ChapterFlow.Board(g).CompletedOrders;
        foreach (var job in new[] { people, cargo })
        {
            Assert.Equal("active", ChapterFlow.Board(g).Obligations.Single(o => o.ContractId == job.ContractId).Status);
            var result = ChapterFlow.Deliver(g, job); Assert.True(result.Applied, result.Reason);
            var credits = g.PlayerCredits;
            Assert.False(ChapterFlow.Deliver(g, job).Applied);
            Assert.Equal(credits, g.PlayerCredits); Assert.Equal(++count, ChapterFlow.Board(g).CompletedOrders);
        }
        g.ReceiveCommand(new("back", 1, g.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder, TargetObjectId: "SPC-0002", Flight: new(FlightModes.AutoDock)));
        g.CaptureSnapshot();
        Travel(g, pace, 180000);
        Assert.Equal("freeport", g.CaptureSnapshot().ActiveDialogue?.DialogueDefinitionId);
        ChapterFlow.Choose(g, "accept_fee");
    }
    [Fact]
    public void TwoSeparateDeliveries()
    {
        foreach (var pace in Paces)
        {
            using var g = ChapterFlow.Start();
            ChapterFlow.Freeport(g);
            DeliverBoth(g, pace);
        }
    }

    [Fact]
    public void ShipSwapRefreshesLimits()
    {
        using var g = ChapterFlow.Start(); ChapterFlow.Freeport(g);
        var old = g.CaptureSnapshot(); DeliverBoth(g, SimulationSpeed.Speed1);
        Exchange(g);
        Assert.NotEqual(old.PlayerShipObjectId, g.PlayerShipObjectId);
        Assert.Null(g.CaptureSnapshot().Flight);
        Launch(g);
        var state = g.CaptureSnapshot();
        var limits = Drive(state);
        Assert.NotEqual(Drive(old).MaxSpeedKmS, limits.MaxSpeedKmS);
        var beacon = state.DemoCampaign!.Survey!.LocalBeacon;
        var order = Visit(g, beacon.Id, beacon.X, beacon.Y, 50);
        Assert.Equal(state.PlayerShipObjectId, order.ObjectId);
        Assert.Equal(limits.MaxSpeedKmS / 2, order.SpeedLimitKmS);
        Assert.Equal(10, order.Request.DistanceKm);
    }

    [Fact]
    public void ExplicitScanOnce()
    {
        foreach (var pace in Paces)
        {
            using var g = ChapterFlow.Start(); ChapterFlow.Freeport(g); DeliverBoth(g, pace);
            Exchange(g); ChapterFlow.Fit(g, "wreck");
            var fill = ChapterFlow.Order(g, "fuel", ShopAction.Refill, quantity: 60);
            Assert.True(g.ExecuteDemoCampaign(fill).Applied);
            Launch(g);
            var beacon = g.CaptureSnapshot().DemoCampaign!.Survey!.LocalBeacon;
            Visit(g, beacon.Id, beacon.X, beacon.Y);
            Travel(g, pace, 300000); Travel(g, pace, 400000);
            var c = g.CaptureSnapshot().DemoCampaign!;
            var scan = c.WreckScan!;
            Assert.False(scan.ChapterComplete); Assert.Null(scan.Blocker);
            var cmd = new ScanWrecksCommand("scan17", c.Revision, scan.BeaconId, scan.ModuleId!);
            var result = g.ExecuteDemoCampaign(cmd); Assert.True(result.Applied, result.Reason);
            Assert.Equal(result, g.ExecuteDemoCampaign(cmd));
            g.LoadScenario(g.CaptureSaveState(), true);
            var end = g.CaptureSnapshot().DemoCampaign!;
            Assert.True(end.WreckScan!.ChapterComplete);
            Assert.False(g.ExecuteDemoCampaign(cmd with { CommandId = "again", ExpectedRevision = end.Revision }).Applied);
        }
    }

    [Fact]
    public void CampaignLimitsEngine()
    {
        using var g = ChapterFlow.Start(); ChapterFlow.Freeport(g);
        var job = ChapterFlow.Accept(g, "cargo"); Launch(g);
        var target = job.Target!;
        var order = Visit(g, "pier", target.X, target.Y, 75);
        Assert.Equal(5, order.Request.DistanceKm);
        Travel(g, SimulationSpeed.Speed4, 300000);
        Assert.Equal(FlightStatus.Completed, g.CaptureSnapshot().Flight!.Status);
        Assert.Equal("active", ChapterFlow.Board(g).Obligations.Single(o => o.ContractId == job.ContractId).Status);
        Assert.True(ChapterFlow.Deliver(g, job).Applied);
    }
}
