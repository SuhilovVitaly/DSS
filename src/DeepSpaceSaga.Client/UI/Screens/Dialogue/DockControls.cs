using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal sealed class DockControls
{
    private readonly HashSet<Key> _held = [];
    private bool _drag;
    private int? _tick;
    internal static string? Action(Key key) => key switch
    {
        Key.A or Key.Left => "a",
        Key.D or Key.Right => "d",
        Key.W or Key.Up => "w",
        Key.S or Key.Down => "s",
        Key.B or Key.Minus or Key.KeypadSubtract => "b",
        Key.F or Key.Equal or Key.KeypadAdd => "f",
        Key.Q => "q",
        Key.E => "e",
        Key.C => "c",
        Key.Space => "stop",
        _ => null
    };
    internal bool Down(Key key) => _held.Add(key);
    internal void Up(Key key) => _held.Remove(key);
    internal void Release() { _drag = false; _tick = null; }
    internal void Reset() { _held.Clear(); Release(); }

    internal static readonly (string Action, string Text, float X, float Y, float Width)[] Buttons = [
        ("a","A ←",251,234,68),("d","D →",401,234,68),("w","W ↑",326,194,68),("s","S ↓",326,234,68),
        ("q","Q −1°",480,194,68),("e","E +1°",565,194,68),("c","sync",523,234,153),
        ("b","B −",253,278,72),("f","F +",578,278,72),("stop","stop",313,326,190),("capture","capture",517,326,194)];
    internal int? Slide(SKPoint point, bool begin = false)
    {
        if (begin) _drag = Math.Abs(point.Y - 278) <= 19 && Math.Abs(point.X - 415) <= 120;
        if (!_drag) return null;
        int next = Math.Clamp((int)MathF.Round((point.X - 305) / 5.5f) - 10, -10, 30);
        if (next == _tick) return null;
        _tick = next; return next;
    }
    internal static void Draw(SKCanvas c, int speed, bool matched)
    {
        foreach (var b in Buttons) DockingView.Label(c, b.X, b.Y, b.Action == "c" ? DockingView.T(matched ? "unspin" : "sync") :
                b.Text == b.Action ? DockingView.T(b.Text) : b.Text, 21, DockingView.Mint, b.Width);
        using var paint = new SKPaint { Color = DockingView.Mint, StrokeWidth = 3, IsAntialias = true };
        c.DrawLine(305, 278, 525, 278, paint);
        for (int i = 0; i <= 40; i += 5) c.DrawLine(305 + i * 5.5f, 272, 305 + i * 5.5f, 284, paint);
        paint.Color = DockingView.Gold;
        c.DrawCircle(305 + (speed + 10) * 5.5f, 278, 9, paint);
    }
}
