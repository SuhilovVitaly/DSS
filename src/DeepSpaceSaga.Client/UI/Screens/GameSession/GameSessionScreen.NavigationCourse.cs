using DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;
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

    internal bool CourseDialHit(float x, float y) => DialHit(CourseDial, x, y);

    private bool CoursePanelHit(float x, float y) =>
        TurnLeftButton.Contains(x, y) || TurnRightButton.Contains(x, y) || CourseDialHit(x, y) ||
        HoldCourseButton.Contains(x, y) || SyncCourseButton.Contains(x, y);

    private double TargetCourse(double current)
    {
        if (_navigationDrag == NavigationDrag.Course && DialAngle(CourseDial, _uiMouseX, _uiMouseY) is double angle) return angle;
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
            _speedInput = null;
            SetCourse(angle);
            return;
        }
        _speedInput = null;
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

    private void DrawCoursePanel(SKCanvas canvas, bool ready)
    {
        if (PanelEngine?.EngineMotion is not { TurnRateDegPerSec: > 0 } || FindPlayerShip(_renderStates) is not { } player)
        {
            ClearCoursePanel();
            if (_navigationDrag == NavigationDrag.Course) _navigationDrag = NavigationDrag.None;
            return;
        }

        double current = CourseOf(player.Pose);
        DashboardButton(canvas, TurnLeftButton, NavigationIcon.Left, NavigationButtonState(TurnLeftButton, ready), "TurnLeft");
        DashboardButton(canvas, TurnRightButton, NavigationIcon.Right, NavigationButtonState(TurnRightButton, ready), "TurnRight");
        DashboardButton(canvas, HoldCourseButton, NavigationIcon.HoldCourse,
            NavigationButtonState(HoldCourseButton, ready && CanHoldCourse(player, current)), "FreezeCourse");
        DashboardButton(canvas, SyncCourseButton, NavigationIcon.MatchCourse,
            NavigationButtonState(SyncCourseButton, ready && SelectedNavigationMotion() != null), "TargetCourse");
        CurrentCourseDegrees = current;
        TargetCourseDegrees = TargetCourse(current);
        DrawNavigationDial(canvas, CourseDial, NavigationDrag.Course, current, TargetCourseDegrees,
            Degrees(current), Degrees(TargetCourseDegrees));
    }
}
