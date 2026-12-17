using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0001Tk0006Tests
{
    [Fact]
    public void RejectForeignParameters()
    {
        using var game = Contact();
        Send(game, Go(0, -500));
        var speed = new FlightRequest(FlightModes.SetSpeed, SpeedMps: 1000);
        foreach (var bad in new[]{ speed with {Points=[new(1,2)]},speed with {HeadingDeg=400},speed with {DistanceKm=double.NaN},
speed with {FinalMode=FlightFinal.Stop},new(FlightModes.Route,Points:[new(1,2)],SpeedMps:1000),
new(FlightModes.Intercept,InterceptKind:"Match",DistanceKm:double.NegativeInfinity)})
        {
            var view = Send(game, Order(Guid.NewGuid().ToString("N"), bad));
            Assert.Equal(CommandResultStatus.Rejected, Assert.Single(view.CommandResults).Status);
            Assert.Equal("go", view.Flight!.Id);
            var slot = game.CaptureSaveState();
            game.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(slot), true, true), true);
            Assert.Equal("go", game.CaptureSnapshot().Flight!.Id);
        }
    }

    [Fact]
    public void LostDestinationAfterEscape()
    {
        using var g = Contact(0, 300, 500);
        Send(g, Order("r", new(FlightModes.Route, Points: [new(0, -900), new(null, null, "OTHER")], FinalMode: FlightFinal.Follow, DistanceKm: 5)));
        Send(g, Order("away", new(FlightModes.Escape)) with { TargetObjectId = "OTHER" });
        var save = g.CaptureSaveStateForTests(18300000, SimulationSpeed.Speed0, 61000);
        g.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = save.GameState.SpaceObjects.Where(o => o.ObjectId != "OTHER").ToArray() } }, true);
        var before = g.CaptureSnapshot().Flight!;
        Assert.Equal("r", before.SuspendedRoute!.Id);
        var after = Send(g, Order("resume", new(FlightModes.Resume, ExpectedId: "r")));
        Assert.Equal("target_lost", Assert.Single(after.CommandResults).ReasonCode);
        Assert.Equal(before, after.Flight);
    }
}
