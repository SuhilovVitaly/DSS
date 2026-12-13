using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

public sealed class BattleFramePaintsTests
{
    [Fact]
    public void FrameAndStandaloneDrawingHaveIdenticalPixels()
    {
        using var expected = new SKBitmap(300, 200);
        using var actual = new SKBitmap(expected.Info);
        using (var canvas = new SKCanvas(expected)) Draw(canvas);
        using (var canvas = new SKCanvas(actual))
        using (new BattleFramePaints()) Draw(canvas);

        Assert.True(expected.GetPixelSpan().SequenceEqual(actual.GetPixelSpan()));
    }

    [Fact]
    public void NestedFramesRestoreOuterPaintAndReleaseHandlesOnFailure()
    {
        using var outer = new BattleFramePaints();
        using var original = BattleFramePaints.Text(11, false);
        SKPaint? inner = null;
        Assert.Throws<InvalidOperationException>(void () =>
        {
            using var scope = new BattleFramePaints();
            using var paint = BattleFramePaints.Text(12, false);
            inner = paint.Paint;
            throw new InvalidOperationException();
        });

        Assert.NotSame(original.Paint, inner);
        Assert.Equal(IntPtr.Zero, inner!.Handle);
        using var restored = BattleFramePaints.Text(13, false);
        Assert.Same(original.Paint, restored.Paint);
        Assert.Equal(13, restored.Paint.TextSize);
        Assert.NotEqual(IntPtr.Zero, restored.Paint.Handle);
    }

    [Fact]
    public void RepeatedDrawsUseLessManagedMemoryWithinFrame()
    {
        using var bitmap = new SKBitmap(300, 200);
        using var canvas = new SKCanvas(bitmap);
        Draw(canvas);
        using (new BattleFramePaints()) Draw(canvas);
        long individual = Measure(canvas);
        using var paints = new BattleFramePaints();
        long shared = Measure(canvas);
        Assert.True(shared < individual / 2, $"Stand-alone {individual} B vs shared {shared} B");
    }

    private static long Measure(SKCanvas canvas)
    {
        long start = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 30; ++i) Draw(canvas);
        return GC.GetAllocatedBytesForCurrentThread() - start;
    }

    private static void Draw(SKCanvas canvas)
    {
        canvas.Clear(SKColors.Black);
        BattleDesign.Round(canvas, new(4, 4, 296, 196), SKColors.Navy, SKColors.White, 4);
        BattleDesign.Round(canvas, new(9, 9, 291, 191), SKColors.Teal);
        BattleDesign.Stroke(canvas, new(10, 14), new(200, 25), SKColors.Red, 3, [4, 5]);
        BattleDesign.Stroke(canvas, new(10, 44), new(270, 36), SKColors.Yellow, 1);
        BattleDesign.T(canvas, "Результат", 250, 90, 16, SKColors.Blue, true, SKTextAlign.Right);
        BattleDesign.T(canvas, "Ход 13", 155, 120, 18, SKColors.White, false, SKTextAlign.Center);
        float width = BattleDesign.Measure("Иван", 12, true);
        BattleDesign.T(canvas, "Иван", 150 - width, 140, 12, SKColors.Green, true);
        BattleDesign.T(canvas, "Пилот", 15, 164, 10, SKColors.Black);
    }
}
