using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0022Tk0004Tests
{
    private static AuthoritativeSnapshot W => new(1, 1, SimulationSpeed.Speed0, [new("p", 0, 0, 1.5, 0)], "p",
    Flight: new("go", "p", "e", new(FlightModes.Route, PauseInZone: true), TimeReason: "TimeZone", ZoneHandled: true));
    [Fact]
    public void IndependentOptions()
    {
        var d = new FlightRequest(FlightModes.Route);
        Assert.False(d.SlowOnArrival || d.PauseInZone);
        var both = ToggleHelp(ToggleHelp(d, true), false); Assert.True(both.SlowOnArrival && both.PauseInZone);
        Assert.Equal(d with { PauseInZone = true }, ToggleHelp(both, true));
    }

    [Fact]
    public void PausedShipStillMoving()
    {
        Assert.Equal("TimeZone", PaceReason(W));
        Assert.Equal(1.5, W.Objects[0].SpeedKmS);
        Assert.Null(PaceReason(W with { CurrentSpeed = SimulationSpeed.Speed1 }));
    }

    [Fact]
    public void OneReason()
    {
        var failed = W with { Flight = W.Flight! with { TimeReason = "TimeFailure" } };
        Assert.Equal("TimeFailure", PaceReason(failed));
        Assert.Null(PaceReason(failed with { CurrentSpeed = SimulationSpeed.Speed4 }));
        Assert.Null(PaceReason(W with { Flight = null }));
    }
}
