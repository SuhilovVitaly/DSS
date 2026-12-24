using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.MainMenu;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameMenu;

public sealed class GameMenuScreen : IScreen
{
    private int _screenWidth;
    private int _screenHeight;

    private GameMenuButton _hoveredButton = GameMenuButton.None;
    private GameMenuButton _pressedButton = GameMenuButton.None;

    private readonly string _title;
    private readonly string _version;
    private readonly string _resume;
    private readonly string _save;
    private readonly string _load;
    private readonly string _settings;
    private readonly string _mainMenu;
    private readonly string _escResume;

    private readonly Func<RescueCheckpointStatus>? _rescue;
    private readonly Func<RescueCheckpointStatus>? _freeport;
    private static string Port(string key) => Localization.Get("Aurora.Alpha.return." + key);

    private bool _confirm, _warningShown, _waiting, _error;
    internal void CompleteRescue(bool failed) { _waiting = false; _error = failed; _confirm = false; }
    public GameMenuScreen(Func<RescueCheckpointStatus>? rescue = null, Func<RescueCheckpointStatus>? freeport = null)
    {
        _freeport = freeport;
        _rescue = rescue;
        XenonStyle.Preload();
        XenonWindowChrome.Preload();
        GenericButtonTypeA.Preload();

        _title = GameInfo.Title;
        _version = GameInfo.Version;
        _resume = Localization.Get("GameMenu.Resume");
        _save = Localization.Get("GameMenu.Save");
        _load = Localization.Get("GameMenu.Load");
        _settings = Localization.Get("GameMenu.Settings");
        _mainMenu = Localization.Get("GameMenu.MainMenu");
        _escResume = Localization.Get("GameMenu.EscResume");
    }

    public void OnActivated()
    {
        _hoveredButton = GameMenuButton.None;
        _pressedButton = GameMenuButton.None;
    }

    public void OnDeactivated() { }

    public ScreenEvent OnKeyDown(Key key)
    {
        if (_waiting) return ScreenEvent.None;
        if (_confirm && _freeport != null && key == Key.Enter) { _confirm = false; return ScreenEvent.None; }
        if (_confirm && key == Key.Escape) { _confirm = false; return ScreenEvent.None; }
        if (_confirm && key == Key.Enter) return RescueAction();
        return key == Key.Escape ? ScreenEvent.Resume : ScreenEvent.None;
    }

    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (button != MouseButton.Left)
            return ScreenEvent.None;

        var hit = GameMenuLayout.HitTest(x, y, _screenWidth, _screenHeight);

        if (_waiting) return ScreenEvent.None;
        if (_freeport != null && _confirm)
        {
            if (hit == GameMenuButton.Resume) _confirm = false;
            else if (_warningShown && hit == GameMenuLayout.ConfirmReturn && _freeport() == RescueCheckpointStatus.Ready)
            {
                _waiting = true;
                return ScreenEvent.ConfirmFreeportReturn;
            }
            return ScreenEvent.None;
        }
        if (_freeport != null && hit == GameMenuLayout.Freeport && IsEnabled(hit))
        {
            _error = false;
            _warningShown = false;
            _confirm = true;
            return ScreenEvent.None;
        }
        if (hit == GameMenuButton.Settings && _rescue != null) return RescueAction();
        if (_confirm) { if (hit == GameMenuButton.Resume) _confirm = false; return ScreenEvent.None; }
        if (!IsEnabled(hit))
            return ScreenEvent.None;

        _pressedButton = hit;

        return hit switch
        {
            GameMenuButton.Resume => ScreenEvent.Resume,
            GameMenuButton.Save => ScreenEvent.OpenSaveWindow,
            GameMenuButton.Load => ScreenEvent.OpenLoadWindow,
            GameMenuButton.MainMenu => ScreenEvent.MainMenu,
            _ => ScreenEvent.None
        };
    }

    /// <summary>Convenience shortcut for a left click — kept for existing call sites/tests.</summary>
    public ScreenEvent OnMouseDown(float x, float y) => OnMouseDown(x, y, MouseButton.Left);

    public bool OnMouseMove(float x, float y)
    {
        var hit = GameMenuLayout.HitTest(x, y, _screenWidth, _screenHeight);
        _hoveredButton = IsEnabled(hit) ? hit : GameMenuButton.None;
        return IsEnabled(hit);
    }

    public ScreenEvent OnMouseWheel(float x, float y, float delta) => ScreenEvent.None;

    public void Render(SKCanvas canvas, int width, int height)
    {
        _screenWidth = width;
        _screenHeight = height;
        XenonWindowChrome.Draw(
            canvas,
            GameMenuLayout.PanelRect(width, height),
            GameMenuLayout.FooterRect(width, height),
            _freeport != null ? (_confirm ? Port("open") : _title) :
            _error ? Localization.Get("Aurora.Retry.Error") : _confirm ? Localization.Get("Aurora.Retry.Warning") : _title,
            _version,
            _freeport != null && _confirm ? "Esc · " + Port("cancel") :
            _freeport != null && (_error || _freeport() == RescueCheckpointStatus.Failed) ? Port("failed") : _escResume);

        if (_confirm && _freeport != null)
        {
            DrawButton(canvas, width, height, Port("cancel"), GameMenuButton.Resume);
            var box = GameMenuLayout.ButtonRect(GameMenuButton.Load, width, height);
            using var paint = new SKPaint
            {
                Typeface = XenonStyle.FooterLeftText.Typeface,
                TextSize = 16,
                TextAlign = SKTextAlign.Center,
                Color = SKColors.White,
                IsAntialias = true
            };
            var lines = Port("warning").Split('\n');
            float widest = lines.Max(line => paint.MeasureText(line));
            if (widest > box.Width) paint.TextSize *= box.Width / widest;
            for (int i = 0; i < lines.Length; i++)
                canvas.DrawText(lines[i], box.MidX, box.MidY + (i - 1) * 28, paint);
            DrawButton(canvas, width, height, Port("confirm"), GameMenuLayout.ConfirmReturn);
            _warningShown = true;
            return;
        }

        DrawButton(canvas, width, height, _confirm ? Localization.Get("Aurora.Retry.Cancel") : _resume, GameMenuButton.Resume);
        DrawButton(canvas, width, height, _save, GameMenuButton.Save);
        DrawButton(canvas, width, height, _load, GameMenuButton.Load);
        string action = _rescue?.Invoke() switch
        {
            RescueCheckpointStatus.Failed => "WriteAgain",
            RescueCheckpointStatus.Ready => _confirm ? "Confirm" : "Title",
            RescueCheckpointStatus.Pending => "Pending",
            _ => "Unavailable"
        };
        DrawButton(canvas, width, height, _freeport != null ?
            Port(_freeport() == RescueCheckpointStatus.Ready ? "open" : "unavailable") :
            _rescue == null ? _settings : Localization.Get("Aurora.Retry." + action), GameMenuButton.Settings);
        DrawButton(canvas, width, height, _mainMenu, GameMenuButton.MainMenu);
        _pressedButton = GameMenuButton.None;
    }

    private ScreenEvent RescueAction()
    {
        _error = false;
        switch (_rescue?.Invoke())
        {
            case RescueCheckpointStatus.Failed: _waiting = true; return ScreenEvent.RetryRescueWrite;
            case RescueCheckpointStatus.Ready when _confirm: _waiting = true; return ScreenEvent.ConfirmRescueLoad;
            case RescueCheckpointStatus.Ready: _confirm = true; break;
        }
        return ScreenEvent.None;
    }

    private bool IsEnabled(GameMenuButton button) => !_waiting && (_freeport != null && _confirm ?
        button == GameMenuButton.Resume || button == GameMenuLayout.ConfirmReturn && _freeport() == RescueCheckpointStatus.Ready :
        _freeport != null && button == GameMenuLayout.Freeport ? _freeport() == RescueCheckpointStatus.Ready :
        _confirm ? button is GameMenuButton.Resume or GameMenuButton.Settings :
        button == GameMenuButton.Settings ? _rescue?.Invoke() is RescueCheckpointStatus.Ready or RescueCheckpointStatus.Failed :
            button is GameMenuButton.Resume or GameMenuButton.Save or GameMenuButton.Load
                or GameMenuButton.MainMenu);

    private ButtonState GetState(GameMenuButton id)
    {
        if (!IsEnabled(id)) return ButtonState.Disabled;
        if (_pressedButton == id) return ButtonState.Pressed;
        if (_hoveredButton == id) return ButtonState.Hovered;
        return ButtonState.Normal;
    }

    private void DrawButton(SKCanvas canvas, int width, int height, string text, GameMenuButton id)
    {
        GenericButtonTypeA.Draw(canvas, GameMenuLayout.ButtonRect(id, width, height), text, GetState(id), primary: id == GameMenuButton.Resume);
    }
}
