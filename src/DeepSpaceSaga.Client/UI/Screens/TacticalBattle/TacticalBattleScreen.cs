using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.Tutorial;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

/// <summary>All information used to draw a battle frame is captured before painting it.</summary>
public sealed record TacticalBattleFrame(TacticalBattleSnapshot Battle, TacticalBattleView View, SKRect Panel,
    float UiScale, bool Pending, string Status, TacticalBattlePresentation Presentation = TacticalBattlePresentation.Current,
    bool EnemyForecast = true, bool EnemySectors = false, string? SelectedDroneId = null, TacticalMovementFrame? Movement = null,
    TacticalFirePlan? FirePlan = null, TacticalSalvoFrame? Salvo = null, bool AllFireSectors = true, string? HoverUnitId = null, SKPoint? HoverPoint = null, string? LastSelectedDroneId = null)
{
    internal bool Approaching { get; init; }
    internal string? ApproachNotice { get; init; }
    internal string? ApproachBlock { get; init; }
    internal TacticalMovementFrame? SecondTurn { get; init; }
    public bool AimingMovement { get; init; }
    /// <summary>Presentation clock at capture time; drives cosmetic idle animation only.</summary>
    internal long ClockMilliseconds { get; init; }
    /// <summary>World carrier appearance id projected from the authoritative carrier surface.</summary>
    public string? CarrierAppearanceId { get; init; }
    internal string? CarrierDisplayName { get; init; }

    internal string UnitName(string id) => Battle.Units.FirstOrDefault(u => u.Id == id) is { } unit ? UnitName(unit) : id;
    internal string UnitName(TacticalUnitSnapshot unit) => unit.Kind == TacticalUnitKind.Carrier && unit.Side == Battle.PlayerSide &&
        CarrierDisplayName is { Length: > 0 } carrierName ? carrierName : PilotCardModel.Name(unit);
}

public sealed partial class TacticalBattleScreen : TacticalBattleModalScreen
{
    private readonly TacticalBattleCamera _camera = new();
    private readonly TacticalBattleSkin _skin;
    private readonly ShortcutButton _exitBattle = new("", "Esc");
    private readonly ShortcutButton _phaseAction = new("", "Enter");
    private readonly ShortcutButton _newBattle = new("");
    private readonly ShortcutButton _replaySalvo = new("");
    private readonly Toggle _enemyForecast = new("", true);
    private readonly Toggle _enemySectors = new("", true);
    private readonly Toggle _allFireSectors = new("", true);
    private readonly ApproachController _approach = new();
    internal bool Approaching => _approach.Active;
    internal bool ReserveApproach()
    {
        if (!Approaching || TurnBusy || _approach.Pending is not null) return false;
        if (ConfirmExit || HasSalvoPresentation || Flow.State is not { Phase: TacticalBattlePhase.Move } state)
        { _approach.Stop(); return false; }
        ObserveOrders(state);
        return _approach.Reserve(state, _orders.Capture());
    }
    internal void CancelUnansweredApproach()
    {
        if (_approach.Pending is not null) _approach.Stop();
    }

    private readonly TacticalBattleOrders _orders = new();
    private TacticalBattleOrders? _trial;
    private readonly SortedSet<Key> _shift = [];

    private void BeginTrial(TacticalBattleSnapshot state)
    {
        if (_trial is not null || _orders.Capture().SelectedOrder is not { } first) return;
        CancelOrderGesture();
        var unit = first.Unit with { Pose = first.Path[^1], Speed = first.Order.Speed };
        _trial = new TacticalBattleOrders();
        _trial.Observe(state with { Units = [unit], Suggestions = [new(unit.Id, unit.Speed, 0)] });
    }

    private void EndTrial()
    {
        _trial = null;
        _shift.Clear();
    }

    public override void OnKeyUp(Key key)
    {
        if (_shift.Remove(key) && _shift.Count == 0) EndTrial();
    }
    private readonly TacticalBattleMovePanel _movePanel;
    private readonly TacticalBattleFireOrders _fireOrders = new();
    private readonly TacticalBattleFirePanel _firePanel;
    private readonly TabStrip _tabs = new([new("phase", L("Tab.Phase")), new("sides", L("Tab.Sides")),
        new("log", L("Tab.Log")), new("forecast", L("Tab.Forecast"))]);
    private readonly TacticalBattleSidesTab _sidesTab = new();
    private readonly TacticalBattleLogTab _logTab = new();
    private readonly TacticalBattleForecastTab _forecastTab = new();
    private bool _orderDrag, _orderDragEdited;
    private SKPoint _lastAim;
    private sealed record TurnPresentation(TacticalBattleSnapshot Accepted, TacticalBattleMovementAnimation? Animation,
        TacticalBattleResults? Results = null, ImmutableArray<TacticalMovementPath> PreviousPaths = default);
    private TurnPresentation? _presentation;
    private TacticalBattleSnapshot? _observedOrders;
    internal Func<long> ClockMilliseconds { get; set; } = () => Environment.TickCount64;
    private SKRect _panel;
    private string? _lastSelectedDroneId;
    internal string? HoverUnitId { get; set; }
    internal BattleLayout Layout { get; private set; } = new();
    /// <summary>Battle-tutorial session; set only for the tutorial battle (EP-0028).</summary>
    internal TutorialSession? Tutorial { get; init; }
    internal SKRect NewBattleBounds => Raw(_phasePanel.ButtonBounds("new"));
    internal SKRect ResultsBounds => Raw(_phasePanel.ButtonBounds("primary"));
    internal (SKRect Forecast, SKRect Sectors, SKRect AllFire) OverlayControls =>
        (_enemyForecast.Bounds, _enemySectors.Bounds, _allFireSectors.Bounds);
    internal TacticalBattleView View => _camera.View;
    internal string SkinId => _skin.Id;
    internal TacticalMovementFrame Movement => _orders.Capture();
    internal TacticalBattleMovePanel MovePanel => _movePanel;
    internal TacticalBattleFirePanel FirePanel => _firePanel;
    internal bool HasSalvoPresentation => Volatile.Read(ref _presentation)?.Results is not null;
    internal SKRect ReplaySalvoBounds => Raw(_phasePanel.ButtonBounds("replay"));
    internal TabStrip PanelTabs => _tabs;
    internal TacticalBattleSidesTab SidesTab => _sidesTab;
    internal TacticalBattleLogTab LogTab => _logTab;
    internal TacticalBattleForecastTab ForecastTab => _forecastTab;

    public TacticalBattleScreen(TacticalBattleFlow flow, float uiScale) : this(flow, uiScale, TacticalBattleSkin.Classic) { }

    internal TacticalBattleScreen(TacticalBattleFlow flow, float uiScale, TacticalBattleSkin skin) : base(flow, isSetup: false, uiScale)
    {
        _skin = skin;
        _movePanel = new(_orders);
        _firePanel = new(_fireOrders);
        _tabs.Changed += _ =>
        {
            CancelOrderGesture();
            _firePanel.ResetInput();
            _logTab.ResetInput();
            _forecastTab.ResetInput();
        };
        if (flow.PresentationState is { } state) _presentation = new(state, null);
    }

    internal bool TurnBusy
    {
        get
        {
            var presentation = Volatile.Read(ref _presentation);
            return Flow.Pending || presentation?.Accepted.Revision != Flow.State?.Revision ||
                presentation?.Animation?.IsActive(ClockMilliseconds()) == true;
        }
    }

    internal bool CanSubmitTurn(ScreenEvent evt) => (!Approaching || _approach.Pending is not null) && !TurnBusy && !HasSalvoPresentation && !ConfirmExit &&
        Flow.State?.Phase == (evt == ScreenEvent.MoveTacticalBattle ? TacticalBattlePhase.Move : TacticalBattlePhase.Fire);

    internal TacticalBattleResults? AudioSalvo => Volatile.Read(ref _presentation)?.Results;
    private bool SalvoInFlight => Volatile.Read(ref _presentation)?.Results?.InFlight(ClockMilliseconds()) == true;
    internal bool CanStartNewBattle => !Flow.IsTutorial && !Flow.IsCampaign && !TurnBusy && !SalvoInFlight && !ConfirmExit &&
        Flow.State is { } state && !(Flow.RequireBattleResults && state.Phase == TacticalBattlePhase.Over);
    private bool OutcomeVisible => Flow.State?.Phase == TacticalBattlePhase.Over && !SalvoInFlight;
    internal bool CanOpenBattleResults => Flow.RequireBattleResults && OutcomeVisible && !TurnBusy && !HasSalvoPresentation;

    internal TacticalBattleFrame? CaptureFrame(int width, int height)
    {
        if (Flow.State is { Phase: TacticalBattlePhase.Over } frozen &&
            Volatile.Read(ref _presentation)?.Accepted.Revision < frozen.Revision &&
            Flow.Session.DemoCampaign?.Rewards?.Loot is { Phase: LootPhases.Open } loot && loot.BattleId == frozen.BattleId)
            ShowConfirmedState();
        if (Volatile.Read(ref _presentation) is not { } presentation || width < 2 || height < 1) return null;
        long now = ClockMilliseconds();
        bool moving = presentation.Animation?.IsActive(now) == true;
        var state = moving ? presentation.Animation!.Interpolate(now) : presentation.Accepted;
        if (moving && !presentation.PreviousPaths.IsDefaultOrEmpty)
            state = state with { Paths = presentation.PreviousPaths.AddRange(state.Paths) };
        var salvo = moving ? null : presentation.Results?.Capture(now);
        if (!moving && presentation.Results is { } results) state = results.Project(now);
        bool planning = !moving && salvo is null;
        _viewport = BattleViewport.From(width, height);
        _camera.Update(state, (int)_viewport.Wd, 720, salvo is not null, _skin.Metric("field.style", "tabletop", 0) == 1);
        if (planning)
        {
            ObserveOrders(state);
            _lastSelectedDroneId = state.Phase == TacticalBattlePhase.Fire ? _fireOrders.Selected : _orders.Selected;
        }
        var firePlan = planning && state.Phase == TacticalBattlePhase.Fire ? _fireOrders.Capture() : null;
        _panel = new(_viewport.Wd - 240, TacticalBattleMinimap.PhaseTop, _viewport.Wd - 6,
            PhasePanel.Bottom(state.Phase, salvo) + (state.Phase == TacticalBattlePhase.Move && salvo is null ? 48 : 0) + TacticalBattleMinimap.PhaseTop - 6);
        return new(state, _camera.View, _panel, 1, moving || Flow.Pending || presentation.Accepted.Revision != Flow.State?.Revision,
            BlockedNotice is { Length: > 0 } notice ? notice : moving ? L("AnimatingMovement") : Flow.Error,
            Presentation: salvo is null ? TacticalBattlePresentation.Current :
                salvo.InFlight ? TacticalBattlePresentation.SalvoFlight : TacticalBattlePresentation.SalvoResults,
            EnemyForecast: false, EnemySectors: false,
            SelectedDroneId: planning ? state.Phase == TacticalBattlePhase.Fire ? _fireOrders.Selected : _orders.Selected : null,
            Movement: planning && state.Phase == TacticalBattlePhase.Move ? _orders.Capture() : null,
            FirePlan: firePlan,
            Salvo: salvo, AllFireSectors: false, HoverUnitId: HoverUnitId,
            LastSelectedDroneId: _lastSelectedDroneId,
            HoverPoint: _lastPointer is { } pointer && !OverlayHit(pointer) ? pointer : null)
        {
            Approaching = Approaching,
            ApproachNotice = Approaching ? _approach.Pending is null ? "Ready" : "Waiting" : _approach.Stopped ? "Stopped" : null,
            ApproachBlock = planning && state.Phase == TacticalBattlePhase.Move ?
                (_trial is not null || _orderDrag ? "ManualPlan" : ApproachController.Block(state, _orders.Capture())) : null,
            SecondTurn = planning && !Flow.Pending && !ConfirmExit && _trial?.Selected == _orders.Selected ? _trial?.Capture() : null,
            AimingMovement = _orderDrag && !_camera.Panning && !ConfirmExit && !Flow.Pending,
            ClockMilliseconds = now,
            CarrierDisplayName = Flow.Session.CarrierOperations is { } carrier &&
                (state.SourceShipId == carrier.ShipId || state.Units.Any(u => u.Kind == TacticalUnitKind.Carrier && u.Side == state.PlayerSide && u.Id == carrier.ShipId))
                ? carrier.Name : null,
            CarrierAppearanceId = Flow.Session.CarrierOperations?.AppearanceId
        };
    }

    private InteractiveAnomalyField? _interactiveField;
    private PaintedCloudLayer? _paintedClouds;

    public override void OnActivated()
    {
        Tutorial?.Prepare(); // a screen transition, not a render frame: the officer portrait is composed here
        base.OnActivated();
    }

    public override void OnDeactivated()
    {
        _approach.Stop();
        EndTrial();
        _lootWindow?.Dispose();
        _interactiveField?.Dispose();
        _interactiveField = null;
        _paintedClouds?.Dispose();
        _paintedClouds = null;
        Tutorial?.Release();
        base.OnDeactivated();
    }

    public override void Render(SKCanvas canvas, int width, int height) => RenderFrame(canvas, width, height, null);

    internal void RenderNative(SKCanvas canvas, int width, int height, GRContext? context = null) =>
        RenderFrame(canvas, width, height, _skin.Metric("field.style", "tabletop", 0) == 1 ? null : _interactiveField ??= new(), context);

    private void RenderFrame(SKCanvas canvas, int width, int height, InteractiveAnomalyField? interactiveField, GRContext? context = null)
    {
        using var skin = TacticalBattleSkinRenderScope.Enter(_skin);
        using var paints = new BattleFramePaints();
        if (CaptureFrame(width, height) is not { } frame) { base.Render(canvas, width, height); return; }
        _minimap = TacticalBattleMinimap.Bounds(frame);
        _pilotColumn.Arrange(frame, PilotCardModel.Project(frame, _portraits));
        if (_lastPointer is { } pointer)
        {
            _hoverFrame = frame;
            UpdateHover(pointer);
            frame = frame with { HoverUnitId = HoverUnitId, HoverPoint = OverlayHit(pointer) ? null : pointer };
        }
        Layout = new() { Camera = frame.View };
        BattleDesign.Recording = Layout;
        canvas.Save();
        try
        {
            canvas.Scale(_viewport.S);
            var clouds = TacticalBattleSkinRenderScope.Tabletop ? _paintedClouds ??= new() : null;
            TacticalBattleMapRenderer.Draw(canvas, frame, interactiveField, _pilotColumn.Bounds.Bottom, clouds, context,
                _pilotColumn.VisiblePanels, _minimap);
            DrawOverlay(canvas, frame);
            if (Tutorial is { } tutorial && !ObserveLoot())
            {
                tutorial.Observe(TutorialObservation.From(frame, _phasePanel.Phase, ClockMilliseconds(),
                    interacting: frame.AimingMovement || _camera.Panning || _pilotColumn.SliderActive, busy: frame.Pending || ConfirmExit));
                tutorial.Draw(canvas, Layout, _viewport.Wd, ClockMilliseconds());
                if (Flow.IsOpeningAmbush && ScenarioResources.Current?.View.Owner is { ScenarioId: "aurora", StoryVersion: 2 })
                    tutorial.DrawAmbushAction(canvas, _phasePanel.Phase, frame.Pending || ConfirmExit || Approaching);
            }
        }
        finally { canvas.Restore(); BattleDesign.Recording = null; }
        if (ConfirmExit) DrawExitConfirmation(canvas, width, height);
    }

    public override ScreenEvent OnKeyDown(Key key, KeyModifiers modifiers, bool repeat)
    {
        if (Approaching)
        {
            if (!repeat && key == Key.Escape) _approach.Stop();
            return ScreenEvent.None;
        }
        if (ObserveLoot())
        {
            if (CanUseLootSave && !repeat && modifiers == KeyModifiers.None && key is Key.F5 or Key.F9)
                return key == Key.F5 ? ScreenEvent.QuickSave : ScreenEvent.QuickLoad;
            if (BlockWorldKey(key, modifiers) || repeat || Flow.Pending) return ScreenEvent.None;
            if (key == Key.Escape)
            {
                if (_lootWindow!.ConfirmDiscard) { _lootWindow.CancelExit(); return ScreenEvent.None; }
                return RequestLootExit();
            }
            if (key is Key.Enter or Key.KeypadEnter && _lootWindow!.ConfirmDiscard && !_lootWindow.Presentation.Pending)
            { Flow.ConfirmLootDiscard = true; return ScreenEvent.CloseTacticalBattle; }
            return ScreenEvent.None;
        }
        if (_skin.Metric("ui.pilot-column", "slim", 0) == 1 && key == Key.Space && modifiers == KeyModifiers.None && !repeat &&
            !ConfirmExit && !TurnBusy && SalvoInFlight)
        {
            AdvanceSalvo();
            return ScreenEvent.None;
        }
        if (BlockWorldKey(key, modifiers)) return ScreenEvent.None;
        if (CanOpenBattleResults && key is Key.Enter or Key.KeypadEnter && modifiers == KeyModifiers.None && !repeat)
            return ScreenEvent.OpenBattleResults;
        if (Flow.RequireBattleResults && Flow.State?.Phase == TacticalBattlePhase.Over && key == Key.Escape)
            return ScreenEvent.None;
        if (!ConfirmExit && Tutorial?.OnKeyDown(key, modifiers, repeat) == true) return ScreenEvent.None;
        if (TurnBusy) return ScreenEvent.None;
        if (key == Key.Escape && !repeat && OutcomeVisible) return ScreenEvent.CloseTacticalBattle;
        if (!ConfirmExit && modifiers == KeyModifiers.None && _logTab.OnKeyDown(key)) return ScreenEvent.None;
        if (!ConfirmExit && HasSalvoPresentation)
        {
            if (!repeat && key is Key.Enter or Key.KeypadEnter) AdvanceSalvo();
            return key == Key.Escape ? base.OnKeyDown(key, modifiers, repeat) : ScreenEvent.None;
        }
        if (!ConfirmExit && !Flow.Pending && Flow.State is { Phase: TacticalBattlePhase.Move } state)
        {
            ObserveOrders(state);
            if (key is Key.ShiftLeft or Key.ShiftRight && !repeat)
            {
                _shift.Add(key);
                BeginTrial(state);
                return ScreenEvent.None;
            }
            if (key == Key.Tab && !repeat && (modifiers & (KeyModifiers.Control | KeyModifiers.Alt)) == 0)
            {
                CancelOrderGesture();
                EndTrial();
                _orders.Cycle(modifiers.HasFlag(KeyModifiers.Shift));
                return ScreenEvent.None;
            }
            if (modifiers == KeyModifiers.None || (_trial is not null && modifiers == KeyModifiers.Shift))
            {
                var active = _trial ?? _orders;
                switch (key)
                {
                    case Key.Left: active.Adjust(0, -5); return ScreenEvent.None;
                    case Key.Right: active.Adjust(0, 5); return ScreenEvent.None;
                    case Key.Up: active.Adjust(2, 0); return ScreenEvent.None;
                    case Key.Down: active.Adjust(-2, 0); return ScreenEvent.None;
                }
            }
        }
        if (!ConfirmExit && Flow.State is { Phase: TacticalBattlePhase.Fire } firing)
        {
            ObserveOrders(firing);
            if (!repeat && modifiers == KeyModifiers.None && key == Key.E && _fireOrders.Selected is { } evader)
            {
                _fireOrders.ToggleEvade(evader);
                return ScreenEvent.None;
            }
            if (!repeat && modifiers == KeyModifiers.None && key == Key.D && _fireOrders.Selected is { } decoy)
            {
                _fireOrders.ToggleDecoy(decoy);
                return ScreenEvent.None;
            }
            if (key == Key.Tab && !repeat && (modifiers & (KeyModifiers.Control | KeyModifiers.Alt)) == 0)
            {
                _firePanel.ResetInput();
                _fireOrders.Cycle(modifiers.HasFlag(KeyModifiers.Shift));
                return ScreenEvent.None;
            }

        }
        if (key is Key.Escape or Key.Enter or Key.KeypadEnter) { EndTrial(); CancelOrderGesture(); }
        return base.OnKeyDown(key, modifiers, repeat);
    }

    public override MoveTacticalBattleRequest BuildMoveRequest()
    {
        if (_approach.Pending is { } step) return step;
        if (Flow.State is not { } state) return base.BuildMoveRequest();
        ObserveOrders(state);
        return new(TacticalBattleFlow.NewIdentity("move"), state.BattleId, state.Revision, _orders.EditedOrders());
    }

    public override FireTacticalBattleRequest BuildFireRequest()
    {
        if (Flow.State is not { } state) return base.BuildFireRequest();
        ObserveOrders(state);
        return new(TacticalBattleFlow.NewIdentity("fire"), state.BattleId, state.Revision, _fireOrders.BuildTargets());
    }

    /// <summary>
    /// Shows the flow's confirmed state as-is, without movement or salvo playback (debug console kill, EP-0030).
    /// Unlike <see cref="OnBattleUpdated"/> it never replays steps from the previous presentation.
    /// </summary>
    internal void ShowConfirmedState()
    {
        if (Flow.PresentationState is { } state) Volatile.Write(ref _presentation, new(state, null));
    }

    public override void OnBattleUpdated(TacticalBattleSnapshot? before, TacticalBattleResponse response)
    {
        _approach.Observe(response);
        if (Flow.PresentationState is not { } state) return;
        if (!response.Accepted && before?.Phase == TacticalBattlePhase.Move) _orders.RejectReturn();
        if (response.State is null) return;
        var current = Volatile.Read(ref _presentation);
        if (current?.Accepted.BattleId == state.BattleId && current.Accepted.Revision >= state.Revision) return;
        if (!response.Accepted)
        {
            Volatile.Write(ref _presentation, new(state, null));
            return;
        }
        long now = ClockMilliseconds();
        var projectedResponse = response with { State = state };
        var animation = TacticalBattleMovementAnimation.Create(before, projectedResponse, now);
        var results = TacticalBattleResults.Create(before, projectedResponse, now + (animation?.PlaybackDurationMs ?? 0),
            _skin.Metric("field.style", "tabletop", 0) == 1);
        var previousPaths = animation is not null && before is not null && !before.Paths.IsDefaultOrEmpty
            ? before.Paths.Where(path => path.Turn == before.Turn - 1).ToImmutableArray()
            : [];
        Volatile.Write(ref _presentation, new(state, animation, results, previousPaths));
    }

    private void ObserveOrders(TacticalBattleSnapshot state)
    {
        if (ReferenceEquals(_observedOrders, state)) return;
        var before = _observedOrders;
        if (before?.BattleId != state.BattleId || before.Revision != state.Revision) EndTrial();
        _observedOrders = state;
        var previouslyFiring = _fireOrders.Selected;
        _fireOrders.Observe(state, _orders.Selected);
        bool selectOnEntry = _skin.Metric("field.style", "tabletop", 0) != 1;
        _orders.Observe(state, selectOnEntry);
        if (state.Turn != before?.Turn || state.Phase != before?.Phase)
        {
            if (selectOnEntry && state.Phase == TacticalBattlePhase.Move && previouslyFiring is not null)
                _orders.Select(previouslyFiring);
            CancelOrderGesture();
            _movePanel.ResetScroll();
            _firePanel.ResetInput();
            _firePanel.ResetScroll();
        }
    }

    /// <summary>A right-drag pan starts outside the battle panels; the tutorial comms areas pass the right button through.</summary>
    private bool BlocksPan(SKPoint p)
    {
        var tutorial = Tutorial?.Bounds.ToArray() ?? [];
        return OverlayRects().Any(r => r.Contains(p) && Array.IndexOf(tutorial, r) < 0);
    }

    public override ScreenEvent OnMouseDown(float x, float y, MouseButton button)
    {
        if (Approaching)
        {
            if (button == MouseButton.Left && _phasePanel.ButtonBounds("approach").Contains(DesignPoint(x, y))) _approach.Stop();
            return ScreenEvent.None;
        }
        if (ObserveLoot()) return LootClick(DesignPoint(x, y), button);
        if (ConfirmExit) return base.OnMouseDown(x, y, button);
        var p = DesignPoint(x, y);
        if (Tutorial?.OnMouseDown(p, button) == true) return ScreenEvent.None;
        if (_logTab.OnMouseDown(p.X, p.Y, button)) return ScreenEvent.None;
        if (button == MouseButton.Left) _logTab.ResetInput();
        if (button == MouseButton.Left && CenterFromMinimap(p)) return ScreenEvent.None;
        if (button == MouseButton.Right)
        {
            if (!BlocksPan(p)) _camera.BeginPan(p.X, p.Y);
            return ScreenEvent.None;
        }
        if (TurnBusy) return ScreenEvent.None;
        if (OverlayHit(p)) return OverlayClick(p, button);
        if (button != MouseButton.Left || HasSalvoPresentation) return ScreenEvent.None;
        if (Flow.State is { Phase: TacticalBattlePhase.Move } state)
        {
            ObserveOrders(state);
            if (_trial is not null)
            {
                var hit = _orders.Hit(View, p, 12 * View.UnitScale, false);
                if (hit is not null && hit != _orders.Selected) { EndTrial(); _orders.Select(hit); }
                else
                {
                    var (x2, y2) = View.Unproject(p.X, p.Y);
                    _trial.AimAt(x2, y2);
                }
                return ScreenEvent.None;
            }
            if (_orders.Hit(View, p, 7, true) is { } handle)
            { _orders.Select(handle); _orderDrag = true; _orderDragEdited = false; _lastAim = p; }
            else if (_orders.Hit(View, p, (float)PyMath.Max(6, (_skin.Metric("field.style", "tabletop", 0) == 1 ? 27 : 12) * View.UnitScale), false) is { } id)
                _orders.ToggleSelection(id);
            else { _orderDrag = _orders.Selected is not null; if (_orderDrag) AimOrder(p); }
        }
        else if (Flow.State is { Phase: TacticalBattlePhase.Fire } fire)
        {
            ObserveOrders(fire);
            _fireOrders.ChooseAt(View, p, (float)PyMath.Max(.5f, (_skin.Metric("field.style", "tabletop", 0) == 1 ? 2 : 1) * View.UnitScale));
        }
        return ScreenEvent.None;
    }
    public override bool OnMouseMove(float x, float y)
    {
        var p = DesignPoint(x, y);
        _lastPointer = p;
        if (ConfirmExit) return base.OnMouseMove(x, y);
        if (_camera.PanTo(p.X, p.Y)) return true;
        if (_logTab.Panel.IsDragging) return _logTab.OnMouseMove(p.X, p.Y);
        if (TurnBusy) return false;
        if (OverlayDrag(p)) return true;
        if (_orderDrag) { if (p != _lastAim) AimOrder(p); return true; }
        UpdateHover(p);
        return !InteractiveBounds(p).IsEmpty;
    }
    public override void OnMouseUp(float x, float y, MouseButton button)
    {
        _logTab.OnMouseUp(button);
        if (button == MouseButton.Right) _camera.EndPan();
        if (button != MouseButton.Left) return;
        EndOverlayDrag();
        if (_orderDrag && !TurnBusy && !ConfirmExit)
        { var p = DesignPoint(x, y); if (p != _lastAim) AimOrder(p); if (_orderDragEdited) _orders.AdvanceToNearestUntouched(); }
        _orderDrag = _orderDragEdited = false;
    }
    public override ScreenEvent OnMouseWheel(float x, float y, float delta)
    {
        var p = DesignPoint(x, y);
        if (ObserveLoot())
        {
            if (!_lootWindow!.ConfirmDiscard && _logTab.OnMouseWheel(p.X, p.Y, delta)) return ScreenEvent.None;
            if (!_lootWindow!.Scroll(p, delta) && !_lootWindow.ConfirmDiscard) _camera.Zoom(p.X, p.Y, delta);
            return ScreenEvent.None;
        }
        if (!ConfirmExit && Tutorial?.OnMouseWheel(p, delta) == true) return ScreenEvent.None;
        if (!ConfirmExit && _logTab.OnMouseWheel(p.X, p.Y, delta)) return ScreenEvent.None;
        if (!ConfirmExit && !TurnBusy && !HasSalvoPresentation && _pilotColumn.ScrollTargets(SelectedPlanningDrone, p, delta))
            return ScreenEvent.None;
        if (!ConfirmExit && (_pilotColumn.Scroll(p, delta) || _phasePanel.ScrollQueue(p, delta) || _hoverCard.ScrollResults(p, delta))) return ScreenEvent.None;
        if (!ConfirmExit && !TurnBusy && !_orderDrag && !OverlayHit(p)) _camera.Zoom(p.X, p.Y, delta);
        return ScreenEvent.None;
    }
    public override void OnInputReset()
    {
        _approach.Stop();
        EndTrial();
        base.OnInputReset();
        EndOverlayDrag();
        HoverUnitId = null;
        _lastPointer = null;
        _camera.EndPan();
        CancelOrderGesture();
        _firePanel.ResetInput();
        _logTab.ResetInput();
        _forecastTab.ResetInput();
        _exitBattle.ResetInput(); _newBattle.ResetInput(); _phaseAction.ResetInput(); _replaySalvo.ResetInput();
        _enemyForecast.HasFocus = _enemySectors.HasFocus = _allFireSectors.HasFocus = false;
    }

    private void AdvanceSalvo()
    {
        var current = Volatile.Read(ref _presentation);
        if (current?.Results is not { } salvo) return;
        long now = ClockMilliseconds();
        var next = salvo.InFlight(now) ? salvo with { Skipped = true, SkippedAtMs = now } : null;
        Interlocked.CompareExchange(ref _presentation, current with { Results = next }, current);
    }

    private ScreenEvent ExitAction()
    {
        if (OutcomeVisible) return Flow.RequireBattleResults
            ? (CanOpenBattleResults ? ScreenEvent.OpenBattleResults : ScreenEvent.None)
            : ScreenEvent.CloseTacticalBattle;
        if (Flow.IsCampaign) return ScreenEvent.None;
        ConfirmExit = true;
        return ScreenEvent.None;
    }

    private void ReplaySalvo()
    {
        var current = Volatile.Read(ref _presentation);
        long now = ClockMilliseconds();
        if (current?.Results is not { } salvo || salvo.InFlight(now)) return;
        Interlocked.CompareExchange(ref _presentation, current with { Results = salvo with { StartedMs = now, Skipped = false, SkippedAtMs = null } }, current);
    }

    private void AimOrder(SKPoint p)
    {
        var (x, y) = View.Unproject(p.X, p.Y);
        _orderDragEdited |= _orders.AimAt(x, y);
        _lastAim = p;
    }

    private void CancelOrderGesture()
    {
        _orderDrag = _orderDragEdited = false;
        _movePanel.ResetInput();
        EndOverlayDrag();
    }
}
