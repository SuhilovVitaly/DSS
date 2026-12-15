using DeepSpaceSaga.Contracts;
using SkiaSharp;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal sealed partial class PhasePanel
{
    private TacticalBattleFrame _frame = null!;
    private float _offset, _topOffset, _db;
    private readonly Dictionary<string, SKRect> _buttons = [];
    internal SKRect Bounds { get; private set; }
    internal SKRect Action { get; private set; }
    internal string Phase => _frame is null ? "" : _frame.Salvo is { InFlight: true } ? "Salvo" : _frame.Salvo is not null ? "Results" : _frame.Battle.Phase == TacticalBattlePhase.Over ? "Outcome" : _frame.Battle.Phase == TacticalBattlePhase.Fire ? "Fire" : "Move";
    internal static float Bottom(TacticalBattlePhase phase, TacticalSalvoFrame? salvo) =>
        salvo is { InFlight: true } ? 382 : salvo is not null ? 366 :
        phase == TacticalBattlePhase.Over ? 358 : 152;

    private SKRect R(float x0, float y0, float x1, float y1) => new(x0 + _offset, y0 + _topOffset, x1 + _offset, y1 + _topOffset);
    internal SKRect ButtonBounds(string key) => _buttons.GetValueOrDefault(key);
    internal string? HitButton(SKPoint point) => _frame is null || (_frame.Pending && !_frame.Approaching) ? null : _buttons.FirstOrDefault(b => b.Value.Contains(point)).Key;
    internal void Draw(SKCanvas c, TacticalBattleFrame f, BattleLayout layout)
    {
        _frame = f; _offset = f.Panel.Right - 1274; _topOffset = f.Panel.Top - 6; _buttons.Clear();
        _db = Bottom(f.Battle.Phase, f.Salvo) - 120;
        float bottom = _db + 120 + (Phase == "Move" ? 48 : 0);
        Bounds = R(1040, 6, 1274, bottom); Action = R(1040, _db + 28, 1274, _db + 120);
        layout.Rects["phase"] = Bounds; layout.Rects["action"] = Action; layout.Rects["details"] = R(1048, 68, 1266, _db + 24);
        c.Save(); c.Translate(_offset, _topOffset);
        try
        {
            PanelBox(c, new(1040, 6, 1274, bottom));
            int turn = f.Salvo is { Turn: > 0 } s ? s.Turn : f.Salvo?.Flights.FirstOrDefault()?.Shot.Turn ?? f.Battle.Turn;
            string heading = U("Turn", turn), phase = U(Phase);
            T(c, heading, 1050, 28, 14, Text, true);
            float px = 1050 + Measure(heading, 14, true) + 8;
            Tag(c, new(px, 12, px + Measure(phase, 12.5f, true) + 16, 33), phase, 12.5f, true);
            int Count(bool own) => f.Battle.Units.Count(u => u.Kind == TacticalUnitKind.Drone && (u.Side == f.Battle.PlayerSide) == own && u.State is not (TacticalUnitState.Destroyed or TacticalUnitState.Recovered));
            int Loss(bool own) => f.Battle.Losses.Where(l => (l.Side == f.Battle.PlayerSide) == own).Sum(l => l.Count);
            string summary = U("Summary", f.Battle.ScenarioName, Count(true), Count(false), Loss(true), Loss(false));
            T(c, summary, 1050, 50, FitSize(summary, 10.5f, 214), Muted);
            Line(c, 1048, 1266, 59);
            if (_db != 32) Line(c, 1048, 1266, _db + 27);
            switch (Phase)
            {
                case "Move":
                    StandardAction(c, f.Movement?.LastLanding(f.Battle) == true ? M("Command.LastDrone") : f.Movement is { } move ? U("AiSuggestions", move.Orders.Count(o => o.Order == o.Suggestion)) : "",
                        f.ApproachNotice is { } notice ? M("Approach." + notice) : U("MoveStatus"), U("MoveAction"));
                    bool blocked = !f.Approaching && (f.ApproachBlock is not null || f.Pending);
                    string risk = M("Approach." + (f.ApproachBlock ?? "CarrierRisk"));
                    T(c, risk, 1050, 163, FitSize(risk, 10, 214), Orange);
                    var approach = new SKRect(1048, 168, 1266, 194);
                    Button(c, approach, M(f.Approaching ? "Approach.Stop" : "Approach.Start"), pending: blocked);
                    if (!blocked) layout.Rects["button:approach"] = _buttons["approach"] = R(1048, 168, 1266, 194);
                    if (f.Approaching) _buttons.Remove("primary");
                    break;
                case "Fire":
                    StandardAction(c, f.FirePlan is { } fire ? FireSummary(fire) : "", U("FireStatus"), U("FireAction"));
                    break;
                case "Salvo": case "Results": DrawSalvo(c); break;
                case "Outcome": DrawOutcome(c); break;
            }
        }
        finally { c.Restore(); }
    }
    private void Head(SKCanvas c, string title, string tag)
    { T(c, title, 1050, 84, FitSize(title, 15, 214, true), Text, true); Tag(c, new(1048, 92, 1266, 110), U(tag)); }
    private void ButtonAt(SKCanvas c, string id, SKRect rect, string text, bool big = false)
    { _buttons[id] = R(rect.Left, rect.Top, rect.Right, rect.Bottom); if (Recording is { } layout) layout.Rects["button:" + id] = _buttons[id]; Button(c, rect, text, big, _frame.Pending || _frame.Approaching); }
    private void StandardAction(SKCanvas c, string title, string status, string primary)
    {
        float y = _db + 28;
        T(c, title, 1050, y + 20, FitSize(title, 14, 214, true), Text, true);
        BoxText(c, new(1048, y + 28, 1266, y + 48), _frame.Status.Length > 0 ? _frame.Status : status);
        ButtonAt(c, "primary", new(1048, y + 56, 1266, _db + 112), primary, true);
    }
    partial void DrawSalvo(SKCanvas c);
    partial void DrawOutcome(SKCanvas c);
}
