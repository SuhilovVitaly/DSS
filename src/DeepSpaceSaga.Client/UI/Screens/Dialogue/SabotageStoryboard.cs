using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal sealed class SabotageStoryboard(SKBitmap strip) : IDisposable
{
    private static float Scale(int w, int h) => Math.Min(w / 1280f, h / 880f);
    private static readonly SKRect Advance = new(980, 768, 1248, 834);
    internal static SKRect Button(int w, int h)
    {
        float s = Scale(w, h), x = (w - 1280 * s) / 2, y = (h - 880 * s) / 2;
        return new(x + Advance.Left * s, y + Advance.Top * s, x + Advance.Right * s, y + Advance.Bottom * s);
    }

    internal void Draw(SKCanvas canvas, int w, int h, string frame, SKBitmap? portrait, string? name, string speech, string action, ButtonState state, string? error = null)
    {
        int column = frame switch { "captive" => 0, "explosion" => 1, "escape" => 2, _ => throw new InvalidDataException(frame) };
        float s = Scale(w, h);
        using var saved = new SKAutoCanvasRestore(canvas);
        canvas.Clear(new SKColor(6, 12, 19));
        canvas.Translate((w - 1280 * s) / 2, (h - 880 * s) / 2);
        canvas.Scale(s);
        using var paint = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.Medium, Typeface = MenuStyle.TypefaceBold };
        canvas.DrawBitmap(strip, SKRect.Create(column * 1280, 0, 1280, 720), SKRect.Create(1280, 720), paint);
        if (column == 0 && portrait != null)
        {
            float factor = Math.Min(535f / portrait.Width, 680f / portrait.Height);
            canvas.DrawBitmap(portrait, SKRect.Create(0, 720 - portrait.Height * factor, portrait.Width * factor, portrait.Height * factor), paint);
        }
        paint.Color = new(239, 185, 93);
        canvas.DrawRect(0, 720, 1280, 3, paint);
        paint.TextSize = 23;
        canvas.DrawText(name ?? "", 32, 755, paint);
        paint.Color = new(243, 238, 228);
        paint.TextSize = 28;
        float y = 797;
        foreach (var line in ControlText.Wrap(speech, 910, paint)) { canvas.DrawText(line, 32, y, paint); y += paint.FontSpacing; }
        GenericButtonTypeA.Draw(canvas, Advance, action, state);
        if (error != null) { paint.TextSize = 17; paint.Color = TabletopStyle.Danger; canvas.DrawText(error, 32, 871, paint); }
    }
    public void Dispose() => strip.Dispose();
}
