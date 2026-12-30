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
        Update(input.AtMs);
        if (Contact != null) return;
        if (Inputs.Count >= DockMotion.MaxInputs)
        {
            Contact = new(Pose, "invalid", "gate");
            return;
        }
        Pose = _last = DockMotion.Apply(permit, _last, input);
        Inputs.Add(input);
    }
    internal void Update(long elapsed)
    {
        if (!Started || Contact != null) return;
        // A late frame may still contain a valid crossing at the deadline.
        long until = Math.Min(elapsed, DockMotion.MaxElapsedMs);
        if (DockMotion.Crossing(permit, _last, until) != null || elapsed > until)
        {
            Contact = DockMotion.Evaluate(permit, [.. Inputs], until);
            if (Contact.Status == "flying") Contact = new(Pose, "invalid", "gate");
            Pose = Contact.Pose;
            return;
        }
        Pose = DockMotion.Advance(permit, _last, elapsed);
    }
    internal DockResult? Contact { get; private set; }
    private const int SealMs = 1450;
    private long? _shownAt;
    internal int LocksShown { get; private set; }
    internal long PresentContact(long now)
    {
        if (Contact == null) return 0;
        // Simulation time fixes the pose. Visible time starts with the first contact frame.
        _shownAt ??= now;
        long age = now - _shownAt.Value;
        if (Contact.Status == "lock" && LocksShown < 3 && age >= (LocksShown + 1) * 370)
            LocksShown++;
        return age;
    }

    private bool _reported;
    internal DockRequest? Finish(long? now = null)
    {
        if (_reported || Contact?.Status != "lock" || LocksShown != 3 ||
            _shownAt is not long start || (now ?? _clock.ElapsedMilliseconds) - start < SealMs) return null;
        _reported = true;
        return new("finish", permit.AttemptId, [.. Inputs]);
    }
    internal void KeyDown(Key key)
    {
        if (!_controls.Down(key)) return;
        if (key == Key.H) Help = !Help;
        if (DockControls.Action(key) is { } action) Pulse(action);
        if (key is >= Key.Number1 and <= Key.Number6) Call(key - Key.Number1 + 1);
    }
    internal DockRequest? Decision(SKPoint point, bool rejected = false, long? now = null)
    {
        if (Math.Abs(point.X - 450) > 164) return null;
        // A click on the previous frame cannot cancel a lock or select an unseen impact action.
        if (Started && Contact == null) Update(now ?? _clock.ElapsedMilliseconds);
        if (Contact != null && _shownAt == null) return null;
        if (Math.Abs(point.Y - 238) < 19 && Contact?.Status is "impact" or "invalid") return new("retry", permit.AttemptId, []);
        if (Math.Abs(point.Y - (Started && Contact == null ? 122 : Contact == null ? 192 : 300)) < 19 && (Contact?.Status != "lock" || rejected)) return new("cancel", permit.AttemptId, []);
        return null;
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
    internal void Draw(SKCanvas canvas, int w, int h, SKBitmap? portrait, string name, string? error = null)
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
        bool answering = !Started || _clock.ElapsedMilliseconds < _replyUntil;
        if (answering || Help && Contact == null && DockGuidance.Read(permit, Pose).Alert != null)
            Label(canvas, -357, 303, T(answering ? Reply : "assigned").Replace("{dock}", (answering ? _call : permit.Dock).ToString("00")), 19, Mint, 340);
        else if (Help && Contact == null) Label(canvas, -357, 303, DockGuidance.Read(permit, Pose).Advice(permit, Pose), 19, Mint, 340);
        if (!Started) Label(canvas, 460, 290, T("start"), 26, Mint, 300);
        else if (Contact == null) DockControls.Draw(canvas, Pose.V10, DockMotion.RelativeSpin(permit, Pose) == 0);
        if (Contact == null) DockInstruments.Draw(canvas, permit, Pose, Started);
        long age = PresentContact(_clock.ElapsedMilliseconds);
        if (Contact is { Status: "impact" or "invalid" } hit) DockImpact.Draw(canvas, hit, age, permit.Dock);
        if (Contact?.Status != "lock" || error != null) Label(canvas, 450, Contact == null ? Started ? 122 : 192 : 300, (Contact == null ? "" : "2 · ") + T("exit"), 22, Gold, 328);
        if (Contact?.Status == "lock" && error == null)
        {
            Label(canvas, 0, 0, age < SealMs || LocksShown < 3 ? T("seal").Replace("{count}", LocksShown.ToString()) : T("pending"), 23, Mint, 360);
            p.Style = SKPaintStyle.Fill;
            for (int j = 0; j < 3; j++)
            {
                p.Color = j < LocksShown ? Mint : Gold;
                canvas.DrawRoundRect(SKRect.Create(-68 + j * 50, 30, 36, 8), 3, 3, p);
            }
        }
        if (error != null) Label(canvas, 0, 126, T(error == "send_failed" ? "write" : "expired"), 23, Gold, 410);
        canvas.Restore();
    }
}
