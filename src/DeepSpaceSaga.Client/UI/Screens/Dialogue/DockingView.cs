using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal sealed class DockingView(DockPermit permit)
{
    internal DockPermit Permit => permit;
    internal static readonly SKColor Mint = new(0xff70fcd4), Gold = new(0xffffc571);
    internal static string T(string key) => Localization.Get("Aurora.Sight." + key);
    internal static void Label(SKCanvas canvas, float x, float y, string text, float size, SKColor color, float width)
    {
        using var p = new SKPaint { IsAntialias = true, Color = new SKColor(0xf0081726), TextSize = size, TextAlign = SKTextAlign.Center };
        canvas.DrawRoundRect(SKRect.Create(x - width / 2, y - size * .8f, width, size * 1.6f), 4, 4, p);
        if (text.Any(char.IsDigit))
        {
            char separator = T("m") == "м" ? ',' : '.';
            for (int i = 1; i < text.Length - 1; i++)
                if (text[i] is '.' or ',' && char.IsDigit(text[i - 1]) && char.IsDigit(text[i + 1])) text = text[..i] + separator + text[(i + 1)..];
        }
        p.Color = color;
        p.TextSize *= Math.Min(1, (width - 10) / Math.Max(1, p.MeasureText(text)));
        canvas.DrawText(text, x, y - (p.FontMetrics.Ascent + p.FontMetrics.Descent) / 2, p);
    }
    internal bool Started { get; private set; }
    private DockPose _last = DockMotion.Start(permit);
    internal DockPose Pose { get; private set; } = DockMotion.Start(permit) with { V10 = 0, Angle = 0 };
    internal DockStation Station => Started ? DockInstruments.Project(permit, Pose) : new(permit, 0, 0, Math.Min(25, 560f / (5.8f * Math.Max(permit.Dock - 1, 6 - permit.Dock) + 3)), 0);
    internal bool Help { get; private set; } = true;
    private long _replyUntil;
    private void Call(int n) { _call = n; _replyUntil = _clock.ElapsedMilliseconds + 1600; }
    private int _call = permit.Dock;
    internal string Reply => Station.Status(_call);
    private static float Scale(int w, int h) => Math.Min(w / 1280f, h / 720f);
    internal static SKPoint Point(float x, float y, int w, int h) => new((x - w / 2f) / Scale(w, h), (y - h / 2f) / Scale(w, h));
    private readonly DockControls _controls = new();
    private readonly System.Diagnostics.Stopwatch _clock = new();
    internal void Reset() { _controls.Reset(); _clock.Stop(); }
    internal void Resume() { if (Started) _clock.Start(); }
    internal void Up(Key key) => _controls.Up(key);
    internal void Release() => _controls.Release();
    internal void Move(SKPoint p) { if (Started && _controls.Slide(p) is int tick) Pulse("set", tick); }
    internal List<DockInput> Inputs { get; } = [];
    private void Pulse(string action, int? tick = null)
    {
        if (!Started)
        {
            if (action == "stop") { Started = true; Pose = _last; _clock.Start(); }
            return;
        }
        Record(new(_clock.ElapsedMilliseconds, action, tick));
    }
    internal void Record(DockInput input)
    {
        Pose = _last = DockMotion.Apply(permit, _last, input);
        Inputs.Add(input);
    }
    internal void Update(long elapsed)
    {
        if (Started) Pose = DockMotion.Advance(permit, _last, elapsed);
    }
    internal void KeyDown(Key key)
    {
        if (!_controls.Down(key)) return;
        if (key == Key.H) Help = !Help;
        if (DockControls.Action(key) is { } action) Pulse(action);
        if (key is >= Key.Number1 and <= Key.Number6) Call(key - Key.Number1 + 1);
    }
    internal void Click(SKPoint point)
    {
        if (Math.Abs(point.X + 495) < 115 && Math.Abs(point.Y - 205) < 18) { Help = !Help; return; }
        if (Started)
        {
            foreach (var b in DockControls.Buttons) if (Math.Abs(point.X - b.X) < b.Width / 2 && Math.Abs(point.Y - b.Y) < 18) { Pulse(b.Action); return; }
            if (_controls.Slide(point, true) is int tick) { Pulse("set", tick); return; }
        }
        if (!Started && Math.Abs(point.X - 460) < 150 && Math.Abs(point.Y - 290) < 29) Pulse("stop");
        else if (Station.Hit(point) is > 0 and var n) Call(n);
    }
    internal void Draw(SKCanvas canvas, int w, int h, SKBitmap? portrait, string name)
    {
        canvas.Clear(new SKColor(0xff040b16));
        canvas.Save();
        canvas.Translate(w / 2f, h / 2f);
        canvas.Scale(Scale(w, h));
        using var p = new SKPaint { Color = new SKColor(0xff859cb7), IsAntialias = true };
        for (int i = 1; i < 380; i++) canvas.DrawCircle(i * 7919 % 2101 - 1050, i * i * 13 % 727 - 363, i % 4 * .38f, p);
        Update(_clock.ElapsedMilliseconds);
        Station.Draw(canvas);
        p.Style = SKPaintStyle.Stroke; p.StrokeWidth = 1.5f;
        canvas.DrawCircle(0, 0, 212, p);
        for (int i = 0; i < 120; i++)
        {
            canvas.DrawLine(0, 212, 0, i % 5 == 0 ? 198 : 207, p);
            if (i % 30 == 0) canvas.DrawLine(0, 10, 0, 37, p);
            canvas.RotateDegrees(3);
        }
        Label(canvas, 0, -288, T("assigned").Replace("{dock}", permit.Dock.ToString("00")), 23, Mint, 344);
        if (portrait != null) canvas.DrawBitmap(portrait, SKRect.Create(-620, 242, 84, 96));
        Label(canvas, -357, 265, name, 17, Gold, 340);
        Label(canvas, -495, 205, "H · " + T("help") + (Help ? "  ●" : "  ○"), 18, Help ? Mint : Gold, 230);
        Label(canvas, -286, 205, T("menu"), 17, SKColors.White, 157);
        if (!Started || _clock.ElapsedMilliseconds < _replyUntil)
            Label(canvas, -357, 303, T(Reply).Replace("{dock}", _call.ToString("00")), 19, Mint, 340);
        else if (Help) Label(canvas, -357, 303, DockGuidance.Read(permit, Pose).Advice(permit, Pose), 19, Mint, 340);
        if (!Started) Label(canvas, 460, 290, T("start"), 26, Mint, 300);
        else DockControls.Draw(canvas, Pose.V10);
        DockInstruments.Draw(canvas, permit, Pose, Started);
        canvas.Restore();
    }
}
