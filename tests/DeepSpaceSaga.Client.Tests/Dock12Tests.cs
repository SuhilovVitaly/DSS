using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock12Tests
{
    [Fact]
    public void RefusalRestoresNextAction()
    {
        var ship = new ObjectMotionSnapshot("shuttle", 0, 0, 1, 90);
        string Step(bool selected = true, double km = 200, SimulationSpeed speed = SimulationSpeed.Speed0) => GameSessionScreen.ManualDockHint(ship, km, selected, speed).Key;
        Assert.Equal("Select", Step(false));
        Assert.Equal("Return", Step(km: 200.01));
        Assert.Equal("Speed", Step());
        ship = ship with { ActiveEngineCommandType = ShipEngineCommandTypes.SpeedSynchronization };
        Assert.Equal("Resume", Step());
        Assert.Equal("Wait", Step(speed: SimulationSpeed.Speed1));
        ship = ship with { SpeedKmS = 0, ActiveEngineCommandType = null };
        Assert.Equal("Direction", Step());
        ship = ship with { Direction = -720 };
        using var panel = new DockingTutorial(null);
        panel.Update(Step(), 1);
        Assert.Equal("Request", panel.Step);
        panel.Update(null, 2);
        Assert.False(panel.Expanded);
        panel.Update(Step(), 3);
        Assert.True(panel.Expanded);
        Assert.Equal("Request", panel.Step);
    }
}
