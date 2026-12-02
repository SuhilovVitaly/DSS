using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.MainMenu;

public sealed class MainMenuScreen : IScreen
{
    private readonly bool _demoProfile;
    private string _status = "";
    internal void ShowStatus(string key) => _status = Localization.Get(key);
    internal string NewGameLabel => Localization.Get(_demoProfile ? "Demo.Start.NewGame" : "MainMenu.NewGame");
    private int _screenWidth;
    private int _screenHeight;

    private MenuButton _hoveredButton = MenuButton.None;
    private MenuButton _pressedButton = MenuButton.None;

    /// <summary>Same size/color/alignment as <see cref="MenuStyle.TextTitle"/>, but in
    /// Humaroid — a local copy rather than mutating the shared paint, which other screens
    /// (GameMenu, Trade, Station, ...) also draw their own titles with.</summary>
    private static readonly SKPaint _titleTextPaint = new()
    {
        Color = MenuStyle.ColorText,
        TextSize = MenuStyle.TitleFontSize,
        IsAntialias = true,
        TextAlign = SKTextAlign.Center,
        Typeface = MenuStyle.TypefaceHumaroid
    };

    public MainMenuScreen(bool demoProfile = false)
    {
        _demoProfile = PublicDemoProfile.Enabled || demoProfile;
        GenericWindowTypeA.Preload();
        GenericButtonTypeA.Preload();
    }

    public void OnActivated()
    {
        _hoveredButton = MenuButton.None;
        _pressedButton = MenuButton.None;
    }

    public void OnDeactivated() { }

    public ScreenEvent OnKeyDown(Key key) => ScreenEvent.None;

    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (button != MouseButton.Left)
            return ScreenEvent.None;

        var hit = MenuLayout.HitTest(x, y, _screenWidth, _screenHeight);

        if (!IsEnabled(hit))
            return ScreenEvent.None;

        _pressedButton = hit;

        return hit switch
        {
            MenuButton.NewGame => ScreenEvent.NewGame,
            MenuButton.Continue => ScreenEvent.ContinueCampaign,
            MenuButton.Load => ScreenEvent.OpenLoadWindow,
            MenuButton.Settings => ScreenEvent.OpenSettings,
            MenuButton.Exit => ScreenEvent.Exit,
            _ => ScreenEvent.None
        };
    }

    /// <summary>Convenience shortcut for a left click — kept for existing call sites/tests.</summary>
    public ScreenEvent OnMouseDown(float x, float y) => OnMouseDown(x, y, MouseButton.Left);

    public bool OnMouseMove(float x, float y)
    {
        var hit = MenuLayout.HitTest(x, y, _screenWidth, _screenHeight);
        _hoveredButton = IsEnabled(hit) ? hit : MenuButton.None;
        return IsEnabled(hit);
    }

    public ScreenEvent OnMouseWheel(float x, float y, float delta) => ScreenEvent.None;

    public void Render(SKCanvas canvas, int width, int height)
    {
        _screenWidth = width;
        _screenHeight = height;
        _pressedButton = MenuButton.None;

        MenuStyle.DrawBackground(canvas, width, height);

        float pl = MenuLayout.PanelLeft(width);
        float pt = MenuLayout.PanelTop(height);
        DrawWindowShell(canvas, MenuLayout.PanelRect(width, height));

        var panelRect = MenuLayout.PanelRect(width, height);
        GenericWindowTypeA.DrawTitle(canvas, panelRect, GameInfo.Title, _titleTextPaint);
        GenericWindowTypeA.DrawVersion(canvas, panelRect, GameInfo.Version);

        DrawButton(canvas, pl, pt, MenuLayout.NewGameY, NewGameLabel, MenuButton.NewGame);
        DrawButton(canvas, pl, pt, MenuLayout.LoadY, Localization.Get("MainMenu.Load"), MenuButton.Load);
        DrawButton(canvas, pl, pt, MenuLayout.SettingsY, Localization.Get("MainMenu.Settings"), MenuButton.Settings);
        DrawButton(canvas, pl, pt, MenuLayout.CreditsY, Localization.Get(_demoProfile ? "Demo.Save.Continue" : "MainMenu.Credits"), _demoProfile ? MenuButton.Continue : MenuButton.Credits);
        DrawButton(canvas, pl, pt, MenuLayout.ExitY, Localization.Get("MainMenu.Exit"), MenuButton.Exit);
        if (_status.Length > 0) canvas.DrawText(_status, panelRect.MidX, panelRect.Bottom - 45, MenuStyle.TextStatus);
    }

    internal static void DrawWindowShell(SKCanvas canvas, SKRect bounds) =>
        GenericWindowTypeA.Draw(canvas, bounds);

    private bool IsEnabled(MenuButton button) =>
        button is MenuButton.NewGame or MenuButton.Load or MenuButton.Settings or MenuButton.Exit || _demoProfile && button == MenuButton.Continue;

    private ButtonState GetState(MenuButton id, bool active)
    {
        if (!active) return ButtonState.Disabled;
        if (_pressedButton == id) return ButtonState.Pressed;
        if (_hoveredButton == id) return ButtonState.Hovered;
        return ButtonState.Normal;
    }

    private void DrawButton(SKCanvas canvas, float panelLeft, float panelTop,
        float buttonLocalY, string text, MenuButton id)
    {
        float bx = panelLeft + (MenuLayout.PanelWidth - MenuLayout.ButtonWidth) / 2f;
        float by = panelTop + buttonLocalY;
        var rect = new SKRect(bx, by, bx + MenuLayout.ButtonWidth, by + MenuLayout.ButtonHeight);

        GenericButtonTypeA.Draw(canvas, rect, text, GetState(id, IsEnabled(id)), primary: id == MenuButton.NewGame);
    }
}
