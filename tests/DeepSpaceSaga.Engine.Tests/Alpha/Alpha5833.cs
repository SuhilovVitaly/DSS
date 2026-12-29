using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public class Alpha5833
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ValidateAtExecution(bool bound, bool expired)
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var job = ChapterFlow.Accept(game, "cargo");
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        var before = game.CaptureSnapshot();
        var target = job.Target!;
        var route = new FlightRequest(FlightModes.Route, Points: [new(target.X, target.Y)],
            ContractIds: bound ? [job.ContractId] : default);
        game.ReceiveCommand(new("visit", 1, game.PlayerShipObjectId!, "rescue-engine",
            ShipEngineCommandTypes.FlightOrder, Flight: route));
        long now = job.DeadlineGameTimeMs + (expired ? 1 : 0);
        var after = game.CaptureSnapshotForTests(now, SimulationSpeed.Speed0,
            before.MotionTimeMs + (now - before.GameTimeMs) / 300);
        var actual = Assert.Single(after.DemoCampaign!.Transport!.StationJobs!.Obligations);
        Assert.Equal(expired ? "failed" : "active", actual.Status);
        var result = Assert.Single(after.CommandResults, r => r.CommandId == "visit");
        if (bound && expired)
        {
            Assert.Equal(CommandResultStatus.Rejected, result.Status);
            Assert.Equal(CommandReasonCodes.InactiveRouteContract, result.ReasonCode);
            Assert.NotEqual("visit", after.Flight?.Id);
        }
        else
        {
            Assert.Equal(CommandResultStatus.Executed, result.Status);
            Assert.Equal("visit", after.Flight?.Id);
        }
    }
}
