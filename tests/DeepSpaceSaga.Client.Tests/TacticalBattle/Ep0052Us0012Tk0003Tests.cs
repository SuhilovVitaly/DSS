using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.Tests.TacticalBattle.View;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0012Tk0003Tests
{
    [Fact]
    public async Task ApproachControls()
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var screen = scene.Screen;
        using var image = scene.Render();
        var rect = screen.Layout.Rects["button:approach"];
        screen.OnMouseDown(rect.MidX * 1.5f, rect.MidY * 1.5f, MouseButton.Left);
        Assert.True(screen.Approaching);
        var before = screen.Flow.State!;
        using var redraw = scene.Render();
        Assert.Same(before, screen.Flow.State);
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Enter));
        await scene.Fixture.Window.AdvanceApproachAsync();
        Assert.Equal(before.Revision + 1, screen.Flow.State!.Revision);
        await scene.Fixture.Window.AdvanceApproachAsync();
        Assert.Equal(before.Revision + 1, screen.Flow.State!.Revision);
        using var moving = scene.Render();
        screen.OnMouseDown(rect.MidX * 1.5f, rect.MidY * 1.5f, MouseButton.Left);
        Assert.False(screen.Approaching);
        scene.Fixture.FinishPresentation();
        screen.CaptureFrame(1920, 1080);
        screen.OnKeyDown(Key.Right);
        if (screen.Movement.SelectedOrder!.Order == screen.Movement.SelectedOrder.Suggestion) screen.OnKeyDown(Key.Left);
        using var edited = scene.Render();
        Assert.DoesNotContain("button:approach", screen.Layout.Rects.Keys);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task CarrierAttackStops(bool absorbed)
    {
        await using var scene = await Ep0019Scenes.Create("1-move-no-hover");
        var f = scene.Frame; var b = f.Battle; var m = f.Movement!;
        var ctl = new ApproachController(); ctl.Start(b, m); ctl.Reserve(b, m);
        var carrier = b.Units.Single(u => u.Side == b.PlayerSide && u.Kind == TacticalUnitKind.Carrier);
        var hit = new TacticalShotSnapshot(b.Turn, "a", carrier.Id, default, default, .4, false, 0, false, false, false) { Absorbed = absorbed };
        var after = b with { Turn = b.Turn + 1, Revision = b.Revision + 1, FireSkipped = true, Shots = [hit] };
        ctl.Observe(new(ctl.Pending!.CommandId, true, default, after.Phase, after, []));
        Assert.False(ctl.Reserve(after, m)); Assert.False(ctl.Active);
    }
}
