using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0014Tk0004Tests
{
    private static FlightFrame Frame => new(new("x", "s", "m", new(FlightModes.AutoDock), "t", Phase: "PortApproach"),
        new("s", 0, 0, 0, 0), new("t", 0, -2500, 0, 0), 1, 1, 4, 45, 0, 0);
    [Fact]
    public void ManualFirstDock()
    {
        Assert.Equal("FirstManual", PortStep(true, false));
        Assert.Equal("PortReady", PortStep(true, true));
        Assert.Equal("PortApproach", PortStep(false, false));
    }

    [Fact]
    public void OperatorDeclines()
    {
        var frame = Frame with { State = Frame.State with { Status = FlightStatus.Cancelled, Reason = "port_declined" } };
        Assert.Empty(NavigationTrajectoryProjector.PortPath(frame));
        Assert.Null(new FlightCard().Cancel("x"));
    }

    [Fact]
    public void OneRequestOnly()
    {
        var permit = Frame.State with { Phase = "Permit", DockRequestId = "port/x" };
        var card = new FlightCard();
        card.Observe(new(1, 0, SimulationSpeed.Speed0, [], Flight: permit));
        Assert.Null(card.Cancel("x"));
        Assert.Empty(NavigationTrajectoryProjector.PortPath(Frame with { State = permit }));
    }

    [Fact]
    public void OnePortRequestView()
    {
        var path = NavigationTrajectoryProjector.PortPath(Frame);
        Assert.True(path.Count > 1);
        Assert.True(path[^1].Y < path[0].Y);
        Assert.Equal("PortReady", PortStep(false, true));
    }
}
