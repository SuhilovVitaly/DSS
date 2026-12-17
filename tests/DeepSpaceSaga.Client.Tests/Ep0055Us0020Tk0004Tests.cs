using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0020Tk0004Tests
{
    [Fact]
    public void ThreatMenu()
    {
        var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed1, [new("t", 0, 0, 1, 0, RelationToPlayer: PlayerRelation.Enemy)]);
        Assert.True(ThreatVisible(world, "t"));
        Assert.False(ThreatVisible(world with { Objects = [] }, "t"));
    }

    [Fact]
    public void ReturnByChoice()
    {
        var paused = new FlightState("r", "p", "m", FreezePoint(new(1, 2)), Status: FlightStatus.Paused);
        var escape = new FlightState("e", "p", "m", new(FlightModes.Escape), SuspendedRoute: paused);
        Assert.Null(ReturnAction(escape, true));
        var stopped = escape with { Status = FlightStatus.Cancelled };
        Assert.Equal("r", ReturnAction(stopped, true)!.ExpectedId);
        Assert.Equal(FlightModes.Cancel, ReturnAction(stopped, false)!.Mode);
    }

    [Fact]
    public void CaptureLocksInput()
    {
        Assert.True(LockedByEncounter(new(new("b", "e", "t"), WorldEncounterPhases.Captured, false)));
        Assert.False(LockedByEncounter(null));
        var f = new FlightFrame(new("e", "p", "m", new(FlightModes.Escape), "t", EscapeRemainingMs: 1000), new("p", 0, 0, 2, 0), new("t", 0, 300, 1, 0), 1, 1, 4, 45, 0, 0);
        Assert.Equal(2, NavigationTrajectoryProjector.EscapePath(f).Count);
        Assert.Empty(NavigationTrajectoryProjector.EscapePath(f with { Target = null }));
    }
}
