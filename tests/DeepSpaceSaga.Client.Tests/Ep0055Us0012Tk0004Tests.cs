using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0012Tk0004Tests
{
    private static AuthoritativeSnapshot World => new(1, 0, SimulationSpeed.Speed1, [new("t", 10, 20, 0, 180)],
 Flight: new("id", "p", "m", new(FlightModes.Follow, DistanceKm: 5), "t", LeaderHeading: 0));
    [Fact]
    public void AftMarker()
    {
        var point = GameSessionScreen.AftMarker(World)!.Value;
        Assert.Equal(10, point.X); Assert.Equal(70, point.Y);
        Assert.Null(GameSessionScreen.RangeBand(World));
    }

    [Fact]
    public void FallbackOffer()
    {
        var request = World.Flight!.Request;
        Assert.Null(Fallback("target_lost", request));
        Assert.Equal(request with { Mode = FlightModes.KeepDistance }, Fallback("no_heading", request));
        Assert.Equal(FlightModes.Follow, request.Mode);
    }

    [Fact]
    public void ManualOverrideDoesNotResume()
    {
        Assert.Null(GameSessionScreen.AftMarker(World with { Flight = World.Flight! with { Status = FlightStatus.Cancelled } }));
        Assert.Null(GameSessionScreen.AftMarker(World with { Objects = [] }));
    }

    [Fact]
    public void AsternSwitchView()
    {
        Assert.Contains(FlightModes.Follow, EscortOptions);
        var free = World with { Flight = World.Flight! with { Request = new(FlightModes.KeepDistance, DistanceKm: 5) } };
        Assert.NotNull(GameSessionScreen.RangeBand(free));
        Assert.Null(GameSessionScreen.AftMarker(free));
    }
}
