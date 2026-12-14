using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using Silk.NET.Input;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class SecondTurnTests
{
    [Fact]
    public async Task TrialUsesEndPoseAndNeverEntersMoveRequest()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var screen = scene.Screen;
        screen.OnKeyDown(Key.Down);
        var first = scene.Frame.Movement!.SelectedOrder!;
        var original = screen.BuildMoveRequest().Orders;
        IScreen input = screen;
        screen.OnKeyDown(Key.ShiftLeft, KeyModifiers.Shift, false);
        var trial = scene.Frame.SecondTurn!.SelectedOrder!;
        Assert.Equal(first.Path[^1], trial.Path[0]);
        Assert.Equal(first.Order.Speed, trial.Order.Speed);
        Assert.Equal(0, trial.Order.Turn);
        screen.OnKeyDown(Key.Up, KeyModifiers.Shift, false);
        screen.OnKeyDown(Key.Right, KeyModifiers.Shift, false);
        var edited = scene.Frame.SecondTurn!.SelectedOrder!;
        Assert.True(edited.MaximumTurn <= trial.MaximumTurn);
        Assert.True(edited.Order.Turn > 0);
        Assert.Equal(original.ToArray(), screen.BuildMoveRequest().Orders.ToArray());
        input.OnKeyUp(Key.ShiftLeft);
        Assert.Null(scene.Frame.SecondTurn);
        Assert.Equal(first, scene.Frame.Movement!.SelectedOrder);
        screen.OnKeyDown(Key.ShiftRight);
        Assert.NotNull(scene.Frame.SecondTurn);
        screen.OnInputReset();
        Assert.Null(scene.Frame.SecondTurn);
        screen.OnKeyDown(Key.ShiftLeft);
        screen.OnKeyDown(Key.Tab, KeyModifiers.Shift, false);
        Assert.Null(scene.Frame.SecondTurn);
        Assert.Equal(scene.Frame.Movement!.Orders[^1].Unit.Id, scene.Frame.Movement.Selected);
        Assert.Equal(original.ToArray(), screen.BuildMoveRequest().Orders.ToArray());
    }
}
