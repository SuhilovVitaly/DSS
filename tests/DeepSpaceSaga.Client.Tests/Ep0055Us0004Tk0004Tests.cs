using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Client.UI.Screens.GameSession;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0004Tk0004Tests
{
    [Fact]
    public async Task CtrlClickSendsOrbit()
    {
        await new GameSessionNavigationTests().Ctrl_click_on_free_area_sends_exactly_one_navigate_command_with_world_coordinates();
        await new GameSessionNavigationTests().Ctrl_click_on_object_or_panel_sends_no_command();
    }

    [Fact]
    public async Task RestNeedsSpeed()
    {
        await GameSessionNavigationTests.CheckRestPass();
        var pose = new ObjectMotionSnapshot("p", 0, 0, 1, 0, ActiveEngineCommandType: ShipEngineCommandTypes.Orbit,
        NavigationTargetX: 0, NavigationTargetY: -2, TurnStepDegrees: 1, TurnStepRemainingMs: 250, TurnStepIntervalMs: 250, NavigationAngularInertiaDegPerSec: 4);
        var path = new NavigationTrajectoryProjector().Project(pose);
        Assert.Equal(-1, path[^1].Y, 7);
        Assert.NotEmpty(Ep0055Us0001Tk0002Tests.Strings("Russian")["Flight.NeedSpeed"]);
    }

    [Fact]
    public void JournalUsesWorldPoint()
    {
        var point = AuroraShopScreen.JournalPoint(-123, 45);
        Assert.Equal(FlightFinal.Stop, point.FinalMode);
        Assert.Equal(new FlightPoint(-123, 45), Assert.Single(point.Points));
    }

    [Fact]
    public async Task PassEntryParityView()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        f.Down(Key.W); f.Emit(2000); f.Up(Key.W);
        f.Commands.Clear();
        f.Screen.ShowPointMenu(400, 400, new(123456, 345678));
        Assert.Empty(f.Commands);
        Assert.True(f.Screen.ChoosePoint(405, 410));
        var command = Assert.Single(f.Commands);
        Assert.Equal(ShipEngineCommandTypes.FlightOrder, command.CommandType);
        var request = Assert.IsType<FlightRequest>(command.Flight);
        Assert.True(request.PilotSpeed);
        Assert.Equal(FlightModes.Route, request.Mode);
        Assert.Equal(FlightFinal.Pass, request.FinalMode);
        Assert.Equal(new FlightPoint(123456, 345678), Assert.Single(request.Points));
        Assert.False(f.Screen.ChoosePoint(405, 410));
    }
}
