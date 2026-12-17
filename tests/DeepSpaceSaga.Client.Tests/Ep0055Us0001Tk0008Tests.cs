using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0001Tk0008Tests
{
    [Fact]
    public void CancelledBeforeFirstFrame()
    {
        var card = new FlightCard { Draft = new(FlightModes.Route) };
        card.Sent("A");
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, [], Flight: new("B", "p", "m", new(FlightModes.Route), "t"));
        var receipt = new CommandResult("A", "p", "m", "engine.flightOrder", CommandResultStatus.Cancelled, 0);
        card.Observe(world with { CommandResults = [receipt] });
        Assert.Null(card.Pending);
        Assert.Null(card.Draft);
        Assert.Null(card.Error);
        Assert.Null(card.Cancel("A"));
        Assert.Equal("B", card.Cancel("B")!.ExpectedId);
        card.Sent("C");
        card.Observe(world, receipt);
        Assert.Equal("C", card.Pending);
        card.Observe(world, receipt with { CommandId = "C" });
        Assert.Null(card.Pending);
    }
}
