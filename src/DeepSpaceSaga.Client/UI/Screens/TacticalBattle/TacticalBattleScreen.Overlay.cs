using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

public sealed partial class TacticalBattleScreen
{
    private readonly HoverCard _hoverCard = new();
    private TacticalBattleFrame? _hoverFrame;
    private SKPoint? _lastPointer;
    private readonly PhasePanel _phasePanel = new();
    private readonly PilotCardColumn _pilotColumn = new();
    private readonly PilotPortraitCatalog _portraits = PilotPortraitCatalog.Default;
    private BattleViewport _viewport = new(1, 1280);
    private SKRect _minimap;
    private TacticalBattleMinimap.Projection _minimapProjection;
    internal IReadOnlyList<SKRect> PanelRects => OverlayRects().Select(r => new SKRect(r.Left * _viewport.S, r.Top * _viewport.S, r.Right * _viewport.S, r.Bottom * _viewport.S)).ToArray();
    private SKRect Raw(SKRect r) => new(r.Left * _viewport.S, r.Top * _viewport.S, r.Right * _viewport.S, r.Bottom * _viewport.S);
    private SKPoint DesignPoint(float x, float y) => new((float)(x / (double)_viewport.S), (float)(y / (double)_viewport.S));
    private IEnumerable<SKRect> OverlayRects()
    {
        if (ObserveLoot())
        {
            yield return _lootWindow!.Bounds;
            yield return _lootWindow.LeaveBounds;
            yield return _lootWindow.JettisonBounds;
            yield return _lootWindow.RetryBounds;
            yield return _logTab.Bounds;
            yield break;
        }
        yield return _panel;
        if (!_minimap.IsEmpty) yield return _minimap;
        if (!_hoverCard.Bounds.IsEmpty) yield return _hoverCard.Bounds;
        if (!_logTab.Bounds.IsEmpty) yield return _logTab.Bounds;
        foreach (var panel in _pilotColumn.VisiblePanels) yield return panel;
        for (int i = 0; i < _pilotColumn.Layout.Cards.Count; i++)
        {
            var rect = _pilotColumn.Rect(i);
            if (!rect.IsEmpty) yield return rect;
        }
        if (Tutorial is { } tutorial)
            foreach (var rect in tutorial.Bounds) yield return rect;
    }
    private bool OverlayHit(SKPoint p) => OverlayRects().Any(r => r.Contains(p));
    private void DrawOverlay(SKCanvas c, TacticalBattleFrame f)
    {
        _hoverFrame = f;
        if (ObserveLoot())
        {
            TacticalBattleMapRenderer.DrawLootSources(c, f.View, _lootWindow!.Presentation.State!, _lootWindow.Presentation.Selected?.ObjectId);
            _lootWindow.Draw(c, _viewport.Wd, 720, Flow.Pending, Flow.Error);
            if (!_lootWindow.ConfirmDiscard) _logTab.Draw(c, f, new(16, 195, (float)PyMath.Min(370, _viewport.Wd - 540), 645));
            return;
        }
        _minimapProjection = TacticalBattleMinimap.Draw(c, f, _minimap);
        _phasePanel.Tutorial = Flow.IsTutorial;
        _phasePanel.Campaign = Flow.IsCampaign;
        _phasePanel.RequireBattleResults = Flow.RequireBattleResults;
        _phasePanel.Draw(c, f, Layout);
        _pilotColumn.Draw(c, _portraits);
        _hoverCard.Draw(c, f, _portraits);
        float logTop = (float)PyMath.Max(f.Panel.Bottom, _hoverCard.Bounds.Bottom) + 6;
        _logTab.Draw(c, f, new(f.Panel.Left, logTop, f.Panel.Right, 714));
        if (!ConfirmExit && !f.Pending && !_orderDrag && !_camera.Panning && _lastPointer is { } p)
        {
            var bounds = InteractiveBounds(p);
            if (!bounds.IsEmpty) BattleDesign.ButtonHover(c, bounds);
        }
    }
    internal SKRect CardCommandBounds(string action) => Raw(_pilotColumn.CommandBounds(action));

    private bool CenterFromMinimap(SKPoint point)
    {
        if (_minimapProjection.Scale <= 0 || !_minimapProjection.Bounds.Contains(point)) return false;
        CancelOrderGesture();
        var (x, y) = _minimapProjection.Unproject(point);
        _camera.CenterOn(x, y);
        return true;
    }

    private string? SelectedPlanningDrone => Flow.State?.Phase switch
    {
        TacticalBattlePhase.Move => _orders.Selected,
        TacticalBattlePhase.Fire => _fireOrders.Selected,
        _ => null
    };

    private SKRect InteractiveBounds(SKPoint p)
    {
        if (_pilotColumn.HitCommand(p) is { } command && !HasSalvoPresentation && SelectedPlanningDrone == command.UnitId)
            return command.Visible;
        if (_phasePanel.HitButton(p) is { } action && (action != "new" || CanStartNewBattle))
            return _phasePanel.ButtonBounds(action);
        if (!HasSalvoPresentation && Flow.State is { Phase: TacticalBattlePhase.Move or TacticalBattlePhase.Fire } &&
            !_pilotColumn.ContainsPanel(p) && _pilotColumn.HitCard(p) is { } card)
            return card.Bounds;
        return SKRect.Empty;
    }

    private ScreenEvent OverlayClick(SKPoint p, MouseButton button)
    {
        if (button != MouseButton.Left) return ScreenEvent.None;
        if (_pilotColumn.HitCommand(p) is { } command)
        {
            if (!HasSalvoPresentation && _hoverFrame is { Pending: false } && SelectedPlanningDrone == command.UnitId)
            {
                if (_trial is not null) return ScreenEvent.None;
                if (!_pilotColumn.BeginSlider(command, p, _orders))
                    ApplyPilotAction(command.Action);
            }
            return ScreenEvent.None;
        }
        if (_pilotColumn.Hit(p) is { } id)
        {
            if (!HasSalvoPresentation && Flow.State is { Phase: TacticalBattlePhase.Move or TacticalBattlePhase.Fire } state)
            {
                CancelOrderGesture();
                EndTrial();
                if (state.Phase == TacticalBattlePhase.Move) _orders.Select(id);
                else _fireOrders.Select(id);
            }
            return ScreenEvent.None;
        }
        var action = _phasePanel.HitButton(p);
        switch (action)
        {
            case "approach":
                if (_trial is null && !_orderDrag && !HasSalvoPresentation && !TurnBusy && Flow.State is { } state)
                {
                    ObserveOrders(state);
                    CancelOrderGesture();
                    _approach.Start(state, _orders.Capture());
                }
                return ScreenEvent.None;
            case "primary":
                if (HasSalvoPresentation) { AdvanceSalvo(); return ScreenEvent.None; }
                return Flow.State?.Phase == TacticalBattlePhase.Over ? ExitAction() : ActionEvent;
            case "replay": ReplaySalvo(); break;
            case "new": return CanStartNewBattle ? ScreenEvent.NewTacticalBattle : ScreenEvent.None;
        }
        return ScreenEvent.None;
    }
    private bool ApplyPilotAction(string? action)
    {
        const string targetPrefix = "target:";
        if (action?.StartsWith(targetPrefix, StringComparison.Ordinal) == true)
        {
            _fireOrders.Choose(action[targetPrefix.Length..]);
            return true;
        }
        switch (action)
        {
            case "speed-": _orders.Adjust(-2, 0); break;
            case "speed+": _orders.Adjust(2, 0); break;
            case "turn-": _orders.Adjust(0, -5); break;
            case "turn+": _orders.Adjust(0, 5); break;
            case "straight": _orders.Straight(); break;
            case "return": _orders.ToggleReturn(); break;
            case "ai": _orders.Suggest(); break;
            case "decoy": if (_fireOrders.Selected is { } decoy) _fireOrders.ToggleDecoy(decoy); break;
            case "track": _fireOrders.ToggleTrack(); break;
            case "aim": _fireOrders.ToggleAim(); break;
            case "hold": _fireOrders.Choose(null); break;
            case "evade": if (_fireOrders.Selected is { } evader) _fireOrders.ToggleEvade(evader); break;
            default: return false;
        }
        return true;
    }

    private bool OverlayDrag(SKPoint p) => !HasSalvoPresentation && _pilotColumn.DragSlider(p, _orders);

    private void EndOverlayDrag() => _pilotColumn.EndSlider();
    private void UpdateHover(SKPoint p)
    {
        if (_hoverFrame is not { } f || OverlayHit(p)) { HoverUnitId = null; return; }
        bool tabletop = _skin.Metric("field.style", "tabletop", 0) == 1;
        HoverUnitId = f.Battle.Units.Where(u => u.State is not (TacticalUnitState.Destroyed or TacticalUnitState.Recovered))
            .Select(u => (Unit: u, Distance: SKPoint.Distance(p, TacticalBattleMapRenderer.HoverPoint(f, u))))
            .Where(pair => pair.Distance <= (float)PyMath.Max(6, (pair.Unit.Kind == TacticalUnitKind.Carrier
                ? tabletop ? 36 : 16 : tabletop ? 26 : 12) * f.View.UnitScale))
            .OrderBy(pair => pair.Distance).FirstOrDefault().Unit?.Id;
    }
}
