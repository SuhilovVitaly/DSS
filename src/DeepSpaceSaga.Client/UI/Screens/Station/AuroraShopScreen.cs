using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Station;

internal sealed partial class AuroraShopScreen(GameSessionHandle session, string initial) : IScreen
{
    private string _section = initial;
    private readonly List<(SKRect Rect, Action Click)> _buttons = [];
    private SKRect _bounds;
    private bool _close;
    private float _x, _y;

    internal static string? Entry(AuroraOpeningSnapshot? opening) =>
        opening is { Phase: "freeport", FreeportSection: "orders" or "shop" } ? opening.FreeportSection : null;

    private static string L(string key) => Localization.Get("Aurora." + key);
    private void Button(SKCanvas canvas, SKRect bounds, string text, Action click, bool enabled = true)
    {
        if (enabled) _buttons.Add((bounds, click));
        GenericButtonTypeA.Draw(canvas, bounds, ControlText.Ellipsize(text, bounds.Width - 24, MenuStyle.TextButton),
            !enabled ? ButtonState.Disabled : bounds.Contains(_x, _y) ? ButtonState.Hovered : ButtonState.Normal);
    }

    public void Render(SKCanvas canvas, int width, int height)
    {
        _buttons.Clear();
        var snapshot = session.Buffer.Latest?.Snapshot;
        float x = width / 2f - 505, y = height / 2f - 320;
        _bounds = SKRect.Create(x, y, 1010, 640);
        canvas.DrawColor(new SKColor(0, 0, 0, 145));
        TabletopStyle.Panel(canvas, _bounds);
        void Label(int offset, string value) => TabletopStyle.Label(canvas, SKRect.Create(x + 26, y + offset, 958, 34),
            ControlText.Ellipsize(value, 942, MenuStyle.TextStatus), MenuStyle.TextStatus);
        Label(14, $"Aurora   ·   {L(_section)}   ·   {snapshot?.PlayerCredits:N0} ₮");
        Label(50, L("goal"));
        Label(84, L("rescue"));
        Button(canvas, SKRect.Create(x + 24, y + 570, 300, 46), L("orders"), () => _section = "orders");
        Button(canvas, SKRect.Create(x + 354, y + 570, 300, 46), L("shop"), () => _section = "shop",
            snapshot?.Objects.Any(o => o.ObjectId == snapshot.PlayerShipObjectId && o.IsDocked) == true);
        Button(canvas, SKRect.Create(x + 684, y + 570, 300, 46), L("back"), () => _close = true);
        Label(286, L("empty"));
    }

    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (button != MouseButton.Left) return ScreenEvent.None;
        if (!_bounds.Contains(x, y)) return ScreenEvent.CloseContracts;
        _buttons.FirstOrDefault(b => b.Rect.Contains(x, y)).Click?.Invoke();
        return _close ? ScreenEvent.CloseContracts : ScreenEvent.None;
    }

    public bool OnMouseMove(float x, float y) { _x = x; _y = y; return true; }
    public ScreenEvent OnMouseWheel(float x, float y, float delta) => ScreenEvent.None;
    public ScreenEvent OnKeyDown(Key key) => key == Key.Escape ? ScreenEvent.CloseContracts : ScreenEvent.None;
    public void OnActivated() { }
    public void OnDeactivated() { }
}
