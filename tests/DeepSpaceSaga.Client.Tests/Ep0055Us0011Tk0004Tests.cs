using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0011Tk0004Tests
{
    private static AuthoritativeSnapshot World => new(1, 0, SimulationSpeed.Speed1, [new("x", 0, 0, 0, 0), new("t", 30, 20, 0, 0)],
 Flight: new("id", "p", "m", new(FlightModes.KeepDistance, DistanceKm: 5), "t", ErrorKm: 0));
    [Fact]
    public void RangeBand()
    {
        var b = GameSessionScreen.RangeBand(World)!.Value;
        Assert.Equal(4.75, b.Inner); Assert.Equal(5.25, b.Outer);
    }

    [Fact]
    public void ActiveAfterEntry()
    {
        Assert.NotNull(GameSessionScreen.RangeBand(World));
        Assert.Null(GameSessionScreen.RangeBand(World with { Flight = World.Flight! with { Status = FlightStatus.Cancelled } }));
    }

    [Fact]
    public void TargetLockAndError()
    {
        Assert.Equal(30, GameSessionScreen.RangeBand(World)!.Value.X);
        Assert.Null(GameSessionScreen.RangeBand(World with { Objects = [] }));
        Assert.NotEqual(EscortDetail(World.Flight!), EscortDetail(World.Flight! with { ErrorKm = 1 }));
    }

    [Fact]
    public void FreePositionView()
    {
        Assert.Contains(FlightModes.KeepDistance, EscortOptions);
        Assert.NotEqual(EscortDetail(World.Flight!), EscortDetail(World.Flight! with { Correcting = true }));
        Assert.Null(GameSessionScreen.RangeBand(World with { Flight = null }));
    }
}
