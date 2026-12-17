using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal sealed class SabotageStoryboard(SKBitmap strip) : IDisposable
{
    internal static SKRect Button(int w, int h) => ComicPanel.Screen(ComicPanel.Button(0, 1), w, h);

    internal ComicPanel.Page Draw(SKCanvas canvas, int w, int h, string frame, SKBitmap? portrait, string? name,
        string speech, string action, ButtonState state, string? error = null, int offset = 0)
    {
        int column = frame switch { "captive" => 0, "explosion" => 1, "escape" => 2, _ => throw new InvalidDataException(frame) };
        canvas.Clear(new SKColor(6, 12, 19));
        return ComicPanel.Draw(canvas, w, h, "solo", strip, new(column == 0 ? portrait : null, name), default,
            speech, offset, [new(action, state == ButtonState.Disabled, state == ButtonState.Hovered)],
            error, SKRect.Create(column * 1280, 0, 1280, 720));
    }

    public void Dispose() => strip.Dispose();
}
