using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal sealed class CampaignFinaleScreen(DemoFinaleSnapshot result) : IScreen
{
    private bool _hover;
    internal SKRect MenuBounds { get; private set; }
    public bool IsOpaque => true;
    public void OnActivated() { _hover = false; }
    public void OnDeactivated() { }
    public ScreenEvent OnMouseWheel(float x, float y, float delta) => ScreenEvent.None;
    public bool OnMouseMove(float x, float y) => _hover = MenuBounds.Contains(x, y);
    public ScreenEvent OnMouseDown(float x, float y, MouseButton button) =>
        button == MouseButton.Left && MenuBounds.Contains(x, y) ? ScreenEvent.MainMenu : ScreenEvent.None;
    public ScreenEvent OnKeyDown(Key key) => key is Key.Enter or Key.Space ? ScreenEvent.MainMenu : ScreenEvent.None;
    public void Render(SKCanvas canvas, int width, int height)
    {
        canvas.Clear(SKColors.Black);
        float scale = (float)PyMath.Max(.01f, PyMath.Min(1, PyMath.Min((width - 16) / 680d, (height - 16) / 430d)));
        float x = (width - 680 * scale) * .5f, y = (height - 430 * scale) * .5f;
        var panel = new SKRect(x, y, x + 680 * scale, y + 430 * scale);
        GenericWindowTypeA.Draw(canvas, panel);
        using var paint = new SKPaint { IsAntialias = true, Color = MenuStyle.ColorText, Typeface = MenuStyle.TextStatus.Typeface };
        float top = y + 57 * scale;
        void Line(string value, float size, float advance)
        {
            paint.TextSize = size * scale;
            float available = panel.Width - 72 * scale;
            float measured = paint.MeasureText(value);
            if (measured > available) paint.TextSize *= (float)((double)available / measured);
            canvas.DrawText(value, x + 36 * scale, top, paint);
            top += advance * scale;
        }
        Line(Localization.Get(result.NarrativeTextKey ?? CaptainFinalePresentation.OutcomeKey(result.Outcome)), 26, 40);
        Line(Localization.Get("Demo.Captain.Results"), 18, 34);
        foreach (var line in CaptainFinalePresentation.Rows(result)) Line(line, 16, 30);
        MenuBounds = new(x + 36 * scale, panel.Bottom - 73 * scale, panel.Right - 36 * scale, panel.Bottom - 28 * scale);
        GenericButtonTypeA.Draw(canvas, MenuBounds, Localization.Get("ShipDestroyed.MainMenu"), _hover ? ButtonState.Hovered : ButtonState.Normal);
    }
}
