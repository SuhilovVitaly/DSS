using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public sealed class IdleDroneBobTests
{
    [Fact]
    public async Task UntouchedOwnDronesBobVerticallyDuringMovePhase()
    {
        await using var fixture = await BattleNavigationTests.Fixture.Create();
        var screen = await Start(fixture);
        long clock = 0;
        screen.ClockMilliseconds = () => clock;
        var frame = screen.CaptureFrame(1280, 720)!;
        var movement = Assert.IsType<TacticalMovementFrame>(frame.Movement);
        Assert.True(movement.Orders.Length >= 2);
        var orders = movement.Orders.SetItem(0, movement.Orders[0] with { Touched = true });
        frame = frame with { Movement = movement with { Orders = orders } };
        var touched = orders[0].Unit;
        var idle = orders[1].Unit;

        float min = float.MaxValue, max = float.MinValue;
        for (long t = 0; t <= 5000; t += 20)
        {
            var at = frame with { ClockMilliseconds = t };
            Assert.Equal(SkiaSharp.SKPoint.Empty, TacticalBattleMapRenderer.IdleBobOffset(at, touched));
            var offset = TacticalBattleMapRenderer.IdleBobOffset(at, idle);
            Assert.Equal(0, offset.X);
            min = Math.Min(min, offset.Y); max = Math.Max(max, offset.Y);
        }
        Assert.InRange(max, 2.2f, 2.4f);
        Assert.InRange(-min, 2.2f, 2.4f);

        // Smooth: one 16 ms frame moves the drone by well under a pixel.
        float step = Math.Abs(TacticalBattleMapRenderer.IdleBobOffset(frame with { ClockMilliseconds = 616 }, idle).Y -
            TacticalBattleMapRenderer.IdleBobOffset(frame with { ClockMilliseconds = 600 }, idle).Y);
        Assert.InRange(step, 0f, .5f);

        var enemy = frame.Battle.Units.First(u => u.Side != frame.Battle.PlayerSide && u.Kind == TacticalUnitKind.Drone);
        Assert.Equal(SkiaSharp.SKPoint.Empty, TacticalBattleMapRenderer.IdleBobOffset(frame with { ClockMilliseconds = 600 }, enemy));
        Assert.Equal(SkiaSharp.SKPoint.Empty,
            TacticalBattleMapRenderer.IdleBobOffset(frame with { Movement = null, ClockMilliseconds = 600 }, idle));
    }

    private static async Task<TacticalBattleScreen> Start(BattleNavigationTests.Fixture fixture)
    {
        await fixture.Route(ScreenEvent.OpenTacticalBattle);
        var setup = Assert.IsAssignableFrom<TacticalBattleModalScreen>(fixture.Screens.Current);
        await setup.Flow.OptionsTask!;
        await fixture.Route(ScreenEvent.StartTacticalBattle);
        return Assert.IsType<TacticalBattleScreen>(fixture.Screens.Current);
    }
}
