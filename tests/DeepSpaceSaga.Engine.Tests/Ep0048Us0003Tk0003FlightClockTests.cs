using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0003Tk0003FlightClockTests
{
    [Fact]
    public void VerifyFlightClock()
    {
        var root = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
        string settings = root + "Settings.json", path = root + "Scenarios/Aurora/scenario.json";
        using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);

        var state = e.CaptureSaveStateForTests(750000, SimulationSpeed.Speed0, 2500);
        var world = state.GameState;
        var old = world.SpaceObjects.Single(o => o.ObjectId == world.PlayerShipObjectId);
        var shuttle = e.BuildAuroraRescue(old.ObjectId, old.Crew!.Single(c => c.Role == "Captain"), 10000, 19982.5);
        var setup = world with { SpaceObjects = world.SpaceObjects.Select(o => o == old ? shuttle : o).ToArray(), DialogueState = null, DemoCampaign = world.DemoCampaign! with { Opening = null }, ScenarioContext = world.ScenarioContext! with { NodeId = null, ParticipantId = null } };
        e.LoadScenario(state with { GameState = setup }, true);
        ScenarioFile At(long t) => e.CaptureSaveStateForTests(750000 + t * 300, SimulationSpeed.Speed0, 2500 + t);
        var half = At(500000);
        foreach (var (time, kg) in new[] { (0L, 150m), (0L, 25m), (502500L, 25m), (502500L, 125m) })
        {
            var forged = half.GameState.ScenarioContext! with { ArrivalReached = true, ArrivalMotionMs = time, ArrivalCalendarMs = time * 300, ArrivalFuelKg = kg };
            var broken = half with { GameState = half.GameState with { ScenarioContext = forged } };
            Assert.Throws<ScenarioException>(() => e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(broken), true, true), true));
        }
        e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(half), true, true), true);
        Assert.False(At(999999).GameState.ScenarioContext!.ArrivalReached);
        var exact = At(1000000);
        var hit = exact.GameState.ScenarioContext!;
        Assert.True(hit.ArrivalReached);
        Assert.Equal(1002500, hit.ArrivalMotionMs);
        Assert.Equal(25m, hit.ArrivalFuelKg);
        Assert.False(exact.GameState.SpaceObjects.Single(o => o.ObjectId == old.ObjectId).IsDocked);
        e.LoadScenario(half, true);
        var after = At(1020000);
        Assert.Equal(hit.ArrivalMotionMs, after.GameState.ScenarioContext!.ArrivalMotionMs);
        Assert.Equal(hit.ArrivalFuelKg, after.GameState.ScenarioContext.ArrivalFuelKg);
        e.LoadScenario(after, true);
        Assert.Equal(hit.ArrivalMotionMs, At(1030000).GameState.ScenarioContext!.ArrivalMotionMs);
    }
}
