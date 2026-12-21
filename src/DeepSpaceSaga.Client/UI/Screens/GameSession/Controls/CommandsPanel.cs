using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;

/// <summary>
/// Commands panel for navigation, maneuver, propulsion and scanners.
/// A Caption (360×32) with a Hide/Show toggle button (26×26) + a list of
/// fixed command-panel groups (Navigation, Maneuver, Engine, Space Control),
/// each caption 360×36 with a fixed-height body (same size for every panel,
/// regardless of how many commands it holds).
/// </summary>
public sealed class CommandsPanel
{
    internal ModuleDiagram? OwnModuleDiagram { get; set; }
    internal long PresentationRevision { get; set; }
    private SKPicture? _cachedPicture;
    private SKPaint? _detailsPaint;
    private SKTypeface? _detailsTypeface;
    private InstalledModuleSnapshot[] _cachedModules = [];
    private object? _cachedTiles;
    private string? _cachedOwner;
    private float _cachedHeight;
    private double _cachedMultiplier;
    private long _cachedRevision, _inputRevision, _cachedInputRevision;

    internal void ReleasePresentationCache()
    {
        _cachedPicture?.Dispose();
        _cachedPicture = null;
        _cachedModules = [];
        _cachedTiles = null;
        _detailsPaint?.Dispose(); _detailsPaint = null;
        _detailsTypeface?.Dispose(); _detailsTypeface = null;
    }

    private void PreparePresentationResources()
    {
        _detailsTypeface ??= SKTypeface.FromFamilyName("Consolas");
        _detailsPaint ??= new() { TextSize = 12f, IsAntialias = true, Typeface = _detailsTypeface };
    }

    internal static IReadOnlyList<string> ModuleDetails(string panel, IReadOnlyList<InstalledModuleSnapshot> modules, ModuleDiagram? diagram)
    {
        if (diagram is null) return [];
        List<string> lines = [];
        foreach (var tile in diagram.Tiles)
        {
            var module = modules.FirstOrDefault(m => m.ModuleId == tile.Id);
            if (module is null) continue;
            string group = !module.Commands.IsDefaultOrEmpty && module.Commands.Any(c => c.CommandTypeId.StartsWith("engine.", StringComparison.Ordinal)) ? "Engine" :
                !module.Commands.IsDefaultOrEmpty && module.Commands.Any(c => c.CommandTypeId.StartsWith("scanner.", StringComparison.Ordinal)) ? "Space Control" : "Navigation";
            if (panel != group) continue;
            lines.Add(tile.Name);
            lines.Add($"{Localization.Get("World.Panel.Structure")} {HealthBar(tile.Structure, tile.StructureMax)} {tile.Structure}");
            if (tile.Destroyed) lines.Add(Localization.Get("World.Panel.Destroyed"));
        }
        return lines;
    }

    private static string HealthBar(int current, int maximum)
    {
        int filled = maximum > 0 ? (int)Math.Round(Math.Clamp((double)current / maximum, 0, 1) * 6) : 0;
        return Localization.Get("World.Panel.BarLeft") +
            string.Concat(Enumerable.Repeat(Localization.Get("World.Panel.BarFull"), filled)) +
            string.Concat(Enumerable.Repeat(Localization.Get("World.Panel.BarEmpty"), 6 - filled)) + Localization.Get("World.Panel.BarRight");
    }

    private static void DrawDetailLine(SKCanvas canvas, string line, float x, float y, SKPaint paint)
    {
        string prefix = Localization.Get("World.Panel.Structure") + " " + Localization.Get("World.Panel.BarLeft");
        int barEnd = line.StartsWith(prefix, StringComparison.Ordinal)
            ? line.IndexOf(Localization.Get("World.Panel.BarRight"), prefix.Length, StringComparison.Ordinal)
            : -1;
        if (barEnd < 0)
        {
            canvas.DrawText(line, x, y, paint);
            return;
        }

        string full = Localization.Get("World.Panel.BarFull");
        string empty = Localization.Get("World.Panel.BarEmpty");
        var segments = line.AsSpan(prefix.Length, barEnd - prefix.Length);
        var bounds = new SKRect();
        float segmentWidth = paint.MeasureText(full, ref bounds);
        canvas.DrawText(prefix, x, y, paint);
        float segmentX = x + paint.MeasureText(prefix);
        canvas.Save();
        canvas.ClipRect(new SKRect(segmentX, y + bounds.Top, segmentX + segmentWidth * 6, y + bounds.Bottom));
        for (int i = 0; i < 6 && !segments.IsEmpty; i++)
        {
            string glyph = segments.StartsWith(full, StringComparison.Ordinal) ? full : empty;
            if (!segments.StartsWith(glyph, StringComparison.Ordinal)) break;
            float left = segmentX + i * segmentWidth;
            if (glyph == empty)
            {
                var color = paint.Color;
                paint.Color = color.WithAlpha((byte)(color.Alpha * .6f));
                canvas.DrawRect(left, y + bounds.Top, segmentWidth, bounds.Height, paint);
                paint.Color = color;
            }
            canvas.DrawText(glyph, left, y, paint);
            segments = segments[glyph.Length..];
        }
        canvas.Restore();
        canvas.DrawText(line[barEnd..], segmentX + segmentWidth * 6, y, paint);
    }

    private const string XenonAssetsPath = "Images/UI/Themes/Xenon/GameSession/CommandPanels";
    private const float XenonButtonSliceInset = 8f;
    private const float ModuleTitleOffsetY = -4f;
    private const float CaptionTitleFontSize = 16f;
    public const float MainCaptionToPanelsGap = 2f;
    public const float CollapsedPanelGap = 2f;

    public const float PanelWidth = 360f;
    public const float CaptionHeight = 32f;
    public const float PanelCaptionHeight = 36f;

    /// <summary>Fixed body height for every panel (restored pre-ТЗ-04 constant: 200f row − 36f caption).</summary>
    public const float PanelBodyHeight = 164f;

    private const float Margin = 8f;
    private const float Padding = 6f;

    // ── Button geometry ─────────────────────────────────────────
    public const float ButtonSize = 26f;
    public const float ButtonLeftPadding = 2f;

    // ── Command button grid (ТЗ-04) ─────────────────────────────
    public const float CommandButtonColumns = 4f;
    public const float CommandButtonHeight = 48f;
    public const float CommandButtonGap = 4f;
    public const float BodyPaddingX = 6f;
    public const float BodyPaddingY = 6f;

    /// <summary>84 = (360 − 2×6 padding − 3×4 gap) / 4 columns.</summary>
    public const float CommandButtonWidth =
        (PanelWidth - 2 * BodyPaddingX - (CommandButtonColumns - 1) * CommandButtonGap) / CommandButtonColumns;

    /// <summary>
    /// Fixed command-panel groups, in display order. Each panel's CommandTypeIds
    /// are rendered strictly in the declared order — this is not derived from
    /// installed modules.
    /// </summary>
    public static readonly ImmutableArray<CommandPanelDefinition> Panels = ImmutableArray.Create(
        new CommandPanelDefinition("Navigation", ImmutableArray.Create(
            FlightModes.Route, FlightModes.Intercept, "Escort", FlightModes.MatchVelocity, NavigationComputerCommandTypes.Dock)),
        new CommandPanelDefinition("Engine", ImmutableArray.Create(
            ShipEngineCommandTypes.TurnLeftStep, ShipEngineCommandTypes.TurnRightStep,
            ShipEngineCommandTypes.Brake, ShipEngineCommandTypes.Accelerate, FlightModes.SetSpeed)),
        new CommandPanelDefinition("Space Control", ImmutableArray.Create(
            ScannerCommandTypes.GeneralScan,
            ScannerCommandTypes.StructuralScan)));

    /// <summary>
    /// Per-command icon files under Images/UI/GameSessionScreenUI/commands-panel/.
    /// A command without an entry (or whose file is missing on disk) falls back to
    /// the plain text-label button. Icons are drawn bare (no button chrome) at a
    /// fixed 48×48 (before UI scaling), centered on the command's clickable area —
    /// source assets may be higher-resolution (e.g. 64×64) for crisp downscaling.
    /// Each file name matches its command type id (e.g. <see cref="ShipEngineCommandTypes.Brake"/>
    /// → "engine.brake.png"). Each entry has a matching ".active" file (e.g.
    /// "engine.brake.png" / "engine.brake.active.png") swapped in on hover, in place
    /// of a background highlight; if the active file is missing the normal icon is
    /// kept on hover. The clickable area, hover/press tracking and cursor-over-interactive
    /// signalling are unchanged from a regular button (see <see cref="OnMouseMove"/>).
    /// </summary>
    internal static readonly IReadOnlyDictionary<string, string> CommandIconFileNames =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ShipEngineCommandTypes.Accelerate] = "engine.accelerate.png",
            [ShipEngineCommandTypes.Brake] = "engine.brake.png",
            [ShipEngineCommandTypes.MaintainCourse] = "engine.maintainCourse.png",
            [ShipEngineCommandTypes.MaintainSpeed] = "engine.maintainSpeed.png",
            [ShipEngineCommandTypes.Orbit] = "engine.orbit.png",
            [ShipEngineCommandTypes.TurnLeftStep] = "engine.turnLeftStep.png",
            [ShipEngineCommandTypes.TurnLeftUntilCancel] = "engine.turnLeftUntilCancel.png",
            [ShipEngineCommandTypes.TurnRightStep] = "engine.turnRightStep.png",
            [ShipEngineCommandTypes.TurnRightUntilCancel] = "engine.turnRightUntilCancel.png",
            [ShipEngineCommandTypes.SpeedSynchronization] = "engine.speedSynchronization.png",
            [ShipEngineCommandTypes.DirectionSynchronization] = "engine.directionSynchronization.png",
            [NavigationComputerCommandTypes.Dock] = "navigation.dock.png",
            [NavigationComputerCommandTypes.StationsList] = "navigation.stationsList.png",
            [ScannerCommandTypes.GeneralScan] = "scanner.generalScan.png",
            [ScannerCommandTypes.StructuralScan] = "scanner.structuralScan.png",
        };

    private const float CommandIconSize = 48f;

    /// <summary>Height of the strip overlaid at the bottom of each panel's own body (not adding to it) that shows the hovered command's name, centered.</summary>
    public const float StatusBarHeight = 24f;

    private readonly record struct CommandIconPair(SKBitmap? Normal, SKBitmap? Active);

    private SKRect _hideShowButtonRect;

    private int _hoveredButtonIndex = -1;  // 0=toggle, -1=none
    private int _pressedButtonIndex = -1;

    private int _hoveredCommandButtonIndex = -1;  // row-major ordinal over rendered command buttons
    private int _pressedCommandButtonIndex = -1;
    private int _commandButtonDrawOrdinal;

    // ── Panel state (in-memory, per session) ─────────────────────
    private readonly Dictionary<string, bool> _panelOpenedByName = new(StringComparer.Ordinal);

    // ── Layout cache (built in Render, read by test seams) ──────
    private readonly List<CommandPanelGeometry> _panelRows = [];
    private readonly List<(string Label, CommandButtonGeometry Button)> _commandButtons = [];
    private readonly List<CommandButtonGeometry> _allCommandButtons = [];
    private SKRect _captionRect;
    private SKRect _bodyRect;

    // ── Hooks (ТЗ-04, injected by the screen) ───────────────────
    private readonly Func<string, bool> _isCommandEnabled;
    private readonly Action<string> _commandClicked;
    private readonly Func<double> _motionMultiplier;
    private readonly Func<string, IReadOnlyList<string>>? _groupDetails;
    private readonly Func<string, string?>? _groupTimeTooltip;
    private float _viewportHeight = float.PositiveInfinity;
    private float _scrollOffset;
    private float _maxScroll;
    private string? _preferredOpenedPanel;
    private string? _guidedCommand;
    internal Func<string, string?>? DisabledReason { get; set; }
    private bool _lesson;
    internal void Lesson(bool show)
    {
        if (_lesson == show) return;
        _lesson = show;
        ++_inputRevision;
        if (show) _panelOpenedByName["Navigation"] = true;
    }
    internal static ImmutableArray<CommandPanelDefinition> ForLesson(bool lesson) => lesson ?
        Panels.SetItem(0, new("Navigation", Panels[0].CommandTypeIds.Add(ShipEngineCommandTypes.SpeedSynchronization)
            .Add(ShipEngineCommandTypes.DirectionSynchronization))) : Panels;

    internal void Guide(string? command)
    {
        if (_guidedCommand == command) return;
        _guidedCommand = command;
        ++_inputRevision;
        if (command == null) return;
        if (_state == CommandsPanelState.Closed) _state = _previousNonClosedState;
        _preferredOpenedPanel = "Navigation";
        _panelOpenedByName["Navigation"] = true;
    }
    internal string? HoveredCommandTypeId => _hoveredCommandButtonIndex >= 0 &&
        _hoveredCommandButtonIndex < _allCommandButtons.Count
            ? _allCommandButtons[_hoveredCommandButtonIndex].CommandTypeId : null;

    /// <summary>Read-only hit-test against a visible command, with current enablement.</summary>
    internal string? EnabledCommandAt(float x, float y)
    {
        if (_state == CommandsPanelState.Closed) return null;
        foreach (var row in _panelRows)
        {
            if (!RowsContain(x, y) || !row.Opened || (_panelOpenedByName.TryGetValue(row.Key, out bool opened) && !opened)) continue;
            foreach (var button in row.Buttons)
                if (button.Rect.Contains(x, y) && button.Enabled && ButtonEnabled(button))
                    return button.CommandTypeId;
        }
        return null;
    }

    internal CommandPanelGeometry? PanelAt(float x, float y)
    {
        if (!RowsContain(x, y)) return null;
        foreach (var row in _panelRows)
            if (row.CaptionRect.Contains(x, y) || row.Opened && row.BodyRect.Contains(x, y)) return row;
        return null;
    }

    // ── Paints ──────────────────────────────────────────────────
    private readonly SKPaint _panelBgPaint;
    private readonly SKPaint _mainCaptionBgPaint;
    private readonly SKPaint _moduleCaptionBgPaint;
    private const float BodyContentInset = 12f;
    private readonly SKPaint _titlePaint;

    private readonly SKPaint _btnNormalPaint;
    private readonly SKPaint _btnHoverPaint;
    private readonly SKPaint _btnPressedPaint;
    private readonly SKPaint _btnActivePaint;
    private readonly SKPaint _btnBorderPaint;

    private readonly SKPaint _moduleCaptionTextPaint;

    // Command button paints (mirror the bottom engine panel palette)
    private readonly SKPaint _commandBtnNormalPaint;
    private readonly SKPaint _commandBtnHoverPaint;
    private readonly SKPaint _commandBtnPressedPaint;
    private readonly SKPaint _commandBtnDisabledPaint;
    private readonly SKPaint _commandBtnTextPaint;
    private readonly SKPaint _commandBtnTextDisabledPaint;
    private readonly SKPaint _commandBtnBorderPaint;
    private readonly SKPaint _commandBtnIconPaint;

    // Status bar paints (hovered command name, bottom of the whole widget)
    private readonly SKPaint _statusBarTextPaint;

    // ── Images ──────────────────────────────────────────────────
    private readonly SKBitmap? _hideImage;
    private readonly SKBitmap? _showImage;
    private readonly SKBitmap? _hideHoverImage;
    private readonly SKBitmap? _hidePressedImage;
    private readonly SKBitmap? _showHoverImage;
    private readonly SKBitmap? _showPressedImage;
    private readonly SKBitmap? _commandButtonNormalImage;
    private readonly SKBitmap? _commandButtonHoverImage;
    private readonly SKBitmap? _commandButtonPressedImage;
    private readonly Dictionary<string, CommandIconPair> _commandIcons = new(StringComparer.Ordinal);

    private CommandsPanelState _state = CommandsPanelState.AllPanels;
    private CommandsPanelState _previousNonClosedState = CommandsPanelState.AllPanels;

    /// <summary>
    /// <paramref name="isCommandEnabled"/> decides per-command button enablement
    /// (default: all enabled); <paramref name="commandClicked"/> receives the
    /// commandType when an enabled button is clicked (default: no-op).
    /// </summary>
    public CommandsPanel(
        Func<string, bool>? isCommandEnabled = null,
        Action<string>? commandClicked = null,
        Func<double>? motionMultiplier = null,
        Func<string, IReadOnlyList<string>>? groupDetails = null,
        Func<string, string?>? groupTimeTooltip = null)
    {
        _isCommandEnabled = isCommandEnabled ?? (_ => true);
        _commandClicked = commandClicked ?? (_ => { });
        _motionMultiplier = motionMultiplier ?? (() => .25);
        _groupDetails = groupDetails;
        _groupTimeTooltip = groupTimeTooltip;

        var typeface = XenonStyle.TypefaceRegular;

        _panelBgPaint = new SKPaint
        {
            Color = TabletopStyle.Inset,
            Style = SKPaintStyle.Fill,
            BlendMode = SKBlendMode.Src
        };
        _mainCaptionBgPaint = new SKPaint
        {
            Color = TabletopStyle.Steel,
            Style = SKPaintStyle.Fill,
            BlendMode = SKBlendMode.Src
        };
        _moduleCaptionBgPaint = new SKPaint
        {
            Color = TabletopStyle.Inset,
            Style = SKPaintStyle.Fill,
            BlendMode = SKBlendMode.Src
        };
        _titlePaint = new SKPaint
        {
            Color = TabletopStyle.Ink,
            TextSize = CaptionTitleFontSize,
            IsAntialias = true,
            Typeface = XenonStyle.TypefaceSemibold
        };

        _btnNormalPaint = new SKPaint { Color = new SKColor(35, 35, 35, 220), Style = SKPaintStyle.Fill };
        _btnHoverPaint = new SKPaint { Color = new SKColor(55, 55, 55, 230), Style = SKPaintStyle.Fill };
        _btnPressedPaint = new SKPaint { Color = new SKColor(70, 70, 70, 240), Style = SKPaintStyle.Fill };
        _btnActivePaint = new SKPaint { Color = new SKColor(50, 80, 50, 230), Style = SKPaintStyle.Fill };
        _btnBorderPaint = new SKPaint { Color = new SKColor(80, 80, 80), Style = SKPaintStyle.Stroke, StrokeWidth = 1f };

        _commandBtnNormalPaint = new SKPaint { Color = new SKColor(26, 28, 31), Style = SKPaintStyle.Fill };
        _commandBtnHoverPaint = new SKPaint { Color = new SKColor(39, 45, 51), Style = SKPaintStyle.Fill };
        _commandBtnPressedPaint = new SKPaint { Color = new SKColor(58, 75, 67), Style = SKPaintStyle.Fill };
        _commandBtnDisabledPaint = new SKPaint { Color = new SKColor(18, 18, 18, 190), Style = SKPaintStyle.Fill };
        _commandBtnTextPaint = new SKPaint { Color = new SKColor(210, 218, 214), TextSize = 10f, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };
        _commandBtnTextDisabledPaint = new SKPaint { Color = new SKColor(96, 96, 96), TextSize = 10f, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };
        _commandBtnBorderPaint = new SKPaint { Color = new SKColor(80, 80, 80), Style = SKPaintStyle.Stroke, StrokeWidth = 1f };
        _commandBtnIconPaint = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.High };

        _moduleCaptionTextPaint = new SKPaint { Color = TabletopStyle.Ink, TextSize = 14f, IsAntialias = true, Typeface = XenonStyle.TypefaceSemibold };

        _statusBarTextPaint = new SKPaint { Color = TabletopStyle.Ink, TextSize = 12f, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };

        _hideImage = LoadImage($"{XenonAssetsPath}/collapse-normal.png");
        _hideHoverImage = LoadImage($"{XenonAssetsPath}/collapse-hover.png");
        _hidePressedImage = LoadImage($"{XenonAssetsPath}/collapse-pressed.png");
        _showImage = LoadImage($"{XenonAssetsPath}/expand-normal.png");
        _showHoverImage = LoadImage($"{XenonAssetsPath}/expand-hover.png");
        _showPressedImage = LoadImage($"{XenonAssetsPath}/expand-pressed.png");
        _commandButtonNormalImage = LoadImage($"{XenonAssetsPath}/command-normal.png");
        _commandButtonHoverImage = LoadImage($"{XenonAssetsPath}/command-hover.png");
        _commandButtonPressedImage = LoadImage($"{XenonAssetsPath}/command-pressed.png");

        foreach (var (commandTypeId, fileName) in CommandIconFileNames)
        {
            string activeFileName = Path.ChangeExtension(fileName, null) + ".active" + Path.GetExtension(fileName);
            _commandIcons[commandTypeId] = new CommandIconPair(
                LoadCommandIcon($"Images/UI/GameSessionScreenUI/commands-panel/{fileName}"),
                LoadCommandIcon($"Images/UI/GameSessionScreenUI/commands-panel/{activeFileName}"));
        }
    }

    private static SKBitmap? LoadImage(string path)
    {
        try { return File.Exists(path) ? SKBitmap.Decode(path) : null; }
        catch { return null; }
    }

    /// <summary>
    /// Decodes and downscales a command icon to the fixed <see cref="CommandIconSize"/>
    /// (48×48, before UI scaling) — source assets may be higher-resolution for a
    /// crisp result. Mirrors <c>GameSessionScreen.LoadButtonIcon</c>.
    /// </summary>
    private static SKBitmap? LoadCommandIcon(string path)
    {
        try
        {
            if (!File.Exists(path))
                return null;

            using var bitmap = SKBitmap.Decode(path);
            return bitmap?.Resize(new SKSizeI((int)CommandIconSize, (int)CommandIconSize), SKFilterQuality.High);
        }
        catch (IOException)
        {
            return null;
        }
    }

    // ── Test seams ──────────────────────────────────────────────

    public CommandsPanelState State => _state;
    public CommandsPanelState PreviousNonClosedState => _previousNonClosedState;
    public SKRect CaptionRect => _captionRect;
    public SKRect BodyRect => _bodyRect;

    public SKRect HideShowButtonRect => _hideShowButtonRect;

    public int HoveredButtonIndex => _hoveredButtonIndex;
    public int PressedButtonIndex => _pressedButtonIndex;

    public int HoveredCommandButtonIndex => _hoveredCommandButtonIndex;
    public int PressedCommandButtonIndex => _pressedCommandButtonIndex;

    /// <summary>True if the normal-state icon file for <paramref name="commandTypeId"/> was found and decoded at construction time.</summary>
    internal bool HasLoadedIconFor(string commandTypeId) =>
        _commandIcons.TryGetValue(commandTypeId, out var pair) && pair.Normal is not null;

    /// <summary>True if the hover-state ("-active") icon file for <paramref name="commandTypeId"/> was found and decoded at construction time.</summary>
    internal bool HasLoadedActiveIconFor(string commandTypeId) =>
        _commandIcons.TryGetValue(commandTypeId, out var pair) && pair.Active is not null;

    /// <summary>True when the command-panel button artwork was found.</summary>
    internal bool HasLoadedXenonChrome =>
        _hideImage is not null && _hideHoverImage is not null && _hidePressedImage is not null &&
        _showImage is not null && _showHoverImage is not null && _showPressedImage is not null &&
        _commandButtonNormalImage is not null &&
        _commandButtonHoverImage is not null &&
        _commandButtonPressedImage is not null;

    public IReadOnlyList<CommandPanelGeometry> CommandPanelRows => _panelRows;
    public IReadOnlyList<CommandButtonGeometry> AllCommandButtons => _allCommandButtons;


    // ── Layout helpers ──────────────────────────────────────────

    private float ButtonTop => Margin + 2f;

    private void LayoutButtons()
    {
        float x = Margin + ButtonLeftPadding;
        float y = ButtonTop;
        _hideShowButtonRect = new SKRect(x, y, x + ButtonSize, y + ButtonSize);
    }

    // ── Input ───────────────────────────────────────────────────

    public bool OnMouseDown(float x, float y)
    {
        _inputRevision++;
        // Toggle button — hide (save state) or show (restore).
        if (_hideShowButtonRect.Contains(x, y))
        {
            _pressedButtonIndex = 0;
            if (_state == CommandsPanelState.Closed)
                _state = _previousNonClosedState;
            else
            {
                _previousNonClosedState = _state;
                _state = CommandsPanelState.Closed;
            }

            return true;
        }

        if (!RowsContain(x, y)) return _captionRect.Contains(x, y);

        // Panel captions — toggle per-panel Opened/Closed.
        foreach (var row in _panelRows)
        {
            if (row.CaptionRect.Contains(x, y))
            {
                string name = row.Key;
                bool wasOpened = row.Opened;
                _panelOpenedByName[name] = !wasOpened;
                if (!wasOpened) _preferredOpenedPanel = name;
                return true;
            }
        }

        // Command buttons (opened rows only, row-major over the render order).
        // Enabled hit → pressed + fire the command; disabled hit → consumed, no action.
        for (int i = 0; i < _commandButtons.Count; i++)
        {
            if (_commandButtons[i].Button.Rect.Contains(x, y))
            {
                if (_commandButtons[i].Button.Enabled && ButtonEnabled(_commandButtons[i].Button))
                {
                    _pressedCommandButtonIndex = i;
                    var button = _commandButtons[i].Button;
                    _commandClicked(button.CommandTypeId);
                }

                return true;
            }
        }

        // Panel bodies (only opened rows) — consumed, no action.
        foreach (var row in _panelRows)
        {
            if (row is { Opened: true, BodyRect: var br } && br.Contains(x, y))
                return true;
        }

        // Panel caption / body — consumed, no action.
        return _captionRect.Contains(x, y) || _bodyRect.Contains(x, y);
    }

    public bool OnMouseMove(float x, float y)
    {
        if (_pointerX != x || _pointerY != y) _inputRevision++;
        _pointerX = x;
        _pointerY = y;
        _hoveredButtonIndex = _hideShowButtonRect.Contains(x, y) ? 0 : -1;

        _hoveredCommandButtonIndex = -1;
        for (int i = 0; i < _commandButtons.Count; i++)
        {
            if (RowsContain(x, y) && _commandButtons[i].Button.Rect.Contains(x, y))
            {
                _hoveredCommandButtonIndex = i;
                break;
            }
        }

        return _hoveredButtonIndex >= 0 ||
               _hoveredCommandButtonIndex >= 0 ||
               (RowsContain(x, y) && _panelRows.Any(r => r.CaptionRect.Contains(x, y)));
    }

    public void OnMouseUp(float x, float y)
    {
        _inputRevision++;
        _pressedButtonIndex = -1;
        _pressedCommandButtonIndex = -1;
    }

    private float _pointerX = -1, _pointerY = -1;
    internal string? CurrentTimeTooltip { get; private set; }
    internal string? CurrentHealthTooltip { get; private set; }

    // ── Render ──────────────────────────────────────────────────

    public void Render(SKCanvas canvas, IReadOnlyList<InstalledModuleSnapshot> modules, float viewportHeight = float.PositiveInfinity,
        string? ownerObjectId = null)
    {
        if (modules is ImmutableArray<InstalledModuleSnapshot> { IsDefault: true }) modules = Array.Empty<InstalledModuleSnapshot>();
        double multiplier = _motionMultiplier();
        bool same = _cachedPicture is not null && _cachedModules.Length == modules.Count &&
            _cachedHeight == viewportHeight && _cachedOwner == ownerObjectId && _cachedMultiplier == multiplier &&
            _cachedRevision == PresentationRevision && _cachedInputRevision == _inputRevision &&
            ReferenceEquals(_cachedTiles, OwnModuleDiagram?.Tiles);
        if (same)
            for (int i = 0; i < modules.Count; i++)
                if (!ReferenceEquals(_cachedModules[i], modules[i])) { same = false; break; }
        if (!same)
        {
            PreparePresentationResources();
            _cachedPicture?.Dispose();
            _cachedPicture = null;
            using var recorder = new SKPictureRecorder();
            var recording = recorder.BeginRecording(new SKRect(0, 0, PanelWidth + Margin * 2,
                float.IsFinite(viewportHeight) ? Math.Max(1, viewportHeight) : 100000));
            RenderCore(recording, modules, viewportHeight, ownerObjectId);
            _cachedPicture = recorder.EndRecording();
            _cachedModules = modules.ToArray();
            _cachedTiles = OwnModuleDiagram?.Tiles;
            _cachedHeight = viewportHeight; _cachedOwner = ownerObjectId;
            _cachedMultiplier = multiplier;
            _cachedRevision = PresentationRevision;
            _cachedInputRevision = _inputRevision;
        }
        canvas.DrawPicture(_cachedPicture!);
    }

    private void RenderCore(SKCanvas canvas, IReadOnlyList<InstalledModuleSnapshot> modules, float viewportHeight,
        string? ownerObjectId)
    {
        if (OwnModuleDiagram is null && _groupDetails is null) viewportHeight = float.PositiveInfinity;
        _viewportHeight = viewportHeight;
        LayoutButtons();

        _captionRect = new SKRect(
            Margin, Margin,
            Margin + PanelWidth, Margin + CaptionHeight);

        _panelRows.Clear();
        _commandButtons.Clear();
        _allCommandButtons.Clear();

        float rowY = _captionRect.Bottom;

        if (_state != CommandsPanelState.Closed)
        {
            rowY += MainCaptionToPanelsGap;
            var safeModules = modules is ImmutableArray<InstalledModuleSnapshot> { IsDefault: true }
                ? ImmutableArray<InstalledModuleSnapshot>.Empty : modules;
            var panels = ForLesson(_lesson);
            var detailPaint = _detailsPaint!;
            var details = panels.ToDictionary(p => p.Key, p => WrapDetails(
                (_groupDetails?.Invoke(p.Name) ?? []).Concat(ModuleDetails(p.Name, safeModules, OwnModuleDiagram)).ToArray(),
                detailPaint), StringComparer.Ordinal);

            // Reserve the ordinary group captions and prioritize the requested expansion.
            HashSet<string>? visibleBodies = null;
            bool constrainLayout = details.Values.Any(lines => !lines.IsDefaultOrEmpty);
            if (!constrainLayout) _viewportHeight = viewportHeight = float.PositiveInfinity;
            float BodyHeight(string name)
            {
                if (!constrainLayout) return PanelBodyHeight;
                var definition = panels.First(p => p.Key == name);
                int rows = (definition.CommandTypeIds.Length + 3) / 4;
                return BodyPaddingY * 2 + rows * CommandButtonHeight + (rows - 1) * CommandButtonGap +
                    StatusBarHeight + BodyContentInset + details[name].Length * 16f;
            }
            var firstExpanded = panels.OrderBy(p => p.Key == _preferredOpenedPanel ? -1 : ExpansionPriority(p))
                .FirstOrDefault(p => !_panelOpenedByName.TryGetValue(p.Key, out bool requested) || requested);
            float reservedBody = firstExpanded is null ? 0 : BodyHeight(firstExpanded.Key);
            float captionHeight = constrainLayout
                ? Math.Clamp((viewportHeight - rowY - reservedBody - (panels.Length - 1) * CollapsedPanelGap) / panels.Length, 18f, PanelCaptionHeight)
                : PanelCaptionHeight;
            if (constrainLayout)
            {
                visibleBodies = new(StringComparer.Ordinal);
                float remaining = viewportHeight - rowY - panels.Length * captionHeight -
                    (panels.Length - 1) * CollapsedPanelGap;
                foreach (string name in panels.OrderBy(p => p.Key == _preferredOpenedPanel ? -1 : ExpansionPriority(p))
                    .Select(p => p.Key))
                {
                    if (!panels.Any(p => p.Key == name)) continue;
                    if (_panelOpenedByName.TryGetValue(name, out bool requested) && !requested) continue;
                    if (remaining < BodyHeight(name) && name != _preferredOpenedPanel && (visibleBodies.Count > 0 || OwnModuleDiagram is null)) continue;
                    visibleBodies.Add(name);
                    remaining -= BodyHeight(name);
                }
                if (visibleBodies.Count == 0 && _preferredOpenedPanel is { } preferred && panels.Any(p => p.Key == preferred) &&
                    (!_panelOpenedByName.TryGetValue(preferred, out bool preferredRequested) || preferredRequested)) visibleBodies.Add(preferred);
            }

            rowY -= _scrollOffset;
            for (int panelIndex = 0; panelIndex < panels.Length; panelIndex++)
            {
                var panel = panels[panelIndex];
                bool opened = !_panelOpenedByName.TryGetValue(panel.Key, out bool o) || o;
                if (visibleBodies is not null) opened &= visibleBodies.Contains(panel.Key);


                var captionRect = new SKRect(
                    Margin, rowY,
                    Margin + PanelWidth, rowY + captionHeight);

                var bodyRect = opened
                    ? new SKRect(
                        Margin, rowY + captionHeight,
                        Margin + PanelWidth, rowY + captionHeight + BodyHeight(panel.Key))
                    : SKRect.Empty;

                int rowStartOrdinal = _commandButtons.Count;
                var buttons = opened
                    ? BuildCommandButtons(panel, safeModules, bodyRect)
                    : ImmutableArray<CommandButtonGeometry>.Empty;
                int rowEndOrdinalExclusive = _commandButtons.Count;

                // The per-panel status bar overlays the bottom of the panel's own
                // fixed-height body (it never grows the body) and only shows a
                // name when the hovered command button belongs to this panel.
                // Inset by the body padding on
                // every side so it sits inside the panel's frame rather than
                // painting over it.
                var statusBarRect = opened
                    ? new SKRect(
                        bodyRect.Left + BodyContentInset,
                        bodyRect.Bottom - BodyContentInset - StatusBarHeight,
                        bodyRect.Right - BodyContentInset,
                        bodyRect.Bottom - BodyContentInset)
                    : SKRect.Empty;
                string? hoveredText = opened &&
                    _hoveredCommandButtonIndex >= rowStartOrdinal &&
                    _hoveredCommandButtonIndex < rowEndOrdinalExclusive
                        ? DisabledReason?.Invoke(_commandButtons[_hoveredCommandButtonIndex].Button.CommandTypeId) ?? _commandButtons[_hoveredCommandButtonIndex].Label
                        : null;
                _panelRows.Add(new CommandPanelGeometry(panel.Name, opened, captionRect, bodyRect, buttons, statusBarRect,
                    hoveredText, details[panel.Key], _groupTimeTooltip?.Invoke(panel.Name),
                    panel.Name == "Engine" && safeModules.Any(m => m.EngineMotion is not null &&
                        (m.IsDestroyed || m.PowerState != "On" || m.OperationalState != "Ready"))));

                rowY += opened ? (captionHeight + BodyHeight(panel.Key)) : captionHeight;
                if (!opened && panelIndex < panels.Length - 1)
                    rowY += CollapsedPanelGap;
            }
        }

        _maxScroll = Math.Max(0, rowY + _scrollOffset - viewportHeight);
        if (_scrollOffset > _maxScroll)
        {
            _scrollOffset = _maxScroll;
            RenderCore(canvas, modules, viewportHeight, ownerObjectId);
            return;
        }
        float bodyBottom = Math.Min(rowY, viewportHeight);
        _bodyRect = new SKRect(
            Margin, _captionRect.Bottom,
            Margin + PanelWidth, bodyBottom);

        _commandButtonDrawOrdinal = 0;
        DrawCaption(canvas);
        canvas.Save();
        canvas.ClipRect(new SKRect(Margin, _captionRect.Bottom, Margin + PanelWidth, float.IsFinite(viewportHeight) ? viewportHeight : float.MaxValue));
        foreach (var row in _panelRows)
            DrawCommandPanel(canvas, row);
        CurrentTimeTooltip = null;
        CurrentHealthTooltip = null;
        foreach (var row in _panelRows)
        {
            if (!row.Opened || !row.BodyRect.Contains(_pointerX, _pointerY)) continue;
            var tooltips = row.TimeTooltip?.Split('\n').ToList() ?? new List<string>();
            CurrentTimeTooltip = row.TimeTooltip;
            foreach (var tile in OwnModuleDiagram?.Tiles ?? [])
            {
                if (!row.DetailLines.Any(line => line.StartsWith(tile.Name, StringComparison.Ordinal))) continue;
                tooltips.Add($"{tile.Name}: {Localization.Get("World.Panel.Structure")} {tile.Structure}/{tile.StructureMax}");
            }
            CurrentHealthTooltip = tooltips.Count == 0 ? null : string.Join("\n", tooltips);
            float top = Math.Min(_pointerY + 18, viewportHeight - tooltips.Count * 18 - 4);
            if (tooltips.Count > 0)
                canvas.DrawRect(new SKRect(Margin, top, Margin + PanelWidth, top + tooltips.Count * 18 + 4), _panelBgPaint);
            for (int i = 0; i < tooltips.Count; i++)
                canvas.DrawText(tooltips[i], Margin + 4, top + 16 + i * 18, _moduleCaptionTextPaint);
        }
        canvas.Restore();
    }

    private bool RowsContain(float x, float y) => _state != CommandsPanelState.Closed && x >= Margin && x <= Margin + PanelWidth &&
        y >= _captionRect.Bottom && y < _viewportHeight;

    private static ImmutableArray<string> WrapDetails(IReadOnlyList<string> source, SKPaint paint)
    {
        var lines = ImmutableArray.CreateBuilder<string>();
        foreach (string line in source)
        {
            if (line.Contains('\t')) { lines.Add(line); continue; }
            string remaining = line;
            while (paint.MeasureText(remaining) > PanelWidth - 20)
            {
                int count = Math.Max(1, (int)paint.BreakText(remaining, PanelWidth - 20));
                int space = remaining.LastIndexOf(' ', count - 1, count);
                if (space > 0) count = space;
                lines.Add(remaining[..count].TrimEnd());
                remaining = remaining[count..].TrimStart();
            }
            lines.Add(remaining);
        }
        return lines.ToImmutable();
    }

    public bool OnMouseWheel(float x, float y, float delta)
    {
        _inputRevision++;
        if (!float.IsFinite(delta) || delta == 0 || _state == CommandsPanelState.Closed || !RowsContain(x, y) || _maxScroll == 0) return false;
        _scrollOffset = Math.Clamp(_scrollOffset - delta * 48, 0, _maxScroll);
        return true;
    }

    private bool ButtonEnabled(CommandButtonGeometry button) => _isCommandEnabled(button.CommandTypeId);

    private static int ExpansionPriority(CommandPanelDefinition panel) =>
        panel.Name == "Navigation" ? 0 : panel.Name == "Engine" ? 1 : panel.Name == "Space Control" ? 2 : 3;

    /// <summary>
    /// One button per the panel's fixed CommandTypeIds, in declaration order, laid
    /// out in a top-down grid of 4 columns. The label comes from the first
    /// installed module (ordered by Position) exposing matching Commands metadata
    /// (fallback: the type id); enablement from the injected hook.
    /// </summary>
    internal static SKRect CommandBounds(SKRect body, CommandPanelDefinition panel, int index)
    {
        int first = panel.Name == "Navigation" && panel.CommandTypeIds.Length == 5 ? 3 : 4;
        int columns = index < first ? first : panel.CommandTypeIds.Length - first;
        float width = (PanelWidth - 2 * BodyPaddingX - (columns - 1) * CommandButtonGap) / columns;
        float x = body.Left + BodyPaddingX + (index % first) * (width + CommandButtonGap);
        float y = body.Top + BodyPaddingY + (index / first) * (CommandButtonHeight + CommandButtonGap);
        if (NavigationButtons.ForCommand(panel.CommandTypeIds[index]) != null)
            return SKRect.Create(MathF.Round(x + (width - CommandButtonHeight) / 2), y, CommandButtonHeight, CommandButtonHeight);
        return SKRect.Create(x, y, width, CommandButtonHeight);
    }

    private ImmutableArray<CommandButtonGeometry> BuildCommandButtons(
        CommandPanelDefinition panel, IReadOnlyList<InstalledModuleSnapshot> modules, SKRect bodyRect)
    {
        var builder = ImmutableArray.CreateBuilder<CommandButtonGeometry>(panel.CommandTypeIds.Length);
        for (int i = 0; i < panel.CommandTypeIds.Length; i++)
        {
            string commandTypeId = panel.CommandTypeIds[i];
            var metadata = FindCommandMetadataAcrossModules(modules, commandTypeId);
            string label = commandTypeId switch
            {
                FlightModes.Route or FlightModes.Intercept or FlightModes.MatchVelocity or FlightModes.SetSpeed or "Escort" => Localization.Get("Flight." + commandTypeId),
                NavigationComputerCommandTypes.Dock => Localization.Get("Flight.Dock"),
                ShipEngineCommandTypes.SpeedSynchronization => Localization.Get("Flight.SyncSpeed"),
                ShipEngineCommandTypes.DirectionSynchronization => Localization.Get("Flight.SyncHeading"),
                ShipEngineCommandTypes.Brake => Localization.Get("Flight.SlowDown"),
                ShipEngineCommandTypes.Accelerate => Localization.Get("Flight.SpeedUp"),
                ShipEngineCommandTypes.TurnLeftStep => Localization.Get("Flight.Left"),
                ShipEngineCommandTypes.TurnRightStep => Localization.Get("Flight.Right"),
                _ => metadata?.DisplayName ?? commandTypeId
            };

            var geometry = new CommandButtonGeometry(
                commandTypeId, CommandBounds(bodyRect, panel, i),
                _isCommandEnabled(commandTypeId), label);

            builder.Add(geometry);
            _commandButtons.Add((label, geometry));
            _allCommandButtons.Add(geometry);
        }

        return builder.MoveToImmutable();
    }

    /// <summary>
    /// Finds command metadata for <paramref name="commandTypeId"/> across all
    /// installed modules, ordered by Position ascending, returning the first
    /// match — consistent with the click-time module resolution.
    /// </summary>
    private static ModuleCommandSnapshot? FindCommandMetadataAcrossModules(
        IReadOnlyList<InstalledModuleSnapshot> modules, string commandTypeId)
    {
        ModuleCommandSnapshot? result = null;
        int firstPosition = int.MaxValue;
        for (int i = 0; i < modules.Count; i++)
        {
            var module = modules[i];
            if (module.Commands.IsDefaultOrEmpty || (result is not null && module.Position >= firstPosition))
                continue;

            foreach (var command in module.Commands)
            {
                if (command.CommandTypeId != commandTypeId) continue;
                result = command;
                firstPosition = module.Position;
                break;
            }
        }

        return result;
    }

    private void DrawCaption(SKCanvas canvas)
    {
        DrawBeveledCaption(canvas, _captionRect, _mainCaptionBgPaint);

        // HideShow toggle: hide icon when open, show icon when closed.
        var hideShowImage = ResolveHideShowImage();
        DrawButton(canvas, _hideShowButtonRect, 0, hideShowImage);

        float textX = _hideShowButtonRect.Right + Padding + 2f;
        float textY = _captionRect.MidY + _titlePaint.TextSize / 3f;
        canvas.DrawText(Localization.Get("World.Panel.Commands"), textX, textY, _titlePaint);
    }

    private void DrawButton(SKCanvas canvas, SKRect rect, int buttonIndex, SKBitmap? image)
    {
        if (image is not null)
        {
            canvas.DrawBitmap(image, rect);
            return;
        }

        SKPaint fill;
        if (buttonIndex == _pressedButtonIndex && buttonIndex == _hoveredButtonIndex)
            fill = _btnPressedPaint;
        else if (buttonIndex == _hoveredButtonIndex)
            fill = _btnHoverPaint;
        else if (IsActiveButton(buttonIndex))
            fill = _btnActivePaint;
        else
            fill = _btnNormalPaint;

        canvas.DrawRect(rect, fill);
        canvas.DrawRect(rect, _btnBorderPaint);
    }

    private SKBitmap? ResolveHideShowImage()
    {
        bool pressed = _pressedButtonIndex == 0 && _hoveredButtonIndex == 0;
        bool hovered = _hoveredButtonIndex == 0;

        if (_state == CommandsPanelState.Closed)
            return pressed ? _showPressedImage : hovered ? _showHoverImage : _showImage;

        return pressed ? _hidePressedImage : hovered ? _hideHoverImage : _hideImage;
    }

    private bool IsActiveButton(int buttonIndex) => buttonIndex == 0 && _state == CommandsPanelState.Closed;

    private void DrawCommandPanel(SKCanvas canvas, CommandPanelGeometry row)
    {
        DrawBeveledCaption(canvas, row.CaptionRect, _moduleCaptionBgPaint);

        float textX = row.CaptionRect.Left + 40f;
        float textY = row.CaptionRect.MidY + _moduleCaptionTextPaint.TextSize / 3f + ModuleTitleOffsetY;
        canvas.DrawText(TruncateLabel(row.Name == "Navigation" ? Localization.Get("Flight.Autopilot") : row.Name == "Engine" ? Localization.Get("Flight.HandControl") : Localization.WorldPanelCaption(row.Name), _moduleCaptionTextPaint,
            row.CaptionRect.Right - 6 - textX), textX, textY, _moduleCaptionTextPaint);

        if (row.Opened && row.BodyRect.Height > 0)
        {
            TabletopStyle.Field(canvas, row.BodyRect);

            foreach (var button in row.Buttons)
            {
                // Rows are drawn in the same order their buttons were built, so the
                // running ordinal matches the flat _commandButtons index used by the
                // hover/pressed seams and the label lookup.
                DrawCommandButton(canvas, _commandButtonDrawOrdinal++);
                if (button.CommandTypeId == _guidedCommand)
                {
                    using var outline = new SKPaint
                    {
                        Style = SKPaintStyle.Stroke,
                        StrokeWidth = 2,
                        Color = new SKColor(255, 214, 76),
                        IsAntialias = true
                    };
                    canvas.DrawRoundRect(button.Rect, 3, 3, outline);
                }
            }

            DrawPanelStatusBar(canvas, row);
            if (!row.DetailLines.IsDefaultOrEmpty)
            {
                var paint = _detailsPaint!; paint.Color = TabletopStyle.Ink;
                canvas.Save();
                canvas.ClipRect(new SKRect(row.BodyRect.Left + 8, row.BodyRect.Top + 4, row.BodyRect.Right - 8, row.StatusBarRect.Top));
                for (int i = 0; i < row.DetailLines.Length; i++)
                {
                    paint.Color = row.DetailsMuted ? TabletopStyle.Ink.WithAlpha(100) : TabletopStyle.Ink;
                    float y = Math.Max(row.BodyRect.Top + 16, row.Buttons.IsDefaultOrEmpty ? 0 : row.Buttons.Max(b => b.Rect.Bottom) + 16) + i * 16;
                    DrawDetailLine(canvas, row.DetailLines[i], row.BodyRect.Left + 10, y, paint);
                }
                canvas.Restore();
            }
        }
    }

    /// <summary>
    /// Draws the hovered command's name centered in a thin strip at the bottom
    /// of this panel's own body (overlaid, not adding height — see the fixed
    /// <see cref="StatusBarHeight"/> reserved within <see cref="PanelBodyHeight"/>
    /// by every current panel's button grid). No-op when nothing in this panel
    /// is hovered.
    /// </summary>
    private void DrawPanelStatusBar(SKCanvas canvas, CommandPanelGeometry row)
    {
        if (row.StatusBarText is null)
            return;

        TabletopStyle.Field(canvas, row.StatusBarRect);

        float textY = row.StatusBarRect.MidY + _statusBarTextPaint.TextSize / 3f;
        canvas.DrawText(TruncateLabel(row.StatusBarText, _statusBarTextPaint, row.StatusBarRect.Width - 12), row.StatusBarRect.MidX, textY, _statusBarTextPaint);
    }

    private static void DrawBeveledCaption(SKCanvas canvas, SKRect rect, SKPaint backgroundPaint) =>
        TabletopStyle.Draw(canvas, rect, backgroundPaint.Color);

    private void DrawCommandButton(SKCanvas canvas, int index)
    {
        var (label, button) = _commandButtons[index];

        if (NavigationButtons.ForCommand(button.CommandTypeId) is { } navigation)
        {
            var state = !button.Enabled ? ButtonState.Disabled :
                index != _hoveredCommandButtonIndex ? ButtonState.Normal :
                index == _pressedCommandButtonIndex ? ButtonState.Pressed : ButtonState.Hovered;
            if (NavigationButtons.TryDraw(canvas, button.Rect, navigation, state)) return;
        }

        var iconPair = _commandIcons.GetValueOrDefault(button.CommandTypeId);
        var icon = iconPair.Normal;
        if (icon is not null)
        {
            // Icon commands render as a bare image — no button chrome, ever. On
            // hover the "-active" variant is swapped in instead of a background
            // highlight (falling back to the normal icon if no active file was
            // found). The clickable area (button.Rect) and hover/press tracking
            // are unchanged either way, so the cursor still switches to the
            // interactive glyph and clicks still land exactly as they would on a
            // regular button.
            bool isHovered = button.Enabled && index == _hoveredCommandButtonIndex;
            if (isHovered && iconPair.Active is not null)
                icon = iconPair.Active;

            float iconX = button.Rect.MidX - CommandIconSize / 2f;
            float iconY = button.Rect.MidY - CommandIconSize / 2f;
            var iconRect = new SKRect(iconX, iconY, iconX + CommandIconSize, iconY + CommandIconSize);

            byte iconAlpha = button.Enabled ? (byte)255 : (byte)110;
            _commandBtnIconPaint.Color = new SKColor(255, 255, 255, iconAlpha);
            canvas.DrawBitmap(icon, iconRect, _commandBtnIconPaint);
            return;
        }

        // The wide Xenon button frame is only a fallback for commands without a
        // dedicated square icon. Drawing it beneath icon assets leaves visible
        // rectangular wings on both sides of the square.
        DrawCommandButtonChrome(canvas, index, button);

        SKPaint fill;
        if (button.Enabled)
        {
            if (index == _pressedCommandButtonIndex && index == _hoveredCommandButtonIndex)
                fill = _commandBtnPressedPaint;
            else if (index == _hoveredCommandButtonIndex)
                fill = _commandBtnHoverPaint;
            else
                fill = _commandBtnNormalPaint;
        }
        else
        {
            fill = _commandBtnDisabledPaint;
        }

        if (_commandButtonNormalImage is null)
        {
            canvas.DrawRect(button.Rect, fill);
            canvas.DrawRect(button.Rect, _commandBtnBorderPaint);
        }

        var textPaint = button.Enabled ? _commandBtnTextPaint : _commandBtnTextDisabledPaint;
        float scale = LabelScale(textPaint.MeasureText(label), button.Rect.Width);
        canvas.Save();
        canvas.Translate(button.Rect.MidX, button.Rect.MidY);
        canvas.Scale(scale, 1);
        canvas.DrawText(label, 0, textPaint.TextSize / 3f, textPaint);
        canvas.Restore();
    }

    internal static float LabelScale(float measured, float width) => Math.Min(1, (width - 8) / Math.Max(1, measured));

    private void DrawCommandButtonChrome(SKCanvas canvas, int index, CommandButtonGeometry button)
    {
        if (_commandButtonNormalImage is null)
            return;

        SKBitmap image = _commandButtonNormalImage;
        SKPaint? paint = null;

        if (!button.Enabled)
        {
            paint = XenonStyle.DisabledImagePaint;
        }
        else if (index == _pressedCommandButtonIndex && index == _hoveredCommandButtonIndex &&
                 _commandButtonPressedImage is not null)
        {
            image = _commandButtonPressedImage;
        }
        else if (index == _hoveredCommandButtonIndex && _commandButtonHoverImage is not null)
        {
            image = _commandButtonHoverImage;
        }

        NinePatch.Draw(canvas, image, button.Rect, XenonButtonSliceInset, paint);
    }

    private static string TruncateLabel(string label, SKPaint paint, float maxWidth)
    {
        if (paint.MeasureText(label) <= maxWidth)
            return label;

        for (int len = label.Length - 1; len > 0; len--)
        {
            string candidate = label[..len] + "…";
            if (paint.MeasureText(candidate) <= maxWidth)
                return candidate;
        }

        return "…";
    }
}

public enum CommandsPanelState
{
    AllPanels,
    Closed = 2,
}

/// <summary>
/// A fixed, gameplay-grouped set of command types shown as one Commands Panel
/// row. Not derived from installed modules — the panel/command order is fixed
/// by design (see ТЗ "Command Panels по наборам команд").
/// </summary>
public sealed record CommandPanelDefinition(string Name, ImmutableArray<string> CommandTypeIds)
{
    public string Key => Name;
}

public readonly record struct CommandPanelGeometry(
    string Name,
    bool Opened,
    SKRect CaptionRect,
    SKRect BodyRect,
    ImmutableArray<CommandButtonGeometry> Buttons,
    SKRect StatusBarRect,
    string? StatusBarText,
    ImmutableArray<string> DetailLines = default,
    string? TimeTooltip = null,
    bool DetailsMuted = false)
{
    public string Key => Name;
}

public readonly record struct CommandButtonGeometry(
    string CommandTypeId,
    SKRect Rect,
    bool Enabled,
    string? Label = null);
