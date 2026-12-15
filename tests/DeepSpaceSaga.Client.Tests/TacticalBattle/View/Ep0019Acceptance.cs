using System.Text.Json;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using SkiaSharp;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;

namespace DeepSpaceSaga.Client.Tests.TacticalBattle.View;

public sealed partial class Ep0019ViewTests
{
    private static string Output(string name)
    {
        string dir = Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT")!, "ep0019", name);
        Directory.CreateDirectory(dir); return dir;
    }
    private static void Save(string name, SKBitmap bitmap, BattleLayout layout)
    {
        string dir = Output(name);
        using var image = SKImage.FromBitmap(bitmap); using var png = image.Encode(SKEncodedImageFormat.Png, 100); File.WriteAllBytes(Path.Combine(dir, "render.png"), png.ToArray());
        var v = layout.Camera;
        File.WriteAllText(Path.Combine(dir, "layout.json"), JsonSerializer.Serialize(new { Camera = new { scale = v.PixelsPerUnit, ox = v.PixelWidth / 2.0 - v.CenterX * v.PixelsPerUnit, oy = v.PixelHeight / 2.0 - v.CenterY * v.PixelsPerUnit }, Rects = layout.Rects.ToDictionary(p => p.Key, p => new { p.Value.Left, p.Value.Top, p.Value.Right, p.Value.Bottom }), layout.Texts }, new JsonSerializerOptions { WriteIndented = true }));
    }
    [Theory, MemberData(nameof(Scenes)), Trait("Category", "Ep0019View")]
    public async Task Scene_layout_matches_design_spec(string name)
    {

        await using var s = await Ep0019Scenes.Create(name); using var locale = Localization.UseLocaleForTests("Russian"); using var bitmap = s.Render(); var f = s.Screen.CaptureFrame(1920, 1080)!; var l = s.Screen.Layout;
        float db = name switch { "3-salvo-flight" => 262, "4-salvo-results" => 246, "5-outcome" => 238, _ => 32 };
        Save(name, bitmap, l);
        float approach = f.Movement is null ? 0 : 48;
        Rect(new(1040, 132, 1274, db + 246 + approach), l.Rects["phase"]); Rect(new(1040, db + 154, 1274, db + 246), l.Rects["action"]);
        Rect(new(1040, 6, 1274, 126), l.Rects["minimap"]);
        float top = 6;
        foreach (var u in f.Battle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side == f.Battle.PlayerSide))
        {
            float height = name switch
            {
                "1-move" or "1-move-no-hover" when u.Id == s.OwnedDroneId("Вера") => 345,
                "2-fire" or "2-fire-hover-own" when u.Id == s.OwnedDroneId("Юн") => 401,
                "3-salvo-flight" when u.Id == s.OwnedDroneId("Марта") => 108,
                "4-salvo-results" when u.Id == s.OwnedDroneId("Марта") => 122,
                _ => 82
            };
            Rect(new(6, top, 196, top + height), l.Rects["pilot:" + u.Id]);
            top += height + 5;
        }
        Assert.DoesNotContain("build", l.Rects.Keys);
        bool hover = name is not ("1-move-no-hover" or "4-salvo-results" or "5-outcome"); Assert.Equal(hover, l.Rects.ContainsKey("hover"));
        Assert.Equal(name == "4-salvo-results", l.Rects.ContainsKey("salvo-report"));
        if (hover) Rect(new(1040, db + 252 + approach, 1274, db + 356 + approach), l.Rects["hover"]);
        float logTop = Math.Max(f.Panel.Bottom, Math.Max(l.Rects.GetValueOrDefault("hover").Bottom,
            l.Rects.GetValueOrDefault("salvo-report").Bottom)) + 6;
        Rect(new(1040, logTop, 1274, 714), l.Rects["battle-log"]);
        if (f.Movement is { } movement)
            foreach (var row in movement.Orders)
            { var p = f.View.Project(row.Path[^1]); float r = row.Unit.Id == movement.Selected ? 5 : 4; Rect(new(p.X - r, p.Y - r, p.X + r, p.Y + r), l.Rects["endpoint:" + row.Unit.Id]); }
        if (name == "5-outcome")
        {
            // This fixture first draws in Fire and keeps that camera through the rest of the battle.
            await using var fire = await Ep0019Scenes.Create("2-fire");
            Assert.Equal(fire.Frame.View, f.View);
        }
        else
        {
            var points = f.Battle.Units.Where(u => name.StartsWith("1-", StringComparison.Ordinal) || u.Kind == TacticalUnitKind.Drone).Select(u => u.Pose).Concat(f.Battle.Paths.SelectMany(p => p.Points)).ToList();
            if (f.Movement is { } m) points.AddRange(m.Orders.Select(o => o.Path[^1]));
            double margin = name.StartsWith("1-", StringComparison.Ordinal) ? 50 : 70;
            double expectedScale = Math.Min((832 - 2 * margin) / Math.Max(1, points.Max(p => p.X) - points.Min(p => p.X)), (708 - 2 * margin) / Math.Max(1, points.Max(p => p.Y) - points.Min(p => p.Y)));
            Assert.InRange(Math.Abs(f.View.PixelsPerUnit - expectedScale), 0, .00001);
            var center = f.View.Project((points.Min(p => p.X) + points.Max(p => p.X)) / 2, (points.Min(p => p.Y) + points.Max(p => p.Y)) / 2);
            Assert.InRange(center.X, 617.99, 618.01); Assert.InRange(center.Y, 359.99, 360.01);
        }
        if (name.StartsWith("2-", StringComparison.Ordinal))
        {
            Rect(new(12, 303, 99, 320), l.Rects["card-command:hold"]);
            Rect(new(103, 303, 190, 320), l.Rects["card-command:evade"]);
            Rect(new(1048, 242, 1266, 270), l.Rects["button:primary"]);
            Assert.DoesNotContain(l.Rects.Keys, key => key is "button:hold" or "button:evade" or "button:decoy"
                || key.StartsWith("button:target:", StringComparison.Ordinal));
            var unit = f.Battle.Units.Single(u => u.Id == s.OwnedDroneId("Юн")); var position = f.View.Project(unit.Pose);
            using var text = BattleTypography.TextPaint(10, false);
            float width = Math.Max(25, text.MeasureText(unit.Build!.PilotName));
            // The selected unit is placed first; its first left candidate is clear in the supplied seed1 geometry.
            Rect(SKRect.Create(position.X - 9 - width, position.Y - 9.5f, width, 19), l.Rects["label:" + unit.Id]);
        }
        static void Rect(SKRect expected, SKRect actual)
        { Assert.InRange(Math.Abs(expected.Left - actual.Left), 0, .01); Assert.InRange(Math.Abs(expected.Top - actual.Top), 0, .01); Assert.InRange(Math.Abs(expected.Right - actual.Right), 0, .01); Assert.InRange(Math.Abs(expected.Bottom - actual.Bottom), 0, .01); }
    }
    private static string[] ExpectedTexts(string name) => name switch
    {
        "1-move" or "1-move-no-hover" => ["ХОД 1  •", "ДВИЖЕНИЕ", "Начальный бой · свои 4 · враг 6 · потери 0:0", "Скорость: 77,0", "50,0", "77,0", "Поворот: +5,5°", "−37,8°", "+37,8°", "4 предложения ИИ", "Движение не выполнено", "Выполнить движение [Enter]", "Движение: скорость 77,1 · поворот −24,3°", "Движение: скорость 81,2 · поворот +4,3°", "Движение: скорость 81,4 · поворот −6,8°", "ИИ"],
        "2-fire" or "2-fire-hover-own" => ["ХОД 4  •", "СТРЕЛЬБА", "72%", "75,4 у.е. · 0,9°", "Копьё I · урон 40–60", "Таг-6: броня 20/20, затем корпус 40/40", "Ловушка [D]", "Не стрелять", "Уклониться [E]", "3 стреляют · 1 без цели", "План готов к отправке", "Выполнить залп [Enter]", "нет целей", "Таг-1 56%", "Таг-6 72%", "Таг-6 71%", "Стрельба: целей 3 · урон 40–60 · иниц. 53"],
        "3-salvo-flight" => ["ХОД 4  •", "ЗАЛП", "Claire Morgan → Таг-1", "ВЫСТРЕЛ В ПОЛЁТЕ", "Очерёдность огня", "Снаряды в полёте", "Выстрел 1", "Пропустить полёт [Enter]", "огонь", "ждёт", "Залп: очередь 2/10 · цель —"],
        "4-salvo-results" => ["ХОД 4  •", "РЕЗУЛЬТАТЫ", "Claire Morgan → Таг-1", "РЕЗУЛЬТАТ ВЫСТРЕЛА", "ПРОМАХ", "Нанесённый урон: 0", "Повреждения Claire Morgan", "Броня: 80 → 80", "100%", "Корпус: 55/55 · без урона", "В строю", "Залп завершён", "5 выстрелов · 3 попадания", "ловушка цели", "56% → 34%", "→ Таг-1 · 34%", "урон 0", "↺ Повтор", "К движению [Enter]", "нет цели", "попадание", "промах"],
        _ => ["ХОД 24  •", "ИТОГ", "Начальный бой · свои 4 · враг 3 · потери 0:6", "Начальный бой", "ИТОГ БОЯ", "ПОБЕДА", "носитель Логово уничтожен", "Ходов", "24", "Выстрелов", "33", "Попаданий", "20", "Потери", "свои 0 · враг 6", "Бой окончен", "Skitalets  354/400", "Логово  0/400", "Результаты боя", "Итог: нанесено 123 · получено 0", "Итог: нанесено 299 · получено −98", "Итог: нанесено 191 · получено −57", "Итог: нанесено 171 · получено 0"]
    };
    [Theory, MemberData(nameof(Scenes)), Trait("Category", "Ep0019View")]
    public async Task Scene_texts_match_design_spec(string name)
    {
        await using var s = await Ep0019Scenes.Create(name); using var locale = Localization.UseLocaleForTests("Russian"); using var bitmap = s.Render();
        foreach (string text in ExpectedTexts(name)) Assert.Contains(text, s.Screen.Layout.Texts.Select(t => t.Text));
        if (name is not ("1-move-no-hover" or "4-salvo-results" or "5-outcome"))
            foreach (string text in name == "2-fire-hover-own" ? new[] { "ПОД КУРСОРОМ · ПИЛОТ", "Rachel Hayes", "Корпус 55/55", "Броня 80/80" } : new[] { "ПОД КУРСОРОМ · ПРОТИВНИК", "Таг-6", "Корпус 40/40", "Броня 20/20", "Обрез I · 40–50 · дальн. 110 · иниц. 41" }) Assert.Contains(s.Screen.Layout.Texts, t => t.Text == text);
        Assert.Contains(s.Screen.Layout.Texts, t => t.Text == "Журнал боя");
        if (name == "3-salvo-flight")
            foreach (string row in new[] { "Claire Morgan → Таг-1", "Evelyn Ward → ждёт", "Таг-2 → ждёт", "Audrey Bennett → ждёт", "Rachel Hayes → ждёт", "Таг-1 → ждёт", "Таг-5 → ждёт", "Таг-3 → ждёт", "Таг-4 → ждёт", "Таг-6 → ждёт" }) Assert.Contains(s.Screen.Layout.Texts, t => t.Text == row);
        Assert.DoesNotContain(s.Screen.Layout.Texts, t => t.Text.Contains("TacticalBattle.", StringComparison.Ordinal));
    }
    [Theory, MemberData(nameof(Scenes)), Trait("Category", "Ep0019View")]
    public async Task Scene_probes_pass(string name)
    {
        await using var s = await Ep0019Scenes.Create(name); using var locale = Localization.UseLocaleForTests("Russian"); using var b = s.Render(); var f = s.Screen.CaptureFrame(1920, 1080)!; var l = s.Screen.Layout;
        var probes = new List<object>(); var failures = new List<string>();
        void Probe(string key, SKRect r, double limit, params SKColor[] colors)
        { double fraction = RasterProbe.Fraction(b, r, colors); probes.Add(new { key, area = new { r.Left, r.Top, r.Right, r.Bottom }, fraction, limit, passed = fraction >= limit }); if (fraction < limit) failures.Add(key + "=" + fraction.ToString("F3")); }
        void GaugeProbe(string key, SKRect card, PilotStat stat, int index)
        {
            float x = card.Left + 129 + index * 22;
            float bottom = card.Top + 56;
            float fillTop = bottom - 40 * (float)Math.Clamp(stat.Fill, 0, 1);
            if (fillTop + 2 < bottom - 2)
                Probe(key + ":fill", new(x - 2, fillTop + 2, x + 2, bottom - 2), .8, stat.Tone);
            if (card.Top + 18 < fillTop - 2)
                Probe(key + ":track", new(x - 2, card.Top + 18, x + 2, fillTop - 2), .8, Track);
        }
        void ReferenceProbe(string key, SKRect area, double limit, SKBitmap expected)
        {
            int matches = 0, count = 0;
            for (int y = (int)Math.Ceiling(area.Top * 1.5); y < area.Bottom * 1.5; y++)
                for (int x = (int)Math.Ceiling(area.Left * 1.5); x < area.Right * 1.5; x++)
                {
                    var actual = b.GetPixel(x, y); var color = expected.GetPixel(x, y);
                    if (Math.Abs(actual.Red - color.Red) <= 40 && Math.Abs(actual.Green - color.Green) <= 40 && Math.Abs(actual.Blue - color.Blue) <= 40) matches++;
                    count++;
                }
            double fraction = matches / (double)count;
            probes.Add(new { key, area = new { area.Left, area.Top, area.Right, area.Bottom }, fraction, limit });
            if (fraction < limit) failures.Add(key + "=" + fraction.ToString("F3"));
        }
        using var fieldLayer = new AnomalyFieldLayer();
        var fieldImage = fieldLayer.Render(f.Battle.Anomalies, f.Battle.Rules.Anomalies, f.View, new(1920, 1080), 1.5f);
        using var mapReference = new SKBitmap(1920, 1080);
        using (var canvas = new SKCanvas(mapReference))
        {
            canvas.Clear(MapBg);
            if (fieldImage is not null) { using var paint = new SKPaint { BlendMode = SKBlendMode.Screen }; canvas.DrawImage(fieldImage, 0, 0, paint); }
        }
        Probe("panel", new(1046, 188, 1270, 192), .9, Panel);
        if (f.Movement is not null || f.FirePlan is not null)
            Probe("status", new(1051, 217, 1053, 231), .9, Box);
        else
            Probe("tag", new(1049.5f, 220, 1053, 234), .9, YellowDark);
        ReferenceProbe("map-field", new(700, 690, 760, 700), .95, mapReference);
        var action = l.Rects["action"]; Probe("primary", new(name is "4-salvo-results" or "5-outcome" ? 1150 : 1078, action.Top + 58.5f, 1236, action.Top + 61), .9, Yellow);
        var cards = PilotCardModel.Project(f);
        foreach (var card in cards)
        {
            var r = l.Rects["pilot:" + card.UnitId];
            for (int i = 0; i < card.Stats.Count; i++)
                GaugeProbe(card.Stats[i].Kind + ":" + card.UnitId, r, card.Stats[i], i);
            if (card.Selected)
            {
                // Independent literal PanelBox §2.2: account for half-physical-pixel row origins.
                using var reference = new SKBitmap(1920, 1080); using var canvas = new SKCanvas(reference); canvas.DrawBitmap(mapReference, 0, 0); canvas.Scale(1.5f);
                using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = Yellow.WithAlpha(50), StrokeWidth = 5 };
                canvas.DrawRoundRect(r, 5, 5, paint); paint.Style = SKPaintStyle.Fill; paint.Color = PanelSel; canvas.DrawRoundRect(r, 5, 5, paint);
                paint.Style = SKPaintStyle.Stroke; paint.Color = Yellow; paint.StrokeWidth = 1.8f; canvas.DrawRoundRect(r, 5, 5, paint);
                ReferenceProbe("selected:" + card.UnitId, new(r.Left + 20, r.Top - .4f, r.Right - 20, r.Top + .4f), .6, reference);
            }
        }
        foreach (var u in f.Battle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.State != TacticalUnitState.Destroyed))
        {
            var p = f.View.Project(u.Pose);
            if (name == "5-outcome" && !TacticalBattleMapRenderer.Safe(f.View).Contains(p)) continue;
            Probe("marker:" + u.Id, SKRect.Create(p.X - 1.5f, p.Y - 1.5f, 3, 3), .1,
                u.State == TacticalUnitState.Disabled ? new SKColor(146, 151, 154) : u.Side == f.Battle.PlayerSide ? Cyan : Orange);
        }
        if (f.HoverUnitId is { } id && f.Battle.Units.Any(u => u.Id == id && u.State != TacticalUnitState.Destroyed))
        {
            var u = f.Battle.Units.Single(u => u.Id == id); var p = f.View.Project(u.Pose); var color = u.Side == f.Battle.PlayerSide ? Cyan : Orange;
            foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 })
            {
                // Three physical pixels along each straight stroke end, as specified in §12.4.
                void End(string key, float xx, float yy, bool horizontal)
                {
                    int hits = 0; int px = (int)Math.Floor(xx * 1.5), py = (int)Math.Floor(yy * 1.5);
                    for (int d = 0; d < 3; d++) { var value = b.GetPixel(px + (horizontal ? d * x : 0), py + (horizontal ? 0 : d * y)); if (Math.Abs(value.Red - color.Red) <= 40 && Math.Abs(value.Green - color.Green) <= 40 && Math.Abs(value.Blue - color.Blue) <= 40) hits++; }
                    probes.Add(new { key, fraction = hits / 3.0, limit = .5 }); if (hits < 2) failures.Add(key + "=" + hits + "/3");
                }
                End($"hover-h:{x}:{y}", p.X + 9 * x, p.Y + 14 * y, true);
                End($"hover-v:{x}:{y}", p.X + 14 * x, p.Y + 9 * y, false);
            }
        }
        if (name.StartsWith("1-", StringComparison.Ordinal))
        { Probe("slider", new(22, 116, 26, 118), .9, Cyan); var row = f.Movement!.SelectedOrder!; var p = f.View.Project(row.Path[row.Path.Length / 2]); Probe("path", SKRect.Create(p.X - 1, p.Y - 1, 2, 2), .4, new SKColor(190, 190, 190)); }
        if (name.StartsWith("2-", StringComparison.Ordinal))
        {
            var row = f.FirePlan!.Selected!; var a = f.View.Project(row.Drone.Pose); var z = f.View.Project(f.Battle.Units.Single(u => u.Id == row.TargetId).Pose);
            var point = a + Scale(z - a, .65f);
            Probe("arrow", SKRect.Create(point.X - 1, point.Y - 1, 2, 2), .35, new SKColor(170, 54, 37));
            double angle = row.Drone.Pose.Course * Math.PI / 180, radius = row.Drone.Build!.Range * f.View.PixelsPerUnit * .6;
            using var sectorReference = new SKBitmap(1920, 1080);
            using (var canvas = new SKCanvas(sectorReference))
            {
                canvas.DrawBitmap(mapReference, 0, 0); canvas.DrawColor(ArcFill, SKBlendMode.SrcOver);
                if (fieldImage is not null) { using var paint = new SKPaint { BlendMode = SKBlendMode.Screen }; canvas.DrawImage(fieldImage, 0, 0, paint); }
            }
            ReferenceProbe("sector-field", SKRect.Create(a.X + (float)(radius * Math.Cos(angle)) - 1.5f, a.Y + (float)(radius * Math.Sin(angle)) - 1.5f, 3, 3), .5, sectorReference);
        }
        if (name == "3-salvo-flight") { var r = l.Rects["projectile"]; Probe("shell", SKRect.Create(r.MidX - 1, r.MidY - 1, 2, 2), .75, Shell); }
        if (name == "4-salvo-results")
        {
            foreach (var damage in f.Salvo!.Damage.Where(d => d.Armor > 0 && d.Unit.Side == f.Battle.PlayerSide))
            {
                var r = l.Rects["callout:" + damage.Unit.Id];
                Probe("damage-callout:" + damage.Unit.Id, SKRect.Create(r.Left + 3, r.Top + 3, 4, 2), .9, YellowDark);
            }
            if (f.Salvo.Damage.All(d => d.Armor == 0 || d.Unit.Side != f.Battle.PlayerSide))
                Assert.DoesNotContain(l.Rects.Keys, key => key.StartsWith("callout:", StringComparison.Ordinal));
        }
        if (name == "5-outcome") Probe("victory", new(1052, 254, 1060, 266), .15, Yellow);
        Save(name, b, l); File.WriteAllText(Path.Combine(Output(name), "probes.json"), JsonSerializer.Serialize(probes, new JsonSerializerOptions { WriteIndented = true }));
        Assert.True(failures.Count == 0, name + ": " + string.Join(", ", failures));
    }
}
