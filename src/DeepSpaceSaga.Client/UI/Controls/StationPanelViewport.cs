using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Controls;

/// <summary>Fit the fixed station panel into the current drawable, using the same units for input and paint.</summary>
internal sealed class StationPanelViewport
{
    private float _scale = 1;
    internal void Fit(SKCanvas canvas, ref int width, ref int height, float panelWidth, float panelHeight)
    {
        _scale = Math.Min(1, Math.Min(Math.Max(1, width) / panelWidth, Math.Max(1, height) / panelHeight));
        canvas.Scale(_scale);
        width = (int)Math.Round(width / _scale);
        height = (int)Math.Round(height / _scale);
    }

    internal void ToPanel(ref float x, ref float y)
    {
        x /= _scale;
        y /= _scale;
    }
}
