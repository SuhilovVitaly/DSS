using SkiaSharp;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal static partial class TacticalBattleMapRenderer
{
    internal static float MovementStrokeScale(TacticalBattleView view) => .5f + view.UnitScale;

    static partial void DrawMovement(SKCanvas c, TacticalBattleFrame f, List<SKRect> occupied)
    {
        if (f.Movement is not { } movement) return;
        if (!f.Pending && movement.SelectedOrder is { Path.IsDefaultOrEmpty: false } own && f.Battle.Units.Any(u => u.Side != f.Battle.PlayerSide && u.State == DeepSpaceSaga.Contracts.TacticalUnitState.Air))
        {
            var end = own.Path[^1];
            var aft = end with { Course = end.Course + 180 };
            using var outer = CreateFireSector(f.View, aft, 58 / f.View.PixelsPerUnit, 2 * f.Battle.Rules.RearArc);
            using var inner = CreateFireSector(f.View, aft, 45 / f.View.PixelsPerUnit, 2 * f.Battle.Rules.Hit.RearBonusArc);
            DrawFireSector(c, outer, Orange.WithAlpha(26), Orange.WithAlpha(175));
            DrawFireSector(c, inner, Yellow.WithAlpha(35), Yellow.WithAlpha(190));
        }
        if (!f.Pending && f.SecondTurn is { SelectedOrder: { } trial } second)
        {
            using var dash = SKPathEffect.CreateDash([4, 3], 0);
            using var previewPaint = new SKPaint { Style = SKPaintStyle.Stroke, Color = Cyan, IsAntialias = true, StrokeWidth = 1.6f, PathEffect = dash };
            using var area = new SKPath();
            area.AddPoly(second.Reachable.Select(f.View.Project).ToArray(), true);
            c.DrawPath(area, previewPaint);
            using var path = new SKPath();
            path.AddPoly(trial.Path.Select(f.View.Project).ToArray(), false);
            previewPaint.StrokeWidth = 3;
            c.DrawPath(path, previewPaint);
            var end = f.View.Project(trial.Path[^1]);
            Triangle(c, end, 7, trial.Path[^1].Course, Cyan);
            occupied.Add(Callout(c, Safe(f.View).MidX, 55, M("Forecast.Second", F(trial.Order.Speed), Deg(trial.Order.Turn)), Cyan, Cyan));
            if (Recording is { } layout) layout.Rects["second-turn"] = area.Bounds;
        }
        if (ManeuverEnvelope.Hovered(f) is { } enemy) DrawEnemyReach(c, f, enemy, occupied);
        if (TacticalBattleSkinRenderScope.Tabletop) { DrawTemplates(c, f, movement, occupied); return; }
        if (movement.SelectedOrder is { } selectedOrder && !selectedOrder.Path.IsDefaultOrEmpty &&
            selectedOrder.Unit.Build is { Range: > 0, ArcDegrees: > 0 } build)
        {
            using var sector = CreateFireSector(f.View, selectedOrder.Path[^1], build.Range, 2 * build.ArcDegrees);
            var forecast = new SKColor(47, 191, 143);
            DrawFireSector(c, sector, forecast.WithAlpha(35), forecast.WithAlpha(115));
        }
        if (f.AimingMovement) DrawReachableArea(c, f.View, movement);
        using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, StrokeCap = SKStrokeCap.Round };
        foreach (var row in movement.Orders)
        {
            bool selected = row.Unit.Id == movement.Selected;
            if (row.Path.IsDefaultOrEmpty) continue;
            using var path = new SKPath(); path.AddPoly(row.Path.Select(f.View.Project).ToArray(), false);
            paint.Color = selected ? new SKColor(190, 190, 190) : new SKColor(128, 128, 128, 60);
            paint.StrokeWidth = (selected ? 1.5f : .75f) * MovementStrokeScale(f.View);
            c.DrawPath(path, paint);
            var end = f.View.Project(row.Path[^1]); float radius = selected ? 5 : 4;
            var rect = new SKRect(end.X - radius, end.Y - radius, end.X + radius, end.Y + radius);
            var color = TacticalBattleSkinRenderScope.Color("field.move.handle", "fill", Cyan);
            Triangle(c, end, radius, row.Path[^1].Course, selected ? color : color.WithAlpha(95));
            if (Recording is { } layout) layout.Rects["endpoint:" + row.Unit.Id] = rect;
            var inflated = rect; inflated.Inflate(1, 1); occupied.Add(inflated);
            if (selected && AnomalyPresentation.Inside(f.Battle, DeepSpaceSaga.Motion.TacticalBattle.TacticalAnomalyKind.Dust, row.Path[^1]))
            {
                var box = Callout(c, end.X, end.Y - 16, M("MoveEndInDust"), Dust, Dust);
                occupied.Add(box);
                if (Recording is { } l) l.Rects["callout:endpoint"] = box;
            }
        }
    }

    private static void DrawEnemyReach(SKCanvas canvas, TacticalBattleFrame frame, ManeuverEnvelope enemy, List<SKRect> occupied)
    {
        var points = enemy.Outline().Select(p => frame.View.Project(p.Pose.X, p.Pose.Y)).ToArray();
        bool area = enemy.Low < enemy.High && enemy.Limit(enemy.Low) > 0;
        using var path = new SKPath();
        path.AddPoly(points, area);
        using var paint = new SKPaint { IsAntialias = true, Color = Orange.WithAlpha(42) };
        if (area) canvas.DrawPath(path, paint);
        paint.Style = SKPaintStyle.Stroke;
        paint.Color = Orange;
        paint.StrokeWidth = 1.6f;
        canvas.DrawPath(path, paint);

        var end = enemy.Straight.Pose;
        var marker = frame.View.Project(end.X, end.Y);
        Diamond(canvas, marker, 6, Panel, Orange, 2);
        occupied.Add(SKRect.Create(marker.X - 7, marker.Y - 7, 14, 14));
        var safe = Safe(frame.View);
        string legend = M("Forecast.Reference");
        float half = Measure(legend, 12) / 2 + 8;
        if (safe.Width > 2 * half && safe.Contains(marker))
            occupied.Add(Callout(canvas, Math.Clamp(marker.X, safe.Left + half, safe.Right - half),
                marker.Y < safe.Top + 34 ? marker.Y + 30 : marker.Y - 12, legend, Orange, Orange));
        if (Recording is { } layout) layout.Rects["enemy-reach"] = path.Bounds;
    }

    private static void DrawReachableArea(SKCanvas canvas, TacticalBattleView view, TacticalMovementFrame movement)
    {
        if (movement.SelectedOrder is null || movement.Reachable.Length < 3) return;
        var points = movement.Reachable.Select(view.Project).ToArray();
        double twiceArea = 0;
        for (int i = 1; i < points.Length - 1; i++)
        {
            var a = points[i] - points[0];
            var b = points[i + 1] - points[0];
            twiceArea += (double)a.X * b.Y - (double)a.Y * b.X;
        }
        if (!double.IsFinite(twiceArea) || Math.Abs(twiceArea) < .01) return;

        using var path = new SKPath();
        path.AddPoly(points, true);
        using var paint = new SKPaint { IsAntialias = true, Color = Cyan.WithAlpha(28) };
        canvas.DrawPath(path, paint);
        paint.Style = SKPaintStyle.Stroke;
        paint.StrokeWidth = 1;
        paint.Color = Cyan.WithAlpha(145);
        canvas.DrawPath(path, paint);
    }
}
