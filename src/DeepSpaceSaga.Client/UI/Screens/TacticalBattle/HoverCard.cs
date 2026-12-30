using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion.TacticalBattle;
using SkiaSharp;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal sealed record AnomalyHoverCard(string Heading, string Name, SKColor Tone, IReadOnlyList<string> Lines);

internal sealed class HoverCard
{
    private const int ReportVisibleRows = 5;
    private SKRect _reportBounds;
    private (string BattleId, int Turn)? _reportKey;
    private int _reportFirst, _reportCount;
    internal static AnomalyHoverCard? Anomaly(TacticalBattleFrame frame) => AnomalyPresentation.HoverKind(frame) is { } kind
        ? new(M("Anomaly.Hover"), M("Anomaly." + kind), kind == TacticalAnomalyKindCode.Heat ? Heat : Dust,
            M("Anomaly." + kind + "Lines").Split(" / ", StringSplitOptions.None)) : null;
    public SKRect Bounds { get; private set; }
    internal bool ScrollResults(SKPoint point, float delta)
    {
        if (_reportBounds.IsEmpty || !_reportBounds.Contains(point) || !float.IsFinite(delta)) return false;
        _reportFirst = (int)PyMath.Clamp(_reportFirst - Math.Sign(delta) * 3, 0, PyMath.Max(0, _reportCount - ReportVisibleRows));
        return true;
    }

    public void Draw(SKCanvas c, TacticalBattleFrame f, PilotPortraitCatalog portraits)
    {
        Bounds = SKRect.Empty;
        _reportBounds = SKRect.Empty;
        var unit = f.Battle.Units.FirstOrDefault(u => u.Id == f.HoverUnitId);
        if (f.Salvo is { InFlight: false } salvo &&
            unit is not { Kind: TacticalUnitKind.Drone, State: not TacticalUnitState.Destroyed })
        {
            DrawRoundReport(c, f, salvo);
            return;
        }
        if (unit is null)
        {
            if (Anomaly(f) is not { } anomaly) return;
            var box = new SKRect(f.Panel.Left, f.Panel.Bottom + 6, f.Panel.Right, f.Panel.Bottom + 110); Bounds = box;
            if (Recording is { } recorded) recorded.Rects["hover"] = box;
            PanelBox(c, box); CursorGlyph(c, box.Left + 9, box.Top + 8, .6f);
            T(c, anomaly.Heading, box.Left + 24, box.Top + 18, 10.5f, Muted, true);
            T(c, anomaly.Name, box.Left + 9, box.Top + 38, 14, anomaly.Tone, true);
            for (int i = 0; i < anomaly.Lines.Count; i++)
                T(c, anomaly.Lines[i], box.Left + 9, box.Top + 58 + 16 * i, FitSize(anomaly.Lines[i], 11, box.Width - 18), Text);
            return;
        }
        bool own = unit.Side == f.Battle.PlayerSide;
        bool disabled = TacticalBattleSkinRenderScope.Tabletop && unit.Kind == TacticalUnitKind.Drone &&
            unit.State == TacticalUnitState.Disabled;
        if (own && unit.Kind == TacticalUnitKind.Drone && f.Salvo is null && f.Battle.Phase == TacticalBattlePhase.Over) return;
        var r = new SKRect(f.Panel.Left, f.Panel.Bottom + 6, f.Panel.Right, f.Panel.Bottom + 110); Bounds = r;
        Recording!.Rects["hover"] = r; PanelBox(c, r); CursorGlyph(c, r.Left + 9, r.Top + 8, .6f);
        T(c, U(own ? "HoverOwn" : "HoverEnemy"), r.Left + 24, r.Top + 18, 10.5f, Muted, true);
        float x = r.Left + 9;
        if (own && unit.Kind == TacticalUnitKind.Drone)
        {
            PilotCardColumn.Portrait(c, portraits, unit.Build?.PilotId ?? "", PilotCardModel.Name(unit), SKRect.Create(r.Left + 9, r.Top + 25, 32, 32),
            unit.Build?.PilotPortraitAssetId); x = r.Left + 48;
        }
        if (disabled)
        {
            TacticalBattleMapRenderer.DrawDisabledCross(c, x, r.Top + 25, 14);
            x += 17;
        }
        T(c, PilotCardModel.Name(unit), x, r.Top + 38, 14, disabled ? Green : own ? Cyan : Orange, true,
            role: disabled ? "field.plate.disabled" : own ? "ui.build.name" : TacticalBattleSkinRenderScope.Steel ? "ui.enemy.name" : "ui.text");
        bool evading = TacticalBattleMapRenderer.IsEvading(f, unit.Id);
        bool decoy = TacticalBattleMapRenderer.HasDecoy(f, unit);
        bool marked = evading || decoy;
        string state = evading ? M("EvadeChip") : decoy ? M("DecoyChip") : PilotCardModel.State(unit); float w = Measure(state, 10.5f, marked) + 12;
        var chip = new SKRect(r.Right - 8 - w, r.Top + 25, r.Right - 8, r.Top + 41);
        Round(c, chip, evading ? PurpleDark : decoy ? GreenDark : Box, evading ? Purple : decoy ? Green : null);
        T(c, state, chip.MidX, chip.MidY + 4, 10.5f, evading ? Purple : decoy ? Green : Text, marked, align: SKTextAlign.Center);
        if (disabled) return;
        T(c, U("HullValue", unit.Hull, unit.MaxHull), x, r.Top + 56, 10.5f, Text);
        Bar(c, r.Left + 130, r.Top + 51, r.Width - 138, 5, unit.MaxHull > 0 ? unit.Hull / (double)unit.MaxHull : 0, Cyan, "ui.bar.hull");
        T(c, U("ArmorValue", unit.Armor, unit.MaxArmor), r.Left + 9, r.Top + 75, 10.5f, Text);
        Bar(c, r.Left + 130, r.Top + 70, r.Width - 138, 5, unit.MaxArmor > 0 ? unit.Armor / (double)unit.MaxArmor : 0, Purple, "ui.bar.armor");
        string details = unit.Build is { } b ? U(own ? "HoverOwnStats" : "HoverEnemyStats", b.WeaponName, b.DamageMin, b.DamageMax,
            own ? unit.Accuracy : Math.Round(b.Range), unit.Initiative?.ToString() ?? "—") : "—";
        T(c, details, r.MidX, r.Top + 96, FitSize(details, 10.5f, r.Width - 16), Muted, align: SKTextAlign.Center);
    }

    private void DrawRoundReport(SKCanvas canvas, TacticalBattleFrame frame, TacticalSalvoFrame salvo)
    {
        var key = (frame.Battle.BattleId, salvo.Turn);
        if (_reportKey != key) { _reportKey = key; _reportFirst = 0; }
        _reportCount = salvo.Flights.Length;
        _reportFirst = (int)PyMath.Min(_reportFirst, PyMath.Max(0, _reportCount - ReportVisibleRows));
        int rows = (int)PyMath.Min(ReportVisibleRows, _reportCount);
        float top = frame.Panel.Bottom + 6;
        Bounds = _reportBounds = new(frame.Panel.Left, top, frame.Panel.Right, top + 32 + (int)PyMath.Max(1, rows) * 17);
        if (Recording is { } layout) layout.Rects["salvo-report"] = Bounds;
        PanelBox(canvas, Bounds, role: "ui.panel.report");
        T(canvas, U("SalvoComplete"), Bounds.Left + 9, top + 19, 12, Text, true);
        if (_reportCount == 0)
        {
            T(canvas, M("EvadeNoFire"), Bounds.Left + 9, top + 37, 11, Muted);
            return;
        }

        string Name(string id) => frame.Battle.Units.FirstOrDefault(u => u.Id == id) is { } unit
            ? PilotCardModel.Name(unit) : id;
        bool indicators = TacticalBattleSkinRenderScope.Has("ui.report", "stroke");
        if (indicators)
            Stroke(canvas, new(Bounds.Left + 9, top + 24), new(Bounds.Right - 9, top + 24),
                TacticalBattleSkinRenderScope.Color("ui.report", "stroke", BoxEdge), 1);
        for (int i = 0; i < rows; i++)
        {
            var shot = salvo.Flights[_reportFirst + i].Shot;
            float y = top + 36 + i * 17;
            string pair = Name(shot.ShooterId) + " → " + Name(shot.TargetId);
            T(canvas, BuildCardModel.Ellipsize(pair, Bounds.Width - 93, 11, false), Bounds.Left + 9, y, 11, Text);
            string outcome = shot.Absorbed ? M("Absorbed") : U(shot.Hit ? "Hit" : "Miss");
            var tone = shot.Absorbed ? Heat : shot.Hit ? Yellow : Muted;
            if (indicators)
            {
                var point = new SKPoint(Bounds.Right - 9.5f, y - 3.5f);
                if (shot.Absorbed) Circle(canvas, point, 2, SKColors.Transparent, tone);
                else if (shot.Hit) Diamond(canvas, point, 2, tone);
                else Stroke(canvas, point + new SKPoint(-2, 0), point + new SKPoint(2, 0), tone, 1);
            }
            string role = shot.Absorbed ? "ui.text" : shot.Hit ? "ui.salvo.result.hit" : "ui.salvo.result.miss";
            T(canvas, outcome, Bounds.Right - 13, y, FitSize(outcome, 10, 69), tone, align: SKTextAlign.Right, role: role);
        }
        if (_reportCount > rows)
        {
            float height = rows * 17;
            float thumb = (float)(height * rows / (double)_reportCount);
            float offset = (float)((height - thumb) * _reportFirst / (double)(_reportCount - rows));
            float x = Bounds.Right - 5;
            Stroke(canvas, new(x, top + 24), new(x, top + 24 + height), Track, 2);
            Stroke(canvas, new(x, top + 24 + offset), new(x, top + 24 + offset + thumb), Muted, 2);
        }
    }
}
