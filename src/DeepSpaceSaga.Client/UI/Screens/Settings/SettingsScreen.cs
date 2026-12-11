using DeepSpaceSaga.Client.Audio;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Settings;

public sealed class SettingsScreen : IScreen
{
    private static readonly double[] UiScaleValues = { 0.8, 1.0, 1.2, 1.5 };
    private static readonly string[] LanguageValues = { "English", "Russian" };

    private readonly IReadOnlyList<string> _monitorNames;
    private readonly Action<int> _onMonitorSelected;
    private readonly Action<double> _onUiScaleSelected;
    private readonly Action<string> _onLanguageSelected;

    private int _screenWidth;
    private int _screenHeight;

    private int _selectedMonitorIndex;
    private bool _isMonitorComboOpen;
    private int _hoveredMonitorOption = -1;

    private int _selectedUiScaleIndex;
    private bool _isUiScaleComboOpen;
    private int _hoveredUiScaleOption = -1;

    private int _selectedLanguageIndex;
    private bool _isLanguageComboOpen;
    private int _hoveredLanguageOption = -1;

    private readonly DropDown<(string Id, string DisplayName)>? _skinPicker;
    private int _selectedSkinIndex;
    internal string? SelectedSkinId => _skinPicker is { HasSelection: true } ? _skinPicker.SelectedItem.Id : null;
    internal bool SkinSaveFailed { get; private set; }

    private DemoAudioMixer.Levels _audioLevels = new();
    private Func<DemoAudioMixer.Levels, bool>? _saveAudio;
    private bool _audioOpen, _audioSaveFailed;
    private int _audioRow;
    private static readonly string[] AudioKeys = ["Master", "Music", "Effects", "Mute", "Back"];
    internal DemoAudioMixer.Levels CurrentAudio => _audioLevels;

    private SKRect AudioButton(int row)
    {
        float w = Math.Min(355, Math.Max(0, _screenWidth - 16));
        float y = row < 0 ? 73 : 126 + row * 58;
        return SKRect.Create((_screenWidth - w) / 2, SettingsLayout.PanelTop(_screenHeight) + y, w, row < 0 ? 26 : 46);
    }

    private void ChangeAudio(int delta)
    {
        if (_audioRow == 4) { _audioOpen = false; return; }
        double Change(double value) => Math.Round(Math.Clamp(value + delta * .1, 0, 1), 2);
        var next = _audioRow switch
        {
            0 => _audioLevels with { Master = Change(_audioLevels.Master) },
            1 => _audioLevels with { Music = Change(_audioLevels.Music) },
            2 => _audioLevels with { Effects = Change(_audioLevels.Effects) },
            _ => _audioLevels with { Mute = !_audioLevels.Mute }
        };
        _audioSaveFailed = _saveAudio?.Invoke(next) != true;
        if (!_audioSaveFailed) _audioLevels = next;
    }

    private void DrawAudio(SKCanvas canvas)
    {
        for (int i = 0; i < AudioKeys.Length; i++)
        {
            string name = Localization.Get("Settings.Audio." + AudioKeys[i]);
            double value = i == 0 ? _audioLevels.Master : i == 1 ? _audioLevels.Music : _audioLevels.Effects;
            string label = i < 3 ? $"−   {name}   {value:P0}   +" : i == 3 ?
                name + "   " + Localization.Get(_audioLevels.Mute ? "Settings.TutorialHints.On" : "Settings.TutorialHints.Off") : name;
            MenuStyle.DrawButton(canvas, AudioButton(i), label, i == _audioRow ? ButtonState.Hovered : ButtonState.Normal);
        }
        if (_audioSaveFailed)
        {
            var back = AudioButton(4);
            ControlVisuals.Label(canvas, Localization.Get("Settings.Audio.SaveFailed"), new(back.Left, back.Bottom + 4, back.Right, back.Bottom + 26), true, 1, center: true);
        }
    }

    private readonly Toggle? _tutorialHints;
    private readonly Func<bool, bool>? _trySetTutorialHints;
    /// <summary>The tutorial-hints toggle state (true when the row is absent: the preference default).</summary>
    internal bool TutorialHintsEnabled => _tutorialHints?.Value ?? true;
    internal bool TutorialHintsSaveFailed { get; private set; }

    private SettingsButton _hoveredButton = SettingsButton.None;
    private SettingsButton _pressedButton = SettingsButton.None;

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

    /// <summary>Restart note in the subdued cyan Xenon footer style.</summary>
    private static readonly SKPaint _noteTextPaint = new()
    {
        Color = TabletopStyle.Secondary,
        TextSize = XenonStyle.FooterFontSize,
        IsAntialias = true,
        TextAlign = SKTextAlign.Center,
        Typeface = XenonStyle.TypefaceRegular
    };

    public SettingsScreen(
        IReadOnlyList<string> monitorNames, int selectedMonitorIndex, Action<int> onMonitorSelected,
        double selectedUiScale, Action<double> onUiScaleSelected,
        string selectedLanguage, Action<string> onLanguageSelected)
    {
        GenericWindowTypeA.Preload();
        GenericButtonTypeA.Preload();
        XenonComboBox.Preload();

        _monitorNames = monitorNames.Count > 0 ? monitorNames : new[] { "Monitor 1" };
        _selectedMonitorIndex = Math.Clamp(selectedMonitorIndex, 0, _monitorNames.Count - 1);
        _onMonitorSelected = onMonitorSelected;

        int scaleIndex = Array.FindIndex(UiScaleValues, v => Math.Abs(v - selectedUiScale) < 0.001);
        _selectedUiScaleIndex = scaleIndex >= 0 ? scaleIndex : Array.IndexOf(UiScaleValues, 1.0);
        _onUiScaleSelected = onUiScaleSelected;

        int languageIndex = Array.IndexOf(LanguageValues, selectedLanguage);
        _selectedLanguageIndex = languageIndex >= 0 ? languageIndex : 0;
        _onLanguageSelected = onLanguageSelected;
    }

    internal SettingsScreen(
        IReadOnlyList<string> monitorNames, int selectedMonitorIndex, Action<int> onMonitorSelected,
        double selectedUiScale, Action<double> onUiScaleSelected, string selectedLanguage, Action<string> onLanguageSelected,
        IReadOnlyList<(string Id, string DisplayName)> skins, string effectiveSkinId, Func<string, bool> trySelectSkin,
        bool tutorialHints = true, Func<bool, bool>? trySetTutorialHints = null,
        DemoAudioMixer.Levels? audio = null, Func<DemoAudioMixer.Levels, bool>? saveAudio = null)
        : this(monitorNames, selectedMonitorIndex, onMonitorSelected, selectedUiScale, onUiScaleSelected, selectedLanguage, onLanguageSelected)
    {
        _audioLevels = audio ?? new();
        _saveAudio = saveAudio;
        _skinPicker = new(skins, skin => skin.Id == TacticalBattleSkin.ClassicId
            ? Localization.Get("Settings.TacticalBattleSkin.Classic") : skin.DisplayName);
        for (int i = 0; i < _skinPicker.Items.Length; i++)
        {
            if (_skinPicker.Items[i].Id != effectiveSkinId)
                continue;
            _selectedSkinIndex = i;
            break;
        }
        if (_skinPicker.HasSelection)
            _skinPicker.SelectIndex(_selectedSkinIndex);
        _skinPicker.Changed += skin =>
        {
            SkinSaveFailed = !trySelectSkin(skin.Id);
            if (SkinSaveFailed)
                _skinPicker.SelectIndex(_selectedSkinIndex);
            else
                _selectedSkinIndex = _skinPicker.SelectedIndex;
        };
        if (trySetTutorialHints is null)
            return;
        _trySetTutorialHints = trySetTutorialHints;
        _tutorialHints = new(string.Empty, tutorialHints);
    }

    public void OnActivated()
    {
        _skinPicker?.ResetInput();
        _hoveredButton = SettingsButton.None;
        _pressedButton = SettingsButton.None;
        _isMonitorComboOpen = false;
        _hoveredMonitorOption = -1;
        _isUiScaleComboOpen = false;
        _hoveredUiScaleOption = -1;
        _isLanguageComboOpen = false;
        _hoveredLanguageOption = -1;
    }

    public void OnDeactivated() => _skinPicker?.ResetInput();

    public ScreenEvent OnKeyDown(Key key)
    {
        if (_skinPicker is { IsOpen: true } picker)
        {
            picker.OnKeyDown(key);
            return ScreenEvent.None;
        }
        if (_audioOpen)
        {
            if (key == Key.Escape) _audioOpen = false;
            else if (key == Key.Up) _audioRow = (_audioRow + 4) % 5;
            else if (key is Key.Down or Key.Tab) _audioRow = (_audioRow + 1) % 5;
            else if (key is Key.Left or Key.Right or Key.Enter or Key.Space) ChangeAudio(key == Key.Left ? -1 : 1);
            return ScreenEvent.None;
        }
        if (key == Key.A && _saveAudio is not null && !_isMonitorComboOpen && !_isUiScaleComboOpen && !_isLanguageComboOpen)
        { _audioOpen = true; _audioRow = 0; return ScreenEvent.None; }
        if (key != Key.Escape)
            return ScreenEvent.None;

        if (_isMonitorComboOpen)
        {
            _isMonitorComboOpen = false;
            return ScreenEvent.None;
        }

        if (_isUiScaleComboOpen)
        {
            _isUiScaleComboOpen = false;
            return ScreenEvent.None;
        }

        if (_isLanguageComboOpen)
        {
            _isLanguageComboOpen = false;
            return ScreenEvent.None;
        }

        return ScreenEvent.CloseSettings;
    }

    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (_skinPicker is { IsOpen: true } picker)
        {
            picker.OnMouseDown(x, y, button);
            return ScreenEvent.None;
        }
        if (button != MouseButton.Left)
            return ScreenEvent.None;

        if (_isMonitorComboOpen)
        {
            int option = SettingsLayout.HitTestMonitorOption(x, y, _screenWidth, _screenHeight, _monitorNames.Count);
            _isMonitorComboOpen = false;

            if (option >= 0 && option != _selectedMonitorIndex)
            {
                _selectedMonitorIndex = option;
                _onMonitorSelected(option);
            }

            return ScreenEvent.None;
        }

        if (_isUiScaleComboOpen)
        {
            int option = SettingsLayout.HitTestUiScaleOption(
                x, y, _screenWidth, _screenHeight, UiScaleValues.Length);
            _isUiScaleComboOpen = false;

            if (option >= 0 && option != _selectedUiScaleIndex)
            {
                _selectedUiScaleIndex = option;
                _onUiScaleSelected(UiScaleValues[option]);
            }

            return ScreenEvent.None;
        }

        if (_isLanguageComboOpen)
        {
            int option = SettingsLayout.HitTestLanguageOption(
                x, y, _screenWidth, _screenHeight, LanguageValues.Length);
            _isLanguageComboOpen = false;

            if (option >= 0 && option != _selectedLanguageIndex)
            {
                _selectedLanguageIndex = option;
                _onLanguageSelected(LanguageValues[option]);
            }

            return ScreenEvent.None;
        }

        if (_audioOpen)
        {
            for (int i = 0; i < AudioKeys.Length; i++)
            {
                var buttonBounds = AudioButton(i);
                if (!buttonBounds.Contains(x, y)) continue;
                _audioRow = i; ChangeAudio(x < buttonBounds.MidX ? -1 : 1); break;
            }
            return ScreenEvent.None;
        }
        if (_saveAudio is not null && AudioButton(-1).Contains(x, y))
        { _audioOpen = true; _audioRow = 0; return ScreenEvent.None; }
        var hit = HitTest(x, y);
        if (hit == SettingsButton.TutorialHints)
        {
            ToggleTutorialHints();
            return ScreenEvent.None;
        }

        if (hit == SettingsButton.SkinCombo)
        {
            _skinPicker?.OnMouseDown(x, y, button);
            return ScreenEvent.None;
        }

        if (hit == SettingsButton.MonitorCombo)
        {
            _isMonitorComboOpen = true;
            return ScreenEvent.None;
        }

        if (hit == SettingsButton.UiScaleCombo)
        {
            _isUiScaleComboOpen = true;
            return ScreenEvent.None;
        }

        if (hit == SettingsButton.LanguageCombo)
        {
            _isLanguageComboOpen = true;
            return ScreenEvent.None;
        }

        if (hit == SettingsButton.None)
            return ScreenEvent.None;

        _pressedButton = hit;

        return hit == SettingsButton.Exit ? ScreenEvent.CloseSettings : ScreenEvent.None;
    }

    /// <summary>Convenience shortcut for a left click — kept for existing call sites/tests.</summary>
    public ScreenEvent OnMouseDown(float x, float y) => OnMouseDown(x, y, MouseButton.Left);

    public bool OnMouseMove(float x, float y)
    {
        if (_skinPicker is { IsOpen: true } picker)
        {
            picker.OnMouseMove(x, y);
            return true;
        }
        if (_isMonitorComboOpen)
        {
            _hoveredMonitorOption = SettingsLayout.HitTestMonitorOption(x, y, _screenWidth, _screenHeight, _monitorNames.Count);
            return true;
        }

        if (_isUiScaleComboOpen)
        {
            _hoveredUiScaleOption = SettingsLayout.HitTestUiScaleOption(
                x, y, _screenWidth, _screenHeight, UiScaleValues.Length);
            return true;
        }

        if (_isLanguageComboOpen)
        {
            _hoveredLanguageOption = SettingsLayout.HitTestLanguageOption(
                x, y, _screenWidth, _screenHeight, LanguageValues.Length);
            return true;
        }

        var hit = HitTest(x, y);
        _hoveredButton = hit;
        return hit != SettingsButton.None;
    }

    public ScreenEvent OnMouseWheel(float x, float y, float delta)
    {
        _skinPicker?.OnMouseWheel(x, y, delta);
        return ScreenEvent.None;
    }

    private SettingsButton HitTest(float x, float y) =>
        SettingsLayout.HitTest(x, y, _screenWidth, _screenHeight, _skinPicker is not null, _tutorialHints is not null);

    /// <summary>Flips the toggle and saves it at once; a failed save keeps the box as it was and shows the failure line.</summary>
    private void ToggleTutorialHints()
    {
        var toggle = _tutorialHints!;
        bool value = !toggle.Value;
        TutorialHintsSaveFailed = !_trySetTutorialHints!(value);
        if (!TutorialHintsSaveFailed)
            toggle.SetValue(value);
    }

    public void Render(SKCanvas canvas, int width, int height)
    {
        _screenWidth = width;
        _screenHeight = height;
        _pressedButton = SettingsButton.None;

        float pl = SettingsLayout.PanelLeft(width);
        float pt = SettingsLayout.PanelTop(height);
        var panelRect = SettingsLayout.PanelRect(width, height);
        GenericWindowTypeA.Draw(canvas, panelRect);

        float cx = pl + SettingsLayout.PanelWidth / 2f;

        GenericWindowTypeA.DrawTitle(canvas, panelRect, Localization.Get("Settings.Title"), _titleTextPaint);

        if (_audioOpen) { DrawAudio(canvas); return; }
        if (_saveAudio is not null) MenuStyle.DrawButton(canvas, AudioButton(-1), Localization.Get("Settings.Audio.Title") + " [A]", ButtonState.Normal);
        DrawMonitorRow(canvas, pl, pt, cx);
        DrawLanguageRow(canvas, pl, pt);
        DrawUiScaleRow(canvas, pl, pt);
        if (_skinPicker is not null)
            DrawSkinRow(canvas, width, height);
        if (_tutorialHints is not null)
            DrawTutorialHintsRow(canvas, width, height);
        DrawButton(canvas, pl, pt, _skinPicker is null ? SettingsLayout.ExitY : SettingsLayout.SkinExitY,
            Localization.Get("Settings.Exit"), SettingsButton.Exit);

        // An open dropdown's option list is drawn last, as a final overlay pass, so it is
        // never covered by a row positioned below it (at most one combo is ever open at a
        // time — opening one always closes whichever other one was open, see OnMouseDown).
        if (_isMonitorComboOpen)
            DrawMonitorOptions(canvas, pl, pt);
        else if (_isUiScaleComboOpen)
            DrawUiScaleOptions(canvas, pl, pt);
        else if (_isLanguageComboOpen)
            DrawLanguageOptions(canvas, pl, pt);
        else
            _skinPicker?.DrawPopup(canvas);
    }

    private void DrawSkinRow(SKCanvas canvas, int width, int height)
    {
        var picker = _skinPicker!;
        var bounds = SettingsLayout.SkinField(width, height);
        picker.Layout(bounds, SKRect.Create(width, height));
        using var caption = new SKPaint { Typeface = XenonStyle.TypefaceRegular, TextSize = 15 };
        var name = ControlText.Ellipsize(picker.SelectedLabel, Math.Max(0, bounds.Width - 56), caption);
        XenonComboBox.DrawClosed(canvas, bounds, Localization.Get("Settings.TacticalBattleSkin"), name,
            picker.IsOpen || _hoveredButton == SettingsButton.SkinCombo);
        if (SkinSaveFailed)
            ControlVisuals.Label(canvas, Localization.Get("Settings.TacticalBattleSkin.SaveFailed"),
                new(bounds.Left, bounds.Bottom + 3, bounds.Right, bounds.Bottom + 25), true, 1, center: true);
    }

    private void DrawTutorialHintsRow(SKCanvas canvas, int width, int height)
    {
        var toggle = _tutorialHints!;
        var bounds = SettingsLayout.TutorialHintsField(width, height);
        toggle.Bounds = bounds;
        toggle.HasFocus = _hoveredButton == SettingsButton.TutorialHints;
        toggle.Label = Localization.Get("Settings.TutorialHints") + ": " +
            Localization.Get(toggle.Value ? "Settings.TutorialHints.On" : "Settings.TutorialHints.Off");
        toggle.Draw(canvas);
        if (TutorialHintsSaveFailed)
            ControlVisuals.Label(canvas, Localization.Get("Settings.TutorialHints.SaveFailed"),
                new(bounds.Left, bounds.Bottom + 3, bounds.Right, bounds.Bottom + 25), true, 1, center: true);
    }

    private void DrawLanguageRow(SKCanvas canvas, float panelLeft, float panelTop)
    {
        float bx = panelLeft + SettingsLayout.RowRightX - SettingsLayout.LanguageComboWidth;
        float by = panelTop + SettingsLayout.LanguageRowY;
        var boxRect = new SKRect(bx, by, bx + SettingsLayout.LanguageComboWidth, by + SettingsLayout.LanguageComboHeight);

        bool boxHighlighted = _isLanguageComboOpen || _hoveredButton == SettingsButton.LanguageCombo;
        XenonComboBox.DrawClosed(canvas, boxRect, Localization.Get("Settings.Language"),
            LanguageValues[_selectedLanguageIndex], boxHighlighted);
    }

    private void DrawLanguageOptions(SKCanvas canvas, float panelLeft, float panelTop)
    {
        float bx = panelLeft + SettingsLayout.RowRightX - SettingsLayout.LanguageComboWidth;
        float by = panelTop + SettingsLayout.LanguageRowY + SettingsLayout.LanguageComboHeight;
        float listHeight = LanguageValues.Length * SettingsLayout.LanguageOptionHeight;

        XenonComboBox.DrawListBackground(canvas,
            new SKRect(bx, by, bx + SettingsLayout.LanguageComboWidth, by + listHeight));

        for (int i = 0; i < LanguageValues.Length; i++)
        {
            float oy = by + i * SettingsLayout.LanguageOptionHeight;
            var optionRect = new SKRect(bx, oy, bx + SettingsLayout.LanguageComboWidth, oy + SettingsLayout.LanguageOptionHeight);

            XenonComboBox.DrawOption(canvas, optionRect, LanguageValues[i],
                highlighted: i == _selectedLanguageIndex || i == _hoveredLanguageOption);
        }
    }

    private void DrawUiScaleRow(SKCanvas canvas, float panelLeft, float panelTop)
    {
        float bx = panelLeft + SettingsLayout.RowRightX - SettingsLayout.UiScaleComboWidth;
        float by = panelTop + SettingsLayout.UiScaleRowY;
        var boxRect = new SKRect(bx, by, bx + SettingsLayout.UiScaleComboWidth, by + SettingsLayout.UiScaleComboHeight);

        bool boxHighlighted = _isUiScaleComboOpen || _hoveredButton == SettingsButton.UiScaleCombo;
        XenonComboBox.DrawClosed(canvas, boxRect, Localization.Get("Settings.InterfaceScale"),
            FormatScaleLabel(UiScaleValues[_selectedUiScaleIndex]), boxHighlighted);
    }

    private void DrawUiScaleOptions(SKCanvas canvas, float panelLeft, float panelTop)
    {
        float bx = panelLeft + SettingsLayout.RowRightX - SettingsLayout.UiScaleComboWidth;
        float by = panelTop + SettingsLayout.UiScaleRowY + SettingsLayout.UiScaleComboHeight;
        float listHeight = UiScaleValues.Length * SettingsLayout.UiScaleOptionHeight;

        XenonComboBox.DrawListBackground(canvas,
            new SKRect(bx, by, bx + SettingsLayout.UiScaleComboWidth, by + listHeight));

        for (int i = 0; i < UiScaleValues.Length; i++)
        {
            float oy = by + i * SettingsLayout.UiScaleOptionHeight;
            var optionRect = new SKRect(bx, oy, bx + SettingsLayout.UiScaleComboWidth, oy + SettingsLayout.UiScaleOptionHeight);

            XenonComboBox.DrawOption(canvas, optionRect, FormatScaleLabel(UiScaleValues[i]),
                highlighted: i == _selectedUiScaleIndex || i == _hoveredUiScaleOption);
        }
    }

    private static string FormatScaleLabel(double scale) => $"{(int)Math.Round(scale * 100)}%";

    private void DrawMonitorRow(SKCanvas canvas, float panelLeft, float panelTop, float centerX)
    {
        float bx = panelLeft + SettingsLayout.RowRightX - SettingsLayout.MonitorComboWidth;
        float by = panelTop + SettingsLayout.MonitorRowY;
        var boxRect = new SKRect(bx, by, bx + SettingsLayout.MonitorComboWidth, by + SettingsLayout.MonitorComboHeight);

        bool boxHighlighted = _isMonitorComboOpen || _hoveredButton == SettingsButton.MonitorCombo;
        XenonComboBox.DrawClosed(canvas, boxRect, Localization.Get("Settings.Monitor"),
            _monitorNames[_selectedMonitorIndex], boxHighlighted);

        if (!_isMonitorComboOpen)
            canvas.DrawText(Localization.Get("Settings.RestartNote"), centerX, panelTop + SettingsLayout.MonitorNoteY, _noteTextPaint);
    }

    private void DrawMonitorOptions(SKCanvas canvas, float panelLeft, float panelTop)
    {
        float bx = panelLeft + SettingsLayout.RowRightX - SettingsLayout.MonitorComboWidth;
        float by = panelTop + SettingsLayout.MonitorRowY + SettingsLayout.MonitorComboHeight;
        float listHeight = _monitorNames.Count * SettingsLayout.MonitorOptionHeight;

        XenonComboBox.DrawListBackground(canvas,
            new SKRect(bx, by, bx + SettingsLayout.MonitorComboWidth, by + listHeight));

        for (int i = 0; i < _monitorNames.Count; i++)
        {
            float oy = by + i * SettingsLayout.MonitorOptionHeight;
            var optionRect = new SKRect(bx, oy, bx + SettingsLayout.MonitorComboWidth, oy + SettingsLayout.MonitorOptionHeight);

            XenonComboBox.DrawOption(canvas, optionRect, _monitorNames[i],
                highlighted: i == _selectedMonitorIndex || i == _hoveredMonitorOption);
        }
    }

    private ButtonState GetState(SettingsButton id)
    {
        if (_pressedButton == id) return ButtonState.Pressed;
        if (_hoveredButton == id) return ButtonState.Hovered;
        return ButtonState.Normal;
    }

    private void DrawButton(SKCanvas canvas, float panelLeft, float panelTop,
        float buttonLocalY, string text, SettingsButton id)
    {
        float bx = panelLeft + (SettingsLayout.PanelWidth - SettingsLayout.ButtonWidth) / 2f;
        float by = panelTop + buttonLocalY;
        var rect = new SKRect(bx, by, bx + SettingsLayout.ButtonWidth, by + SettingsLayout.ButtonHeight);

        GenericButtonTypeA.Draw(canvas, rect, text, GetState(id));
    }
}
