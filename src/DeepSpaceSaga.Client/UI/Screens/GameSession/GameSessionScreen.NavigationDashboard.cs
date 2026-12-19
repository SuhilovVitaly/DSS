using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private const float DashboardWidth = 1232, DashboardHeight = 152;
    private static readonly SKColor NavigationBlue = new(0x9E, 0xD5, 0xFA);
    private static readonly SKColor NavigationGold = new(0xFF, 0xDC, 0x72);
    internal SKRect NavigationBounds { get; private set; }
    private float _dashboardInset;
    private float DashboardScale => NavigationBounds.Width / DashboardWidth;

    // Use the same logical coordinates for hit testing and rendering.
    private SKRect DashboardRect(float x, float y, float w, float h)
    {
        float k = DashboardScale;
        // Snap both axes to the same diameter. A fractional rim can reject a click
        // at the left edge or turn the minimum speed bearing into the maximum.
        float width = MathF.Round(w * k), height = MathF.Round(h * k);
        float cx = MathF.Round(NavigationBounds.Left + (x + w / 2) * k);
        float bottom = MathF.Round(NavigationBounds.Top + (y + h) * k);
        if (w == h) bottom = NavigationBounds.MidY + height / 2;
        return SKRect.Create(cx - width / 2, bottom - height, width, height);
    }

    private void LayoutDashboard()
    {
        _dashboardInset = 0;
        NavigationBounds = SKRect.Empty;
        NavigationHint = default;
        if (!TryNavigationSpeed(out _, out _)) return;

        // Keep the side panels in their corners if there is room. On small displays
        // reserve one strip below both stacks instead of shrinking the labels to fit.
        float left = Controls.CommandsPanel.PanelWidth + PanelMargin;
        float right = _uiViewportW - 640 - 2 * PanelMargin;
        bool separateRow = right - left < DashboardWidth * .72f;
        if (separateRow)
        {
            left = PanelMargin;
            right = _uiViewportW - PanelMargin;
        }
        // Leave room for selecting nearby contacts below the ship on short maps.
        float cap = separateRow ? Math.Clamp(_uiViewportH * .16f / DashboardHeight, .72f, 1) : 1;
        float width = MathF.Floor(Math.Clamp(right - left, 1, DashboardWidth * cap));
        float height = MathF.Round(width * DashboardHeight / DashboardWidth);
        float x = Math.Max(left, Math.Min((_uiViewportW - width) / 2, right - width));
        NavigationBounds = SKRect.Create(x, _uiViewportH - PanelMargin - height, width, height);
        if (separateRow) _dashboardInset = height + PanelMargin;

        SpeedDial = DashboardRect(10, 13, 126, 126);
        CourseDial = DashboardRect(1096, 13, 126, 126);
        StopButton = DashboardRect(144, 98, 40, 46);
        SyncSpeedButton = DashboardRect(188, 98, 40, 46);
        FullSpeedButton = DashboardRect(232, 98, 40, 46);
        HoldSpeedButton = DashboardRect(276, 98, 124, 46);
        TurnLeftButton = DashboardRect(832, 98, 40, 46);
        SyncCourseButton = DashboardRect(876, 98, 40, 46);
        TurnRightButton = DashboardRect(920, 98, 40, 46);
        HoldCourseButton = DashboardRect(964, 98, 124, 46);
        ApproachToButton = DashboardRect(408, 112, 100, 32);
        InterceptButton = DashboardRect(513, 112, 100, 32);
        RendezvousButton = DashboardRect(618, 112, 100, 32);
        CancelManeuverButton = DashboardRect(723, 112, 101, 32);
    }

    private static void DashboardText(SKCanvas canvas, SKPaint paint, string text, float x, float y, float size,
        float width, SKColor color, SKTextAlign align = SKTextAlign.Left, bool bold = true)
    {
        paint.Typeface = bold ? MenuStyle.TypefaceBold : MenuStyle.TypefaceRegular;
        paint.TextSize = size;
        paint.TextAlign = align;
        paint.Color = color;
        paint.TextScaleX = 1;
        if (paint.MeasureText(text) > width)
        {
            paint.TextScaleX = Math.Max(.78f, (width - 2) / paint.MeasureText(text));
            if (paint.MeasureText(text) > width) text = ControlText.Ellipsize(text, width, paint);
        }
        var m = paint.FontMetrics;
        canvas.DrawText(text, x, y - (m.Ascent + m.Descent) / 2, paint);
    }

    private static class DashboardArt
    {
        private static SKBitmap? Texture(string name) => Controls.ObjectInfoPanel.LoadImage(
            Path.Combine(AppContext.BaseDirectory, "Skins", "tabletop", "assets", name + ".png"));

        internal static readonly SKBitmap? Panel = Texture("ui/steel");
        internal static readonly SKBitmap? Button = Texture("ui/steel-button");
        internal static readonly SKBitmap? Active = Texture("ui/gold-button");
        internal static readonly SKBitmap? Ship = Texture("units/pxd-carrier-own");

        internal static void Fill(SKCanvas canvas, SKRect rect, SKBitmap? texture)
        {
            if (texture == null) return; // The base TabletopStyle bevel also works without the optional skin.
            rect.Inflate(-2, -2);
            canvas.DrawBitmap(texture, rect);
        }
    }

    private SKColor DashboardButton(SKCanvas canvas, SKRect rect, ButtonState state, string? label = null, bool active = false)
    {
        TabletopStyle.Button(canvas, rect, state, active);
        if (state != ButtonState.Disabled)
            DashboardArt.Fill(canvas, rect, active ? DashboardArt.Active : DashboardArt.Button);
        bool hot = state == ButtonState.Hovered;
        if (hot) TabletopStyle.Fill(canvas, rect, NavigationGold.WithAlpha(28));
        SKColor ink = hot && !active ? NavigationGold : TabletopStyle.ButtonInk(state, active);
        if (label != null)
        {
            using var text = new SKPaint { IsAntialias = true };
            DashboardText(canvas, text, label, rect.MidX, rect.MidY, (rect == HoldSpeedButton ? 11 : 13) * DashboardScale,
                rect.Width - 8 * DashboardScale, ink, SKTextAlign.Center);
        }
        return ink;
    }

    private void DrawDashboard(SKCanvas canvas, double speed, double maximum)
    {
        if (FindPlayerShip(_renderStates) is not { } player || PanelEngine?.EngineMotion is not { } motor) return;
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.Translate(NavigationBounds.Left, NavigationBounds.Top);
        canvas.Scale(DashboardScale);
        var bounds = SKRect.Create(DashboardWidth, DashboardHeight);
        TabletopStyle.Panel(canvas, bounds);
        DashboardArt.Fill(canvas, bounds, DashboardArt.Panel);
        using var text = new SKPaint { IsAntialias = true };
        using var art = new SKPaint { FilterQuality = SKFilterQuality.Medium, IsAntialias = true };
        var target = SelectedNavigationMotion();
        var ship = player.Pose;
        void Pair(float x, float right, float y, string label, string value, bool highlight = false)
        {
            float split = x + (right - x) * .47f;
            DashboardText(canvas, text, FlightText(label), x, y, 13, split - x, TabletopStyle.Secondary, bold: false);
            DashboardText(canvas, text, value, right, y, 15, right - split - 2,
                highlight ? NavigationGold : TabletopStyle.Ink, SKTextAlign.Right);
        }
        SKBitmap? Card(float x, RenderMotion? pose, bool own)
        {
            TabletopStyle.Field(canvas, SKRect.Create(x, 8, 256, 84));
            if (pose is not { } p)
            {
                DashboardText(canvas, text, FlightText("SelectContact"), x + 128, 50, 15, 240, TabletopStyle.Secondary, SKTextAlign.Center);
                return null;
            }
            var sprite = _objectInfoPanel.ResolveObjectImage(new(p.ObjectId, p.DisplayName, p.SpeedKmS,
                p.Direction, p.RenderObjectType, p.Image, p.Motion.Survey));
            if (sprite != null)
            {
                float k = 73f / Math.Max(sprite.Width, sprite.Height);
                float w = sprite.Width * k, h = sprite.Height * k;
                canvas.DrawBitmap(sprite, SKRect.Create(x + 42 - w / 2, 50 - h / 2, w, h), art);
            }
            float start = x + (sprite == null ? 11 : 84);
            string title = p.Motion.Survey != null || string.IsNullOrWhiteSpace(p.DisplayName) ? p.ObjectId : p.DisplayName;
            DashboardText(canvas, text, title.ToUpperInvariant(), start, 26, 16, x + 245 - start, own ? NavigationBlue : NavigationGold);
            Pair(start, x + 245, 51, "Speed", SpeedWithUnit(p.SpeedKmS));
            Pair(start, x + 245, 73, "Heading", Degrees(CourseOf(p)));
            return sprite;
        }
        Card(144, ship, true);
        var targetImage = Card(832, target, false);
        DrawDashboardPlot(canvas, text, ship, target, targetImage);
        TabletopStyle.Field(canvas, SKRect.Create(630, 8, 194, 72));
        double dx = (target?.X ?? ship.X) - ship.X, dy = (target?.Y ?? ship.Y) - ship.Y;
        string distance = target == null ? "—" : Kilometres(double.Hypot(dx, dy) / 10);
        string bearing = dx == 0 && dy == 0 ? "—" : Degrees(ArrivalPlan.Bearing(dx, dy));
        Pair(641, 812, 22, "Range", distance);
        Pair(641, 812, 44, "Azimuth", bearing);
        var eta = NavigationEtaMs;
        Pair(641, 812, 66, ActiveNavigation switch
        {
            "NavigationIntercept" => "UntilIntercept",
            "Rendezvous" => "UntilMeeting",
            _ => "UntilArrival"
        }, eta is long ms ? Seconds(Math.Round(ms / 1000d, ms < 10000 ? 1 : 0)) : "—", true);

        NavigationHint = BuildNavigationHint(speed, maximum, CourseOf(ship), target, motor, distance);
        TabletopStyle.Field(canvas, SKRect.Create(408, 84, 416, 24));
        TabletopStyle.Fill(canvas, SKRect.Create(410, 86, 3, 20), NavigationGold);
        DashboardText(canvas, text, NavigationHint.Title, 422, 96, 13, 163, NavigationGold);
        float space = 380 - text.MeasureText(NavigationHint.Title);
        DashboardText(canvas, text, NavigationHint.Detail, 812, 96, 14, space, TabletopStyle.Ink, SKTextAlign.Right);
    }
}
