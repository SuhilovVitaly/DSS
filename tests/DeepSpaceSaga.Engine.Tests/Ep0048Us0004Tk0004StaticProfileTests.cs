using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0004Tk0004StaticProfileTests
{
    [Fact]
    public void VerifyStaticProfile()
    {
        var root = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
        string settings = root + "Settings.json", path = root + "Scenarios/Aurora/scenario.json";
        using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);
        var first = e.CaptureSnapshotForTests();
        Assert.Equal("aurora", first.Scenario!.ScenarioId);
        Assert.Equal(7, first.CarrierOperations!.Crew.Length);
        Assert.Equal(4, first.CarrierOperations.OwnedDrones.Length);
        Assert.Single(first.DemoCampaign!.Start!.Stations);
        var save = e.CaptureSaveStateForTests(0, SimulationSpeed.Speed0);
        var station = save.GameState.SpaceObjects.Single(o => o.ObjectType == "Station");
        var all = save.GameState.SpaceObjects;
        foreach (var objects in new[] { all.Where(o => o != station).ToArray(), all.Append(station with { ObjectId = "extra" }).ToArray(), all.Select(o => o == station ? station with { SpeedMps = 20 } : o).ToArray() })
            Assert.Throws<ScenarioException>(() => e.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = objects } }, true));
        Assert.Equal(first.Scenario, e.CaptureSnapshotForTests().Scenario);
        using var demo = EngineContentLoader.CreateEngineFromScenarioFile(settings, root + "Scenarios/Demo/scenario.json");
        var old = demo.CaptureSaveStateForTests(0, SimulationSpeed.Speed0);
        Assert.Equal(5, old.GameState.SpaceObjects.Count(o => o.ObjectType == "Station"));
        var four = old.GameState.SpaceObjects.Where(o => o.ObjectId != "SPC-0002").ToArray();
        Assert.Throws<ScenarioException>(() => demo.LoadScenario(old with { GameState = old.GameState with { SpaceObjects = four } }, true));
    }
}
