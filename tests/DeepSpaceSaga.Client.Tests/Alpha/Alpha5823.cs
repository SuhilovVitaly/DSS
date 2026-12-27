using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5823
{
    private static readonly ObjectMotionSnapshot Ship = new("shuttle", 0, 0, 0, 0);

    [Fact]
    public void AtRadiusAndOutside()
    {
        var moving = Ship with { SpeedKmS = 1, Direction = 90 };
        Assert.Equal("Return", GameSessionScreen.ManualDockHint(moving, 200.001, true, SimulationSpeed.Speed0).Key);
        Assert.Equal("Select", GameSessionScreen.ManualDockHint(moving, 200, false, SimulationSpeed.Speed0).Key);
        Assert.Equal("Speed", GameSessionScreen.ManualDockHint(moving, 200, true, SimulationSpeed.Speed0).Key);
        Assert.Equal("Direction", GameSessionScreen.ManualDockHint(moving with { SpeedKmS = 0 }, 199, true, SimulationSpeed.Speed0).Key);
    }

    [Fact]
    public void RefuseThenRequest()
    {
        using var tutorial = new DockingTutorial(null);
        tutorial.Update("Request", 1);
        tutorial.Update("Request", 100000);
        Assert.False(tutorial.Expanded);
        tutorial.Activate(null);
        var hint = GameSessionScreen.ManualDockHint(Ship, 200, true, SimulationSpeed.Speed0);
        tutorial.Update(hint.Key, 100001);
        Assert.True(tutorial.Expanded);
        Assert.Equal(NavigationComputerCommandTypes.Dock, hint.Command);
        Assert.Equal("Request", tutorial.Step);
    }

    [Fact]
    public void PausedLoadNoThrust()
    {
        var ship = Ship with { ActiveEngineCommandType = ShipEngineCommandTypes.SpeedSynchronization };
        var view = new AuthoritativeSnapshot(1, 10, SimulationSpeed.Speed0, [ship], "shuttle",
            DemoCampaign: new(1, 1)
            {
                Aurora = new("rescued", "port", ArrivalReached: true),
                Survey = new([], new("beacon", 5000, 0, SurveySource.FleetBeacon), new("port", 2000, 0, SurveySource.StationEmission))
            });
        var screen = new GameSessionScreen(new SnapshotBuffer(), new LinearMotionPredictor());
        Assert.Equal("Resume", screen.CurrentDockHint(view)?.Key);
        var dry = view with { RescueShuttle = new("shuttle", 1, 0, 100, false) };
        Assert.Null(screen.CurrentDockHint(dry));
        Assert.NotNull(GameSessionScreen.DriftStatus(dry));
        screen.OnRemoved();
    }
}
