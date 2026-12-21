using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;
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

    // Hit testing and painting share one square, including at fractional UI scales.
    private SKRect DashboardSquare(float centerX, float size, float centerY)
    {
        float side = MathF.Round(size * DashboardScale);
        float x = MathF.Round(NavigationBounds.Left + centerX * DashboardScale);
        return SKRect.Create(x - side / 2, centerY - side / 2, side, side);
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

        SpeedDial = DashboardSquare(73, 126, NavigationBounds.MidY);
        CourseDial = DashboardSquare(1159, 126, NavigationBounds.MidY);
        float row = MathF.Round(NavigationBounds.Top + 125 * DashboardScale);
        SKRect Button(float center) => DashboardSquare(center, 42, row);
        StopButton = Button(170);
        SyncSpeedButton = Button(238);
        FullSpeedButton = Button(306);
        HoldSpeedButton = Button(374);
        ApproachToButton = Button(502);
        InterceptButton = Button(578);
        RendezvousButton = Button(654);
        CancelManeuverButton = Button(730);
        TurnLeftButton = Button(858);
        SyncCourseButton = Button(926);
        TurnRightButton = Button(994);
        HoldCourseButton = Button(1062);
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
        internal static readonly SKBitmap? Ship = Texture("units/pxd-carrier-own");
        internal static readonly SKBitmap? PlayerShuttle = Controls.ObjectInfoPanel.LoadImage(
            Path.Combine(AppContext.BaseDirectory, "Images", "CelestialObjects", "Spacecraft", "shuttle-01-aurora.png"));

        internal static void Fill(SKCanvas canvas, SKRect rect, SKBitmap? texture)
        {
            if (texture == null) return; // The base TabletopStyle bevel also works without the optional skin.
            rect.Inflate(-2, -2);
            canvas.DrawBitmap(texture, rect);
        }
    }

    private void DashboardButton(SKCanvas canvas, SKRect rect, NavigationIcon icon, ButtonState state,
        string labelKey, bool active = false)
    {
        if (NavigationButtons.TryDraw(canvas, rect, icon, state, active)) return;

        // Keep the control usable if the skin is unavailable.
        TabletopStyle.Button(canvas, rect, state, active);
        using var text = new SKPaint { IsAntialias = true };
        DashboardText(canvas, text, FlightText(labelKey), rect.MidX, rect.MidY, 11 * DashboardScale,
            rect.Width - 6 * DashboardScale, TabletopStyle.ButtonInk(state, active), SKTextAlign.Center);
    }

    private void DrawDashboard(SKCanvas canvas, double speed, double maximum, long uiTimeMs)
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
            var sprite = own ? DashboardArt.PlayerShuttle : null;
            sprite ??= _objectInfoPanel.ResolveObjectImage(new(p.ObjectId, p.DisplayName, p.SpeedKmS,
                p.Direction, p.RenderObjectType, p.Image, p.Motion.Survey));
            if (sprite != null)
            {
                float k = 73f / Math.Max(sprite.Width, sprite.Height);
                float w = sprite.Width * k, h = sprite.Height * k;
                // Align the 73 px player sprite to whole pixels at native dashboard scale.
                var rect = SKRect.Create(x + 42 - w / 2, 50 - h / 2, w, h);
                if (own) rect.Offset(.5f, .5f);
                canvas.DrawBitmap(sprite, rect, art);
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
        DrawDashboardPlot(canvas, text, ship, target, targetImage, uiTimeMs);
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
        TabletopStyle.Field(canvas, SKRect.Create(408, 82, 416, 20));
        TabletopStyle.Fill(canvas, SKRect.Create(410, 84, 3, 16), NavigationGold);
        DashboardText(canvas, text, NavigationHint.Title, 422, 92, 13, 163, NavigationGold);
        float space = 380 - text.MeasureText(NavigationHint.Title);
        DashboardText(canvas, text, NavigationHint.Detail, 812, 92, 14, space, TabletopStyle.Ink, SKTextAlign.Right);
    }
}
