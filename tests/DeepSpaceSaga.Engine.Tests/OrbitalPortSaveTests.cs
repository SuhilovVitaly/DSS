using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.OrbitalSynchronizationTests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class OrbitalPortSaveTests
{
    [Fact]
    public void SaveMidCaptureDoesNotAdvanceThePermit()
    {
        using var engine = new SimulationEngine(SeededWorldBootstrapTests.Registry());
        var scenario = SeededWorldBootstrapTests.Scenario();
        var port = scenario.GameState.SpaceObjects.Single(o => o.ObjectId == Station);
        engine.LoadScenario(scenario with
        {
            GameState = scenario.GameState with
            {
                MasterSeed = 1,
                SpaceObjects = scenario.GameState.SpaceObjects.Select(o => o.ObjectId == Ship ?
                    o with { PositionX = port.PositionX, PositionY = port.PositionY + 100, SpeedMps = 500, DirectionDegrees = 0 } : o).ToArray()
            }
        });
        engine.ReceiveCommand(Ep0055Us0014Tk0002Tests.Auto with { Flight = new(FlightModes.AutoDock, PilotSpeed: true) });
        At(engine, 0);
        var mid = At(engine, 173);
        Assert.NotNull(mid.Flight!.Slice);
        Assert.Null(mid.ActiveDialogue);
        var save = engine.CaptureSaveStateForTests(mid.GameTimeMs, SimulationSpeed.Speed0, 173);
        var whole = At(engine, 60000);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true, isSave: true), true);
        Assert.Equal(mid.Flight.Slice, engine.CaptureSnapshot().Flight!.Slice);
        At(engine, 219);
        var resumed = At(engine, 60000);
        Assert.NotNull(resumed.ActiveDialogue);
        Assert.Equal("Permit", resumed.Flight!.Phase);
        Assert.False(Player(resumed).IsDocked);
        Assert.Equal(whole.MotionTimeMs, resumed.MotionTimeMs);
        Assert.Equal(Player(whole).Y, Player(resumed).Y, 6);
    }
}
