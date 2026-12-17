using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0017Tk0003Tests
{
    private static AuthoritativeSnapshot World => new(80, 500, SimulationSpeed.Speed0, [], "p",
Flight: new("r", "p", "m", new(FlightModes.Route, Points: [new(0, 5), new(null, null, "dest")], FinalMode: FlightFinal.Dock), "dest", Axes: FlightAxes.None, Status: FlightStatus.Paused, Phase: "Paused", Index: 1), WorldRevision: 99);
    [Fact]
    public async Task NoHeldInputAfterLoad()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Down(Key.A); f.Down(Key.ShiftLeft); int sent = f.Commands.Count;
        Assert.False(f.Screen.UpdateMapWorld(null));
        Assert.NotNull(f.Screen.LastManeuverCommandId);
        Assert.True(f.Screen.UpdateMapWorld(World));
        f.Screen.OnKeyUp(Key.A); f.Screen.OnKeyUp(Key.ShiftLeft);
        Assert.Null(f.Screen.LastManeuverCommandId); Assert.Equal(sent, f.Commands.Count);
    }

    [Fact]
    public void PausedRouteWaits()
    {
        var card = new FlightCard(); card.Observe(World); card.Observe(World);
        Assert.Equal(FlightStatus.Paused, card.Active!.Status); Assert.Equal(1, card.Active.Index);
        Assert.Equal("r", card.Cancel("r")!.ExpectedId); Assert.Null(card.Pending);
    }

    [Fact]
    public async Task PendingDialogNotSentAgain()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Screen.UpdateMapWorld(World with { Flight = new("d", "p", "m", new(FlightModes.AutoDock), "port", Phase: "Permit", DockRequestId: "port/d") });
        var card = f.Screen.CurrentFlightCard;
        Assert.Equal("port/d", card.Active!.DockRequestId); Assert.Null(card.Cancel("d")); Assert.Null(card.Pending); Assert.Empty(f.Commands);
    }

    [Fact]
    public async Task RestoreOrderView()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Screen.UpdateMapWorld(World);
        var card = f.Screen.CurrentFlightCard; card.Sent("pending"); card.Draft = new(FlightModes.SetSpeed);
        Assert.False(f.Screen.UpdateMapWorld(World)); Assert.Equal("pending", card.Pending);
        Assert.True(f.Screen.UpdateMapWorld(World with { WorldRevision = 100, SnapshotSequence = 90, GameTimeMs = 777 }));
        card = f.Screen.CurrentFlightCard; Assert.Null(card.Pending); Assert.Null(card.Draft); Assert.Equal("dest", OrderTarget(card.Active)); Assert.Equal(1, card.Active!.Index);
        Assert.Empty(f.Commands);
    }
}
