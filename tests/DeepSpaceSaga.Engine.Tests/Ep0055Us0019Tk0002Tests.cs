using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0019Tk0002Tests
{
    private static PlayerCommand Meet => Order("meet", new(FlightModes.Intercept, InterceptKind: "Match")) with { TargetObjectId = "OTHER" };
    [Fact]
    public void ObjectiveRadius()
    {
        foreach (var (kind, id, km) in new[] { ("cargo", "pier", 5), ("inspection", "survey", 5) })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Freeport(game);
            var job = ChapterFlow.Accept(game, kind, id);
            ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
            var target = job.Target!;
            var request = new FlightRequest(FlightModes.Route, Points: [new(target.X, target.Y)], FinalMode: FlightFinal.Near, RadiusSource: "Objective", ObjectiveId: id);
            game.ReceiveCommand(new("near", 1, game.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder, Flight: request));
            var result = game.CaptureSnapshot();
            Assert.Equal(km, result.Flight!.Request.DistanceKm);
            ChapterFlow.Advance(game, 300000);
            Assert.Equal(FlightStatus.Completed, game.CaptureSnapshot().Flight!.Status);
            var current = ChapterFlow.Board(game).Obligations.Single(o => o.ContractId == job.ContractId);
            Assert.Equal("active", current.Status);
            if (kind == "cargo") Assert.NotNull(current.ContactAtMs);
        }
        using var beaconGame = ChapterFlow.Start();
        ChapterFlow.Freeport(beaconGame);
        ChapterFlow.Send(beaconGame, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        var campaign = beaconGame.CaptureSnapshot().DemoCampaign!;
        var beacon = campaign.Survey!.LocalBeacon;
        beaconGame.ReceiveCommand(new("beacon", 1, beaconGame.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder,
            Flight: new(FlightModes.Route, Points: [new(beacon.X, beacon.Y)], FinalMode: FlightFinal.Near, RadiusSource: "Objective", ObjectiveId: beacon.Id)));
        var underway = beaconGame.CaptureSnapshot();
        Assert.Equal(10, underway.Flight!.Request.DistanceKm);
        Assert.Equal(campaign.WreckScan!.RadiusKm, underway.Flight.Request.DistanceKm);
        Assert.Equal(FlightStatus.Running, underway.Flight.Status);
        Assert.False(underway.DemoCampaign!.WreckScan!.ChapterComplete);
    }

    [Fact]
    public void VelocityRequired()
    {
        using var e = Contact(0, -100, 1000, turn: 45);
        Send(e, Meet);
        var s = e.CaptureSaveStateForTests(900000, SimulationSpeed.Speed1, 3000);
        var end = At(e, 60000);
        Assert.Equal(FlightStatus.Completed, end.Flight!.Status);
        Assert.True(end.Flight.RelativeKmS <= 1e-6);
        Assert.False(end.Objects[0].IsDocked);
        e.LoadScenario(s, true);
        Assert.Equal(end.Objects[0].Y, At(e, 60000).Objects[0].Y, 7);
        using var fast = Contact(speed: 5000);
        Send(fast, Go(0, -100));
        Assert.Equal("go", Send(fast, Meet).Flight!.Id);
    }

    [Fact]
    public void LostContact()
    {
        using var e = Contact();
        Send(e, Meet);
        var s = e.CaptureSaveState();
        e.LoadScenario(s with { GameState = s.GameState with { SpaceObjects = s.GameState.SpaceObjects.Take(1).ToArray() } }, true);
        Assert.Equal("target_lost", At(e, 1000).Flight!.Reason);
    }
}
