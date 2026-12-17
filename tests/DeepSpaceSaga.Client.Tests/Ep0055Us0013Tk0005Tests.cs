using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0013Tk0005Tests
{
    private static FlightFrame Frame => new(new("c", "p", "m", CircleRequest(5, true)!, "t"), new("p", 0, 0, 4, 0), new("t", 0, -80, 0, 0), 1, 1, 4, 30, 0, 100);
    [Fact]
    public void RadiusAndSide()
    {
        Assert.Null(CircleRequest(0, true));
        Assert.Equal(5, CircleRequest(5, true)!.DistanceKm);
        Assert.False(CircleRequest(5, false)!.Clockwise);
    }

    [Fact]
    public void BrakingBeforeEntry()
    {
        var path = NavigationTrajectoryProjector.OrbitPath(Frame);
        Assert.Equal(101, path.Count);
        Assert.True(OrbitPlan.Step(Frame).State.Slowed);
        Assert.NotEqual(path[0], path[1]);
    }

    [Fact]
    public void UnavailableOrbitClears()
    {
        Assert.Empty(NavigationTrajectoryProjector.OrbitPath(Frame with { Target = null }));
        Assert.Empty(NavigationTrajectoryProjector.OrbitPath(Frame with { State = Frame.State with { Status = FlightStatus.Cancelled } }));
    }

    [Fact]
    public void CircleModeView()
    {
        Assert.Contains(FlightModes.OrbitObject, EscortOptions);
        Assert.DoesNotContain(FlightModes.OrbitObject, ContactActions(false));
        var f = Frame;
        Assert.NotEqual(NavigationTrajectoryProjector.OrbitPath(f)[^1], NavigationTrajectoryProjector.OrbitPath(f with { State = f.State with { Request = CircleRequest(5, false)! } })[^1]);
    }
}
