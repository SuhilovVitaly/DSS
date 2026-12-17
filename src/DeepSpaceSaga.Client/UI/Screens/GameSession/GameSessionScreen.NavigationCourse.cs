using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal SKRect TurnLeftButton { get; private set; }
    internal SKRect TurnRightButton { get; private set; }
    internal SKRect CourseSlider { get; private set; }
    internal SKRect HoldCourseButton { get; private set; }
    internal SKRect SyncCourseButton { get; private set; }
    internal float TargetCourseX { get; private set; }
    internal float CurrentCourseX { get; private set; }

    private void ClearCoursePanel() =>
        TurnLeftButton = TurnRightButton = CourseSlider = HoldCourseButton = SyncCourseButton = SKRect.Empty;

    private bool CoursePanelHit(float x, float y) =>
        TurnLeftButton.Contains(x, y) || TurnRightButton.Contains(x, y) || CourseSlider.Contains(x, y) ||
        HoldCourseButton.Contains(x, y) || SyncCourseButton.Contains(x, y);

    private double TargetCourse(double current)
    {
        if (_navigationDrag == NavigationDrag.Course) return SliderFraction(CourseSlider, _uiMouseX) * 360;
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
        if (CourseSlider.Contains(x, y))
        {
            _navigationDrag = NavigationDrag.Course;
            _uiMouseX = x;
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
        SKRect Beside(SKRect row) => SKRect.Create(SpeedSlider.Right + gap, row.Top, width, row.Height);
        CourseSlider = Beside(SpeedSlider);
        HoldCourseButton = Beside(HoldSpeedButton);
        SyncCourseButton = Beside(SyncSpeedButton);
        float size = Math.Min(FullSpeedButton.Width, (width - gap) / 2);
        float y = FullSpeedButton.Bottom - size;
        TurnLeftButton = SKRect.Create(CourseSlider.MidX - gap / 2 - size, y, size, size);
        TurnRightButton = SKRect.Create(CourseSlider.MidX + gap / 2, y, size, size);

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
        (TargetCourseX, CurrentCourseX) = DrawNavigationScale(canvas, CourseSlider, NavigationDrag.Course,
            TargetCourse(current) / 360, current / 360, "0°", "360°", $"{current:0.#}°");
    }
}
