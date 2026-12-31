using DeepSpaceSaga.Client.UI.Portraits;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Client.UI.Screens.Tutorial;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

/// <summary>The map uses the battle comms controls, but actual flight state drives the lesson.</summary>
internal sealed class DockingTutorial : IDisposable
{
    private static readonly TutorialLimits Limits = new();
    private static readonly TutorialOfficer Dispatch = new("Aurora.Dock.OperatorName",
        "Dialogue.Duty.DockOperator", "asset:dispatch", "dispatch");
    private readonly TutorialCommsPanel _panel = new();
    private readonly TutorialJournal _journal = new();
    private readonly BattleLayout _layout = new();
    private readonly List<TutorialStep> _heard = [];
    private readonly string? _settings;
    internal TutorialOfficer Operator { get; private set; } = Dispatch;
    internal SKBitmap? Portrait { get; private set; }
    private TutorialLine? _line;
    private long _now;
    private bool _collapsed;
    private float _left, _top, _designWidth, _scale = 1;
    private const float PanelTop = TutorialCommsPanel.Bottom - TutorialCommsPanel.Height;
    private const float JournalShift = TutorialCommsPanel.Height + TutorialJournal.Height + 12;

    internal DockingTutorial(string? settings) => _settings = settings;

    internal void Activate(ObjectMotionSnapshot? station)
    {
        // A declined request closes the dialogue and restores this same step.
        if (Step == "Request") Update(null, _now);
        if (_settings != null) Enabled = TutorialHintsPreference.Read(_settings);
        // A station signal can precede the known station's crew data. Use Aurora's dialogue asset then.
        var speaker = station == null ? Dispatch : Dispatch with
        {
            NameKey = station.DockOperatorDisplayName is null or "Marina Ayala"
                ? Dispatch.NameKey : station.DockOperatorDisplayName,
            Portrait = station.DockOperatorPortraitImage ?? Dispatch.Portrait,
            PortraitKey = station.ObjectId
        };
        if (Operator == speaker && Portrait != null) return;
        Operator = speaker;
        Portrait?.Dispose();
        string path = speaker.Portrait;
        Portrait = path.StartsWith("asset:", StringComparison.Ordinal)
            ? ScenarioResources.Current?.Copy(path)
            : DialoguePortraitComposer.Compose(path, DialoguePortraitComposer.SexFor(path), speaker.PortraitKey);
    }

    internal bool Enabled { get; private set; } = true;
    internal bool Expanded => _line != null && Enabled && !_collapsed;
    internal bool JournalOpen => _journal.IsOpen;
    internal string? Step => _line?.Step.Id;
    internal SKRect Bounds(string key)
    {
        if (!_layout.Rects.TryGetValue("tutorial:" + key, out var r)) return SKRect.Empty;
        if (key is "highlight" or "arrow") return r;
        if (key is "journal" or "journal-close") r.Offset(0, JournalShift);
        return SKRect.Create(_left + (r.Left - TutorialCommsPanel.Left) * _scale,
            _top + (r.Top - PanelTop) * _scale, r.Width * _scale, r.Height * _scale);
    }

    internal void Update(string? key, long now)
    {
        _now = now;
        if (key == null || !Enabled)
        {
            if (key == null) _journal.Close();
            _line = null;
            return;
        }
        if (_line?.Step.Id == key)
        {
            if (now - _line.ShownAtMs >= Limits.AutoCollapseMs) _collapsed = true;
            return;
        }
        var textKey = key switch
        {
            "Resume" => "Aurora.Alpha.helm.resume",
            "Request" when _heard.Any(s => s.Id == "Request") => "Aurora.Alpha.helm.retryDock",
            _ => "Aurora.Dock." + key
        };
        var step = new TutorialStep(key, textKey, new("Dock", null, null, null, TutorialSignal.None),
            TutorialCompletion.Acknowledged, null, 0);
        _line = new(step, now);
        _collapsed = false;
        if (_heard.Count == 64) _heard.RemoveAt(0);
        _heard.Add(step);
    }

    // When the middle column is too narrow, stack comms above the scrollable object card.
    internal float Arrange(float left, float right, int width, int height, float uiScale, float margin)
    {
        // Battle renders in a 720-unit viewport. The map canvas already has its UI scale applied.
        var battle = BattleViewport.From(width, Math.Max(1, height));
        _scale = battle.S / uiScale;
        _designWidth = battle.Wd;
        float panelWidth = TutorialCommsPanel.WidthFor(_designWidth) * _scale;
        _top = margin - (Expanded ? 0 : TutorialCommsPanel.Height - TutorialCommsPanel.ChipHeight) * _scale;
        float lastLeft = Math.Max(margin, width / uiScale - panelWidth - margin);
        _left = Math.Min(lastLeft, Math.Max(left, (left + right - panelWidth) / 2));
        return _left + panelWidth > right + .01f ? _top + TutorialCommsPanel.Height * _scale + margin : margin;
    }

    internal void Draw(SKCanvas canvas, SKRect target)
    {
        _layout.Rects.Clear();
        if (Expanded && !target.IsEmpty) TutorialHighlight.Draw(canvas, _layout, target, _now);
        // Place the log below the panel on the map, leaving the speed and scale controls clear.
        canvas.Save();
        canvas.Translate(_left, _top);
        canvas.Scale(_scale);
        canvas.Translate(-TutorialCommsPanel.Left, -PanelTop);
        _panel.Draw(canvas, _layout, _designWidth, Expanded ? _line : null, Enabled, Portrait, Operator);
        canvas.Translate(0, JournalShift);
        _journal.Draw(canvas, _layout, _designWidth, _heard);
        canvas.Restore();
    }

    private SKPoint Point(float x, float y) =>
        new((x - _left) / _scale + TutorialCommsPanel.Left, (y - _top) / _scale + PanelTop);

    internal bool Contains(float x, float y)
    {
        var p = Point(x, y);
        return _panel.Contains(p) || _journal.Bounds.Contains(p.X, p.Y - JournalShift);
    }

    internal bool Click(float x, float y)
    {
        var p = Point(x, y);
        if (_journal.OnMouseDown(new(p.X, p.Y - JournalShift))) return true;
        if (!_panel.Contains(p)) return false;
        switch (_panel.Hit(p))
        {
            case "ack": _collapsed = true; break;
            case "hints-on":
            case "hints-off":
                Enabled = !Enabled;
                if (_settings != null) TutorialHintsPreference.TryWrite(_settings, Enabled, InterfaceLog.Write);
                break;
            case null when _collapsed && _line != null:
                _collapsed = false;
                _line = _line with { ShownAtMs = _now };
                break;
        }
        return true;
    }

    internal bool Wheel(float x, float y, float delta)
    {
        var p = Point(x, y);
        return _journal.OnMouseWheel(new(p.X, p.Y - JournalShift), delta) || _panel.Contains(p);
    }

    internal bool KeyDown(Key key)
    {
        if (key == Key.H) _journal.Toggle();
        else if (key == Key.Escape && _journal.IsOpen) _journal.Close();
        else return false;
        return true;
    }

    public void Dispose() => Portrait?.Dispose();
}
