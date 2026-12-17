using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0009Tk0004Tests
{
    private static AuthoritativeSnapshot World => new(1, 0, SimulationSpeed.Speed1, [new("t", 0, 0, 1, 0)],
        Flight: new("i", "p", "m", new(FlightModes.Intercept), "t", MeetingX: 100, MeetingY: -20, MeetingMs: 1000));

    [Fact]
    public void MarkerChangesOnTurn()
    {
        var before = MeetingMarker(World)!.Value;
        var after = MeetingMarker(World with { Flight = World.Flight! with { MeetingX = 200, MeetingMs = 900 } })!.Value;
        Assert.NotEqual(before.X, after.X);
        Assert.Equal(900, after.Ms);
    }

    [Fact]
    public void HorizonReason()
    {
        Assert.NotEqual(InterceptReason("horizon"), InterceptReason("unreachable"));
        Assert.Contains("600", InterceptReason("horizon"));
    }

    [Fact]
    public void ContactLossClearsMarker()
    {
        Assert.Null(MeetingMarker(World with { Objects = [] }));
        Assert.Null(MeetingMarker(World with { Flight = World.Flight! with { Status = FlightStatus.Completed } }));
    }

    [Fact]
    public void EarlierContactView()
    {
        var frame = new FlightFrame(World.Flight!, new("p", 0, 0, 4, 0), new("t", 0, -400, 0, 0), 1, 1, 4, 20, 0, 0);
        var plan = NavigationTrajectoryProjector.PredictMeeting(frame, true);
        Assert.True(plan.Warning!.Value.Ms < plan.Hit!.Value.Ms);
        Assert.Null(NavigationTrajectoryProjector.PredictMeeting(frame, false).Warning);
    }
}
