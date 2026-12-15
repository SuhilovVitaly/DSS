using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

/// <summary>Scratch paints for one synchronous battle draw. Other screens still own their individual paints.</summary>
internal sealed class BattleFramePaints : IDisposable
{
    [ThreadStatic] private static BattleFramePaints? _current;
    private readonly BattleFramePaints? _previous;
    private SKPaint? _regular, _bold, _line, _box;

    internal BattleFramePaints()
    {
        _previous = _current;
        _current = this;
    }

    internal readonly ref struct Lease(SKPaint paint, bool owned)
    {
        public SKPaint Paint { get; } = paint;
        public void Dispose()
        {
            if (owned) Paint.Dispose();
        }
    }

    internal static Lease Text(float size, bool bold)
    {
        if (_current is not { } frame) return new(BattleTypography.TextPaint(size, bold), true);
        ref var paint = ref (bold ? ref frame._bold : ref frame._regular);
        paint ??= BattleTypography.TextPaint(size, bold);
        paint.TextSize = size;
        paint.TextAlign = SKTextAlign.Left;
        return new(paint, false);
    }

    internal static Lease Line(SKColor color, float width)
    {
        var paint = _current is { } frame ? frame._line ??= NewLine() : NewLine();
        paint.Color = color;
        paint.StrokeWidth = width;
        return new(paint, _current is null);

        static SKPaint NewLine() => new() { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeCap = SKStrokeCap.Round };
    }

    internal static Lease Box(SKColor fill)
    {
        var paint = _current is { } frame ? frame._box ??= new SKPaint() : new SKPaint();
        paint.IsAntialias = true;
        paint.Color = fill;
        paint.Style = SKPaintStyle.Fill;
        return new(paint, _current is null);
    }

    public void Dispose()
    {
        _current = _previous;
        _regular?.Dispose();
        _bold?.Dispose();
        _line?.Dispose();
        _box?.Dispose();
    }
}
