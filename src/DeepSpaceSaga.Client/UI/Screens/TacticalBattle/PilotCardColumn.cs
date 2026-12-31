using DeepSpaceSaga.Motion.TacticalBattle;
using DeepSpaceSaga.Contracts;
using SkiaSharp;
using Skin = DeepSpaceSaga.Client.UI.Screens.TacticalBattle.TacticalBattleSkinRenderScope;
using static DeepSpaceSaga.Client.UI.Screens.TacticalBattle.BattleDesign;

namespace DeepSpaceSaga.Client.UI.Screens.TacticalBattle;

internal readonly record struct PilotCardCommand(string UnitId, string Action, SKRect Bounds, SKRect Visible);

internal sealed class PilotCardColumn
{
    private IReadOnlyList<PilotCard> _cards = [];
    private readonly List<PilotCardCommand> _commands = [];
    private PilotCardCommand? _slider;
    private readonly PilotCardFireBlock _fireBlock = new();
    private TacticalBattleFrame? _frame;
    private readonly Dictionary<string, TacticalShotFlight> _results = new(StringComparer.Ordinal);
    private float _scroll;
    private string? _selectedId;
    private float _selectedHeight;
    public PilotColumnLayout Layout { get; private set; } = new([], 0);
    public SKRect Bounds => Layout.Bounds;
    public SKRect Rect(int index) => Layout.Visible(index);
    public IEnumerable<SKRect> VisiblePanels => Enumerable.Range(0, _cards.Count)
        .Select(Layout.VisiblePanelAt).Where(rect => !rect.IsEmpty);
    public bool ContainsPanel(SKPoint point) => VisiblePanels.Any(rect => rect.Contains(point));

    public string? Hit(SKPoint point) => HitCard(point)?.UnitId;

    public (string UnitId, SKRect Bounds)? HitCard(SKPoint point)
    {
        for (int i = 0; i < _cards.Count; i++)
        {
            var bounds = Rect(i);
            if (!bounds.IsEmpty && bounds.Contains(point))
                return (_cards[i].UnitId, bounds);
        }
        return null;
    }

    public void RegisterCommand(string unitId, string action, SKRect bounds)
    {
        if (unitId != _selectedId) return;
        var visible = SKRect.Intersect(bounds, Layout.Slim ? Layout.VisiblePanel : PilotColumnLayout.Viewport);
        if (visible.IsEmpty) return;
        _commands.Add(new(unitId, action, bounds, visible));
        if (Recording is { } layout) layout.Rects["card-command:" + action] = visible;
    }

    public PilotCardCommand? HitCommand(SKPoint point)
    {
        foreach (var command in _commands)
            if (command.Visible.Contains(point))
                return command;
        return null;
    }

    public SKRect CommandBounds(string action) =>
        _commands.Find(command => command.Action == action).Visible;

    public bool BeginSlider(PilotCardCommand command, SKPoint point, TacticalBattleOrders orders)
    {
        if (command.Action is not ("slider:speed" or "slider:turn")) return false;
        _slider = command;
        return DragSlider(point, orders);
    }

    public bool DragSlider(SKPoint point, TacticalBattleOrders orders)
    {
        if (_slider is not { } command) return false;
        if (orders.Selected != command.UnitId)
        {
            EndSlider();
            return false;
        }
        float inset = Layout.Slim ? 3 : 7;
        ApplySlider(orders, command.Action == "slider:speed", point.X, command.Bounds.Left + inset, command.Bounds.Right - inset);
        return true;
    }

    public void EndSlider() => _slider = null;
    internal bool SliderActive => _slider is not null;

    internal static void ApplySlider(TacticalBattleOrders orders, bool speed, float x, float start, float end)
    {
        if (orders.Capture().SelectedOrder is not { } row) return;
        double fraction = PyMath.Clamp((x - (double)start) / (double)(end - start), 0, 1);
        if (speed) orders.SetSpeed(row.MinimumSpeed + fraction * (row.MaximumSpeed - row.MinimumSpeed));
        else orders.SetTurn((2 * fraction - 1) * row.MaximumTurn);
    }

    public bool ScrollTargets(string? selectedId, SKPoint point, float delta) =>
        selectedId is not null && selectedId == _selectedId && _fireBlock.Scroll(point, delta);

    public bool Scroll(SKPoint point, float delta)
    {
        if (!float.IsFinite(delta) || delta == 0 || Layout.MaxScroll == 0 || !ContainsColumn(point))
            return false;
        _scroll = (float)PyMath.Clamp(_scroll - 40 * Math.Sign(delta), 0, Layout.MaxScroll);
        return true;
    }

    // The slim column only owns its visible cards and panels; the map shows between and beside them.
    private bool ContainsColumn(SKPoint point) => ContainsPanel(point) || (Layout.Slim
        ? Hit(point) is not null
        : PilotColumnLayout.Viewport.Contains(point));

    internal SKRect ScrollTrack => SKRect.Create(Layout.Slim ? 158 : 198, PilotColumnLayout.Viewport.Top, 2,
        PilotColumnLayout.Viewport.Height);

    public void Arrange(TacticalBattleFrame frame, IReadOnlyList<PilotCard> cards)
    {
        _frame = frame;
        _results.Clear();
        if (Skin.Tabletop && Skin.SlimPilots && frame.Salvo is { } salvo)
            foreach (var flight in salvo.Flights)
                if (flight.Arrived || salvo.PlaybackSkipped)
                    _results[flight.Shot.ShooterId] = flight;
        _fireBlock.Observe(frame.FirePlan?.Selected);
        Arrange(cards, card => ExpandedHeight(frame, card));
    }

    private static float ExpandedHeight(TacticalBattleFrame frame, PilotCard card)
    {
        if (Skin.SlimPilots)
            return frame.FirePlan?.Selected is { } selectedFire
                ? PilotCardFireBlock.FireHeight(frame.Battle, selectedFire, frame.FirePlan.SalvoForecast)
                : frame.Salvo is not null ? PilotCardSalvoBlock.SalvoHeight(frame) : PilotCardMoveBlock.MoveHeight + MovementContacts.Height(frame);
        if (frame.Movement?.Selected == card.UnitId) return 10 + PilotCardMoveBlock.Height + MovementContacts.Height(frame);
        if (frame.FirePlan?.Selected is { } fire && fire.Drone.Id == card.UnitId)
            return 10 + PilotCardFireBlock.Height(fire, frame.Battle);
        if (frame.Salvo is { } salvo) return 10 + PilotCardSalvoBlock.Height(salvo);
        return 0;
    }

    public void Arrange(IReadOnlyList<PilotCard> cards, Func<PilotCard, float>? expandedHeight = null)
    {
        _commands.Clear();
        bool slim = Skin.SlimPilots;
        int selected = -1;
        float panelHeight = 0;
        var heights = new float[cards.Count];
        var panels = new float[cards.Count];
        for (int i = 0; i < cards.Count; i++)
        {
            var card = cards[i];
            heights[i] = slim ? 40 : PilotColumnLayout.BaseHeight;
            if (slim && _results.TryGetValue(card.UnitId, out var flight))
                panels[i] = PilotCardSalvoBlock.ResultHeight(flight);
            if (!card.Selected) continue;
            selected = i;
            if (slim)
            {
                if (panels[i] == 0 && !(Skin.Tabletop && _frame?.Salvo is { InFlight: false }))
                    panels[i] = expandedHeight?.Invoke(card) ?? 91;
                panelHeight = panels[i];
            }
            else heights[i] += expandedHeight?.Invoke(card) ?? 0;
        }

        string? selectedId = selected < 0 ? null : cards[selected].UnitId;
        float selectedHeight = selected < 0 ? 0 : heights[selected] + panelHeight;
        int reveal = selectedId != _selectedId || selectedHeight != _selectedHeight ? selected : -1;
        Layout = new(heights, _scroll, reveal, slim, selected, panelHeights: panels);
        _scroll = Layout.Scroll;
        _selectedId = selectedId;
        _selectedHeight = selectedHeight;
        _cards = cards;
    }

    public void Draw(SKCanvas c, IReadOnlyList<PilotCard> cards, PilotPortraitCatalog portraits)
    {
        _frame = null;
        _results.Clear();
        Arrange(cards);
        Draw(c, portraits);
    }

    public void Draw(SKCanvas c, PilotPortraitCatalog portraits)
    {
        c.Save();
        try
        {
            var clip = PilotColumnLayout.Viewport;
            if (Layout.Slim) { clip.Inflate(3, 3); clip.Right = 205; }
            c.ClipRect(clip);
            DrawCards(c, portraits);
            if (Layout.Slim)
                for (int i = 0; i < _cards.Count; i++)
                    DrawCommandPanel(c, i);
        }
        finally { c.Restore(); }

        if (Layout.MaxScroll == 0) return;
        var track = ScrollTrack;
        float thumbHeight = (float)PyMath.Max(24, track.Height * track.Height / (double)Layout.ContentHeight);
        float thumbTop = track.Top + (float)((track.Height - thumbHeight) * Layout.Scroll / (double)Layout.MaxScroll);
        const string scrollRole = "ui.pilot-card.scroll";
        var role = new Skin.Role(scrollRole, ScopeRoot: scrollRole);
        using var paint = new SKPaint { IsAntialias = true, Color = Skin.Color(role, "fill", Track) };
        c.Save();
        try
        {
            // In the slim column the track runs beside the cards and passes under the command panels.
            foreach (var panel in VisiblePanels) c.ClipRect(panel, SKClipOperation.Difference);
            c.DrawRoundRect(track, 1, 1, paint);
            paint.Color = Skin.Color(role, "stroke", Muted);
            c.DrawRoundRect(SKRect.Create(track.Left, thumbTop, track.Width, thumbHeight), 1, 1, paint);
        }
        finally { c.Restore(); }
    }

    private void DrawCards(SKCanvas c, PilotPortraitCatalog portraits)
    {
        bool segmented = Skin.Has("ui.bar.segments", "image");
        for (int i = 0; i < _cards.Count; i++)
        {
            var visible = Rect(i);
            if (visible.IsEmpty) continue;
            var card = _cards[i];
            var r = Layout.Cards[i];
            if (Recording is { } layout) layout.Rects["pilot:" + card.UnitId] = visible;
            if (Layout.Slim) { DrawSlimCard(c, card, r, portraits); continue; }
            PanelBox(c, r, card.Selected, 5, card.Selected ? "ui.pilot-card.selected" : "ui.pilot-card");
            Portrait(c, portraits, card.PilotId, card.Name, SKRect.Create(r.Left + 6, r.Top + 6, 34, 34), card.PortraitAssetId);
            DrawChip(c, card, r);
            T(c, BuildCardModel.Ellipsize(card.Name, 108, 11.5f), r.Left + 6, r.Top + 51, 11.5f, Text, true);
            DrawWeapon(c, card, r.Left + 6, r.Top + 62, 8.5f, 108, Muted);
            for (int j = 0; j < card.Stats.Count; j++)
                DrawGauge(c, card.Stats[j], r.Left + 129 + 22 * j, r.Top, segmented);
            DrawPhase(c, card, r);
            if (card.Selected && r.Height > PilotColumnLayout.BaseHeight)
                DrawExpanded(c, card, r);
        }
    }

    internal static void SmallText(SKCanvas c, string text, float x, float y, float size, SKColor color,
        bool bold = false, bool italic = false, SKTextAlign align = SKTextAlign.Left)
    {
        using var paint = BattleTypography.TextPaint(size, bold);
        paint.Color = color; paint.TextAlign = align; paint.TextSkewX = italic ? -.18f : 0;
        c.DrawText(text, x, y, paint); Recording?.Texts.Add(new(text, color));
    }

    private void DrawSlimCard(SKCanvas c, PilotCard card, SKRect r, PilotPortraitCatalog portraits)
    {
        var unit = _frame?.Battle.Units.FirstOrDefault(u => u.Id == card.UnitId);
        bool destroyed = unit?.State == TacticalUnitState.Destroyed;
        bool disabled = unit?.State == TacticalUnitState.Disabled;
        var gold = SKColor.Parse("#FFD24A");
        PanelBox(c, r, role: "ui.pilot-card");
        var portrait = SKRect.Create(r.Left + 4, r.Top + 4, 32, 32);
        if (destroyed)
        {
            using var filter = SKColorFilter.CreateColorMatrix([
                .2126f, .7152f, .0722f, 0, 0, .2126f, .7152f, .0722f, 0, 0,
                .2126f, .7152f, .0722f, 0, 0, 0, 0, 0, 1, 0]);
            using var layer = new SKPaint { ColorFilter = filter };
            c.SaveLayer(layer); Portrait(c, portraits, card.PilotId, card.Name, portrait, card.PortraitAssetId); c.Restore();
        }
        else Portrait(c, portraits, card.PilotId, card.Name, portrait, card.PortraitAssetId);
        var light = Skin.Color("ui.panel.bevel", "fill", SKColor.Parse("#4C5764"));
        var dark = Skin.Color("ui.panel.bevel", "stroke", SKColor.Parse("#0A0E12"));
        Stroke(c, new(portrait.Left, portrait.Bottom), new(portrait.Left, portrait.Top), dark, 1.6f);
        Stroke(c, new(portrait.Left, portrait.Top), new(portrait.Right, portrait.Top), dark, 1.6f);
        Stroke(c, new(portrait.Right, portrait.Top), new(portrait.Right, portrait.Bottom), light, 1.6f);
        Stroke(c, new(portrait.Right, portrait.Bottom), new(portrait.Left, portrait.Bottom), light, 1.6f);
        using var edge = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = SKColor.Parse("#05070A"), StrokeWidth = .7f };
        c.DrawRect(portrait, edge);
        var ink = Skin.Color("ui.text", "text", Text);
        const float nameSize = 9.8f;
        float nameX = r.Left + 41;
        if (disabled)
        {
            TacticalBattleMapRenderer.DrawDisabledCross(c, nameX, r.Top + 5, nameSize);
            nameX += nameSize + 3;
        }
        var name = BuildCardModel.Ellipsize(card.Name, r.Left + 109 - nameX, nameSize, true);
        SmallText(c, name, nameX, r.Top + 14, nameSize, disabled ? Green : ink, true);
        if (!disabled)
        {
            DrawHealth("hull", r.Top + 17, Cyan);
            DrawHealth("armor", r.Top + 26, Purple);
        }
        DrawWeapon(c, card, r.Left + 41, r.Top + 38, 5.6f, 106, SKColor.Parse("#9AAABB"), italic: true);
        if (unit is not null)
        {
            int factor = (int)PyMath.Max(1, TacticalShipSprites.Factor(TacticalShipSprites.CanvasScale(c)) / 2d);
            TacticalShipSprites.Draw(c, unit, new(r.Right - 14, r.Top + 10), true, 0,
                factor: factor, shadow: false, unitScale: .85f);
        }
        if (destroyed)
        {
            using var dim = new SKPaint { Color = new SKColor(0, 0, 0, 77) }; c.DrawRect(r, dim);
        }
        if (card.Selected)
        {
            var selection = r; selection.Inflate(2.2f, 2.2f);
            edge.Color = gold; edge.StrokeWidth = 2; c.DrawRect(selection, edge);
        }
        void DrawHealth(string kind, float y, SKColor color)
        {
            const float width = 55, height = 5;
            var box = SKRect.Create(r.Left + 50, y, width, height);
            string role = "ui.bar." + kind;
            var stat = card.Stats.FirstOrDefault(s => s.Kind == kind);
            double fraction = PyMath.Clamp(stat?.Fill ?? 0, 0, 1);
            var icon = new SKPoint(r.Left + 45, box.MidY);
            PilotCardIcons.StatIcon(c, kind, icon, destroyed ? Muted : gold, .5f);
            Bar(c, box.Left, box.Top, width, height, fraction, color, role);
            string value = stat?.Value ?? "—";
            SmallText(c, value, box.Right + 4, box.MidY + 2.2f, FitSize(value, 7.2f, 36), ink);
            if (Recording is { } layout)
            {
                layout.Rects[$"pilot-{kind}:{card.UnitId}"] = box;
                layout.Rects[$"pilot-{kind}-fill:{card.UnitId}"] = SKRect.Create(box.Left, box.Top, (float)fraction * width, height);
            }
        }
    }

    private void DrawExpanded(SKCanvas c, PilotCard card, SKRect r)
    {
        float x0 = r.Left + 6, x1 = r.Right - 6;
        const string divider = "ui.pilot-card.divider";
        using (var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke })
        using (Skin.Stroke(paint, new(divider, ScopeRoot: divider), BoxEdge, 1, 1, [2, 2]))
            c.DrawLine(x0, r.Top + 83, x1, r.Top + 83, paint);
        float top = r.Top + 88;
        if (_frame?.Movement?.SelectedOrder is { } move)
        {
            PilotCardMoveBlock.Draw(c, this, card.UnitId, move, x0, x1, top);
            MovementContacts.Draw(c, this, _frame, move, x0, x1, top + PilotCardMoveBlock.Height);
        }
        else if (_frame?.FirePlan?.Selected is { } fire)
            _fireBlock.Draw(c, this, _frame.Battle, fire, x0, x1, top, _frame.FirePlan.SalvoForecast);
        else if (_frame?.Salvo is not null)
            PilotCardSalvoBlock.Draw(c, _frame, card.UnitId, x0, x1, top);
    }

    private static void DrawWeapon(SKCanvas canvas, PilotCard card, float x, float y, float size, float width,
        SKColor color, bool italic = false)
    {
        string count = card.AvailableTargets is { } available ? " · " + U("AvailableTargets", available) : "";
        string weapon = BuildCardModel.Ellipsize(card.Weapon, width - Measure(count, size), size, false);
        SmallText(canvas, weapon + count, x, y, size, color, italic: italic);
    }

    private void DrawCommandPanel(SKCanvas c, int index)
    {
        var visible = Layout.VisiblePanelAt(index);
        if (visible.IsEmpty) return;
        var card = _cards[index];
        var panel = Layout.PanelAt(index);
        PanelBox(c, panel, role: "ui.pilot-card");
        Polygon(c, [new(panel.Left + 8, panel.Top - 2), new(panel.Left + 14, panel.Top + 2.5f), new(panel.Left + 20, panel.Top - 2)],
            SKColor.Parse("#FFD24A"), SKColor.Parse("#1B150E"), .5f);
        if (Recording is { } layout) layout.Rects["pilot-panel:" + card.UnitId] = visible;
        c.Save();
        try
        {
            c.ClipRect(visible);
            float left = panel.Left + 6, right = panel.Right - 6, top = panel.Top + 5;
            if (_frame?.Movement?.SelectedOrder is { } move)
            {
                PilotCardMoveBlock.Draw(c, this, card.UnitId, move, left, right, top);
                MovementContacts.Draw(c, this, _frame, move, left, right, top + PilotCardMoveBlock.MoveHeight);
            }
            else if (_frame?.FirePlan?.Selected is { } fire)
                _fireBlock.Draw(c, this, _frame.Battle, fire, left, right, top, _frame.FirePlan.SalvoForecast);
            else if (_frame?.Salvo is not null)
                PilotCardSalvoBlock.Draw(c, _frame, card.UnitId, left, right, top, _results.GetValueOrDefault(card.UnitId));
        }
        finally { c.Restore(); }
    }

    internal static void CommandButton(SKCanvas c, SKRect bounds, string label, bool active = false, float size = 9.5f)
    {
        string role = Skin.Steel && active ? "ui.button.primary" : "ui.button";
        Round(c, bounds, active ? YellowDark : ButtonFill, active ? Yellow : BoxEdge, .8f, 2.5f, role);
        T(c, BuildCardModel.Ellipsize(label, bounds.Width - 4, size, active), bounds.MidX,
            bounds.MidY + size * .36f, size, active ? Yellow : Text, active, SKTextAlign.Center, role);
    }

    internal static void FittedText(SKCanvas canvas, string text, float x, float y, float size,
        float width, SKColor tone, bool bold = false, SKTextAlign align = SKTextAlign.Left, string role = "ui.text")
    {
        while (size > 6.5f && Measure(text, size, bold) > width) size -= .25f;
        string fitted = BuildCardModel.Ellipsize(text, width, size, bold);
        T(canvas, fitted, x, y, size, tone, bold, align, role);
        if (fitted != text) Recording?.Texts.Add(new(text, Skin.Color(role, "text", tone)));
    }

    private static void DrawChip(SKCanvas c, PilotCard card, SKRect r)
    {
        if (card.Chip.Length == 0) return;
        float maxWidth = card.Decoy ? 51 : 68;
        float fontSize = 9;
        while (fontSize > 7 && Measure(card.Chip, fontSize, card.ChipAccent) > maxWidth - 9)
            fontSize -= .25f;
        string text = BuildCardModel.Ellipsize(card.Chip, maxWidth - 9, fontSize, card.ChipAccent);
        float width = Measure(text, fontSize, card.ChipAccent) + 9;
        var chip = SKRect.Create(r.Left + 46, r.Top + 6, width, 13);
        Round(c, chip, card.Evading ? PurpleDark : card.ChipAccent ? YellowDark : Box,
            card.Evading ? Purple.WithAlpha(200) : card.ChipAccent ? Yellow.WithAlpha(170) : BoxEdge,
            .8f, role: "ui.pilot-card.chip");
        var tone = card.Evading ? Purple : card.ChipAccent ? Yellow : Text;
        T(c, text, chip.MidX, chip.MidY + 3.2f, fontSize, tone, card.ChipAccent, SKTextAlign.Center);
        if (text != card.Chip) Recording?.Texts.Add(new(card.Chip, tone));
        if (!card.Decoy) return;

        var icon = SKRect.Create(chip.Right + 4, chip.Top, 13, 13);
        Round(c, icon, GreenDark, Green.WithAlpha(200), .8f);
        Diamond(c, new(icon.MidX, icon.MidY), 4, SKColors.Transparent, Green, 1);
        Circle(c, new(icon.MidX, icon.MidY), 1.2f, Green);
        var visible = SKRect.Intersect(icon, PilotColumnLayout.Viewport);
        if (!visible.IsEmpty && Recording is { } recorded)
            recorded.Rects["pilot-decoy:" + card.UnitId] = visible;
    }

    private static void DrawGauge(SKCanvas c, PilotStat stat, float x, float top, bool segmented)
    {
        int separator = stat.Value.IndexOf('/');
        string value = separator < 0 ? stat.Value : stat.Value[..separator];
        T(c, value, x, top + 12, 8.5f, stat.ValueTone ?? Text, true, SKTextAlign.Center);
        var track = SKRect.Create(x - 4, top + 16, 8, 40);
        const string trackRole = "ui.pilot-card.gauge.track";
        using var paint = new SKPaint
        {
            IsAntialias = true,
            Color = Skin.Color(new Skin.Role(trackRole, ScopeRoot: trackRole), "fill", Track)
        };
        c.DrawRoundRect(track, 2, 2, paint);
        const string barRoot = "ui.pilot-card.bar";
        var color = Skin.Color(new Skin.Role(barRoot + "." + stat.Kind, ScopeRoot: barRoot), "fill", stat.Tone);
        float height = 40 * (float)PyMath.Clamp(stat.Fill, 0, 1);
        if (height > 0)
        {
            var fill = SKRect.Create(track.Left, track.Bottom - height, track.Width, height);
            paint.Color = color;
            c.DrawRoundRect(fill, 2, 2, paint);
            if (segmented)
            {
                using var clip = new SKRoundRect(fill, 2, 2);
                c.Save();
                c.ClipRoundRect(clip, antialias: true);
                Skin.Image(c, "ui.bar.segments", track);
                c.Restore();
            }
        }
        const string iconRoot = "ui.pilot-card.icon";
        var icon = Skin.Color(new Skin.Role(iconRoot + "." + stat.Kind, ScopeRoot: iconRoot), "stroke", color);
        PilotCardIcons.StatIcon(c, stat.Kind, new(x, top + 65), icon);
    }

    private static void DrawPhase(SKCanvas c, PilotCard card, SKRect r)
    {
        float size = 8.5f;
        const float width = 178;
        float Width() => card.Segments.Sum(segment => Measure(segment.Text, size, segment.Bold));
        while (size > 6.5f && Width() > width) size -= .25f;
        float x = r.Left + 6;
        float right = x + width;
        foreach (var segment in card.Segments)
        {
            string text = BuildCardModel.Ellipsize(segment.Text, right - x, size, segment.Bold);
            if (text.Length > 0)
                T(c, text, x, r.Top + 76, size, segment.Tone, segment.Bold);
            if (text != segment.Text) break;
            x += Measure(text, size, segment.Bold);
        }
        Recording?.Texts.Add(new(card.PhaseText, Muted));
    }

    internal static void Portrait(SKCanvas c, PilotPortraitCatalog catalog, string id, string name, SKRect r,
        string? portraitAssetId = null)
    {
        Round(c, r, PortraitBg);
        if (catalog.TryGet(id, portraitAssetId, out var image))
        {
            c.Save(); using var clip = new SKRoundRect(r, Skin.Steel ? 0 : 3, Skin.Steel ? 0 : 3); c.ClipRoundRect(clip, antialias: true);
            using var p = new SKPaint { IsAntialias = true, FilterQuality = SKFilterQuality.High };
            c.DrawBitmap(image, PilotPortraitCatalog.SourceRect(image), r, p); c.Restore();
        }
        else T(c, string.Concat(name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(s => s[..1])), r.MidX, r.MidY + 4, 11, Text, true, SKTextAlign.Center);
    }
}
