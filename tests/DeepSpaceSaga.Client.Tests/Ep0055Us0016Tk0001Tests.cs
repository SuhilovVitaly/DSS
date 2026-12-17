using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using static DeepSpaceSaga.Client.UI.Screens.GameSession.GameSessionScreen;
using DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0016Tk0001Tests
{
    [Fact]
    public void PanelOrderAndOwners()
    {
        var panels = CommandsPanel.Panels;
        Assert.Equal(new[] { FlightModes.Route, FlightModes.Intercept, "Escort", FlightModes.MatchVelocity, NavigationComputerCommandTypes.Dock }, panels[0].CommandTypeIds);
        Assert.Equal(new[] { ShipEngineCommandTypes.TurnLeftStep, ShipEngineCommandTypes.TurnRightStep, ShipEngineCommandTypes.Brake, ShipEngineCommandTypes.Accelerate, FlightModes.SetSpeed }, panels[1].CommandTypeIds);
        Assert.Equal(NavigationComputerCommandTypes.Dock, OwnerAction(panels[0].CommandTypeIds[^1]));
        Assert.Equal(ShipEngineCommandTypes.FlightOrder, OwnerAction(FlightModes.Route));
    }

    [Fact]
    public void TenControlsAndNoRetiredActions()
    {
        var actions = CommandsPanel.Panels.Take(2).SelectMany(p => p.CommandTypeIds).ToArray();
        Assert.Equal(10, actions.Distinct().Count());
        foreach (var key in new[] { NavigationComputerCommandTypes.Approach, NavigationComputerCommandTypes.StationsList, ShipEngineCommandTypes.Orbit, ShipEngineCommandTypes.FlightOrder, "Retreat" }) Assert.DoesNotContain(key, actions);
    }

    [Fact]
    public void AvailabilityMatrix()
    {
        foreach (var a in CommandsPanel.Panels[0].CommandTypeIds)
        {
            bool port = a == NavigationComputerCommandTypes.Dock;
            Assert.Null(PickerReason(a, true, true, port, false, false));
            Assert.NotNull(PickerReason(a, false, false, false, false, false));
        }
        Assert.Null(PickerReason(FlightModes.Route, true, false, false, false, false));
        Assert.NotNull(PickerReason("Escort", true, true, true, false, false));
        Assert.Contains("ObjectInfo", ContextActions(false, false, true));
        Assert.DoesNotContain("Escort", ContextActions(false, true, false));
    }

    [Fact]
    public void TwoBlocksView()
    {
        var p = CommandsPanel.ForLesson(true);
        Assert.Contains(ShipEngineCommandTypes.DirectionSynchronization, p[0].CommandTypeIds);
        Assert.Contains(ShipEngineCommandTypes.SpeedSynchronization, p[0].CommandTypeIds);
        Assert.Equal(5, CommandsPanel.ForLesson(false)[0].CommandTypeIds.Length);
        Assert.Equal(5, p[1].CommandTypeIds.Length);
        var card = new FlightCard(); card.Sent("lost"); card.Observe(new(1, 0, SimulationSpeed.Speed1, []), sendFailed: true);
        Assert.Equal("send_failed", card.Error); Assert.Null(card.Pending);
    }
}
