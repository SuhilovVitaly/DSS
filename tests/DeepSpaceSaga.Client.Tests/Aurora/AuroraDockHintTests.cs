using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.Tutorial;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class AuroraDockHintTests
{
    [Fact]
    public void DockingLinesFitTheBattleCommsPanel()
    {
        var scope = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        foreach (var locale in new[] { scope.Russian, scope.English })
        {
            Assert.False(string.IsNullOrWhiteSpace(locale["Aurora.Dock.OperatorName"]));
            Assert.Contains("100×", locale["Aurora.Dock.Approach"]);
            Assert.Contains("1×", locale["Aurora.Dock.Resume"]);
            foreach (var key in new[] { "Approach", "Cruise", "Select", "Speed", "Direction", "Resume", "Wait", "Request", "Return", "Auto", "Running" })
            {
                var text = locale["Aurora.Dock." + key];
                Assert.True(TutorialCommsPanel.Wrap(text).Length <= 2, text);
            }
        }
    }

    [Fact]
    public void PauseAfterOneTickSupersedesPendingResume()
    {
        var buffer = new SnapshotBuffer();
        var chapter = new DemoCampaignSnapshot(1, 1) { Aurora = new("rescued", "SPC-0002", ArrivalReached: true) };
        buffer.Update(new(1, 259200000, SimulationSpeed.Speed0, [], DemoCampaign: chapter, SimulationTimeMs: 864000));
        buffer.CurrentSpeed = SimulationSpeed.Speed1;
        buffer.Update(new(2, 259200300, SimulationSpeed.Speed0, [], DemoCampaign: chapter, SimulationTimeMs: 864001));
        Assert.Equal(SimulationSpeed.Speed0, buffer.CurrentSpeed);
    }

    [Fact]
    public void GuidanceFollowsActualMotionInsteadOfClickCount()
    {
        var ship = new ObjectMotionSnapshot("shuttle", 0, 0, 1, 90);
        GameSessionScreen.DockHint Hint(bool selected = true, double km = 200, SimulationSpeed speed = SimulationSpeed.Speed0)
            => GameSessionScreen.ManualDockHint(ship, km, selected, speed);
        Assert.Equal("Select", Hint(false).Key);
        Assert.Equal("Return", Hint(km: 201).Key);
        Assert.Equal(ShipEngineCommandTypes.SpeedSynchronization, Hint().Command);
        ship = ship with { ActiveEngineCommandType = ShipEngineCommandTypes.SpeedSynchronization };
        Assert.Equal("Resume", Hint().Key);
        Assert.Equal("Wait", Hint(speed: SimulationSpeed.Speed1).Key);
        ship = ship with { ActiveEngineCommandType = null, SpeedKmS = 0 };
        Assert.Equal(ShipEngineCommandTypes.DirectionSynchronization, Hint().Command);
        ship = ship with { Direction = 0 };
        Assert.Equal(NavigationComputerCommandTypes.Dock, Hint().Command);
    }
}
