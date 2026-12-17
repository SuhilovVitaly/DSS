using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0007Tk0004Tests
{
    [Fact]
    public void SingleAxisVersusBoth()
    {
        Assert.Equal(ShipEngineCommandTypes.FlightOrder, SyncCommand(ContactActions(false)[0]));
        Assert.Equal(ShipEngineCommandTypes.DirectionSynchronization, SyncCommand("SyncHeading"));
        Assert.Equal(ShipEngineCommandTypes.SpeedSynchronization, SyncCommand("SyncSpeed"));
    }

    [Fact]
    public void ResidualChanges()
    {
        var order = new FlightState("sync", "p", "m", new(FlightModes.MatchVelocity), "t", RelativeKmS: 2);
        Assert.Equal(2000, ResidualMps(order));
        Assert.Equal(1, ResidualMps(order with { RelativeKmS = .001 }));
    }

    [Fact]
    public void NoDockOnCompletion()
    {
        var card = new FlightCard();
        card.Observe(new(1, 0, SimulationSpeed.Speed1, [], Flight: new("sync", "p", "m", new(FlightModes.MatchVelocity), "t", Status: FlightStatus.Completed)));
        Assert.Null(card.Cancel("sync"));
        Assert.False(card.Active!.AutoDockAvailable);
        Assert.DoesNotContain(NavigationComputerCommandTypes.Dock, ContactActions(false).Select(SyncCommand));
    }

    [Fact]
    public void TutorialModesView()
    {
        Assert.Equal(new[] { "SyncHeading", "SyncSpeed" }, ContactActions(true));
        Assert.DoesNotContain("SyncBoth", ContactActions(true));
    }
}
