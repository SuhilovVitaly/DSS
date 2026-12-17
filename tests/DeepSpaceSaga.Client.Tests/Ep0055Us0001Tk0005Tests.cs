using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0001Tk0005Tests
{
    private static AuthoritativeSnapshot World => new(1, 0, SimulationSpeed.Speed0, [],
        Flight: new("id", "p", "m", new("MatchVelocity"), "A"));

    [Fact]
    public void SelectionDoesNotRetarget()
    {
        var card = new FlightCard { Draft = new("MatchVelocity") };
        card.Observe(World);
        card.Draft = new("Intercept");
        Assert.Equal("A", card.Active!.TargetId);
        Assert.Equal("Intercept", card.Draft.Mode);
    }

    [Fact]
    public void StaleCancelIgnored()
    {
        var card = new FlightCard();
        card.Observe(World);
        Assert.Null(card.Cancel("B"));
        Assert.Equal("id", card.Cancel("id")!.ExpectedId);
    }

    [Fact]
    public void PendingIsNotSuccess()
    {
        var card = new FlightCard();
        card.Sent("b");
        card.Observe(World);
        Assert.Equal("b", card.Pending);
        Assert.Null(card.Cancel("id"));
        card.Observe(World with { CommandResults = [new("b", "p", "m", "engine.flightOrder", CommandResultStatus.Rejected, 0, "missing")] });
        Assert.Equal("missing", card.Error);
        Assert.Equal("A", card.Active!.TargetId);
    }

    [Fact]
    public void SingleIntentView()
    {
        var card = new FlightCard { Draft = new("MatchVelocity") };
        card.Sent("id");
        card.Observe(World);
        Assert.Null(card.Pending);
        Assert.Null(card.Draft);
        Assert.Equal("id", card.Active!.Id);
    }
}
