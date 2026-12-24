using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5834
{
    [Fact]
    public void CurrentTrip()
    {
        Assert.False(JsonSerializer.Deserialize<StationJobsSnapshot>("{}")!.PaidThisTrip);
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var people = ChapterFlow.Accept(game, "passenger");
        var freight = ChapterFlow.Accept(game, "cargo");
        ChapterFlow.Pier(game);
        Assert.True(ChapterFlow.Deliver(game, people).Applied);
        Assert.True(ChapterFlow.Deliver(game, freight).Applied);
        AuroraFlow.Reload(game);
        Assert.True(ChapterFlow.Board(game).PaidThisTrip);
        ChapterFlow.Return(game);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        var empty = ChapterFlow.Board(game);
        Assert.Equal(2, empty.CompletedOrders);
        Assert.Equal(1, empty.CompletedTrips);
        Assert.False(empty.PaidThisTrip);
    }

    [Fact]
    public void PierAtSpeed()
    {
        foreach (var mode in new[] { FlightFinal.Stop, FlightFinal.Near, FlightFinal.Pass })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Freeport(game);
            var cargo = ChapterFlow.Accept(game, "cargo");
            ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
            var pier = cargo.Target!;
            var route = new FlightRequest(FlightModes.Route, Points: [new(pier.X, pier.Y)], FinalMode: mode,
                RadiusSource: mode == FlightFinal.Near ? "Objective" : null,
                ObjectiveId: mode == FlightFinal.Near ? pier.Id : null, PilotSpeed: true);
            game.ReceiveCommand(new("visit", 1, game.PlayerShipObjectId!, "rescue-engine", ShipEngineCommandTypes.FlightOrder, Flight: route));
            var start = game.CaptureSnapshot();
            Assert.Equal("visit", start.Flight?.Id);
            if (mode == FlightFinal.Near) Assert.Equal(5d, start.Flight!.Request.DistanceKm);
            var saved = game.CaptureSaveStateForTests(start.GameTimeMs + 54000000, SimulationSpeed.Speed4, start.MotionTimeMs + 180000);
            game.LoadScenario(saved with { GameState = saved.GameState with { CurrentSpeed = "Speed0" } }, true);
            var job = Assert.Single(ChapterFlow.Board(game).Obligations);
            Assert.Equal(mode != FlightFinal.Pass, job.ContactAtMs.HasValue);
            Assert.Equal(mode != FlightFinal.Pass, ChapterFlow.Deliver(game, job).Applied);
        }
    }
}
