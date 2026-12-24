using DeepSpaceSaga.Client.UI.Controls;
using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using System.Diagnostics;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen : IScreen
{
    private readonly SnapshotBuffer _buffer;
    private readonly ModuleDiagram _moduleDiagram = new();
    private readonly IMotionPredictor _predictor;
    private readonly CameraState _camera;
    private readonly GridRenderer _grid;
    private ObjectTrailStore _trailStore;
    private readonly FutureTrajectoryProjector _futureTrajectoryProjector;
    private readonly NavigationTrajectoryProjector _navigationTrajectoryProjector;
    private readonly ObjectLabelRenderer _labelRenderer;
    private readonly TacticalMapDepthRenderer _depthRenderer;
    private readonly List<ObjectRenderState> _renderStates = new();
    private readonly FrameMapPoses _mapPoses = new();
    private readonly List<FutureTrajectoryPoint> _futureTrajectoryPoints = new(FutureTrajectoryProjector.MaxSamplePoints);
    private readonly PausedPath _pausedPlayerPath = new(), _pausedTargetPath = new();
    private readonly SolarSystemLayerRenderer _solarSystemLayer = new();
    private readonly Dictionary<string, RenderMotion> _pausedVisualAnchors = new(StringComparer.Ordinal);
    private readonly Dictionary<string, VisualCorrection> _visualCorrections = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ObjectMotionSnapshot> _lastSnapshotBaselineObjects = new(StringComparer.Ordinal);
    private ulong _lastSnapshotBaselineSequence;
    private long _lastSnapshotBaselineGameTimeMs;
    private AuthoritativeSnapshot? _lastFlightBaseline;
    private long _travelEstimateMotionTimeMs;
    private long _lastObservedForwardJumpMs;
    private long _lastObservedBackwardMs;
    private bool _hasSnapshotBaseline;
    private bool _diagInterestingFrame;
    private readonly HashSet<string> _currentVisualObjectIds = new(StringComparer.Ordinal);
    private readonly List<string> _visualObjectIdsToRemove = new();
    private readonly HashSet<string> _initialTrailBootstrapObjectIds = new(StringComparer.Ordinal);
    private readonly GameSessionHandle? _handle;
    internal SKRect RadioBounds { get; private set; }
    private Task<DemoCampaignResponse>? _radioRequest;
    private string? _radioError;
    private readonly Func<long> _timestampProvider;
    private readonly bool _showTrajectoryPrediction;
    private readonly string _tacticalMapSnapshotDirectory;

    /// <summary>
    /// UI-only scale factor applied to the GameSession overlay panels (top-left
    /// Commands Panel, top-right Object Info panel, bottom-right scale/speed
    /// panels, bottom info panels). Never
    /// affects the tactical map, camera, or hit-testing against map objects — only
    /// the UI-pass canvas transform and the UI-space mouse coordinates derived
    /// from it.
    /// </summary>
    private float _uiScale = 1.0f;
    private static readonly float[] AllowedUiScales = { 0.8f, 1.0f, 1.2f, 1.5f, 2.0f };

    // Object paints
    private readonly SKPaint _trailPaint;
    private readonly List<double> _trailLengths = new(256);
    private readonly ObjectTrailGeometry _trailGeometry = new();
    private readonly SKPath _playerShipGlyphPath = new();

    // Shared UI paints
    private readonly SKPaint _panelTextPaint;
    private readonly SKPaint _panelLabelPaint;
    private readonly SKPaint _panelClosePaint;

    // Speed panel paints
    private readonly SKPaint _speedBtnTextPaint;
    private readonly SKPaint _gameTimeTextPaint;
    private readonly SKPaint _speedIndicatorPaint;

    // Scale panel paints
    private readonly SKPaint _scaleBtnTextPaint;
    private readonly SKPaint _scaleIndicatorPaint;

    private int _viewportW;
    private int _viewportH;
    private float _uiViewportW;
    private float _uiViewportH;
    private int _lastViewportW;
    private int _lastViewportH;
    private float _mouseX;
    private float _mouseY;
    private float _uiMouseX;
    private float _uiMouseY;
    private bool _isPanningMap;
    private float _panLastScreenX;
    private float _panLastScreenY;
    private bool _shouldBootstrapInitialTrails = true;
    private bool _capturedInitialTrailBootstrapObjects;
    private long _lastFrameTimestamp;
    private bool _hasLastFrameTimestamp;
    private SimulationSpeed _previousRenderSpeed = SimulationSpeed.Speed1;

    /// <summary>Monotonic start reference for UI-time (status square blink).</summary>
    private readonly long _uiTimeStartTimestamp;

    // Info panel state
    private bool _panelVisible = true;
    private SKRect _lastPanelRect;
    private SKRect _lastCloseRect;

    // Speed state
    private SimulationSpeed _lastNonPauseSpeed = SimulationSpeed.Speed1;
    private SKRect _lastSpeedPanelRect;
    private readonly SKRect[] _speedButtonRects = new SKRect[7];
    private SimulationSpeed[] _renderedSpeedValues = PeaceSpeedValues;

    // Scale state
    private SKRect _lastScalePanelRect;
    private readonly SKRect[] _scaleButtonRects = new SKRect[ScaleLabels.Length];

    // Mechanics panel (bottom-right) state — holds the Finance/Ship/... buttons
    // (DB/Documentation/02-FirstRelease/Screens/Finance.md, DB/Documentation/02-FirstRelease/Screens/Ship.md)
    private SKRect _lastMechanicsPanelRect;
    private SKRect _lastGameTimeRect;
    private SKRect _lastFinanceButtonRect;
    private SKRect _lastShipButtonRect;
    private SKRect _lastTempCharacterImageButtonRect;
    private bool _isTempCharacterImageButtonHovered;
    private static readonly SKPaint PortraitButtonTextPaint = new()
    {
        IsAntialias = true,
        TextSize = 14,
        TextAlign = SKTextAlign.Center,
        Color = new SKColor(220, 220, 220),
        Typeface = DeepSpaceSaga.Client.UI.Controls.MenuStyle.TypefaceRegular
    };
    internal SKRect LastTempCharacterImageButtonRect => _lastTempCharacterImageButtonRect;
    private bool _isFinanceButtonHovered;
    private bool _isShipButtonHovered;

    // Commands Panel (top-left) — ТЗ подзадача 1 skeleton + ТЗ-04 data-driven buttons
    private readonly CommandsPanel _commandsPanel;

    // Object Info Panel (top-right) — mirrors Commands Panel chrome; Player Ship + Selected/Active Object rows
    private readonly ObjectInfoPanel _objectInfoPanel;

    // Mechanics panel paints (bottom-right)
    private readonly SKPaint _mechanicsBtnTextPaint;

    // Camera state
    private bool _isFocusAttachedToPlayer = true;

    // Navigation (Ctrl+Click) state — ТЗ: Navigation Waypoints
    private bool _isCtrlLeftDown;
    private bool _isCtrlRightDown;
    private bool IsCtrlDown => _isCtrlLeftDown || _isCtrlRightDown;

    // Object interaction state — ТЗ: ActiveObject and SelectedObject
    private string? _activeObjectId;
    internal bool BoundToRescue { get; private set; }
    private string? _selectedObjectId;
    private string? _selectedFieldId;
    private string? _selectedPoiId;
    private IReadOnlyList<AiMapPresentation.PoiGeometry> _poiGeometry = [];
    private readonly EnvironmentFieldRenderer _fieldRenderer = new();
    private IReadOnlyList<EnvironmentFieldRenderer.Geometry> _fieldGeometry = [];

    /// <summary>Last snapshot sequence <see cref="ConsumePendingAutoTransition"/> already
    /// checked for a dialogue or docking-state transition — see that method.</summary>
    private ulong? _lastAutoTransitionCheckedSnapshotSequence;
    private bool _wasDocked;
    /// <summary>
    /// True once a real OnMouseMove has reported a position on THIS activation of the
    /// screen. False before the first-ever move (avoids treating the (0,0) field default
    /// as a real cursor position) and reset on every OnActivated/OnDeactivated so a modal
    /// round-trip (e.g. GameMenu closing) never reuses a stale pre-modal position — the
    /// panel/Engine correctly show no ActiveObjectId until a fresh move arrives.
    /// </summary>
    private bool _hasMousePosition;

    // Layout constants
    private const float PanelPaddingX = 10f;
    private const float PanelPaddingY = 8f;
    private const float PanelLineHeight = 16f;
    private const float PanelFontSize = 12f;
    private const float CloseButtonSize = 14f;
    private const float CloseButtonMargin = 4f;
    private const float PanelMargin = 8f;
    private const double VisualReconciliationDurationSeconds = 0.3;
    private const double ReconciliationCorrectionToleranceWorldUnitsSq = 0.25; // 0.5 world unit (~50 m)
    private const double ReconciliationCorrectionToleranceDegrees = 0.25;

    // Speed panel layout
    private const float SpeedBtnW = 32f;
    private const float SpeedBtnH = 22f;
    private const float SpeedBtnGap = 2f;
    private const float SpeedPanelPadX = 6f;
    private const float SpeedPanelPadY = 4f;
    private const float SpeedIndicatorSize = 8f;

    // Scale panel layout
    private const float ScaleBtnW = 32f;
    private const float ScaleBtnH = 22f;
    private const float ScaleBtnGap = 2f;
    private const float ScalePanelPadX = 6f;
    private const float ScalePanelPadY = 4f;
    private const float ScaleIndicatorSize = 8f;
    private const float ScalePanelGapFromSpeed = 4f;
    private const double ScaleSnapTolerance = 0.05;

    // Mechanics panel (bottom-right) layout — one button per gameplay-mechanic
    // window (Finance, Ship, ...), all sharing the same button size.
    private const float MechanicsPanelPadding = 6f;
    private const float MechanicsButtonWidth = 56f;
    private const float PortraitButtonWidth = 188f;
    private const float SnapshotButtonWidth = 84f;
    private const float MechanicsButtonHeight = 32f;
    private const float MechanicsButtonGap = 6f;

    internal string PlayerEngineModuleId => CurrentMotor(_buffer.Latest?.Snapshot);
    internal static string CurrentMotor(AuthoritativeSnapshot? snapshot) => snapshot is { InstalledModules.IsDefaultOrEmpty: false } world &&
 world.InstalledModules.Where(m => m.ModuleTypeId.StartsWith("module.engine.", StringComparison.Ordinal)).MinBy(m => m.Position) is { } motor ?
 motor.ModuleId : "MOD-PLAYER-ENGINE-01";
    private bool WaitingForRescue => _handle?.Connection.RescueWriteStatus is RescueCheckpointStatus.Pending or RescueCheckpointStatus.Failed;

    /// <summary>
    /// Fixed screen-space hit-test radius for ActiveObjectId/SelectedObjectId (ТЗ §54):
    /// exactly 30 px from the drawn marker center (ObjectRenderState.Pose),
    /// independent of zoom, marker size, and uiScale. Border-inclusive (&lt;=).
    /// </summary>
    private const float ObjectHitTestRadiusPx = 30f;

    private SimulationSpeed PanelDisplaySpeed
    {
        get
        {
            if (_buffer.CurrentSpeed != SimulationSpeed.Speed0) _lastNonPauseSpeed = _buffer.CurrentSpeed;
            else if (TeachingDock(_buffer.Latest?.Snapshot) || PaceReason(_buffer.Latest?.Snapshot) != null) _lastNonPauseSpeed = SimulationSpeed.Speed1;
            return PanelTime.EffectiveSpeed(_buffer.CurrentSpeed, _lastNonPauseSpeed);
        }
    }
    private static readonly string[] ExtendedSpeedLabels = ["II", "1x", "2x", "5x", "10x", "20x", "100x"];
    private static readonly SimulationSpeed[] ExtendedSpeedValues = [SimulationSpeed.Speed0, SimulationSpeed.Speed1,
        SimulationSpeed.SpeedDouble, SimulationSpeed.Speed2, SimulationSpeed.SpeedTen, SimulationSpeed.Speed3, SimulationSpeed.Speed4];
    private bool HasExtendedPeaceSpeed => _buffer.Latest?.Snapshot.DemoCampaign?.Aurora?.Phase == "course" || _buffer.CurrentSpeed is SimulationSpeed.SpeedDouble or SimulationSpeed.SpeedTen;
    private string[] SpeedLabels => HasExtendedPeaceSpeed ? ExtendedSpeedLabels : PeaceSpeedLabels;
    private SimulationSpeed[] SpeedValues => HasExtendedPeaceSpeed ? ExtendedSpeedValues : PeaceSpeedValues;
    internal IReadOnlyList<SimulationSpeed> SpeedOptions => SpeedValues;
    private static readonly string[] PeaceSpeedLabels = { "II", "1x", "5x", "20x", "100x" };
    private static readonly SimulationSpeed[] PeaceSpeedValues =
        { SimulationSpeed.Speed0, SimulationSpeed.Speed1, SimulationSpeed.Speed2, SimulationSpeed.Speed3, SimulationSpeed.Speed4 };
    private static readonly string[] ScaleLabels = { "M0.5", "M1", "M10", "M100", "M1000" };
    private double[] ScaleTargets;

    // ── Test seams ──────────────────────────────────────────────

    internal bool IsPanelVisible => _panelVisible;
    internal AuthoritativeSnapshot? FrameEvidenceSnapshot => _buffer.Presented?.Snapshot;
    // A speed acknowledgement may arrive between drawing and the swap.
    // Measure the frame against the snapshot that supplied its poses.
    internal AuthoritativeSnapshot? RenderedFrameSnapshot => _mapPresentationSnapshot;
    internal double CameraFocusX => _camera.FocusX;
    internal double CameraFocusY => _camera.FocusY;
    internal double CameraPixelsPerWorldUnit => _camera.PixelsPerWorldUnit;
    internal FutureTrajectoryPoint? DisplayedPlayerTrajectoryEnd { get; private set; }
    internal SKRect LastPanelRect => _lastPanelRect;
    internal SKRect LastCloseRect => _lastCloseRect;
    internal SimulationSpeed LastNonPauseSpeed => _lastNonPauseSpeed;
    internal SKRect LastSpeedPanelRect => _lastSpeedPanelRect;
    internal IReadOnlyList<SKRect> SpeedButtonRects => new ArraySegment<SKRect>(_speedButtonRects, 0, _renderedSpeedValues.Length);
    internal SKRect LastScalePanelRect => _lastScalePanelRect;
    internal IReadOnlyList<SKRect> ScaleButtonRects => _scaleButtonRects;
    internal SKRect LastMechanicsPanelRect => _lastMechanicsPanelRect;
    internal SKRect LastFinanceButtonRect => _lastFinanceButtonRect;
    internal SKRect LastShipButtonRect => _lastShipButtonRect;
    internal IReadOnlyList<string> ScalePanelLabels => ScaleLabels;
    internal float ScaleIndicatorCenterX => ComputeScaleIndicatorPosition();
    internal CommandsPanel CommandsPanel => _commandsPanel;
    internal ObjectInfoPanel ObjectInfoPanel => _objectInfoPanel;
    internal float UiScale => _uiScale;

    /// <summary>Current frame's client-visible contacts before presentation detail/clustering.</summary>
    internal IReadOnlyList<ObjectRenderState> RenderStates => _renderStates;
    /// <summary>Optional CPU profiling hook; null in normal play. UI-thread only.</summary>
    internal Action<string>? RenderStageCompleted { get; set; }
    internal (int Trails, int Points, int Capacity) TrailStatistics
    {
        get
        {
            int points = 0, capacity = 0;
            foreach (var trail in _trailStore.Trails.Values)
            {
                points += trail.Count;
                capacity += trail.Capacity;
            }
            return (_trailStore.Trails.Count, points, capacity);
        }
    }
    internal bool IsFocusAttachedToPlayer => _isFocusAttachedToPlayer;
    internal IReadOnlyList<ObjectTrailPoint> GetObjectTrail(string objectId) => _trailStore.GetTrail(objectId);
    internal string? ActiveObjectId => _activeObjectId;
    internal string? SelectedObjectId => _selectedObjectId;
    internal string? SelectedFieldId => _selectedFieldId;
    internal string? SelectedPoiId => _selectedPoiId;
    internal ObjectInfoPanelData? PlayerShipInfo => ToObjectInfoPanelData(FindPlayerShip(_renderStates));
    /// <summary>Object Info prioritizes a selected POI/field, then the cycled real selection; otherwise hover precedes the last real click.</summary>
    internal ObjectInfoPanelData? SelectedOrActiveObjectInfo => SelectedPoiInfo() ?? SelectedFieldInfo() ?? (_activeObjectId is not null && _selectionCycleIndex == 0
        ? ToObjectInfoPanelData(FindRenderStateById(_activeObjectId), FindPlayerShip(_renderStates))
        : ToObjectInfoPanelData(FindRenderStateById(_selectedObjectId), FindPlayerShip(_renderStates)));

    private ObjectInfoPanelData? SelectedPoiInfo()
    {
        var point = _poiGeometry.FirstOrDefault(p => p.Data.ObjectId == _selectedPoiId)?.Data;
        return point is null ? null : new(point.ObjectId, point.Name, 0, 0, null, PoiDescription: point.Description);
    }

    private ObjectInfoPanelData? SelectedFieldInfo()
    {
        var field = _fieldGeometry.FirstOrDefault(f => f.Data.Id == _selectedFieldId)?.Data;
        return field is null ? null : new(field.Id, field.Kind, 0, 0, null, FieldKind: field.Kind, FieldIntensity: field.Intensity);
    }

    // ── Constructor ─────────────────────────────────────────────

    public GameSessionScreen(
        SnapshotBuffer buffer,
        IMotionPredictor predictor,
        GameSessionHandle? handle = null,
        Func<long>? timestampProvider = null,
        bool showTrajectoryPrediction = true,
        float uiScale = 1.0f,
        TacticalMapSettings? mapSettings = null,
        string? tacticalMapSnapshotDirectory = null,
        TacticalBattleInputSettings? tacticalBattleInputs = null,
        ManeuverInputSettings? maneuverInputs = null)
    {
        _buffer = buffer;
        var initial = buffer.Latest?.Snapshot;
        BoundToRescue = initial?.DemoCampaign?.Aurora?.Phase == "rescued";
        _selectedObjectId = BoundToRescue ? initial!.DemoCampaign!.Aurora!.StationId : initial?.SelectedObjectId;
        if (BoundToRescue) handle?.UpdateObjectInteractionState(null, _selectedObjectId);
        ManeuverInputs = (maneuverInputs ?? ManeuverInputSettings.Default).Validate();
        _tacticalBattleInputs = tacticalBattleInputs ?? TacticalBattleInputSettings.Default;
        _predictor = predictor;
        _handle = handle;
        InitializeDebugTuning();
        _timestampProvider = timestampProvider ?? Stopwatch.GetTimestamp;
        _showTrajectoryPrediction = showTrajectoryPrediction;
        _tacticalMapSnapshotDirectory = tacticalMapSnapshotDirectory ?? TacticalMapSnapshotWriter.DefaultDirectory;
        _uiScale = ValidateUiScale(uiScale);
        _uiTimeStartTimestamp = _timestampProvider();

        _mapSettings = _configuredMapSettings = (mapSettings ?? new()).Validate();
        ScaleTargets = _mapSettings.ScaleTargets;
        _camera = new CameraState(focusX: 10000, focusY: 10000, pixelsPerWorldUnit: ScaleTargets[0]);
        _grid = new GridRenderer(_mapSettings);
        _trailStore = new ObjectTrailStore(_predictor, _timestampProvider);
        _futureTrajectoryProjector = new FutureTrajectoryProjector(_predictor);
        _navigationTrajectoryProjector = new NavigationTrajectoryProjector();
        _labelRenderer = new ObjectLabelRenderer();
        _depthRenderer = new TacticalMapDepthRenderer();

        _trailPaint = new SKPaint { Color = new SKColor(190, 190, 190, 160), Style = SKPaintStyle.Stroke, StrokeWidth = 2f, IsAntialias = true };


        var typeface = SKTypeface.FromFamilyName("Consolas") ?? SKTypeface.Default;

        _panelTextPaint = new SKPaint { Color = new SKColor(200, 200, 200), TextSize = PanelFontSize, IsAntialias = true, Typeface = typeface };
        _panelLabelPaint = new SKPaint { Color = new SKColor(140, 140, 140), TextSize = PanelFontSize, IsAntialias = true, Typeface = typeface };
        _panelClosePaint = new SKPaint { Color = new SKColor(180, 80, 80), TextSize = CloseButtonSize, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };

        _gameTimeTextPaint = new SKPaint { Color = new SKColor(220, 235, 240), TextSize = 14f, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };
        _speedBtnTextPaint = new SKPaint { Color = new SKColor(180, 180, 180), TextSize = 11f, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };
        _speedIndicatorPaint = new SKPaint { Color = new SKColor(80, 200, 80), Style = SKPaintStyle.Fill, IsAntialias = true };

        _scaleBtnTextPaint = new SKPaint { Color = new SKColor(180, 180, 180), TextSize = 11f, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };
        _scaleIndicatorPaint = new SKPaint { Color = new SKColor(80, 200, 80), Style = SKPaintStyle.Fill, IsAntialias = true };

        _mechanicsBtnTextPaint = new SKPaint { Color = new SKColor(200, 200, 200), TextSize = 13f, IsAntialias = true, Typeface = typeface, TextAlign = SKTextAlign.Center };

        _commandsPanel = new CommandsPanel(IsModuleCommandEnabled, SendCommandFromPanel,
            motionMultiplier: () => PanelDisplaySpeed.MotionTimeMultiplier(),
            groupDetails: GetEnginePanelDetails, groupTimeTooltip: GetEnginePanelTimeTooltip);
        _objectInfoPanel = new ObjectInfoPanel();
    }

    /// <summary>
    /// Falls back to 1.0 (100%) whenever the requested scale is outside the allowed
    /// set — an invalid uiScale must never break rendering.
    /// </summary>
    private static float ValidateUiScale(float scale) =>
        Array.Exists(AllowedUiScales, v => Math.Abs(v - scale) < 0.001f) ? scale : 1.0f;

    /// <summary>
    /// Applies a new UI scale immediately to this already-open session screen
    /// (called from Settings while the game session is running). The map, camera,
    /// and simulation state are never touched by this call.
    /// </summary>
    internal void SetUiScale(float scale) => _uiScale = ValidateUiScale(scale);

    // ── IScreen ─────────────────────────────────────────────────

    public void OnActivated()
    {
        PrepareDockTutorial();
        // Wait for a fresh MouseMove before hit-testing again — the position we had
        // before this screen was last deactivated (e.g. under a since-closed modal) is
        // stale and must not silently reactivate an object under it.
        _hasMousePosition = false;
    }

    public void OnRemoved()
    {
        _dockTutorial?.Dispose();
        _fieldRenderer.ReleaseClouds();
    }

    public void OnInputReset()
    {
        _dragRoute = -1;
        _numberInput = null;
        _speedInput = null;
        _navigationDrag = NavigationDrag.None;
        _navigationPress = null;
        CancelManeuverInput();
        _isPanningMap = _isCtrlLeftDown = _isCtrlRightDown = false;
    }

    public void OnDeactivated()
    {
        _numberInput = null;
        _speedInput = null;
        _navigationDrag = NavigationDrag.None;
        _navigationPress = null;
        _tacticalBattleEntry.ResetInput();
        _commandsPanel.ReleasePresentationCache();
        CancelManeuverInput();
        DisposeDebugTuning();
        _zoomTransition.Cancel();
        _isPanningMap = false;
        _selectionCycle = []; _selectionCycleIndex = 0;
        _isCtrlLeftDown = false;
        _isCtrlRightDown = false;
        _hasMousePosition = false;
        SetActiveObjectId(null);
    }

    public ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (WaitingForRescue) return ScreenEvent.None;
        if (HandleDebugMouse(x, y, button)) return ScreenEvent.None;
        // UI panels are laid out and hit-tested in logical (unscaled) space — the
        // raw window coordinates must be converted before testing against them.
        // The map (below) always uses the raw x, y.
        float uiX = x / _uiScale;
        float uiY = y / _uiScale;

        if (button == MouseButton.Left)
        {
            if (ActiveDockTutorial?.Click(uiX, uiY) == true)
                return ScreenEvent.None;
            if (_numberInput != null && _numberTitle != null) return ScreenEvent.None;
            if (_mapPoint != null && ChoosePoint(uiX, uiY))
            {
                if (_openPort) { _openPort = false; return ScreenEvent.OpenStation; }
                return ScreenEvent.None;
            }
            if (ProposalClick(uiX, uiY) || _flightCard.Draft != null &&
                (ArrivalClick(uiX, uiY) || LimitClick(uiX, uiY) || ChooseDraft(uiX, uiY))) return ScreenEvent.None;
            if (RadioBounds.Contains(uiX, uiY))
            {
                if (_radioRequest is not { IsCompleted: false } && _handle?.DemoCampaign is { Story: { } story } campaign &&
                    story.OptionalEvents.FirstOrDefault(e => !e.Consumed) is { } message)
                {
                    _radioError = null;
                    _radioRequest = _handle.ExecuteDemoCampaignAsync(new OpenDemoEventCommand(Guid.NewGuid().ToString("N"), campaign.Revision, message.Id)).AsTask();
                }
                return ScreenEvent.None;
            }
            if (_flightCard.Draft == null && (ArrivalClick(uiX, uiY) || LimitClick(uiX, uiY))) return ScreenEvent.None;
            if (CanOpenTacticalBattle && _tacticalBattleEntry.OnMouseDown(uiX, uiY, button))
            {
                _tacticalBattleEntry.HasFocus = false;
                return ScreenEvent.OpenTacticalBattle;
            }
        }

        if (button == MouseButton.Left && NavigationPanelDown(uiX, uiY)) return ScreenEvent.None;
        if (_flightCard.Draft != null && button == MouseButton.Left && !_limitRect.Contains(uiX, uiY) && _mapPoint == null &&
            RouteMouseDown(x, y, uiX, uiY)) return ScreenEvent.None;
        if (button == MouseButton.Right)
        {
            // Right-click on a UI panel is not a map click — it must not reset the
            // selection (ТЗ §54). Elsewhere on the map, right-click always clears
            // SelectedObjectId (regardless of hitting an object or empty space),
            // never touches ActiveObjectId, and never moves the camera or sends a
            // navigation command.
            if (!IsClickOnUiPanel(uiX, uiY))
            {
                _selectedFieldId = null; _selectedPoiId = null;
                SetSelectedObjectId(null);
                var (wx, wy) = _camera.ScreenToWorld(x, y, _viewportW, _viewportH);
                if (ObjectiveAt(x, y) is { } goal)
                {
                    ShowPointMenu(uiX, uiY, new(goal.X, goal.Y));
                    _pointGoal = goal;
                    _pointMenu.Bottom = _pointMenu.Top + PointMenuHeight;
                    return ScreenEvent.None;
                }
                if (GroupAt(x, y) is { } group)
                {
                    ShowPointMenu(uiX, uiY, new(group.X, group.Y), group.IsDetected && group.ObservationAgeMotionMs == 0 ? group.Id : null);
                    return ScreenEvent.None;
                }
                var hit = FindRenderStateById(PickMapItem(x, y).Id);
                ShowPointMenu(uiX, uiY, hit == null ? new(wx, wy) : new(hit.Value.Pose.X, hit.Value.Pose.Y), hit?.Pose.ObjectId);
            }

            return ScreenEvent.None;
        }

        if (button != MouseButton.Left)
            return ScreenEvent.None;

        // The diagnostic overlay must remain dismissible even in a crowded viewport.
        if (_panelVisible && _lastCloseRect.Contains(uiX, uiY))
        {
            _panelVisible = false;
            return ScreenEvent.None;
        }

        if (SpeedClick(uiX, uiY)) return ScreenEvent.None;
        if (HandleMapToolbarClick(uiX, uiY)) return ScreenEvent.None;

        // 0. Scale panel buttons (left of speed panel — check first)
        int scaleIdx = HitTestScalePanel(uiX, uiY);
        if (scaleIdx >= 0)
        {
            if (scaleIdx == 3 && _chapterRadius > 0 && ChapterSurvey is { } survey)
                ShowChapterOverview(survey, ScaleTargets[scaleIdx]);
            else ApplyScale(ScaleTargets[scaleIdx]);
            return ScreenEvent.None;
        }

        // 1. Speed panel buttons
        int speedIdx = HitTestSpeedPanel(uiX, uiY);
        if (speedIdx >= 0)
        {
            ApplySpeed(_renderedSpeedValues[speedIdx]);
            return ScreenEvent.None;
        }

        // 1.5. Mechanics panel buttons (bottom-right)
        if (_lastFinanceButtonRect.Contains(uiX, uiY))
            return ScreenEvent.OpenFinance;
        if (_lastShipButtonRect.Contains(uiX, uiY))
            return ScreenEvent.OpenShip;
        if (_lastJournalButtonRect.Contains(uiX, uiY))
            return ScreenEvent.OpenContracts;
        if (!PublicDemoProfile.Enabled && _lastTempCharacterImageButtonRect.Contains(uiX, uiY))
            return ScreenEvent.OpenTempCharacterImage;

        // 4. Info panel (consume, don't pan)
        if (_panelVisible && _lastPanelRect.Contains(uiX, uiY))
        {
            return ScreenEvent.None;
        }

        // Commands are below the entire info overlay, not just its close button.
        if (HandleFlightClick(uiX, uiY)) return ScreenEvent.None;
        if (_commandsPanel.OnMouseDown(uiX, uiY))
        {
            if (_openPort) { _openPort = false; return ScreenEvent.OpenStation; }
            return ScreenEvent.None;
        }

        // 5. Object Info panel (top-right) — consume clicks, don't pan
        if (_objectInfoPanel.OnMouseDown(uiX, uiY))
            return ScreenEvent.None;
        if (IsClickOnUiPanel(uiX, uiY)) return ScreenEvent.None;
        if (_pickRoute)
        {
            _pickRoute = false;
            var (rx, ry) = _camera.ScreenToWorld(x, y, _viewportW, _viewportH);
            var target = PickMapItem(x, y).Id;
            _pointGoal = ObjectiveAt(x, y);
            var contact = ObservedContact(_buffer.Latest!.Snapshot, target);
            OpenRoute(new(_pointGoal?.X ?? contact?.X ?? rx, _pointGoal?.Y ?? contact?.Y ?? ry), contact?.ObjectId);
            return ScreenEvent.None;
        }
        if (TryExpandMapCluster(x, y)) return ScreenEvent.None;

        // Stable overlap cycling precedes map panning and Ctrl+Click navigation.
        // Descriptor selections stay client-local. A unique player candidate enables
        // Follow; cycling overlapping objects preserves the camera for the next click.
        var picked = PickMapItem(x, y);
        if (picked.Kind is 1 or 2)
        {
            _selectedPoiId = picked.Kind == 1 ? picked.Id : null;
            _selectedFieldId = picked.Kind == 2 ? picked.Id : null;
            return ScreenEvent.None;
        }
        string? hitObjectId = picked.Id;
        if (hitObjectId is not null)
        {
            _selectedFieldId = null; _selectedPoiId = null;
            SetSelectedObjectId(hitObjectId);

            if (hitObjectId == _buffer.Presented?.Snapshot.PlayerShipObjectId && _selectionCycle.Length == 1)
            {
                SetFollowPlayer();
            }

            // While docked, a successful navigation.dock physically snaps the ship onto
            // the station with only a (1, 1) world-unit offset (requirements Docking.md)
            // — at any normal zoom the two markers sit within 1-2 screen px of each other,
            // so FindNearestObjectId's nearest/tie-break result between them is effectively
            // unpredictable pixel-by-pixel. Clicking either the docked station OR the
            // player ship itself (authoritative IsDocked/DockedStationObjectId from the
            // snapshot) therefore (re)opens the Station screen — clicking "the ship" and
            // clicking "the station" are the same physical spot once docked. Docking
            // itself is unaffected by this click either way.
            var snapshot = _buffer.Presented?.Snapshot;
            var playerShip = snapshot?.Objects.FirstOrDefault(o => o.ObjectId == snapshot.PlayerShipObjectId);
            if (playerShip is { IsDocked: true } dockedShip &&
                (hitObjectId == dockedShip.DockedStationObjectId || hitObjectId == dockedShip.ObjectId))
            {
                return ScreenEvent.OpenStation;
            }

            return ScreenEvent.None;
        }

        // 5.6. Ctrl+Click navigation: free map area only (object case handled above)
        // — send exactly one engine.orbit command with world coordinates.
        // The camera focus is NOT changed.
        if (IsCtrlDown)
        {
            var (navWorldX, navWorldY) = _camera.ScreenToWorld(x, y, _viewportW, _viewportH);
            SendNavigationCommand(navWorldX, navWorldY);
            return ScreenEvent.None;
        }

        // 6. Map click -> start a potential drag-pan. The camera no longer jumps/
        // re-centers on a plain click by itself (disabled per user feedback: the
        // jump fought with dragging, making it feel broken) — only actual mouse
        // movement while held pans the camera, in OnMouseMove below.
        _zoomTransition.Cancel();
        _isFocusAttachedToPlayer = false;
        _isPanningMap = true;
        _panLastScreenX = x;
        _panLastScreenY = y;
        return ScreenEvent.None;
    }

    /// <summary>Convenience shortcut for a left click — kept for existing call sites/tests.</summary>
    public ScreenEvent OnMouseDown(float x, float y) => OnMouseDown(x, y, MouseButton.Left);

    public bool OnMouseMove(float x, float y)
    {
        // Keep the current cursor even when an overlay consumes this event:
        // Render recomputes map hover without waiting for another mouse move.
        // Raw coordinates serve camera hit-testing; UI coordinates are logical.
        _mouseX = x;
        _mouseY = y;
        _uiMouseX = x / _uiScale;
        _uiMouseY = y / _uiScale;
        _hasMousePosition = true;
        if (_navigationDrag != NavigationDrag.None) return true;
        if (DragRoute(x, y)) return true;
        if (!TacticalBattleEntryBounds.Contains(_uiMouseX, _uiMouseY)) _tacticalBattleEntry.ResetInput();

        if (_debugTuningPanel.Contains(_uiMouseX, _uiMouseY) || ActiveDockTutorial?.Contains(_uiMouseX, _uiMouseY) == true)
        {
            _panLastScreenX = x; _panLastScreenY = y;
            _commandsPanel.OnMouseMove(-1, -1); _objectInfoPanel.OnMouseMove(-1, -1);
            _isFinanceButtonHovered = _isShipButtonHovered = _isJournalButtonHovered = _isTempCharacterImageButtonHovered = false;
            SetActiveObjectId(null); return true;
        }
        if (double.Hypot(x - _selectionCycleX, y - _selectionCycleY) > 3) { _selectionCycle = []; _selectionCycleIndex = 0; }
        if (_isPanningMap)
        {
            float dx = x - _panLastScreenX;
            float dy = y - _panLastScreenY;
            if (dx != 0f || dy != 0f)
            {
                double ppu = _camera.PixelsPerWorldUnit;
                _camera.SetFocus(_camera.FocusX - dx / ppu, _camera.FocusY - dy / ppu);
            }
            _panLastScreenX = x;
            _panLastScreenY = y;
        }

        RecomputeActiveObjectId();
        _isFinanceButtonHovered = _lastFinanceButtonRect.Contains(_uiMouseX, _uiMouseY);
        _isShipButtonHovered = _lastShipButtonRect.Contains(_uiMouseX, _uiMouseY);
        _isJournalButtonHovered = _lastJournalButtonRect.Contains(_uiMouseX, _uiMouseY);
        _isTempCharacterImageButtonHovered = !PublicDemoProfile.Enabled && _lastTempCharacterImageButtonRect.Contains(_uiMouseX, _uiMouseY);
        bool objectInfoHovered = _objectInfoPanel.OnMouseMove(_uiMouseX, _uiMouseY);
        bool infoOverlayHovered = _panelVisible && _lastPanelRect.Contains(_uiMouseX, _uiMouseY);
        bool commandHovered = infoOverlayHovered
            ? _commandsPanel.OnMouseMove(-1, -1) : _commandsPanel.OnMouseMove(_uiMouseX, _uiMouseY);
        bool battleHovered = CanOpenTacticalBattle && _tacticalBattleEntry.OnMouseMove(_uiMouseX, _uiMouseY);
        return NavigationPanelHit(_uiMouseX, _uiMouseY) || battleHovered || commandHovered || objectInfoHovered || _isFinanceButtonHovered || _isShipButtonHovered || _isJournalButtonHovered || _isTempCharacterImageButtonHovered ||
            _mapViewButtons.Where((_, i) => IsMapViewAvailable(i)).Any(r => r.Contains(_uiMouseX, _uiMouseY));
    }

    public void OnMouseUp(float x, float y)
    {
        _dragRoute = -1;
        _mouseX = x;
        _mouseY = y;
        _uiMouseX = x / _uiScale;
        _uiMouseY = y / _uiScale;
        _isPanningMap = false;
        ReleaseNavigationDrag(_uiMouseX, _uiMouseY);
        EndAxisPress();
        _commandsPanel.OnMouseUp(_uiMouseX, _uiMouseY);
        _objectInfoPanel.OnMouseUp(_uiMouseX, _uiMouseY);
    }

    public ScreenEvent OnMouseWheel(float x, float y, float delta)
    {
        if (HandleDebugMouse(x, y, null, delta)) return ScreenEvent.None;
        if (ActiveDockTutorial?.Wheel(x / _uiScale, y / _uiScale, delta) == true) return ScreenEvent.None;
        if (_numberInput != null || _mapPoint != null && _pointMenu.Contains(x / _uiScale, y / _uiScale) ||
            _proposal != null && _proposalRect.Contains(x / _uiScale, y / _uiScale)) return ScreenEvent.None;
        if (_objectInfoPanel.Scroll(x / _uiScale, y / _uiScale, delta)) return ScreenEvent.None;
        if (_commandsPanel.OnMouseWheel(x / _uiScale, y / _uiScale, delta)) return ScreenEvent.None;
        if (!float.IsFinite(delta) || delta == 0 || _viewportW <= 0 || _viewportH <= 0 ||
            IsClickOnUiPanel(x / _uiScale, y / _uiScale))
            return ScreenEvent.None;
        ZoomBy(delta / _mapSettings.WheelUnitsPerStep, x, y);
        return ScreenEvent.None;
    }

    public ScreenEvent OnKeyDown(Key key)
    {
        if (WaitingForRescue) return key == Key.Escape ? ScreenEvent.OpenGameMenu : ScreenEvent.None;
        if (key == Key.Escape && _navigationDrag != NavigationDrag.None) { _navigationDrag = NavigationDrag.None; return ScreenEvent.None; }
        if (NumberKey(key)) return ScreenEvent.None;
        if (key == Key.Escape && _proposal != null) { _proposal = null; return ScreenEvent.None; }
        if (key == Key.Escape && _pickRoute) { _pickRoute = false; return ScreenEvent.None; }
        if (key == Key.Escape && _mapPoint == null && _flightCard.Draft != null)
        { ClearDraft(); return ScreenEvent.None; }
        if (key == Key.Escape && _mapPoint != null) { _mapPoint = null; return ScreenEvent.None; }
        if (SpeedEditorKey(key)) return ScreenEvent.None;
        if (HandleDebugKey(key)) return ScreenEvent.None;
        if (!IsCtrlDown && ActiveDockTutorial?.KeyDown(key) == true) return ScreenEvent.None;
        if (!PublicDemoProfile.Enabled && CanOpenTacticalBattle && _tacticalBattleInputs.ShortcutAvailable && key == _tacticalBattleInputs.TacticalBattle)
            return ScreenEvent.OpenTacticalBattle;
        if (HandleManeuverKey(key)) return ScreenEvent.None;
        if (key is Key.Equal or Key.KeypadAdd or Key.Minus or Key.KeypadSubtract)
        {
            ZoomBy(key is Key.Equal or Key.KeypadAdd ? 1 : -1, _viewportW / 2f, _viewportH / 2f);
            return ScreenEvent.None;
        }
        if (key == Key.Home) { SetFollowPlayer(); return ScreenEvent.None; }
        if (key == Key.End) { FitMapView(MapFitMode.System); return ScreenEvent.None; }
        if (key == Key.ControlLeft)
        {
            _isCtrlLeftDown = true;
            return ScreenEvent.None;
        }

        if (key == Key.ControlRight)
        {
            _isCtrlRightDown = true;
            return ScreenEvent.None;
        }

        if (key == Key.C && IsCtrlDown)
        {
            // Reattach camera focus to the player ship. Object selection no longer
            // makes the camera follow another object (story-20260827-083137.md UX
            // change), so there is no "detach from a followed non-player object"
            // case to handle here anymore — Ctrl+C always reattaches to the player.
            SetFollowPlayer();
            return ScreenEvent.None;
        }

        if (key == Key.Escape)
            return ScreenEvent.OpenGameMenu;

        if (key == Key.I)
        {
            _panelVisible = true;
            return ScreenEvent.None;
        }

        if (key == Key.F)
        {
            if (IsCtrlDown) return ScreenEvent.OpenFinance;
            FitMapView(MapFitMode.Route);
            return ScreenEvent.None;
        }

        if (key == Key.S && IsCtrlDown)
            return ScreenEvent.OpenShip;

        if (key == Key.J && IsCtrlDown)
            return ScreenEvent.OpenContracts; // EP-0034 US-0006 obligations journal

        if (key == Key.Space)
        {
            TogglePause();
            return ScreenEvent.None;
        }

        if (key == Key.F5)
            return ScreenEvent.QuickSave;

        if (key == Key.F9)
            return ScreenEvent.QuickLoad;

        // Number keys 1..4 select running speeds; Space toggles pause.
        if (key >= Key.Number1 && key <= Key.Number4)
        {
            ApplySpeed(SpeedValues[1 + (int)(key - Key.Number1)]);
            return ScreenEvent.None;
        }

        return ScreenEvent.None;
    }

    internal void SynchronizeModifiers(bool controlLeft, bool controlRight)
    {
        _isCtrlLeftDown = controlLeft;
        _isCtrlRightDown = controlRight;
    }

    public void OnKeyUp(Key key)
    {
        ReleaseManeuverKey(key);
        if (key == Key.ControlLeft)
            _isCtrlLeftDown = false;
        else if (key == Key.ControlRight)
            _isCtrlRightDown = false;
    }

    // ── Speed control ───────────────────────────────────────────

    private void TogglePause()
    {
        var current = _buffer.CurrentSpeed;
        if (current == SimulationSpeed.Speed0)
        {
            ApplySpeed(TeachingDock(_buffer.Latest?.Snapshot) ? SimulationSpeed.Speed1 : _lastNonPauseSpeed);
        }
        else
        {
            _lastNonPauseSpeed = current;
            ApplySpeed(SimulationSpeed.Speed0);
        }
    }

    private void ApplySpeed(SimulationSpeed speed)
    {
        if (speed != SimulationSpeed.Speed0)
            _lastNonPauseSpeed = speed;

        if (_handle is not null)
            _ = _handle.SetSpeedAsync(speed);
        else
            _buffer.CurrentSpeed = speed; // fallback for tests
    }

    private int HitTestSpeedPanel(float x, float y)
    {
        for (int i = 0; i < _renderedSpeedValues.Length; i++)
        {
            if (_speedButtonRects[i].Contains(x, y))
                return i;
        }
        return -1;
    }

    private void SendEngineCommand(string commandType)
    {
        var playerShipObjectId = _buffer.LatestPrediction?.BufferedSnapshot.Snapshot.PlayerShipObjectId;
        if (_handle is null || string.IsNullOrWhiteSpace(playerShipObjectId))
            return;

        _ = _handle.SendEngineCommandAsync(playerShipObjectId, PlayerEngineModuleId, commandType);
    }

    // ── Commands Panel (top-left) hooks — ТЗ-04 ─────────────────

    /// <summary>
    /// Data-driven enablement for Commands Panel buttons: the target requirement
    /// comes from the snapshot's per-module command metadata. "point" commands are
    /// never enabled from the panel (Ctrl+Click map navigation is the only path);
    /// "object" commands (match/scanner) require SelectedObjectId; engine commands
    /// additionally respect the engine command panel rules. A button is also
    /// disabled when no installed module currently exposes the commandType, or when
    /// its target metadata is missing (never send a command blind). navigation.stationsList
    /// has no station-list screen yet, so it stays visible but always disabled.
    /// </summary>
    internal bool IsModuleCommandEnabled(string commandType)
    {
        if (IsFlightPicker(commandType)) return FlightDisabledReason(commandType) == null;
        if ((_selectedFieldId is not null || _selectedPoiId is not null) && FindCommandTarget(commandType) == "object") return false;
        var snapshot = _buffer.Presented?.Snapshot;
        if (commandType == NavigationComputerCommandTypes.Dock && AiMapPresentation.Base(snapshot, _selectedObjectId) is not null)
            return false;
        if (snapshot is not null && FindPlayerShipMotion(snapshot)?.IsDestroyed == true)
            return false;
        if (commandType == NavigationComputerCommandTypes.StationsList)
            return false; // no station-list screen yet — visible, always disabled this pass

        string? moduleId = ResolveModuleId(commandType);
        if (moduleId is null)
            return false; // no installed module exposes this commandType

        if (commandType == ScannerCommandTypes.StructuralScan)
        {
            var selected = snapshot?.Objects.FirstOrDefault(o => o.ObjectId == _selectedObjectId);
            var module = snapshot?.InstalledModules.FirstOrDefault(m => m.ModuleId == moduleId);
            return FindCommandTarget(commandType) == "object"
                && selected is { IsDestroyed: false, Survey: { CompositionKnown: false, CanStructuralScan: true } }
                && module is { PowerState: "On", OperationalState: "Ready", StructurePoints: > 0, ActiveCommandType: null };
        }

        string? target = FindCommandTarget(commandType);
        switch (target)
        {
            case "point":
                return false;
            case "object":
                if (commandType is ShipEngineCommandTypes.SpeedSynchronization or ShipEngineCommandTypes.DirectionSynchronization)
                    return snapshot != null && ObservedContact(snapshot, _selectedObjectId) != null;
                return _selectedObjectId is not null && !IsSurveyMarker(snapshot?.DemoCampaign?.Survey,
                    snapshot?.DemoCampaign?.WreckScan, _selectedObjectId);
            case "none":
                return commandType.StartsWith("engine.", StringComparison.Ordinal)
                    ? CanSendEngineCommand(commandType, _buffer.Presented?.Snapshot)
                    : true;
            default:
                return false; // metadata missing — never send a command blind
        }
    }

    /// <summary>
    /// Send a command from a Commands Panel button. Fire-and-forget like the engine
    /// panel — the authoritative engine validates the command and its target. The
    /// panel groups commands by gameplay meaning, so the addressed installed module
    /// is resolved here by matching CommandTypeIds (first module by Position).
    /// Dock requests open a dialogue only after the authoritative snapshot confirms it.
    /// </summary>
    private void SendCommandFromPanel(string commandType)
    {
        if (IsFlightPicker(commandType)) { OpenFlightPicker(commandType); return; }
        if ((_selectedFieldId is not null || _selectedPoiId is not null) && FindCommandTarget(commandType) == "object") return;
        if (FindCommandTarget(commandType) == "object" && !IsModuleCommandEnabled(commandType)) return;

        string? moduleId = ResolveModuleId(commandType);
        if (moduleId is null)
            return; // defensive — IsModuleCommandEnabled already gates this

        var playerShipObjectId = _buffer.LatestPrediction?.BufferedSnapshot.Snapshot.PlayerShipObjectId;
        if (_handle is null || string.IsNullOrWhiteSpace(playerShipObjectId))
            return;

        string? targetObjectId = FindCommandTarget(commandType) == "object" ? _selectedObjectId : null;

        if (commandType is ShipEngineCommandTypes.TurnLeftStep or ShipEngineCommandTypes.TurnRightStep or
            ShipEngineCommandTypes.Accelerate or ShipEngineCommandTypes.Brake)
        {
            BeginAxisPress(commandType, Environment.TickCount64);
            return;
        }
        _ = _handle.SendCommandAsync(playerShipObjectId, moduleId, commandType, targetObjectId);
    }

    /// <summary>
    /// Resolves the installed module that should receive <paramref name="commandType"/>:
    /// the first module (ordered by Position) whose CommandTypeIds contains it.
    /// </summary>
    private string? ResolveModuleId(string commandType)
    {
        var modules = _buffer.Presented?.Snapshot.InstalledModules;
        if (modules is null || modules.Value.IsDefaultOrEmpty)
            return null; // no snapshot yet, or InstalledModules left at its default (uninitialized) value

        string? moduleId = null;
        int firstPosition = int.MaxValue;
        foreach (var module in modules.Value)
        {
            if ((moduleId is null || module.Position < firstPosition) && module.CommandTypeIds.Contains(commandType))
            {
                moduleId = module.ModuleId;
                firstPosition = module.Position;
            }
        }
        return moduleId;
    }

    /// <summary>Target requirement ("none"/"point"/"object") for a command type, from the buffered snapshot's Commands metadata.</summary>
    private string? FindCommandTarget(string commandType)
    {
        var snapshot = _buffer.Presented?.Snapshot;
        if (snapshot is null || snapshot.InstalledModules.IsDefaultOrEmpty)
            return null;

        foreach (var module in snapshot.InstalledModules)
        {
            if (module.Commands.IsDefaultOrEmpty)
                continue;

            foreach (var command in module.Commands)
            {
                if (command.CommandTypeId == commandType)
                    return command.Target;
            }
        }

        return null;
    }

    /// <summary>
    /// Ctrl+Click and the map menu share a pilot-speed pass. Older engines
    /// without flight orders still accept the legacy waypoint command.
    /// </summary>
    internal void SendNavigationCommand(double worldX, double worldY)
    {
        var buffer = _buffer.LatestPrediction;
        if (_handle is null || buffer is null)
            return;

        var playerShipObjectId = buffer.BufferedSnapshot.Snapshot.PlayerShipObjectId;
        if (string.IsNullOrWhiteSpace(playerShipObjectId))
            return;

        if (PanelEngine is { EngineMotion: not null } engine &&
            engine.CommandTypeIds.Contains(ShipEngineCommandTypes.FlightOrder))
        {
            SubmitFlight(new(FlightModes.Route, Points: [new(worldX, worldY)], FinalMode: FlightFinal.Pass));
            return;
        }

        // Client-side precheck: predict current ship state and validate target safety.
        // Avoids sending a command the engine would reject, and prevents drawing a
        // looping pending trajectory.
        var motion = _predictor.Predict(
            FindPlayerShipMotion(buffer.BufferedSnapshot.Snapshot) ?? throw new InvalidOperationException("Player ship missing"),
            buffer.EffectivePredictionDeltaMs);

        _passNotice = motion.SpeedKmS <= 0 ? FlightText("NeedSpeed") : null;
        if (_passNotice != null) return;
        // Use the active navigation angular inertia if present; otherwise fall back
        // to the engine module's known value (4 deg/sec). Without an active cycle
        // the snapshot carries 0, but the safety check needs the real value.
        int angularInertia = motion.NavigationAngularInertiaDegPerSec > 0
            ? motion.NavigationAngularInertiaDegPerSec
            : FlyingShuttle ? 12 : 4;

        if (!NavigationWaypointMath.IsTargetSafe(
                motion.X, motion.Y, motion.Direction, motion.SpeedKmS,
                worldX, worldY,
                angularInertia))
        {
            return;
        }

        _ = _handle.SendEngineCommandAsync(
            playerShipObjectId, PlayerEngineModuleId, ShipEngineCommandTypes.Orbit, worldX, worldY);
    }

    /// <summary>
    /// Click-selection priority when several objects fall within the hit-test radius at
    /// once (lower number wins): Station, then the player's own ship, then any other ship
    /// (NPC), then everything else (asteroids, planets, the sun, unknown objects, ...).
    /// Distance is only the tiebreaker within the same tier — see
    /// <see cref="FindNearestObjectId"/>. IsPlayerShip (identity), not RenderObjectType, is
    /// what marks the player's own ship — RenderObjectType for it is
    /// <see cref="SpaceObjectType.PlayerShip"/> too, but IsPlayerShip is the authoritative
    /// signal used everywhere else in this file for the same distinction.
    /// </summary>
    private static int GetClickPriority(ObjectRenderState state)
    {
        if (state.Pose.RenderObjectType == SpaceObjectType.Station)
            return 0;
        if (state.IsPlayerShip)
            return 1;
        if (state.Pose.RenderObjectType == SpaceObjectType.NpcShip)
            return 2;
        return 3;
    }

    /// <summary>
    /// Highest-priority (see <see cref="GetClickPriority"/>), then nearest, visible object
    /// within <see cref="ObjectHitTestRadiusPx"/> screen pixels of (x, y), or null if none
    /// qualifies (ТЗ §54). Only objects currently in <see cref="_renderStates"/> (i.e.
    /// passing the scale visibility filter) participate. Distance comparisons use squared
    /// distance (no sqrt); ties (equal priority AND equal squared distance) break on the
    /// lexicographically smaller ObjectId (Ordinal) so the result never depends on
    /// iteration/snapshot order.
    /// </summary>
    private string? FindNearestObjectId(float x, float y)
    {
        string? bestId = null;
        int bestPriority = int.MaxValue;
        bool bestIsLabelOnly = false;
        double bestDistanceSq = double.MaxValue;
        const double radiusSq = (double)ObjectHitTestRadiusPx * ObjectHitTestRadiusPx;

        for (int i = 0; i < _renderStates.Count; i++)
        {
            var state = _renderStates[i];
            if (_clusteredObjectIds.Contains(state.Pose.ObjectId)) continue;
            var (sx, sy) = _camera.WorldToScreen(state.Pose.X, state.Pose.Y, _viewportW, _viewportH);
            double dx = x - sx;
            double dy = y - sy;
            double distanceSq = dx * dx + dy * dy;
            bool labelOnly = distanceSq > radiusSq;
            if (labelOnly)
            {
                if (!HasSelectableMapLabel(state.Source) || !_labelRenderer.Geometries.TryGetValue(state.Source.ObjectId, out var label) || !label.PlaqueRect.Contains(x, y))
                    continue;
                distanceSq = 0;
            }

            int priority = GetClickPriority(state);

            if (bestId is null || (bestIsLabelOnly && !labelOnly) ||
                (bestIsLabelOnly == labelOnly &&
                 (priority < bestPriority ||
                  (priority == bestPriority &&
                   (distanceSq < bestDistanceSq ||
                    (distanceSq == bestDistanceSq &&
                     string.CompareOrdinal(state.Pose.ObjectId, bestId) < 0))))))
            {
                bestId = state.Pose.ObjectId;
                bestIsLabelOnly = labelOnly;
                bestPriority = priority;
                bestDistanceSq = distanceSq;
            }
        }

        return bestId;
    }

    /// <summary>
    /// Recompute ActiveObjectId from the current cursor position against the current
    /// <see cref="_renderStates"/> (ТЗ §54). Called on every OnMouseMove and again every
    /// Render (after render states/camera are refreshed) so that camera pan/zoom, object
    /// motion under a stationary cursor, and objects appearing/disappearing all keep it
    /// current without waiting on an extra input event.
    /// Requires a real position: before the first-ever OnMouseMove (or right after
    /// reactivation, before a fresh one arrives) <see cref="_hasMousePosition"/> is
    /// false, so the (0,0) field default never masquerades as "cursor at the top-left
    /// corner". Silk.NET/SkiaWindow have no mouse-leave signal, so a position outside
    /// the current viewport (possible once the OS cursor has actually left the window
    /// and no further OnMouseMove arrives) is also treated as "no cursor" rather than
    /// hit-testing against a stale in-window position.
    /// </summary>
    private void RecomputeActiveObjectId()
    {
        bool cursorInViewport = _hasMousePosition &&
            _viewportW > 0 && _viewportH > 0 &&
            _mouseX >= 0 && _mouseX <= _viewportW &&
            _mouseY >= 0 && _mouseY <= _viewportH;

        string? candidate = cursorInViewport && !_debugTuningPanel.Contains(_uiMouseX, _uiMouseY) &&
            ActiveDockTutorial?.Contains(_uiMouseX, _uiMouseY) != true
            ? FindNearestObjectId(_mouseX, _mouseY) : null;
        SetActiveObjectId(candidate);
    }

    private void SetActiveObjectId(string? objectId)
    {
        if (_activeObjectId == objectId)
            return;

        _activeObjectId = objectId;
        NotifyInteractionStateChanged();
    }

    private void SetSelectedObjectId(string? objectId)
    {
        if (_selectedObjectId == objectId)
            return;

        _selectedObjectId = objectId;
        NotifyInteractionStateChanged();
    }

    /// <summary>
    /// Push the full (ActiveObjectId, SelectedObjectId) pair to the engine — only when
    /// running with a real session (_handle is null in tests that construct the screen
    /// directly against a SnapshotBuffer). Non-blocking: GameSessionHandle queues and
    /// sends in the background (ТЗ §54 "Ограничение частоты").
    /// </summary>
    private void NotifyInteractionStateChanged()
    {
        _handle?.UpdateObjectInteractionState(_activeObjectId, _selectedObjectId);
    }

    /// <summary>
    /// True when (uiX, uiY) lands on any currently-drawn UI panel/button — used to keep
    /// a right-click on a panel from being treated as a map click (ТЗ §54: "Правый клик
    /// по UI-панели не считается кликом по карте и не должен сбрасывать выбор"). Mirrors
    /// every panel hit-test the left-click handler already consumes clicks on, using the
    /// same rects computed by the last Render.
    /// </summary>
    private bool IsClickOnUiPanel(float uiX, float uiY)
    {
        if (NavigationPanelHit(uiX, uiY)) return true;
        if (_returnRect.Contains(uiX, uiY) ||
            _limitRect.Contains(uiX, uiY) || _offerBounds.Contains(uiX, uiY)) return true;
        if (_quoteBounds.Contains(uiX, uiY) || _helpBounds.Contains(uiX, uiY) || _draftBounds.Contains(uiX, uiY) || _speedField.Contains(uiX, uiY)) return true;
        if (ActiveDockTutorial?.Contains(uiX, uiY) == true) return true;
        if (_lastGameTimeRect.Contains(uiX, uiY) || RadioBounds.Contains(uiX, uiY) || TacticalBattleEntryBounds.Contains(uiX, uiY) || _mapToolbarRect.Contains(uiX, uiY) || _lastScalePanelRect.Contains(uiX, uiY) ||
            _lastSpeedPanelRect.Contains(uiX, uiY) || _lastMechanicsPanelRect.Contains(uiX, uiY)) return true;
        if (HitTestScalePanel(uiX, uiY) >= 0)
            return true;
        if (HitTestSpeedPanel(uiX, uiY) >= 0)
            return true;
        if (_lastFinanceButtonRect.Contains(uiX, uiY))
            return true;
        if (_lastShipButtonRect.Contains(uiX, uiY))
            return true;
        if (_lastJournalButtonRect.Contains(uiX, uiY))
            return true;
        if (_commandsPanel.CaptionRect.Contains(uiX, uiY) || _commandsPanel.BodyRect.Contains(uiX, uiY))
            return true;
        if (_panelVisible && (_lastCloseRect.Contains(uiX, uiY) || _lastPanelRect.Contains(uiX, uiY)))
            return true;
        if (_objectInfoPanel.CaptionRect.Contains(uiX, uiY) || _objectInfoPanel.BodyRect.Contains(uiX, uiY))
            return true;

        return false;
    }

    // ── Render ──────────────────────────────────────────────────

    public void Render(SKCanvas canvas, int width, int height)
    {
        UpdateAxisPress(Environment.TickCount64);
        RefreshManeuverInput();
        BeginFrameProfile();
        DisplayedPlayerTrajectoryEnd = null;
        _dashboardLine = null;
        _dashboardDrift.Clear();
        _externalPlayerTrajectoryPoints.Clear();
        RenderStageCompleted?.Invoke("begin");
        _viewportW = width;
        _viewportH = height;
        _uiViewportW = width / _uiScale;
        _uiViewportH = height / _uiScale;
        var prediction = HoldPendingFlightPause(_buffer.LatestPrediction, _mapPresentationSnapshot, _travelEstimateMotionTimeMs);
        var buffered = prediction?.BufferedSnapshot;
        if (buffered?.Snapshot.DemoCampaign?.Shop?.LightCarrier == true &&
            (BoundToRescue || _mapPresentationSnapshot != null && _mapPresentationSnapshot.PlayerShipObjectId != buffered.Snapshot.PlayerShipObjectId))
        {
            BoundToRescue = false;
            SetActiveObjectId(null);
            SetSelectedObjectId(null);
            SetFollowPlayer();
        }
        bool sameSnapshot = ReferenceEquals(_mapPresentationSnapshot, buffered?.Snapshot);
        _mapPresentationSnapshot = buffered?.Snapshot;
        if (!sameSnapshot)
        {
            // Reconciliation advances the old observation to the new display
            // time. Keep its last integrated pose, including unfinished burns.
            (_prediction, _previousPrediction) = (_previousPrediction, _prediction);
            UpdateChapterScale();
        }

        // Docking stops the world for the port dialogue. Never extrapolate
        // map objects or the estimate clock beyond that physical event.
        if (prediction is { EffectivePredictionDeltaMs: > 0 } moving &&
            buffered?.Snapshot is { Flight: { Status: FlightStatus.Running } active } worldAtPort &&
            (active.Request.Mode == FlightModes.AutoDock || active.Request.FinalMode == FlightFinal.Dock) &&
            FindPlayerShipMotion(worldAtPort) is { } playerAtPort)
            prediction = LimitPortPrediction(moving, _prediction.At(worldAtPort, playerAtPort, moving.EffectivePredictionDeltaMs));

        // Frame timing for label smoothing.
        long now = _timestampProvider();
        double deltaSeconds = 0.02; // reasonable default (~50 fps)
        if (_hasLastFrameTimestamp)
        {
            long deltaTicks = now - _lastFrameTimestamp;
            deltaSeconds = (double)deltaTicks / Stopwatch.Frequency;
            if (deltaSeconds <= 0) deltaSeconds = 0.016; // floor at ~60 fps
            if (deltaSeconds > 0.5) deltaSeconds = 0.5;   // cap at 500 ms
        }
        _lastFrameTimestamp = now;
        _hasLastFrameTimestamp = true;

        // UI time in milliseconds — monotonic, independent of simulation
        // speed and game time. Drives the status square blink.
        long uiTimeMs = (long)((now - _uiTimeStartTimestamp) * 1000.0 / Stopwatch.Frequency);
        if (uiTimeMs < 0)
            uiTimeMs = 0;

        bool viewportResized = width != _lastViewportW || height != _lastViewportH;
        double previousMaximum = MapScalePolicy.MaximumPpu(_mapSettings, _lastViewportW, _lastViewportH, MapReferenceSpeed);
        _lastViewportW = width;
        _lastViewportH = height;

        if (viewportResized)
        {
            _zoomTransition.Cancel();
            double zoom = Math.Abs(_camera.PixelsPerWorldUnit / previousMaximum - 1) < 1e-10
                ? LocalMaximumPpu : _camera.PixelsPerWorldUnit;
            _camera.SetZoom(zoom, _mapSettings.MinimumPpu, LocalMaximumPpu);
        }
        _zoomTransition.Advance(_camera, deltaSeconds, _isFocusAttachedToPlayer, _mapSettings, width, height, LocalMaximumPpu);

        bool mapWorldChanged = UpdateMapWorld(buffered?.Snapshot);
        UpdateJournalDraft();
        if (sameSnapshot && _hasSnapshotBaseline && _predictor is LinearMotionPredictor &&
            _previousRenderSpeed == SimulationSpeed.Speed0 && prediction is { CurrentSpeed: SimulationSpeed.Speed0 } &&
            _travelEstimateMotionTimeMs == GetPredictedGameTimeMs(prediction) &&
            _lastObservedForwardJumpMs == prediction.TotalReconciliationForwardJumpMs && !PauseResumeDiagnostics.Enabled)
        {
            // Selection and hover may change independently of the frozen world.
            _profilePlayerRaw = PausedProfilePose(buffered!.Snapshot.PlayerShipObjectId, prediction.EffectivePredictionDeltaMs);
            _profileTargetRaw = PausedProfilePose(_profileTargetId, prediction.EffectivePredictionDeltaMs);
        }
        else
        {
            UpdateObjectRenderStates(prediction, deltaSeconds);
            _mapPoses.Update(_renderStates, buffered?.Snapshot.ClusterMap is not null, buffered?.Snapshot.AiMap is not null);
        }
        LayoutDashboard();
        LayoutTacticalBattleEntry();
        if (!_mapCameraInitialized && FindPlayerShip(_renderStates) is not null)
        {
            _mapCameraInitialized = true;
            _zoomTransition.Cancel();
            _isFocusAttachedToPlayer = true;
            _camera.SetZoom(LocalMaximumPpu, _mapSettings.MinimumPpu, LocalMaximumPpu);
        }
        _travelEstimateMotionTimeMs = prediction is null ? 0 : GetPredictedGameTimeMs(prediction);
        _fieldGeometry = buffered is null ? [] : EnvironmentFieldRenderer.ResolveIndexed(buffered.Snapshot,
            _mapPoses, _travelEstimateMotionTimeMs);
        if (_selectedFieldId is not null && !_fieldGeometry.Any(f => f.Data.Id == _selectedFieldId)) _selectedFieldId = null;
        _poiGeometry = buffered is not null && MapLayers.HasFlag(MapLayerFlags.PointsOfInterest)
            ? AiMapPresentation.PointsIndexed(buffered.Snapshot, _mapPoses, _travelEstimateMotionTimeMs)
            : [];
        if (_selectedPoiId is not null && !_poiGeometry.Any(p => p.Data.ObjectId == _selectedPoiId)) _selectedPoiId = null;

        // On first paint or resize there are no current HUD hit boxes yet.
        // Resolve the toolbar before anchoring the ship, including its wrapped row.
        if (viewportResized || mapWorldChanged) LayoutMapToolbar();
        UpdateCameraFocusFromPlayer(_renderStates);
        UpdateMapClusters();

        // Hover is recomputed below, after this frame's label layout, so resize,
        // pan and moving contacts never use stale plaque hit regions.
        CompleteRenderStage("coordinates_and_hit_test");

        if (_diagInterestingFrame && PauseResumeDiagnostics.Enabled)
        {
            PauseResumeDiagnostics.Write(
                $"CAMERA focusX={_camera.FocusX:F3} focusY={_camera.FocusY:F3} attached={_isFocusAttachedToPlayer}");
            _diagInterestingFrame = false;
        }

        // 1. Grid
        _grid.Draw(canvas, _camera, width, height, TabletopStyle.Background);
        RenderStageCompleted?.Invoke("gridLines");

        _solarSystemLayer.Draw(canvas, buffered?.Snapshot.SolarSystemMap, _camera, SKRect.Create(width, height),
            ShowOrbits, _renderStates, _clusteredObjectIds, VisibleDistrictOrbits(), _districtOrbitMemberIds);
        RenderStageCompleted?.Invoke("solar");

        // 2. Camera focus indicator
        if (buffered is not null)
        {
            if (MapLayers.HasFlag(MapLayerFlags.Fields)) _fieldRenderer.Draw(canvas, _fieldGeometry, _camera, width, height, _selectedFieldId);
            RenderStageCompleted?.Invoke("fields");
            if (MapLayers.HasFlag(MapLayerFlags.Territories)) AiMapPresentation.DrawTerritoriesIndexed(canvas, buffered.Snapshot, _mapPoses, _camera, width, height, _selectedObjectId);
            RenderStageCompleted?.Invoke("territories");
            ClusterMapPresentation.DrawIndexed(canvas, buffered.Snapshot, _mapPoses, _camera, width, height, _selectedObjectId, MapDetail);
            DrawDockingZones(canvas, width, height);
        }
        float cx = width / 2f;
        float cy = height / 2f;
        _depthRenderer.DrawFocusIndicator(canvas, cx, cy);
        CompleteRenderStage("grid");

        // 3. Object trails
        if (prediction is not null)
        {
            CaptureInitialTrailBootstrapObjects();
            long predictedGameTimeMs = GetPredictedGameTimeMs(prediction);
            bool shouldBootstrapInitialTrails = _shouldBootstrapInitialTrails;

            _trailStore.Update(
                _renderStates,
                prediction.CurrentSpeed,
                predictedGameTimeMs,
                shouldBootstrapInitialTrails,
                _initialTrailBootstrapObjectIds,
                prediction.BufferedSnapshot.Snapshot.SnapshotSequence);
            if (shouldBootstrapInitialTrails)
            {
                _shouldBootstrapInitialTrails = false;
                _initialTrailBootstrapObjectIds.Clear();
            }

            DrawObjectTrails(canvas, width, height);
            CompleteRenderStage("trails");

            // 3.5. Future trajectory (before objects, after historical trails)
            DrawExternalPlayerTrajectory(canvas, width, height);
            DrawFutureTrajectories(canvas, width, height);

            // 3.55. Navigation trajectory (Ctrl+Click) — after future trajectory,
            // painted last so the solid flight path covers the target forecast at overlaps.
            DrawNavigationTrajectories(canvas, width, height);
            CompleteRenderStage("forecasts");

            // Compute smoothed label geometries once per frame so both
            // DrawLeaders and DrawPlaques see the same positions.
            bool resetSmoothing = viewportResized || mapWorldChanged;
            PrepareMapSummaryLabels();
            _labelRenderer.ComputeGeometries(_renderStates, deltaSeconds, width, height, _camera, resetSmoothing,
                _mapSettings, IsPrimaryMapLabel, _clusteredObjectIds, AvailableMapRect(), _selectedObjectId, _activeObjectId, MapDetail, _mapSummaryLabelRects);
            RecomputeActiveObjectId();

            // 3.75. Label leader lines (behind objects)
            ClusterMapPresentation.DrawFactoryLinks(canvas, _renderStates, _clusteredObjectIds, _camera, width, height);
            _labelRenderer.DrawLeaders(canvas, _renderStates, width, height, _camera);
            RenderStageCompleted?.Invoke("label_leaders");

            if (MapLayers.HasFlag(MapLayerFlags.PointsOfInterest)) AiMapPresentation.DrawPoints(canvas, _poiGeometry, _camera, width, height, _selectedPoiId);
            DrawMapClusters(canvas);
            // Important markers and plaques stay above clusters and background contacts.
            for (int markerPass = 0; markerPass < 2; markerPass++)
                foreach (var state in _renderStates)
                {
                    if (IsImportantMapObject(state.Pose.ObjectId) != (markerPass == 1)) continue;
                    if (_clusteredObjectIds.Contains(state.Pose.ObjectId)) continue;
                    var (sx, sy) = _camera.WorldToScreen(state.Pose.X, state.Pose.Y, width, height);
                    // Marker radius from the shared policy (screen-space, zoom-independent).
                    // The player ship's render type comes from identity (IsPlayerShip), not
                    // the payload — legacy payloads without RenderObjectType still draw as a ship.
                    float r = TacticalMapMarkerPolicy.GetMarkerRadiusPx(
                        state.IsPlayerShip ? SpaceObjectType.PlayerShip : state.Pose.RenderObjectType);
                    if (!TacticalMapMarkerPolicy.IsInViewport(sx, sy, r, width, height))
                        continue;

                    PlanetMapData? planet = null;
                    if (state.Pose.RenderObjectType == SpaceObjectType.Planet && buffered?.Snapshot.SolarSystemMap is { } planetMap)
                    {
                        foreach (var entry in planetMap.Planets)
                        {
                            if (entry.ObjectId != state.Pose.ObjectId) continue;
                            planet = entry;
                            break;
                        }
                        if (planet is not null) SolarSystemLayerRenderer.DrawPlanet(canvas, planet, state.Pose.X, state.Pose.Y, _camera, width, height);
                    }

                    // Selection takes visual priority when the same object is also active;
                    // orange is reserved for hovered objects that are not selected.
                    if (state.Pose.ObjectId == _selectedObjectId)
                        _depthRenderer.DrawSelectionReticle(canvas, sx, sy, r, uiTimeMs);
                    else if (state.Pose.ObjectId == _activeObjectId)
                        _depthRenderer.DrawActiveObjectReticle(canvas, sx, sy, r, uiTimeMs);
                    if (state.Pose.ObjectId == _selectedObjectId || state.Pose.ObjectId == _activeObjectId)
                        RenderStageCompleted?.Invoke("reticle");

                    if (AiMapPresentation.Base(buffered?.Snapshot, state.Pose.ObjectId) is { } aiBase)
                    {
                        AiMapPresentation.DrawBase(canvas, aiBase, sx, sy, r);
                        continue;
                    }
                    if (state.IsPlayerShip)
                    {
                        if (state.Pose.ActiveEngineCommandType == ShipEngineCommandTypes.Accelerate)
                        {
                            _depthRenderer.DrawEngineFlame(canvas, sx, sy, state.Pose.Direction, r, uiTimeMs);
                        }
                        if (IsRescueMarker(buffered?.Snapshot.CarrierOperations, state.Pose.ObjectId))
                            DrawRescueGlyph(canvas, sx, sy, state.Pose.Direction, r);
                        else DrawPlayerShipGlyph(canvas, sx, sy, state.Pose.Direction, r);
                    }
                    else
                    {
                        var markerColor = SpaceMapColorResolver.GetColor(
                            state.Pose.RenderObjectType, state.Pose.RelationToPlayer);
                        if (planet is not null)
                            markerColor = SolarSystemLayerRenderer.PlanetColor(planet.Kind);
                        if (_camera.PixelsPerWorldUnit <= _mapSettings.CompactMarkerPpu && !IsImportantMapObject(state.Pose.ObjectId) &&
                            state.Pose.RenderObjectType is not (SpaceObjectType.Planet or SpaceObjectType.Sun))
                        {
                            _mapMarkerPaint.Color = markerColor;
                            canvas.DrawCircle(sx, sy, 2.5f, _mapMarkerPaint);
                            continue;
                        }
                        if (TacticalMapMarkerPolicy.UsesGlintMarker(state.Pose.RenderObjectType))
                        {
                            _depthRenderer.DrawGlintMarker(canvas, sx, sy, r, markerColor);
                        }
                        else if (state.Pose.RenderObjectType == SpaceObjectType.Station)
                        {
                            _depthRenderer.DrawStationToken(canvas, sx, sy, r, markerColor);
                        }
                        else
                        {
                            _depthRenderer.DrawSphericalMarker(canvas, sx, sy, r, markerColor);
                        }
                    }
                }

            // 4.5. Object label plaques (on top of objects, before UI panels)
            RenderStageCompleted?.Invoke("marker_geometry");
            _labelRenderer.DrawPlaques(canvas, _renderStates, uiTimeMs, _buffer.CurrentSpeed, width, height, _camera, buffered?.Snapshot.SolarSystemMap);
            if (MapLayers.HasFlag(MapLayerFlags.PointsOfInterest)) AiMapPresentation.DrawSelectedPointLabel(canvas, _poiGeometry, _camera, width, height, _selectedPoiId);
            DeepSpaceSaga.Client.UI.Demo.BountySearchAreaPresentation.Draw(canvas,
                buffered?.Snapshot.DemoCampaign?.Rewards?.Bounties, _camera, width, height);
            DeepSpaceSaga.Client.UI.Demo.PirateGroupsPresentation.Draw(canvas,
                buffered?.Snapshot.DemoCampaign?.Encounters, _camera, width, height);
            RenderStageCompleted?.Invoke("label_plaques");
            DrawOffscreenTargets(canvas, buffered?.Snapshot.DemoCampaign?.Story?.OpeningInvestigation);
            CompleteRenderStage("markers_and_labels");
        }

        // UI overlay pass — everything from here on is a GameSession UI panel, never
        // the tactical map. Panels are laid out in logical (unscaled) coordinates;
        // the canvas transform is the only thing that grows them to _uiScale. Text
        // scales vectorially as part of this transform — base font sizes are never
        // multiplied, and the transform is never combined with a TextSize change.
        canvas.Save();
        canvas.Scale(_uiScale);

        // 4.75. Scale panel (bottom-right, left of speed panel)
        DrawScalePanel(canvas);

        // 5. Speed panel (bottom-right)
        DrawSpeedPanel(canvas);


        // 6. Commands Panel (top-left)
        if (_panelVisible) LayoutInfoPanel(buffered);
        float commandsBottom = _panelVisible && _lastPanelRect.Left < CommandsPanel.PanelWidth + PanelMargin
            ? _lastPanelRect.Top - PanelMargin : _uiViewportH - _dashboardInset;
        if (!TacticalBattleEntryBounds.IsEmpty && TacticalBattleEntryBounds.Left < CommandsPanel.PanelWidth + PanelMargin)
            commandsBottom = Math.Min(commandsBottom, TacticalBattleEntryBounds.Top - PanelMargin);
        var playerShip = FindPlayerShip(_renderStates);
        var dockHint = CurrentDockHint(buffered?.Snapshot);
        ActiveDockTutorial = dockHint == null ? null : _dockTutorial;
        _dockTutorial?.Update(dockHint?.Key, uiTimeMs);
        _commandsPanel.DisabledReason = FlightDisabledReason;
        _commandsPanel.Lesson(TeachingDock(buffered?.Snapshot));
        _commandsPanel.Guide(ActiveDockTutorial?.Expanded == true && dockHint?.Command is { } command &&
            IsModuleCommandEnabled(command) ? command : null);
        _commandsPanel.PresentationRevision = HashCode.Combine(buffered?.Snapshot.SnapshotSequence, _mouseX, _mouseY, _selectedObjectId);
        if (buffered?.Snapshot is { } moduleSnapshot)
        {
            _moduleDiagram.Update(moduleSnapshot.InstalledModules);
            _commandsPanel.OwnModuleDiagram = _moduleDiagram;
        }
        else _commandsPanel.OwnModuleDiagram = null;
        _commandsPanel.Render(canvas,
            buffered?.Snapshot.InstalledModules ?? ImmutableArray<InstalledModuleSnapshot>.Empty, commandsBottom,
            buffered?.Snapshot.PlayerShipObjectId);
        CompleteRenderStage("command_panel");

        var toolbar = LayoutMapToolbar();

        // 7. Info panel (bottom-left)
        if (_panelVisible)
            DrawInfoPanel(canvas, buffered);

        // 8. Object Info panel (top-right) — Player Ship + Selected/Active Object rows
        // Reserve the actual space occupied by the controls below the scrollable details.
        float infoTop = ActiveDockTutorial?.Arrange(_commandsPanel.CaptionRect.Right + PanelMargin,
            _uiViewportW - 2 * PanelMargin - ObjectInfoPanel.ResolveWidth(_uiViewportW, _uiViewportH),
            width, height, _uiScale, PanelMargin) ?? PanelMargin;
        float controlTop = DrawShipControls(canvas, buffered?.Snapshot, infoTop);
        _objectInfoPanel.Render(canvas, _uiViewportW, infoTop,
            ToObjectInfoPanelData(playerShip), SelectedOrActiveObjectInfo, _uiViewportH, Math.Max(PanelMargin, controlTop - PanelMargin));

        // 9. Map tools and flight overlays.
        DrawMapToolbar(canvas, toolbar.LayerHeight, toolbar.WrapHeight, toolbar.Columns);
        DrawGameTime(canvas);
        DrawNavigationPanels(canvas, uiTimeMs);
        string? checkpoint = _handle?.Connection.RescueWriteStatus switch
        {
            RescueCheckpointStatus.Failed => Localization.Get("Aurora.Retry.Failed"),
            RescueCheckpointStatus.Pending => Localization.Get("Aurora.Retry.Pending"),
            _ => null
        };
        if ((checkpoint ?? DriftStatus(buffered?.Snapshot)) is string drift)
            canvas.DrawText(drift, _uiViewportW / 2f, 138, MenuStyle.TextStatus);
        DrawTacticalBattleEntry(canvas);
        bool editingRoute = _flightCard.Draft != null;
        if (!editingRoute) DrawFlightOverlays(canvas, buffered?.Snapshot);
        RadioBounds = SKRect.Empty;
        if (_radioRequest?.IsCompleted == true)
        {
            if (_radioRequest.IsFaulted) { _ = _radioRequest.Exception; _radioError = "Demo.Radio.Reject"; }
            else if (_radioRequest.IsCanceled) _radioError = "Demo.Radio.Reject";
            else if (!_radioRequest.Result.Applied) _radioError = _radioRequest.Result.Reason == DemoCampaignReasons.StaleRevision ? "Demo.Radio.Stale" : "Demo.Radio.Reject";
            _radioRequest = null;
        }
        if (buffered?.Snapshot.DemoCampaign?.Story?.OptionalEvents.Any(e => !e.Consumed) == true)
        {
            float middle = _uiViewportW / 2;
            RadioBounds = new(middle - 152, 72, middle + 152, 109);
            MenuStyle.DrawButton(canvas, RadioBounds, Localization.Get(_radioError ?? (_radioRequest is null ? "Demo.Radio.Incoming" : "Demo.Radio.Opening")),
                _radioRequest is null ? ButtonState.Normal : ButtonState.Disabled);
        }
        if (_panelVisible)
        {
            TabletopStyle.Button(canvas, _lastCloseRect, ButtonState.Normal);
            canvas.DrawText("×", _lastCloseRect.MidX, _lastCloseRect.Top + 16, _panelClosePaint);
        }
        if (CanOpenTacticalBattle && !_debugTuningPanel.Contains(_uiMouseX, _uiMouseY))
            _tacticalBattleEntry.DrawTooltip(canvas, new SKRect(0, 0, _uiViewportW, _uiViewportH));
        if (editingRoute) DrawFlightOverlays(canvas, buffered?.Snapshot);
        if (buffered?.Snapshot is { } overlayWorld)
        {
            DrawProposal(canvas, overlayWorld);
            DrawPointMenu(canvas, overlayWorld);
            DrawNumberPrompt(canvas);
        }
        if (dockHint is { } hint)
            ActiveDockTutorial?.Draw(canvas, DockTarget(hint));
        RenderDebugTuning(canvas);
        CompleteRenderStage("info_panels");

        canvas.Restore();
        FinishFrameProfile(prediction, now);
    }

    // ── Speed panel ─────────────────────────────────────────────

    private void UpdateObjectRenderStates(SnapshotPrediction? prediction, double deltaSeconds)
    {
        if (prediction is null)
        {
            _renderStates.Clear();
            return;
        }

        bool isPaused = prediction.CurrentSpeed == SimulationSpeed.Speed0;
        bool enteringPause = isPaused && _previousRenderSpeed != SimulationSpeed.Speed0;
        bool resuming = !isPaused && _previousRenderSpeed == SimulationSpeed.Speed0;

        if (enteringPause)
        {
            _pausedVisualAnchors.Clear();
            for (int i = 0; i < _renderStates.Count; i++)
            {
                var state = _renderStates[i];
                _pausedVisualAnchors[state.Pose.ObjectId] = state.Pose;
            }

            _visualCorrections.Clear();
        }

        _renderStates.Clear();
        _currentVisualObjectIds.Clear();

        long ed = prediction.EffectivePredictionDeltaMs;
        var snapshot = prediction.BufferedSnapshot.Snapshot;
        if (!_hasSnapshotBaseline && _selectedObjectId is null)
            _selectedObjectId = snapshot.SelectedObjectId;
        string? playerShipObjectId = snapshot.PlayerShipObjectId;

        // A fresh authoritative snapshot can reveal that the object's real trajectory
        // (velocity/heading) differed from what the client had been extrapolating from
        // the PREVIOUS snapshot — e.g. an engine command or turn cycle progressed while
        // paused/off-screen, or the engine's and client's clocks simply disagree by a few
        // ms (amplified hugely at Speed4). Either way, "what the client was already
        // showing, carried forward to the same target time" is the previous baseline
        // object extrapolated to now — NOT the new snapshot's own object (which is the
        // discontinuity itself, not a continuity reference). Must apply exactly once (the
        // first frame that observes this snapshot as latest) and smooth like a resume
        // correction, otherwise it snaps instantly on whichever frame receives it — not
        // necessarily the pause/resume transition frame at all.
        bool newSnapshotArrived = _hasSnapshotBaseline && snapshot.SnapshotSequence != _lastSnapshotBaselineSequence;
        long targetGameTimeMs = snapshot.MotionTimeMs + ed;

        foreach (var obj in snapshot.Objects)
        {
            var predicted = PredictRenderMotion(obj, ed, snapshot);
            if (obj.ObjectId == playerShipObjectId) _profilePlayerRaw = predicted;
            if (obj.ObjectId == _profileTargetId) _profileTargetRaw = predicted;
            _currentVisualObjectIds.Add(obj.ObjectId);

            if (predicted.HasAbsoluteOrbit)
            {
                _visualCorrections.Remove(obj.ObjectId);
                _pausedVisualAnchors.Remove(obj.ObjectId);
            }
            else if (isPaused)
            {
                if (!_pausedVisualAnchors.TryGetValue(obj.ObjectId, out var anchor))
                {
                    anchor = predicted;
                    _pausedVisualAnchors[obj.ObjectId] = anchor;
                }

                predicted = ApplyVisualPose(predicted, anchor);
            }
            else
            {
                bool correctionCreated = false;
                if (resuming && _pausedVisualAnchors.TryGetValue(obj.ObjectId, out var anchor))
                {
                    var newCorrection = CreateVisualCorrection(anchor, predicted);
                    if (newCorrection.HasOffset)
                    {
                        _visualCorrections[obj.ObjectId] = newCorrection;
                        correctionCreated = true;
                    }
                }
                else if (newSnapshotArrived &&
                         _lastSnapshotBaselineObjects.TryGetValue(obj.ObjectId, out var prevBaseline))
                {
                    long unseenForwardJump = prediction.TotalReconciliationForwardJumpMs - _lastObservedForwardJumpMs;
                    long unseenBackward = prediction.TotalReconciliationBackwardMs - _lastObservedBackwardMs;
                    long elapsedFromPrevBaseline = targetGameTimeMs - unseenForwardJump + unseenBackward - _lastSnapshotBaselineGameTimeMs;
                    var continuityExpected = elapsedFromPrevBaseline > 0
                        ? PredictRenderMotion(prevBaseline, elapsedFromPrevBaseline, _lastFlightBaseline)
                        : new RenderMotion(prevBaseline);

                    // Carry any unfinished correction into this rebase; otherwise a
                    // second snapshot during smoothing would snap back to raw motion.
                    if (_visualCorrections.TryGetValue(obj.ObjectId, out var previousCorrection))
                        continuityExpected = ApplyVisualCorrection(continuityExpected,
                            previousCorrection with { ElapsedSeconds = previousCorrection.ElapsedSeconds + deltaSeconds });
                    var newCorrection = CreateVisualCorrection(continuityExpected, predicted);
                    if (IsMeaningfulCorrection(newCorrection))
                    {
                        _visualCorrections[obj.ObjectId] = newCorrection;
                        correctionCreated = true;
                    }
                    else
                    {
                        // The new baseline may already include the old correction.
                        // Keeping it here would apply that offset for a second time.
                        _visualCorrections.Remove(obj.ObjectId);
                    }
                }

                if (_visualCorrections.TryGetValue(obj.ObjectId, out var correction))
                {
                    if (!correctionCreated)
                        correction = correction with { ElapsedSeconds = correction.ElapsedSeconds + deltaSeconds };

                    predicted = ApplyVisualCorrection(predicted, correction);
                    if (correction.ElapsedSeconds >= VisualReconciliationDurationSeconds)
                        _visualCorrections.Remove(obj.ObjectId);
                    else
                        _visualCorrections[obj.ObjectId] = correction;
                }
            }

            if (PauseResumeDiagnostics.Enabled && obj.ObjectId == playerShipObjectId &&
                (enteringPause || resuming || newSnapshotArrived ||
                 _visualCorrections.ContainsKey(obj.ObjectId) || isPaused))
            {
                _diagInterestingFrame = true;
                PauseResumeDiagnostics.Write(
                    $"OBJECT id={obj.ObjectId} isPaused={isPaused} enteringPause={enteringPause} resuming={resuming} " +
                    $"newSnapshotArrived={newSnapshotArrived} " +
                    $"snapSeq={snapshot.SnapshotSequence} snapGameTimeMs={snapshot.MotionTimeMs} ed={ed} " +
                    $"authX={obj.X:F3} authY={obj.Y:F3} authDir={obj.Direction:F3} " +
                    $"visualX={predicted.X:F3} visualY={predicted.Y:F3} visualDir={predicted.Direction:F3} " +
                    $"turnStepDeg={obj.TurnStepDegrees} turnStepRemainingMs={obj.TurnStepRemainingMs} " +
                    $"correctionActive={_visualCorrections.ContainsKey(obj.ObjectId)}");
            }

            _lastSnapshotBaselineObjects[obj.ObjectId] = obj;

            // Every client-visible contact stays available. Labels, compact markers and
            // clusters reduce detail without removing selected/navigation targets.

            _renderStates.Add(new ObjectRenderState(obj, predicted, obj.ObjectId == playerShipObjectId));
        }

        RemoveMissingVisualStates(_pausedVisualAnchors);
        RemoveMissingVisualStates(_visualCorrections);
        RemoveMissingVisualStates(_lastSnapshotBaselineObjects);

        if (resuming)
            _pausedVisualAnchors.Clear();

        _lastObservedForwardJumpMs = prediction.TotalReconciliationForwardJumpMs;
        _lastObservedBackwardMs = prediction.TotalReconciliationBackwardMs;
        _lastSnapshotBaselineGameTimeMs = snapshot.MotionTimeMs;
        _lastFlightBaseline = snapshot.Flight?.Status == FlightStatus.Running ? snapshot : null;
        _lastSnapshotBaselineSequence = snapshot.SnapshotSequence;
        _hasSnapshotBaseline = true;

        // SelectedObjectId survives a scale-filter change (it isn't recomputed from
        // _renderStates like ActiveObjectId) but must still be cleared the moment the
        // object no longer exists in the authoritative world at all — checked against
        // every object in this snapshot, not just the scale-filtered _renderStates
        // (ТЗ §54 "Жизненный цикл объекта").
        if (_selectedObjectId is not null && !_currentVisualObjectIds.Contains(_selectedObjectId))
            SetSelectedObjectId(null);

        _previousRenderSpeed = prediction.CurrentSpeed;
    }

    private RenderMotion? PausedProfilePose(string? id, long elapsedMs) =>
        id is not null && _lastSnapshotBaselineObjects.TryGetValue(id, out var source)
            ? PredictRenderMotion(source, elapsedMs, _lastFlightBaseline) : null;

    internal static ObjectMotionSnapshot? PredictFlight(AuthoritativeSnapshot world, ObjectMotionSnapshot ship, long elapsedMs) =>
        PlayerFrame(world, ship) is { } frame ? FlightMotion.Step(frame with { DeltaMs = elapsedMs }, render: true)?.Ship : null;

    private static FlightFrame? PlayerFrame(AuthoritativeSnapshot world, ObjectMotionSnapshot ship)
    {
        if (ship.ObjectId != world.PlayerShipObjectId || world.Flight is not
            { Status: FlightStatus.Running, Phase: not ("Cycle" or "Permit") } order || order.ObjectId != ship.ObjectId ||
            world.InstalledModules.IsDefaultOrEmpty ||
            world.InstalledModules.FirstOrDefault(m => m.ModuleId == order.ModuleId)?.EngineMotion is not
                { AccelerationKmS2: > 0, MaxSpeedKmS: > 0, TurnRateDegPerSec: > 0 } motor) return null;
        var target = ObservedContact(world, order.Request.Mode == FlightModes.Route ? order.Request.Points[^1].ObjectId : order.TargetId);
        return new(order, ship, target, motor.AccelerationKmS2, motor.AccelerationKmS2,
            motor.MaxSpeedKmS, motor.TurnRateDegPerSec, world.MotionTimeMs, 0);
    }

    private RenderMotion PredictRenderMotion(ObjectMotionSnapshot state, long elapsedMs, AuthoritativeSnapshot? world = null)
    {
        if (elapsedMs == 0 && state.Orbit is null) return new(state);
        if (_predictor is LinearMotionPredictor)
        {
            var cursor = ReferenceEquals(world, _mapPresentationSnapshot) ? _prediction : _previousPrediction;
            if (world != null && elapsedMs > 0 && cursor.At(world, state, elapsedMs) is { } step)
                return new(step.Ship);
            if (state.Orbit is { } orbit && state.SpeedHoldAccelerationKmS2 is null && state.TurnHoldRateDegPerSec is null)
            {
                long time = checked((state.OrbitSampleSimulationTimeMs ?? orbit.EpochSimulationTimeMs) + elapsedMs);
                var sample = OrbitalMotionMath.Sample(state, orbit, time);
                return new(state, sample.X, sample.Y, sample.Direction, sample.SpeedKmS, time);
            }
            if (LinearMotionPredictor.TryPredictLinearPosition(state, elapsedMs, out double x, out double y))
                return new(state, x, y, state.Direction);
        }
        return new(_predictor.Predict(state, elapsedMs));
    }
    private static RenderMotion ApplyVisualPose(
        RenderMotion target,
        RenderMotion visualPose)
    {
        if (target.X == visualPose.X && target.Y == visualPose.Y && target.Direction == visualPose.Direction)
            return target;
        return target with
        {
            X = visualPose.X,
            Y = visualPose.Y,
            Direction = visualPose.Direction
        };
    }

    private static VisualCorrection CreateVisualCorrection(
        RenderMotion visualPose,
        RenderMotion target)
    {
        return new VisualCorrection(
            visualPose.X - target.X,
            visualPose.Y - target.Y,
            ShortestDirectionDelta(visualPose.Direction, target.Direction),
            ElapsedSeconds: 0);
    }

    private static RenderMotion ApplyVisualCorrection(
        RenderMotion target,
        VisualCorrection correction)
    {
        double progress = Math.Clamp(
            correction.ElapsedSeconds / VisualReconciliationDurationSeconds,
            0,
            1);
        double smoothProgress = progress * progress * (3 - 2 * progress);
        double remaining = 1 - smoothProgress;

        return target with
        {
            X = target.X + correction.OffsetX * remaining,
            Y = target.Y + correction.OffsetY * remaining,
            Direction = NormalizeDirection(target.Direction + correction.DirectionOffset * remaining)
        };
    }

    private static bool IsMeaningfulCorrection(VisualCorrection correction)
    {
        double distanceSq = correction.OffsetX * correction.OffsetX + correction.OffsetY * correction.OffsetY;
        return distanceSq > ReconciliationCorrectionToleranceWorldUnitsSq ||
               Math.Abs(correction.DirectionOffset) > ReconciliationCorrectionToleranceDegrees;
    }

    private static double ShortestDirectionDelta(double visualDirection, double targetDirection)
    {
        double delta = (visualDirection - targetDirection) % 360;
        if (delta > 180)
            delta -= 360;
        else if (delta < -180)
            delta += 360;

        return delta;
    }

    private static double NormalizeDirection(double direction)
    {
        double normalized = direction % 360;
        return normalized < 0 ? normalized + 360 : normalized;
    }

    private void RemoveMissingVisualStates<T>(Dictionary<string, T> states)
    {
        _visualObjectIdsToRemove.Clear();
        foreach (string objectId in states.Keys)
        {
            if (!_currentVisualObjectIds.Contains(objectId))
                _visualObjectIdsToRemove.Add(objectId);
        }

        for (int i = 0; i < _visualObjectIdsToRemove.Count; i++)
            states.Remove(_visualObjectIdsToRemove[i]);
    }

    private void UpdateCameraFocusFromPlayer(IReadOnlyList<ObjectRenderState> renderStates)
    {
        if (!_isFocusAttachedToPlayer)
            return;

        for (int i = 0; i < renderStates.Count; i++)
        {
            var state = renderStates[i];
            if (!state.IsPlayerShip)
                continue;

            float cx = _viewportW / 2f, cy = _viewportH / 2f;
            if (_viewportW > 0 && _viewportH > 0 && IsClickOnUiPanel(cx / _uiScale, cy / _uiScale))
            {
                var free = AvailableMapRect();
                if (!free.IsEmpty)
                {
                    double scale = _camera.PixelsPerWorldUnit;
                    _camera.SetFocus(state.Pose.X - (free.MidX - cx) / scale, state.Pose.Y - (free.MidY - cy) / scale);
                    return;
                }
            }
            _camera.SetFocus(state.Pose.X, state.Pose.Y);
            return;
        }
    }

    internal static SnapshotPrediction LimitPortPrediction(SnapshotPrediction prediction, FlightStep? step) =>
        step is { State.Phase: "PortReady", UsedMs: >= 0 } && step.UsedMs < prediction.EffectivePredictionDeltaMs
            ? prediction with { EffectivePredictionDeltaMs = step.UsedMs } : prediction;

    // The speed acknowledgement can precede the paused world. Extrapolating
    // that last running snapshot again can overrun the actual stop by a frame.
    internal static SnapshotPrediction? HoldPendingFlightPause(SnapshotPrediction? prediction,
        AuthoritativeSnapshot? previous, long displayedMs)
    {
        if (prediction is not { CurrentSpeed: SimulationSpeed.Speed0 } ||
            prediction.BufferedSnapshot.Snapshot is not
                { CurrentSpeed: not SimulationSpeed.Speed0, Flight: { Status: FlightStatus.Running } flight } world ||
            previous?.Flight?.Id != flight.Id || previous.PlayerShipObjectId != world.PlayerShipObjectId)
            return prediction;

        long hold = Math.Max(0, displayedMs - world.MotionTimeMs);
        return hold < prediction.EffectivePredictionDeltaMs
            ? prediction with { EffectivePredictionDeltaMs = hold } : prediction;
    }

    private static long GetPredictedGameTimeMs(SnapshotPrediction prediction)
    {
        return prediction.BufferedSnapshot.Snapshot.MotionTimeMs + prediction.EffectivePredictionDeltaMs;
    }

    private void CaptureInitialTrailBootstrapObjects()
    {
        if (_capturedInitialTrailBootstrapObjects)
            return;

        for (int i = 0; i < _renderStates.Count; i++)
            _initialTrailBootstrapObjectIds.Add(_renderStates[i].Pose.ObjectId);

        _capturedInitialTrailBootstrapObjects = true;
    }

    private void DrawObjectTrails(SKCanvas canvas, int width, int height)
    {
        string? playerShipId = null;
        foreach (var state in _renderStates)
        {
            if (state.IsPlayerShip)
                playerShipId = state.Pose.ObjectId;
        }

        foreach (var kvp in _trailStore.Trails)
        {
            if (AiMapPresentation.Base(_mapPresentationSnapshot, kvp.Key) is not null) continue;
            if (_camera.PixelsPerWorldUnit < _mapSettings.TrailDetailPpu && !IsImportantMapObject(kvp.Key)) continue;
            var points = kvp.Value;
            if (points.Count < 2)
                continue;

            var bounds = points.Bounds;
            var (left, top) = _camera.WorldToScreen(bounds.MinX, bounds.MinY, width, height);
            var (right, bottom) = _camera.WorldToScreen(bounds.MaxX, bounds.MaxY, width, height);
            // Test the entire trail, not the current marker: offscreen objects may
            // still have visible historical paths, including curved ones.
            if (right < -2 || bottom < -2 || left > width + 2 || top > height + 2)
                continue;
            var trailState = FindRenderStateById(kvp.Key);
            bool isShip = kvp.Key == playerShipId || trailState?.Source.RenderObjectType == SpaceObjectType.NpcShip;
            var trailColor = kvp.Key == playerShipId ? SpaceMapColorResolver.PlayerShipColor :
                SpaceMapColorResolver.GetColor(trailState?.Source.RenderObjectType, trailState?.Source.RelationToPlayer);
            _trailGeometry.Build(points, _camera, width, height, isShip);
            double totalLength = 0;
            _trailLengths.Clear();
            _trailLengths.Add(0);
            for (int i = 1; i < _trailGeometry.Points.Count; i++)
            {
                totalLength += SKPoint.Distance(_trailGeometry.Points[i - 1], _trailGeometry.Points[i]);
                _trailLengths.Add(totalLength);
            }
            foreach (var segment in _trailGeometry.Segments)
            {
                var from = _trailGeometry.Points[segment.Start];
                var to = _trailGeometry.Points[segment.End];
                float fromX = from.X, fromY = from.Y, toX = to.X, toY = to.Y;

                // A long trail can cross the viewport while most of its segments
                // are outside. Reject only segments wholly beyond one clip edge.
                if (!((fromX < -2 && toX < -2) || (fromX > width + 2 && toX > width + 2) ||
                      (fromY < -2 && toY < -2) || (fromY > height + 2 && toY > height + 2)))
                {
                    float startT = totalLength > 0 ? (float)(_trailLengths[segment.Start] / totalLength) : 0;
                    float endT = totalLength > 0 ? (float)(_trailLengths[segment.End] / totalLength) : 1;
                    using var shader = SKShader.CreateLinearGradient(from, to,
                        new SKColor[] { GetTrailSegmentColor(startT, isShip, trailColor), GetTrailSegmentColor(endT, isShip, trailColor) },
                        null, SKShaderTileMode.Clamp);
                    _trailPaint.Color = SKColors.White;
                    _trailPaint.Shader = shader;
                    canvas.DrawLine(fromX, fromY, toX, toY, _trailPaint);
                    _trailPaint.Shader = null;
                }
            }
        }
    }

    /// <summary>Opacity by displayed length fraction: zero at the oldest end, one at the object.</summary>
    internal static SKColor GetTrailSegmentColor(float t, bool isShip, SKColor? objectColor = null) =>
        isShip ? TacticalMapPalette.Trail(objectColor ?? SpaceMapColorResolver.PlayerShipColor, t) :
            TacticalMapPalette.Trail(TacticalMapPalette.OtherTrail, t, 25);

    private void DrawDockingZones(SKCanvas canvas, int width, int height)
    {
        if (FindPlayerShip(_renderStates) is not { Source: { IsDestroyed: false, IsDocked: false } }) return;

        foreach (var state in _renderStates)
        {
            if (state.Source.DockingRangeKm is not double km || state.Source.IsDestroyed ||
                state.Pose.RenderObjectType != SpaceObjectType.Station || _clusteredObjectIds.Contains(state.Pose.ObjectId))
                continue;

            float radius = (float)(km * 1000 / TacticalMapSettings.MetersPerWorldUnit * _camera.PixelsPerWorldUnit);
            if (!float.IsFinite(radius) || radius <= 0) continue;
            var (x, y) = _camera.WorldToScreen(state.Pose.X, state.Pose.Y, width, height);
            // The near side of the zone may be visible even when its station is off screen.
            if (x + radius < 0 || y + radius < 0 || x - radius > width || y - radius > height) continue;
            _depthRenderer.DrawDockingZone(canvas, x, y, radius);
        }
    }

    // ── Future trajectory ────────────────────────────────────────

    private readonly List<FutureTrajectoryPoint> _externalPlayerTrajectoryPoints = new(2);
    internal IReadOnlyList<FutureTrajectoryPoint> ExternalPlayerTrajectory => _externalPlayerTrajectoryPoints;

    private void LimitStationCourse(RenderMotion ship, List<FutureTrajectoryPoint> points)
    {
        if (points.Count < 2) return;
        if (ship.NavigationTargetX is double x && ship.NavigationTargetY is double y)
        {
            // A waypoint set by clicking the map may carry only coordinates.
            foreach (var state in _renderStates)
                if (state.Pose.RenderObjectType == SpaceObjectType.Station && !state.Source.IsDestroyed &&
                    state.Pose.X == x && state.Pose.Y == y)
                {
                    TrajectoryViewportGeometry.StopAtStation(points, x, y);
                    return;
                }
            return;
        }
        // Rescue starts on course for the station without an explicit navigation target.
        var destination = FindRenderStateById(RecommendedStationId ?? _selectedObjectId);
        if (destination is { Pose.RenderObjectType: SpaceObjectType.Station, Source.IsDestroyed: false } station)
            TrajectoryViewportGeometry.StopAtStation(points, station.Pose.X, station.Pose.Y);
    }

    private void DrawExternalPlayerTrajectory(SKCanvas canvas, int width, int height)
    {
        if (!_showTrajectoryPrediction || ShowingNavigation || FindPlayerShip(_renderStates) is not { } player ||
            player.Source.IsDestroyed || !(player.Pose.SpeedKmS > 0)) return;
        // Guidance uses the target's instantaneous velocity, without its planned
        // maneuver. Show that assumption separately from the player's own route.
        _externalPlayerTrajectoryPoints.Add(new(player.Pose.X, player.Pose.Y));
        TrajectoryViewportGeometry.ExtendToEdge(_externalPlayerTrajectoryPoints, player.Pose.Direction, _camera, width, height);
        LimitStationCourse(player.Pose, _externalPlayerTrajectoryPoints);
        _depthRenderer.DrawTargetTrajectory(canvas, _externalPlayerTrajectoryPoints, _camera, width, height,
            SpaceMapColorResolver.PlayerShipColor, opacity: 77);
        CaptureDrawnTrajectory(player.Pose.ObjectId, "external-linear", _externalPlayerTrajectoryPoints, isPlayer: true);
    }

    // The drift and manual steering paths extend to the viewport edge.
    // Store the unclipped points so station selection can change independently.
    private sealed class PausedPath
    {
        internal ObjectMotionSnapshot? Motion;
        internal (long Time, double X, double Y, double Scale, int Width, int Height, double Rate, bool Navigate) View;
        internal readonly List<FutureTrajectoryPoint> Points = new();
    }

    private List<FutureTrajectoryPoint> ViewportPath(ObjectMotionSnapshot motion, bool player,
        int width, int height, double rate = 0, bool navigate = false)
    {
        var saved = player ? _pausedPlayerPath : _pausedTargetPath;
        var points = _futureTrajectoryPoints;
        bool paused = _mapPresentationSnapshot?.CurrentSpeed == SimulationSpeed.Speed0;
        var view = (_mapPresentationSnapshot?.MotionTimeMs ?? 0, _camera.FocusX, _camera.FocusY,
            _camera.PixelsPerWorldUnit, width, height, rate, navigate);
        if (paused && saved.View == view && NavigationTrajectoryProjector.SameMotion(saved.Motion, motion))
        {
            points.Clear();
            points.AddRange(saved.Points);
            return points;
        }

        if (navigate)
            _navigationTrajectoryProjector.ProjectPlayerInto(motion, points, _camera, width, height);
        else
            _futureTrajectoryProjector.ProjectViewportInto(motion, points, _camera, width, height, rate);
        saved.Motion = paused ? motion : null;
        if (paused)
        {
            saved.View = view;
            saved.Points.Clear();
            saved.Points.AddRange(points);
        }
        return points;
    }

    private void DrawFutureTrajectories(SKCanvas canvas, int width, int height)
    {
        if (!_showTrajectoryPrediction)
            return;

        foreach (var state in _renderStates)
        {
            if (state.Pose.RenderObjectType == SpaceObjectType.Factory)
                continue;

            bool isSelectedTarget = !state.IsPlayerShip && state.Pose.ObjectId == _selectedObjectId;

            if (!state.IsPlayerShip && !isSelectedTarget)
                continue;
            if (isSelectedTarget && AiMapPresentation.Base(_mapPresentationSnapshot, state.Pose.ObjectId) is not null)
                continue;

            if (!(state.Pose.SpeedKmS > 0 || state.Pose.ActiveEngineCommandType is not null))
                continue;

            // Active navigation has its own complete, single-color player path.
            // Do not overlay a second, finite-horizon forecast on that same course.
            if (state.IsPlayerShip && (ShowingNavigation || state.Pose.NavigationTargetX is not null))
                continue;

            var points = ViewportPath(state.Pose.ToSnapshot(), state.IsPlayerShip, width, height,
                _buffer.GetNpcObservedTurnRate(state.Pose.ObjectId));
            if (points.Count < 2)
                continue;

            if (state.IsPlayerShip) LimitStationCourse(state.Pose, points);
            CaptureDrawnTrajectory(state.Pose.ObjectId, "future", points, state.IsPlayerShip);
            if (state.IsPlayerShip)
            {
                DisplayedPlayerTrajectoryEnd = points[^1];
                // The projector reuses its list for the next contact.
                _dashboardDrift.AddRange(points);
                _depthRenderer.DrawFutureTrajectory(canvas, points, _camera, width, height);
            }
            else
            {
                _depthRenderer.DrawTargetTrajectory(canvas, points, _camera, width, height,
                    SpaceMapColorResolver.GetColor(state.Source.RenderObjectType, state.Source.RelationToPlayer));
            }
        }
    }

    // ── Navigation trajectory ────────────────────────────────────

    /// <summary>
    /// Draw the navigation trajectory (AC3/AC4/AC10): the authoritative-projected
    /// path when the snapshot carries an active navigate cycle (same
    /// NavigationWaypointMath as the engine), otherwise the pending preview — a plain
    /// straight line to the last Ctrl+Click target, drawn strictly client-side until
    /// the authoritative target arrives (≤1 s) or the command is rejected. Unconfirmed
    /// commands never affect motion prediction (architectural invariant).
    /// </summary>
    private void DrawNavigationTrajectories(SKCanvas canvas, int width, int height)
    {
        if (!_showTrajectoryPrediction && _flightCard.Draft == null && _proposal == null)
            return;

        foreach (var state in _renderStates)
        {
            if (!state.IsPlayerShip)
                continue;

            var predicted = state.Pose.ToSnapshot();
            if (_proposal != null) { DrawProposalLine(canvas, width, height); return; }
            if (_flightCard.Draft != null) { DrawRoutePath(canvas, width, height); return; }
            DrawProposalLine(canvas, width, height);
            DrawMeeting(canvas, width, height);
            DrawRange(canvas, width, height);
            if (!ShowingNavigation)
            {
                DrawOrbitPath(canvas, width, height);
                DrawPortPath(canvas, width, height);
                DrawEscapePath(canvas, width, height);
            }
            DrawAstern(canvas, width, height);
            DrawRoutePath(canvas, width, height);

            if (predicted.NavigationTargetX is not null)
            {
                // Draw the maneuver and its continuation as one continuous path.
                var points = ViewportPath(predicted, true, width, height, navigate: true);
                if (points.Count >= 2)
                {
                    LimitStationCourse(state.Pose, points);
                    CaptureDrawnTrajectory(state.Pose.ObjectId, "navigation", points, isPlayer: true);
                    DisplayedPlayerTrajectoryEnd = points[^1];
                    _dashboardDrift.Clear();
                    _dashboardDrift.AddRange(points);
                    _depthRenderer.DrawNavigationTrajectory(canvas, points, _camera, width, height);
                }

                DrawNavigationTargetMarker(canvas, predicted.NavigationTargetX.Value, predicted.NavigationTargetY!.Value, width, height);
            }
        }
    }

    private void DrawNavigationTargetMarker(SKCanvas canvas, double worldX, double worldY, int width, int height)
    {
        var (x, y) = _camera.WorldToScreen(worldX, worldY, width, height);
        _depthRenderer.DrawNavigationTarget(canvas, x, y);
    }

    // ── Test seams for future trajectory ─────────────────────────

    /// <summary>
    /// Test seam: navigation trajectory of the given object (player ship only).
    /// Empty when the object has no authoritative navigation target in the snapshot.
    /// </summary>
    internal IReadOnlyList<FutureTrajectoryPoint> GetNavigationTrajectory(string objectId)
    {
        foreach (var state in _renderStates)
        {
            if (state.Pose.ObjectId == objectId)
            {
                if (!state.IsPlayerShip || state.Pose.NavigationTargetX is null)
                    return Array.Empty<FutureTrajectoryPoint>();

                return _navigationTrajectoryProjector.Project(state.Pose.ToSnapshot());
            }
        }

        return Array.Empty<FutureTrajectoryPoint>();
    }

    internal IReadOnlyList<FutureTrajectoryPoint> GetFutureTrajectory(string objectId)
    {
        foreach (var state in _renderStates)
        {
            if (state.Pose.ObjectId == objectId)
            {
                if (!state.IsPlayerShip)
                    return Array.Empty<FutureTrajectoryPoint>();

                return (state.Pose.SpeedKmS > 0 || state.Pose.ActiveEngineCommandType is not null)
                    ? _futureTrajectoryProjector.Project(state.Pose.ToSnapshot())
                    : Array.Empty<FutureTrajectoryPoint>();
            }
        }

        return Array.Empty<FutureTrajectoryPoint>();
    }

    private float RightControlLeft(float width) => _uiViewportW - PanelMargin - width;

    private float ComputeScaleSpeedRowY()
    {
        float bottom = TacticalBattleEntryBounds.IsEmpty
            ? _uiViewportH - PanelMargin
            : TacticalBattleEntryBounds.Top - PanelMargin;
        return Math.Min(bottom, _uiViewportH - PanelMargin - _dashboardInset)
            - (SpeedPanelPadY * 2 + SpeedBtnH + SpeedIndicatorSize + 2f);
    }

    private float MechanicsPanelBottom => GameTimeTop - PanelMargin;
    private float FlightPanelBottom => MechanicsPanelBottom - MechanicsButtonHeight - 2 * MechanicsPanelPadding - PanelMargin;

    private float ComputeScalePanelWidth()
    {
        int btnCount = ScaleLabels.Length;
        return ScalePanelPadX * 2 + btnCount * ScaleBtnW + (btnCount - 1) * ScaleBtnGap;
    }

    private float ComputeSpeedPanelWidth()
    {
        int btnCount = SpeedLabels.Length;
        return SpeedPanelPadX * 2 + btnCount * SpeedBtnW + (btnCount - 1) * SpeedBtnGap;
    }

    private float ComputeScaleSpeedRowLeft()
    {
        float combinedW = ComputeScalePanelWidth() + ScalePanelGapFromSpeed + ComputeSpeedPanelWidth();
        return RightControlLeft(combinedW);
    }

    /// <summary>Compute the speed panel rect from current viewport — used both by DrawSpeedPanel and DrawScalePanel.</summary>
    private SKRect ComputeSpeedPanelRect()
    {
        float totalW = ComputeSpeedPanelWidth();
        float panelH = SpeedPanelPadY * 2 + SpeedBtnH + SpeedIndicatorSize + 2f;
        float panelX = ComputeScaleSpeedRowLeft() + ComputeScalePanelWidth() + ScalePanelGapFromSpeed;
        float panelY = ComputeScaleSpeedRowY();
        return new SKRect(panelX, panelY, panelX + totalW, panelY + panelH);
    }

    internal SKRect LastGameTimeRect => _lastGameTimeRect;
    private float GameTimeTop => _mapToolbarRect.Top - 36;

    private void DrawGameTime(SKCanvas canvas)
    {
        string text = GameTimeDisplay.Minutes(_buffer.Presented?.Snapshot.GameTimeMs)
            + " · " + GameTimeDisplay.Status(_buffer.CurrentSpeed);
        if (_buffer.Presented?.Snapshot.MissingRations > 0) text += " · " + Localization.Get("Demo.Port.RationsAlert");
        float width = _gameTimeTextPaint.MeasureText(text) + 24;
        var rect = SKRect.Create(RightControlLeft(width), GameTimeTop, width, 30);
        _lastGameTimeRect = rect;
        TabletopStyle.Field(canvas, rect);
        canvas.DrawText(text, rect.MidX, rect.Top + 20, _gameTimeTextPaint);
    }

    internal static bool ShowFlightHint(AuthoritativeSnapshot? snapshot) =>
        snapshot is
        {
            DemoCampaign: { Aurora.Phase: "rescued", Lieutenant: not null }, ActiveDialogue: null,
            CurrentSpeed: SimulationSpeed.Speed0, MotionTimeMs: 0, RescueShuttle.HasThrust: true
        };

    private void DrawSpeedPanel(SKCanvas canvas)
    {
        // An admitted snapshot can change while drawing. Keep values and labels
        // from the same option set, including the mapping used by mouse input.
        var values = SpeedValues;
        var labels = ReferenceEquals(values, ExtendedSpeedValues) ? ExtendedSpeedLabels : PeaceSpeedLabels;
        _renderedSpeedValues = values;
        int btnCount = values.Length;
        _lastSpeedPanelRect = ComputeSpeedPanelRect();
        TabletopStyle.Panel(canvas, _lastSpeedPanelRect);

        float btnX = _lastSpeedPanelRect.Left + SpeedPanelPadX;
        float btnY = _lastSpeedPanelRect.Top + SpeedPanelPadY;

        var currentSpeed = _buffer.CurrentSpeed;
        int activeIdx = Array.IndexOf(values, currentSpeed);
        if (activeIdx < 0) activeIdx = 0;

        for (int i = 0; i < btnCount; i++)
        {
            var btnRect = new SKRect(btnX, btnY, btnX + SpeedBtnW, btnY + SpeedBtnH);
            _speedButtonRects[i] = btnRect;

            bool isActive = i == activeIdx;
            TabletopStyle.Button(canvas, btnRect, ButtonState.Normal, primary: isActive);
            _speedBtnTextPaint.Color = TabletopStyle.ButtonInk(ButtonState.Normal, primary: isActive);

            float textY = btnY + SpeedBtnH / 2f + _speedBtnTextPaint.TextSize / 3f;
            canvas.DrawText(labels[i], btnX + SpeedBtnW / 2f, textY, _speedBtnTextPaint);

            if (_dockTutorial == null && values[i] == SimulationSpeed.Speed4 && ShowFlightHint(_buffer.Latest?.Snapshot))
            {
                using var hint = new SKPaint { Color = TacticalMapPalette.Target, IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeWidth = 2 };
                canvas.DrawRoundRect(btnRect, 3, 3, hint);
                if (!WaitingForRescue)
                    canvas.DrawText(Localization.Get("Aurora.SpeedHint"), _uiViewportW / 2f, 138, MenuStyle.TextStatus);
            }

            // Green indicator under active button
            if (isActive)
            {
                float indX = btnX + SpeedBtnW / 2f - SpeedIndicatorSize / 2f;
                float indY = btnY + SpeedBtnH + 1f;
                using var path = new SKPath();
                path.MoveTo(indX, indY);
                path.LineTo(indX + SpeedIndicatorSize, indY);
                path.LineTo(indX + SpeedIndicatorSize / 2f, indY + SpeedIndicatorSize);
                path.Close();
                canvas.DrawPath(path, _speedIndicatorPaint);
            }

            btnX += SpeedBtnW + SpeedBtnGap;
        }
    }

    // ── Scale panel ─────────────────────────────────────────────

    private void DrawScalePanel(SKCanvas canvas)
    {
        int btnCount = ScaleLabels.Length;
        float totalW = ComputeScalePanelWidth();
        float panelH = ScalePanelPadY * 2 + ScaleBtnH + ScaleIndicatorSize + 2f;

        float panelX = ComputeScaleSpeedRowLeft();
        float panelY = ComputeScaleSpeedRowY();

        _lastScalePanelRect = new SKRect(panelX, panelY, panelX + totalW, panelY + panelH);
        TabletopStyle.Panel(canvas, _lastScalePanelRect);

        float btnX = panelX + ScalePanelPadX;
        float btnY = panelY + ScalePanelPadY;

        int activeIdx = GetClosestScaleIndex();

        for (int i = 0; i < btnCount; i++)
        {
            var btnRect = new SKRect(btnX, btnY, btnX + ScaleBtnW, btnY + ScaleBtnH);
            _scaleButtonRects[i] = btnRect;

            bool isActive = (i == activeIdx);
            TabletopStyle.Button(canvas, btnRect, ButtonState.Normal, primary: isActive);
            _scaleBtnTextPaint.Color = TabletopStyle.ButtonInk(ButtonState.Normal, primary: isActive);

            float textY = btnY + ScaleBtnH / 2f + _scaleBtnTextPaint.TextSize / 3f;
            canvas.DrawText(ScaleLabels[i], btnX + ScaleBtnW / 2f, textY, _scaleBtnTextPaint);

            btnX += ScaleBtnW + ScaleBtnGap;
        }

        // Continuous indicator — under the active button or between buttons.
        float indX = ComputeScaleIndicatorPosition() - ScaleIndicatorSize / 2f;
        float indY = panelY + ScalePanelPadY + ScaleBtnH + 1f;
        using var path = new SKPath();
        path.MoveTo(indX, indY);
        path.LineTo(indX + ScaleIndicatorSize, indY);
        path.LineTo(indX + ScaleIndicatorSize / 2f, indY + ScaleIndicatorSize);
        path.Close();
        canvas.DrawPath(path, _scaleIndicatorPaint);
    }

    /// <summary>
    /// Index of the scale button nearest to the current PPU (active highlight).
    /// </summary>
    private int GetClosestScaleIndex()
    {
        double position = ScalePosition();
        return (int)Math.Round(position);
    }

    /// <summary>
    /// Continuous scale position in button space from the configured physical presets.
    /// Piecewise-log interpolation between
    /// neighboring buttons (ScaleTargets sorted by descending PPU),
    /// clamped to [0, ScaleTargets.Length - 1]. Exact button values
    /// yield integer positions, so the indicator sits exactly under
    /// the active button.
    /// </summary>
    private double ScalePosition()
    {
        // PPU is always clamped to a positive range by CameraState, so log10 is defined.
        double logPpu = Math.Log10(_camera.PixelsPerWorldUnit);

        for (int i = 0; i < ScaleTargets.Length - 1; i++)
        {
            double logHigh = Math.Log10(ScaleTargets[i]);
            double logLow = Math.Log10(ScaleTargets[i + 1]);
            if (logPpu <= logHigh && logPpu >= logLow)
            {
                double position = i + (logHigh - logPpu) / (logHigh - logLow);
                return Math.Clamp(position, 0, ScaleTargets.Length - 1);
            }
        }

        return logPpu > Math.Log10(ScaleTargets[0]) ? 0 : ScaleTargets.Length - 1;
    }

    private float ComputeScaleIndicatorPosition()
    {
        double position = ScalePosition();
        int nearest = (int)Math.Round(position);
        if (Math.Abs(position - nearest) < ScaleSnapTolerance)
            return _scaleButtonRects[nearest].MidX;

        int lower = (int)Math.Floor(position);
        int upper = (int)Math.Ceiling(position);
        if (lower == upper)
            return _scaleButtonRects[lower].MidX;

        float frac = (float)(position - lower);
        float lowerX = _scaleButtonRects[lower].MidX;
        float upperX = _scaleButtonRects[upper].MidX;
        return lowerX + (upperX - lowerX) * frac;
    }

    private void ApplyScale(double targetPpu)
    {
        _zoomTransition.Start(_camera, targetPpu, _viewportW / 2f, _viewportH / 2f, _mapSettings, _viewportW, _viewportH, LocalMaximumPpu);
        InterfaceLog.Write($"Scale → PPU={targetPpu:F4}");
    }

    private int HitTestScalePanel(float x, float y)
    {
        for (int i = 0; i < _scaleButtonRects.Length; i++)
        {
            if (_scaleButtonRects[i].Contains(x, y))
                return i;
        }
        return -1;
    }

    /// <summary>
    /// Draw the player ship glyph scaled to the policy marker radius
    /// (10 px diameter at default scale): nose = radius, half-width =
    /// radius * 5/7 — the whole glyph fits inside the 10 px marker.
    /// </summary>
    internal static string? DriftStatus(AuthoritativeSnapshot? world)
    {
        if (world?.RescueShuttle is not { HasThrust: false } fuel || fuel.ShipId != world.PlayerShipObjectId) return null;
        bool marker = IsRescueMarker(world.CarrierOperations, fuel.ShipId);
        if (world.DemoCampaign?.Aurora?.Phase == "rescued")
            return Localization.Get(marker ? "Aurora.Retry.NoThrust" : "Aurora.Alpha.helm.noThrust");
        return marker ? Localization.Get("Ship.Rescue.NoThrust") : null;
    }

    internal static bool IsRescueMarker(CarrierOperationsSnapshot? ship, string id) =>
        ship is { ShipClassId: "ship.rescue-shuttle" } && ship.ShipId == id;

    internal static void DrawRescueGlyph(SKCanvas canvas, float x, float y, double direction, float radius)
    {
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.Translate(x, y);
        canvas.RotateDegrees((float)direction);
        canvas.Scale(radius / 10);
        using var paint = new SKPaint { IsAntialias = true, Color = SpaceMapColorResolver.PlayerShipColor };
        using var hull = new SKPath();
        hull.MoveTo(0, -10);
        hull.LineTo(5, -6);
        hull.LineTo(7, 5);
        hull.LineTo(3, 6);
        hull.LineTo(2, 9);
        hull.LineTo(-2, 9);
        hull.LineTo(-3, 6);
        hull.LineTo(-7, 5);
        hull.LineTo(-5, -6);
        hull.Close();
        canvas.DrawPath(hull, paint);
        if (radius < TacticalMapMarkerPolicy.RegularMarkerSizePx / 2) return;
        paint.Color = new SKColor(11, 35, 54);
        canvas.DrawRect(-4, -4, 3, 4, paint);
        canvas.DrawRect(1, -4, 3, 4, paint);
        paint.Color = new SKColor(255, 176, 80);
        canvas.DrawRect(-2, 6, 4, 2, paint);
    }

    private void DrawPlayerShipGlyph(SKCanvas canvas, float sx, float sy, double directionDegrees, float radius)
    {
        double radians = directionDegrees * Math.PI / 180.0;
        float dx = (float)Math.Sin(radians);
        float dy = -(float)Math.Cos(radians);
        float rx = dy;
        float ry = -dx;
        float halfWidth = radius * 5f / 7f;

        var nose = new SKPoint(sx + dx * radius, sy + dy * radius);
        var left = new SKPoint(sx - dx * halfWidth - rx * halfWidth, sy - dy * halfWidth - ry * halfWidth);
        var right = new SKPoint(sx - dx * halfWidth + rx * halfWidth, sy - dy * halfWidth + ry * halfWidth);

        _playerShipGlyphPath.Reset();
        _playerShipGlyphPath.MoveTo(nose);
        _playerShipGlyphPath.LineTo(left);
        _playerShipGlyphPath.LineTo(right);
        _playerShipGlyphPath.Close();

        _depthRenderer.DrawPlayerShipGlyph(
            canvas,
            _playerShipGlyphPath,
            radius,
            SpaceMapColorResolver.PlayerShipColor);
    }

    /// <summary>
    /// Polled once per frame by SkiaWindow's render loop (unlike every other ScreenEvent
    /// here, this one isn't produced by a direct input handler — a successful Dock is an
    /// authoritative outcome the client only learns about from the next snapshot, not
    /// synchronously when the button is clicked). Requirements Docking.md: "После
    /// успешного Dock экран станции открывается автоматически" — this is that wiring.
    /// Edge-triggered on SnapshotSequence so it fires at most once per completed Dock
    /// command, not on every frame the same snapshot stays "Latest" (which would also
    /// fight a player who deliberately closes the Station screen right after auto-open).
    /// </summary>
    internal ScreenEvent ConsumePendingAutoTransition()
    {
        var snapshot = _buffer.Presented?.Snapshot;
        if (snapshot is null || snapshot.SnapshotSequence == _lastAutoTransitionCheckedSnapshotSequence)
            return ScreenEvent.None;

        _lastAutoTransitionCheckedSnapshotSequence = snapshot.SnapshotSequence;

        if (snapshot.ActiveDialogue is not null) return ScreenEvent.OpenDialogue;
        if (!FlyingShuttle && snapshot.DemoCampaign?.WorldEncounter is ({ CanContinue: true } or { Phase: WorldEncounterPhases.PendingBattle })) return ScreenEvent.OpenTacticalBattle;
        bool docked = snapshot.Objects.Any(o => o.ObjectId == snapshot.PlayerShipObjectId && o.IsDocked && !o.IsDestroyed);
        bool justDocked = docked && !_wasDocked;
        _wasDocked = docked;
        return justDocked ? ScreenEvent.OpenStation : ScreenEvent.None;
    }

    private bool CanSendEngineCommand(string commandType, AuthoritativeSnapshot? snapshot)
    {
        if (_handle is null || string.IsNullOrWhiteSpace(snapshot?.PlayerShipObjectId))
            return false;

        var ship = FindPlayerShipMotion(snapshot);
        if (ship is null || ship.IsDestroyed)
            return false;

        // Rule 1: only the button matching the currently active periodic
        // (cyclic) command is disabled — every other button stays active.
        if (IsCyclicEngineCommand(commandType) && commandType == ship.ActiveEngineCommandType)
            return false;

        // Rule 2: Brake is disabled at zero speed.
        if (commandType == ShipEngineCommandTypes.Brake && ship.SpeedKmS <= 0)
            return false;

        // Rule 3: Accelerate is disabled at max speed.
        if (commandType == ShipEngineCommandTypes.Accelerate &&
            ship.MaxSpeedKmS is { } max && ship.SpeedKmS >= max)
            return false;

        return true;
    }

    private static ObjectMotionSnapshot? FindPlayerShipMotion(AuthoritativeSnapshot? snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot?.PlayerShipObjectId))
            return null;

        foreach (var obj in snapshot.Objects)
        {
            if (obj.ObjectId == snapshot.PlayerShipObjectId)
                return obj;
        }

        return null;
    }

    private static bool IsCyclicEngineCommand(string commandType)
    {
        return commandType == ShipEngineCommandTypes.Accelerate ||
               commandType == ShipEngineCommandTypes.Brake ||
               commandType == ShipEngineCommandTypes.TurnLeftUntilCancel ||
               commandType == ShipEngineCommandTypes.TurnRightUntilCancel;
    }

    // ── Info panel ──────────────────────────────────────────────

    private (IReadOnlyList<(string Label, string Value)> Lines, float LabelWidth) LayoutInfoPanel(BufferedSnapshot? buffered)
    {
        var lines = BuildPanelLines(buffered);

        float labelWidth = 0, valueWidth = 0;
        foreach (var (label, value) in lines)
        {
            labelWidth = Math.Max(labelWidth, _panelLabelPaint.MeasureText(label));
            valueWidth = Math.Max(valueWidth, _panelTextPaint.MeasureText(value));
        }

        float gap = 8f;
        float extraForClose = CloseButtonSize + CloseButtonMargin;
        float panelW = PanelPaddingX * 2 + labelWidth + gap + valueWidth + extraForClose;
        float panelH = PanelPaddingY * 2 + lines.Count * PanelLineHeight;

        float panelX = PanelMargin;
        float panelY = _uiViewportH - panelH - PanelMargin - _dashboardInset;
        var entry = TacticalBattleEntryBounds;
        if (!entry.IsEmpty && panelX + panelW + PanelMargin > entry.Left)
            panelY = Math.Max(PanelMargin, entry.Top - PanelMargin - panelH);

        _lastPanelRect = new SKRect(panelX, panelY, panelX + panelW, panelY + panelH);

        float closeX = panelX + panelW - CloseButtonMargin - CloseButtonSize / 2f;
        float closeY = panelY + PanelPaddingY + CloseButtonSize - 2f;
        _lastCloseRect = new SKRect(closeX - 9, closeY - 16, closeX + 9, closeY + 4);

        return (lines, labelWidth);
    }

    private void DrawInfoPanel(SKCanvas canvas, BufferedSnapshot? buffered)
    {
        var (lines, labelWidth) = LayoutInfoPanel(buffered);
        float panelX = _lastPanelRect.Left, panelY = _lastPanelRect.Top;
        const float gap = 8f;

        TabletopStyle.Panel(canvas, _lastPanelRect);

        float textY = panelY + PanelPaddingY + PanelLineHeight - 3f;
        float labelX = panelX + PanelPaddingX;
        float valueX = labelX + labelWidth + gap;

        foreach (var (label, value) in lines)
        {
            canvas.DrawText(label, labelX, textY, _panelLabelPaint);
            canvas.DrawText(value, valueX, textY, _panelTextPaint);
            textY += PanelLineHeight;
        }
    }

    internal List<(string Label, string Value)> BuildPanelLines(BufferedSnapshot? buffered)
    {
        var lines = new List<(string Label, string Value)>();

        if (buffered is not null)
        {
            long ms = buffered.Snapshot.GameTimeMs;
            long sec = ms / 1000;
            lines.Add(("Game Time", $"{sec / 3600:D2}:{(sec % 3600) / 60:D2}:{sec % 60:D2}"));
            lines.Add(("Speed", buffered.Snapshot.CurrentSpeed.ToString()));
        }
        else
        {
            lines.Add(("Game Time", "--:--:--"));
            lines.Add(("Speed", "—"));
        }

        lines.Add(("Cursor Window", $"({_mouseX:F0}, {_mouseY:F0})"));
        lines.Add(("Scale", $"{_camera.PixelsPerWorldUnit:G6} px/unit"));

        if (_viewportW > 0 && _viewportH > 0)
        {
            var (wx, wy) = _camera.ScreenToWorld(_mouseX, _mouseY, _viewportW, _viewportH);
            lines.Add(("Cursor Game", $"({wx:F0}, {wy:F0})"));
        }
        else
        {
            lines.Add(("Cursor Game", "(—, —)"));
        }

        int objectCount = buffered?.Snapshot.Objects.Length ?? 0;
        lines.Add(("Celestial objects", objectCount.ToString()));

        if (buffered?.Snapshot.Voyage is { } voyage)
        {
            if (voyage.Phase != VoyagePhases.Docked)
            {
                lines.Add(("Voyage", voyage.Phase == VoyagePhases.InTransit ? "In transit" : voyage.Phase));
                lines.Add(("Destination", voyage.DestinationDisplayName ?? voyage.DestinationStationObjectId ?? "Unknown"));
                if (ClusterMapPresentation.ClusterName(buffered.Snapshot, voyage.DestinationStationObjectId) is { } district)
                    lines.Add(("Destination cluster", district));
                lines.Add(("Progress", (Math.Clamp(voyage.ProgressPermille, 0, 1000) / 10m)
                    .ToString("F1", System.Globalization.CultureInfo.InvariantCulture) + "%"));
            }
            if (voyage.BlockReasonCode is not null)
                lines.Add(("Departure", VoyageReasonText(voyage.BlockReasonCode)));
        }
        return lines;
    }

    internal static string VoyageReasonText(string? reasonCode) =>
        Station.StationScreen.DepartureReasonText(reasonCode, diagnostic: true);

    // ── Object Info panel (top-right) ────────────────────────────

    private static ObjectRenderState? FindPlayerShip(IReadOnlyList<ObjectRenderState> renderStates)
    {
        for (int i = 0; i < renderStates.Count; i++)
        {
            if (renderStates[i].IsPlayerShip)
                return renderStates[i];
        }
        return null;
    }

    /// <summary>
    /// Resolves <paramref name="objectId"/> (the caller passes
    /// <c>_activeObjectId ?? _selectedObjectId</c> — hover takes priority over the last
    /// click) against the current <see cref="_renderStates"/> for the Object Info
    /// panel's "Selected Object" row.
    /// </summary>
    private ObjectRenderState? FindRenderStateById(string? objectId)
    {
        if (objectId is null)
            return null;

        for (int i = 0; i < _renderStates.Count; i++)
        {
            if (_renderStates[i].Pose.ObjectId == objectId)
                return _renderStates[i];
        }
        return null;
    }

    private ObjectInfoPanelData? ToObjectInfoPanelData(ObjectRenderState? state, ObjectRenderState? player = null)
    {
        if (state is not { } s)
            return null;

        var p = s.Pose;
        var survey = s.Source.Survey;
        double? distanceKm = null;
        if (player is { } ship)
        {
            double dx = p.X - ship.Pose.X;
            double dy = p.Y - ship.Pose.Y;
            distanceKm = double.Hypot(dx, dy) / 10.0;
        }
        // Resolve against this snapshot only. Unknown and non-station objects cannot inherit a market row.
        StationMarketKnowledgeSnapshot? market = null;
        var observations = _buffer.Presented?.Snapshot.StationMarketKnowledge ?? default;
        if (s.Source.ObjectType == SpaceObjectType.Station && p.RenderObjectType == SpaceObjectType.Station &&
            !observations.IsDefaultOrEmpty)
            market = observations.FirstOrDefault(o => string.Equals(o.StationObjectId, p.ObjectId, StringComparison.Ordinal));
        var cluster = ClusterMapPresentation.Station(_buffer.Presented?.Snapshot, p.ObjectId);
        var ai = AiMapPresentation.Base(_buffer.Presented?.Snapshot, p.ObjectId);
        var territory = AiMapPresentation.Territory(_buffer.Presented?.Snapshot, p.ObjectId);
        var resource = ClusterMapPresentation.Resource(_buffer.Presented?.Snapshot, p.ObjectId);
        var resourceCluster = resource is null ? null : _buffer.Presented?.Snapshot.ClusterMap?.Clusters.FirstOrDefault(c => c.Id == resource.ClusterId)?.Name;
        return new ObjectInfoPanelData(p.ObjectId, survey is not null ? p.ObjectId : p.DisplayName,
            p.SpeedKmS, p.Direction, p.RenderObjectType, p.Image, survey, s.Source.CaptainDisplayName, s.Source.RelationToPlayer, distanceKm, market,
            cluster?.ClusterName, cluster?.Profile, cluster?.Directions, resourceCluster, resource?.AnchorStationId,
            cluster is not null && distanceKm is { } distance && player is { } playerState
                ? ClusterMapPresentation.EstimateStraightDays(distance * 10, playerState.Source.MaxSpeedKmS ?? 0) : null,
            cluster is null ? null : _travelEstimateMotionTimeMs, ai?.Owner, ai?.BaseType,
            territory?.DefenceRadiusKm, territory?.PatrolRadiusKm,
            MotionTimeMs: _buffer.Presented?.Snapshot.MotionTimeMs ?? 0);
    }

    /// <summary>
    /// Bottom-right panel holding the snapshot and gameplay-mechanic buttons — "F"
    /// opens Finance (DB/Documentation/02-FirstRelease/Screens/Finance.md), "S" opens Ship
    /// (DB/Documentation/02-FirstRelease/Screens/Ship.md). Ctrl+F / Ctrl+S open the same overlays
    /// without needing the buttons (see OnKeyDown). Clicking pushes
    /// ScreenEvent.OpenFinance / OpenShip, handled by SkiaWindow's generic
    /// PushModalAsync — pause-on-open/resume-on-close needs no logic here.
    /// </summary>
    internal static string? JournalEnding(bool alpha, DemoCampaignSnapshot? campaign) =>
        Station.AuroraShopScreen.Finished(alpha, campaign) ? Localization.Get("Aurora.Alpha.ending.reopen") : null;

    private void DrawMechanicsPanel(SKCanvas canvas)
    {
        float panelH = MechanicsButtonHeight + MechanicsPanelPadding * 2;
        bool showSnapshot = !PublicDemoProfile.IsAlpha && TryNavigationSpeed(out _, out _);
        string? ending = JournalEnding(PublicDemoProfile.IsAlpha, _buffer.Latest?.Snapshot.DemoCampaign);
        float journalWidth = ending == null ? MechanicsButtonWidth : MenuStyle.TextButton.MeasureText(ending) + 30;
        float panelWidth = 2 * MechanicsPanelPadding + 2 * MechanicsButtonWidth + journalWidth + 2 * MechanicsButtonGap +
            (PublicDemoProfile.Enabled ? 0 : PortraitButtonWidth + MechanicsButtonGap) +
            (showSnapshot ? SnapshotButtonWidth + MechanicsButtonGap : 0);
        float panelX = RightControlLeft(panelWidth);
        float panelY = MechanicsPanelBottom - panelH;

        _lastMechanicsPanelRect = SKRect.Create(panelX, panelY, panelWidth, panelH);
        TabletopStyle.Panel(canvas, _lastMechanicsPanelRect);

        float btnX = panelX + MechanicsPanelPadding;
        float btnY = panelY + MechanicsPanelPadding;
        NavigationSnapshotButton = SKRect.Empty;
        if (showSnapshot)
        {
            var snapshot = SKRect.Create(_lastMechanicsPanelRect.Right - MechanicsPanelPadding - SnapshotButtonWidth,
                btnY, SnapshotButtonWidth, MechanicsButtonHeight);
            NavigationSnapshotButton = ShipControlRect(snapshot);
            MenuStyle.DrawButton(canvas, snapshot, Localization.Get("Map.Snapshot"),
                NavigationButtonState(NavigationSnapshotButton, CanCaptureSnapshot));
        }

        _lastFinanceButtonRect = new SKRect(btnX, btnY, btnX + MechanicsButtonWidth, btnY + MechanicsButtonHeight);
        DrawMechanicsButton(canvas, _lastFinanceButtonRect, "F", _isFinanceButtonHovered);

        btnX += MechanicsButtonWidth + MechanicsButtonGap;
        _lastShipButtonRect = new SKRect(btnX, btnY, btnX + MechanicsButtonWidth, btnY + MechanicsButtonHeight);
        DrawMechanicsButton(canvas, _lastShipButtonRect, "S", _isShipButtonHovered);
        btnX += MechanicsButtonWidth + MechanicsButtonGap;
        _lastJournalButtonRect = new SKRect(btnX, btnY, btnX + journalWidth, btnY + MechanicsButtonHeight);
        if (ending == null) DrawMechanicsButton(canvas, _lastJournalButtonRect, "J", _isJournalButtonHovered);
        else MenuStyle.DrawButton(canvas, _lastJournalButtonRect, ending, _isJournalButtonHovered ? ButtonState.Hovered : ButtonState.Normal);
        btnX += journalWidth + MechanicsButtonGap;
        if (PublicDemoProfile.Enabled) { _lastTempCharacterImageButtonRect = SKRect.Empty; return; }
        _lastTempCharacterImageButtonRect = new SKRect(btnX, btnY, btnX + PortraitButtonWidth, btnY + MechanicsButtonHeight);
        TabletopStyle.Button(canvas, _lastTempCharacterImageButtonRect, _isTempCharacterImageButtonHovered ? ButtonState.Hovered : ButtonState.Normal);
        canvas.DrawText("TempCharacterImage", _lastTempCharacterImageButtonRect.MidX, _lastTempCharacterImageButtonRect.MidY + 5, PortraitButtonTextPaint);
    }

    private void DrawMechanicsButton(SKCanvas canvas, SKRect rect, string label, bool hovered)
    {
        TabletopStyle.Button(canvas, rect, hovered ? ButtonState.Hovered : ButtonState.Normal);

        float textY = rect.MidY + _mechanicsBtnTextPaint.TextSize / 3f;
        canvas.DrawText(label, rect.MidX, textY, _mechanicsBtnTextPaint);
    }

    private readonly record struct VisualCorrection(
        double OffsetX,
        double OffsetY,
        double DirectionOffset,
        double ElapsedSeconds)
    {
        internal bool HasOffset => OffsetX != 0 || OffsetY != 0 || DirectionOffset != 0;
    }

}
