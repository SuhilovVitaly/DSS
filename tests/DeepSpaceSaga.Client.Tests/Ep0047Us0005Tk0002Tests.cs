using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.Tests.TacticalBattle;
using DeepSpaceSaga.Client.UI.Screens;
using Silk.NET.Input;
using SkiaSharp;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0005Tk0002Tests
{
    [Fact]
    public async Task HidesCarrierActions()
    {
        await using var f = await BattleNavigationTests.Fixture.Create();
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        var buffer = f.Handle.Buffer;
        var original = buffer.Latest!.Snapshot;
        var id = original.PlayerShipObjectId!;
        var s = new CarrierOperationsSnapshot(id, "ship.rescue-shuttle", "Rescue", 1, 60, 60, false);
        f.Game.Render(canvas, 1280, 720);
        var rect = f.Game.TacticalBattleEntryBounds;
        Assert.False(rect.IsEmpty);
        buffer.Update(original with { SnapshotSequence = original.SnapshotSequence + 1000, CarrierOperations = s });
        Assert.NotEqual(ScreenEvent.OpenTacticalBattle, f.Game.OnMouseDown(rect.MidX, rect.MidY, MouseButton.Left));
        await f.PressKey(Key.F8);
        Assert.Same(f.Game, f.Screens.Current);
        f.Game.Render(canvas, 1280, 720);
        Assert.Empty(f.Game.TacticalBattleHint);
        Assert.True(f.Game.TacticalBattleEntryBounds.IsEmpty);
        Assert.Equal(0, f.Proxy.Starts);
        buffer.Update(original with { SnapshotSequence = original.SnapshotSequence + 1001 });
        f.Game.Render(canvas, 1280, 720);
        Assert.False(f.Game.TacticalBattleEntryBounds.IsEmpty);
    }
}
