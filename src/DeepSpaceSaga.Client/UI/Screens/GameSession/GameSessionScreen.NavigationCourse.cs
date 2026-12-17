using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal SKRect TurnLeftButton { get; private set; }
    internal SKRect TurnRightButton { get; private set; }
    internal SKRect CourseDial { get; private set; }
    internal SKRect HoldCourseButton { get; private set; }
    internal SKRect SyncCourseButton { get; private set; }
    internal double TargetCourseDegrees { get; private set; }
    internal double CurrentCourseDegrees { get; private set; }

    private void ClearCoursePanel() =>
        TurnLeftButton = TurnRightButton = CourseDial = HoldCourseButton = SyncCourseButton = SKRect.Empty;

    internal bool CourseDialHit(float x, float y) =>
        !CourseDial.IsEmpty && double.Hypot(x - CourseDial.MidX, y - CourseDial.MidY) <= CourseDial.Width / 2;

    // A drag may extend beyond the rim for finer aiming. The centre has no bearing.
    private double? DialHeading(float x, float y)
    {
        float dx = x - CourseDial.MidX, dy = y - CourseDial.MidY;
        return CourseDial.IsEmpty || dx * dx + dy * dy < 25 ? null : ArrivalPlan.Bearing(dx, dy);
    }

    private bool CoursePanelHit(float x, float y) =>
        TurnLeftButton.Contains(x, y) || TurnRightButton.Contains(x, y) || CourseDialHit(x, y) ||
        HoldCourseButton.Contains(x, y) || SyncCourseButton.Contains(x, y);

    private double TargetCourse(double current)
    {
        if (_navigationDrag == NavigationDrag.Course && DialHeading(_uiMouseX, _uiMouseY) is double angle) return angle;
        if (_flightCard.PendingHeadingDeg is double pending) return pending;
        return _flightCard.Active is { Status: FlightStatus.Running, Request.Mode: FlightModes.AlignTo } order
            ? order.Request.HeadingDeg ?? order.LeaderHeading ?? current : current;
    }

    // Map reconciliation can briefly rotate a marker after pause or a new snapshot.
    // Use the simulated heading for orders. Orbit sampling stores it directly in the pose.
    private static double CourseOf(RenderMotion pose) =>
        pose.HasAbsoluteOrbit ? pose.Direction : pose.Motion.Direction;

    private bool CanHoldCourse(ObjectRenderState player, double current) =>
        Math.Abs(ArrivalPlan.Delta(current, TargetCourse(current))) > 1e-8 ||
        player.Pose.Motion.TurnHoldRateDegPerSec is not null || player.Source.TurnStepDegrees != 0 ||
        _flightCard.Active is { Status: FlightStatus.Running, Request.Mode: not FlightModes.AlignTo,
            Axes: FlightAxes.Heading or FlightAxes.Both };

    private void SetCourse(double degrees)
    {
        if (PanelEngine?.EngineMotion is not { TurnRateDegPerSec: > 0 } ||
            BearingPlan.Angle(degrees) is not double angle) return;
        _turnAxisKeys.Clear();
        _heldTurn = null;
        SubmitFlight(new(FlightModes.AlignTo, HeadingDeg: angle));
    }

    private void CoursePanelDown(float x, float y)
    {
        if (FindPlayerShip(_renderStates) is not { } player) return;
        bool sync = SyncCourseButton.Contains(x, y);
        if (sync || HoldCourseButton.Contains(x, y))
        {
            // Copy the observed course, not a bearing toward the contact's position.
            double angle = CourseOf(player.Pose);
            if (sync)
            {
                if (SelectedNavigationMotion() is not { } target) return;
                angle = CourseOf(target);
            }
            else if (!CanHoldCourse(player, angle)) return;
            _angleInput = _speedInput = null;
            SetCourse(angle);
            return;
        }
        _angleInput = _speedInput = null;
        if (CourseDialHit(x, y))
        {
            _navigationDrag = NavigationDrag.Course;
            _uiMouseX = x;
            _uiMouseY = y;
            return;
        }
        BeginAxisPress(TurnLeftButton.Contains(x, y) ? ShipEngineCommandTypes.TurnLeftStep :
            ShipEngineCommandTypes.TurnRightStep, Environment.TickCount64);
    }

    private void DrawCoursePanel(SKCanvas canvas, float gap, bool ready)
    {
        if (PanelEngine?.EngineMotion is not { TurnRateDegPerSec: > 0 } || FindPlayerShip(_renderStates) is not { } player)
        {
            ClearCoursePanel();
            if (_navigationDrag == NavigationDrag.Course) _navigationDrag = NavigationDrag.None;
            return;
        }

        float width = SpeedSlider.Width;
        float left = SpeedSlider.Right + gap, mid = left + width / 2;
        float actionHeight = HoldSpeedButton.Height;
        SyncCourseButton = SKRect.Create(left, StopButton.Bottom - actionHeight, width, actionHeight);
        HoldCourseButton = SKRect.Create(left, SyncCourseButton.Top - gap - actionHeight, width, actionHeight);
        float diameter = Math.Min(164, width);
        CourseDial = SKRect.Create(mid - diameter / 2, HoldCourseButton.Top - gap - diameter, diameter, diameter);
        float size = Math.Min(FullSpeedButton.Width, (width - gap) / 2);
        float y = CourseDial.Top - gap - size;
        TurnLeftButton = SKRect.Create(mid - gap / 2 - size, y, size, size);
        TurnRightButton = SKRect.Create(mid + gap / 2, y, size, size);

        void TurnArrow(SKRect rect, int side)
        {
            var state = NavigationButtonState(rect, ready);
            TabletopStyle.Button(canvas, rect, state);
            using var paint = new SKPaint
            {
                Color = TabletopStyle.ButtonInk(state), IsAntialias = true, Style = SKPaintStyle.Stroke,
                StrokeWidth = 2, StrokeCap = SKStrokeCap.Round, StrokeJoin = SKStrokeJoin.Round
            };
            float x = rect.MidX, top = rect.MidY - size / 7, u = size / 14;
            using var path = new SKPath();
            path.MoveTo(x - side * 3 * u, top + 6 * u);
            path.LineTo(x - side * 3 * u, top + 2 * u);
            path.QuadTo(x - side * 3 * u, top, x - side * u, top);
            path.LineTo(x + side * 3 * u, top);
            path.LineTo(x + side * u, top - 2 * u);
            path.MoveTo(x + side * 3 * u, top);
            path.LineTo(x + side * u, top + 2 * u);
            canvas.DrawPath(path, paint);
        }

        TurnArrow(TurnLeftButton, -1);
        TurnArrow(TurnRightButton, 1);
        double current = CourseOf(player.Pose);
        bool narrow = width < 130;
        MenuStyle.DrawButton(canvas, HoldCourseButton, narrow ? "=" : FlightText("FreezeCourse"),
            NavigationButtonState(HoldCourseButton, ready && CanHoldCourse(player, current)));
        MenuStyle.DrawButton(canvas, SyncCourseButton, FlightText(narrow ? "SyncCompact" : "HeadingSync"),
            NavigationButtonState(SyncCourseButton, ready && SelectedNavigationMotion() != null));
        CurrentCourseDegrees = current;
        TargetCourseDegrees = TargetCourse(current);
        DrawCourseDial(canvas);
    }

    private void DrawCourseDial(SKCanvas canvas)
    {
        bool focused = _flightCard.Pending == null &&
            (_navigationDrag == NavigationDrag.Course || CourseDialHit(_uiMouseX, _uiMouseY));
        double turn = ArrivalPlan.Delta(CurrentCourseDegrees, TargetCourseDegrees);
        bool turning = Math.Abs(turn) > 1e-8;
        using var paint = new SKPaint { IsAntialias = true, Typeface = _panelTextPaint.Typeface, TextAlign = SKTextAlign.Center };
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.Translate(CourseDial.MidX, CourseDial.MidY);
        canvas.Scale(CourseDial.Width / 164f);

        void Disc(float radius, SKColor color)
        {
            paint.Color = color;
            canvas.DrawCircle(0, 0, radius, paint);
        }

        Disc(82, focused ? TabletopStyle.Gold : TabletopStyle.Edge);
        Disc(80, TabletopStyle.Steel);
        Disc(72, TabletopStyle.Secondary);
        Disc(71, TabletopStyle.Inset);
        Disc(39, TabletopStyle.Background);

        int interval = CourseDial.Width < 110 ? 15 : 5;
        for (int angle = 0; angle < 360; angle += interval)
        {
            bool major = angle % 30 == 0;
            paint.Color = major ? TabletopStyle.Ink : TabletopStyle.Secondary;
            paint.StrokeWidth = major ? 2 : 1;
            canvas.DrawLine(0, -70, 0, major ? -61 : -66, paint);
            canvas.RotateDegrees(interval);
        }
        if (turning)
        {
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = 2;
            paint.Color = TabletopStyle.Gold;
            canvas.DrawArc(new(-71, -71, 71, 71), (float)CurrentCourseDegrees - 90, (float)turn, false, paint);
            paint.Style = SKPaintStyle.Fill;
        }

        // Opposite pointers meet at the ring even when the two headings coincide.
        using var pointer = new SKPath();
        void Pointer(double heading, float outer, SKColor color)
        {
            using var rotation = new SKAutoCanvasRestore(canvas, true);
            canvas.RotateDegrees((float)heading);
            pointer.Reset();
            pointer.MoveTo(-6, outer);
            pointer.LineTo(0, -71);
            pointer.LineTo(6, outer);
            pointer.Close();
            paint.Color = color;
            canvas.DrawPath(pointer, paint);
        }
        Pointer(TargetCourseDegrees, -80, TabletopStyle.Gold);
        Pointer(CurrentCourseDegrees, -60, TabletopStyle.Ink);

        if (CourseDial.Width >= 110)
        {
            paint.Color = TabletopStyle.Secondary;
            paint.TextSize = 11;
            canvas.DrawText("0", 0, -46, paint);
            canvas.DrawText("90", 50, 4, paint);
            canvas.DrawText("180", 0, 54, paint);
            canvas.DrawText("270", -50, 4, paint);
        }
        void Readout(double degrees, float y, float size, SKColor color)
        {
            string value = $"{Math.Round(degrees, 1) % 360:0.#}°";
            paint.Color = color;
            paint.TextSize = size;
            paint.TextScaleX = 1;
            paint.TextScaleX = Math.Min(1, 72 / paint.MeasureText(value));
            canvas.DrawText(value, 0, y, paint);
        }
        Readout(CurrentCourseDegrees, turning ? -1 : 7, 20, TabletopStyle.Ink);
        if (turning) Readout(TargetCourseDegrees, 19, 15, TabletopStyle.Gold);
    }
}
