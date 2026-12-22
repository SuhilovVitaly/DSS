using System.Globalization;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal (string Title, string Detail) NavigationHint { get; private set; }

    private string ActiveNavigation => _flightCard.Active is { Status: FlightStatus.Running or FlightStatus.Paused } order
        ? order.Request switch
        {
            { Mode: FlightModes.Intercept, InterceptKind: "Match" } => "Rendezvous",
            { Mode: FlightModes.Intercept } => "NavigationIntercept",
            var request when PilotNavigation.IsApproachTo(request) => "ApproachTo",
            _ => order.Request.Mode
        } : "None";

    private static string NavNumber(double value, string format = "0.#") =>
        value.ToString(format, CultureInfo.GetCultureInfo(FlightText("NavCulture")));
    private static string SpeedNumber(double kmS) => NavNumber(kmS * 1000, "#,0").Replace('\u00a0', ' ').Replace('\u202f', ' ');
    private static string SpeedWithUnit(double kmS) => $"{SpeedNumber(kmS)} {FlightText("Mps")}";
    private static string Seconds(double value) => $"{NavNumber(value)} {FlightText("Seconds")}";
    private static string Kilometres(double value) => $"{NavNumber(value)} {FlightText("Km")}";
    private static string Degrees(double angle) => NavNumber((Math.Round(angle, 1) % 360 + 360) % 360) + "°";

    private (string, string) BuildNavigationHint(double speed, double maximum, double heading, RenderMotion? target,
        EngineMotionLimitsSnapshot motor, string distance)
    {
        bool Hot(SKRect r) => r.Contains(_uiMouseX, _uiMouseY);
        (string, string) Hint(string title, string detail) => (FlightText(title),
            _flightCard.Pending != null ? FlightText("Pending") : detail);
        (string, string) Throttle(string name, double desired)
        {
            double delta = desired - speed;
            string time = Seconds(Math.Abs(delta) / motor.AccelerationKmS2);
            string change = desired == 0 ? Kilometres(speed * speed / (2 * motor.AccelerationKmS2))
                : NavNumber(delta * 1000, "+0;-0;0") + " " + FlightText("Mps");
            return Hint(name, $"{SpeedWithUnit(desired)}  ·  {change}  ·  {time}");
        }
        (string, string) Turn(string name, double desired)
        {
            double change = ArrivalPlan.Delta(heading, desired);
            string direction = Math.Abs(change) < .05 ? "" : " " + FlightText(change > 0 ? "Right" : "Left").ToLowerInvariant();
            string angle = NavNumber(change, "+0.#;-0.#;0") + "°" + direction;
            return Hint(name, $"{Degrees(desired)}   ·   {angle}   ·   {Seconds(Math.Abs(change) / motor.TurnRateDegPerSec)}");
        }

        if (_navigationDrag == NavigationDrag.Speed || _navigationDrag == NavigationDrag.None && DialHit(SpeedDial, _uiMouseX, _uiMouseY))
            return Throttle("SetSpeed", (SpeedDialFraction(_uiMouseX, _uiMouseY) ?? speed / maximum) * maximum);
        if (motor.TurnRateDegPerSec > 0 && (_navigationDrag == NavigationDrag.Course || CourseDialHit(_uiMouseX, _uiMouseY)))
            return Turn("AlignTo", DialAngle(CourseDial, _uiMouseX, _uiMouseY) ?? heading);
        if (Hot(StopButton)) return Throttle("Stop", 0);
        if (Hot(FullSpeedButton)) return Throttle("FullSpeed", maximum);
        if (Hot(HoldSpeedButton)) return Hint("FreezeSpeed", $"{SpeedWithUnit(speed)}  ·  {speed / maximum * 100:0}%");
        if (Hot(HoldCourseButton)) return Hint("FreezeCourse", Degrees(heading));
        if (Hot(TurnLeftButton)) return Turn("TurnLeft", heading - motor.TurnStepDegrees);
        if (Hot(TurnRightButton)) return Turn("TurnRight", heading + motor.TurnStepDegrees);
        string active = ActiveNavigation;
        if (Hot(CancelManeuverButton)) return Hint("Cancel", FlightText(active == "None" ? "NoManeuver" : active));

        string? action = Hot(SyncSpeedButton) ? "MatchTargetSpeed" : Hot(SyncCourseButton) ? "TargetCourse" :
            Hot(ApproachToButton) ? "ApproachTo" : Hot(InterceptButton) ? "NavigationIntercept" :
            Hot(RendezvousButton) ? "Rendezvous" : null;
        if (action != null)
        {
            if (target is not { } contact) return Hint(action, FlightText("SelectContact"));
            if (action == "MatchTargetSpeed")
                return contact.SpeedKmS > maximum ? Hint(action, FlightText("TargetFast")) : Throttle(action, contact.SpeedKmS);
            if (motor.TurnRateDegPerSec <= 0) return Hint(action, FlightText("Unavailable"));
            if (action == "TargetCourse") return Turn(action, CourseOf(contact));
            if (action != "ApproachTo" && NavigationInterceptDisabledReason is { } reason) return Hint(action, reason);
            return Hint(action, action switch
            {
                "ApproachTo" => $"{FlightText("NavPass")}  ·  {Degrees(CourseOf(contact))}",
                "Rendezvous" => $"{FlightText("NavMatch")}  ·  {SpeedWithUnit(contact.SpeedKmS)}",
                _ => $"{FlightText("NavCatch")}  ·  {distance}"
            });
        }
        if (_flightCard.Error is { } error) return Hint("Rejected", Localization.FlightError(error));
        if (_flightCard.Active is { Status: FlightStatus.Running, Reason: { } reasonCode } order &&
            !(reasonCode == "unreachable" && _dashboardLine is { Leg: not null, Final.Reason: null } projected &&
                projected.Final.Id == order.Id && _proposal == null && _flightCard.Draft == null))
            return Hint(active, GuidanceReason(reasonCode));
        if (_flightCard.Active is { Status: FlightStatus.Cancelled or FlightStatus.Failed, Reason: "target_lost" })
            return Hint("Cancelled", FlightText("TargetLost"));
        if (active == "None") return Hint("PilotSpeed", $"{SpeedWithUnit(speed)}  ·  {Degrees(heading)}");
        string status = _flightCard.Active?.Status == FlightStatus.Paused ? "Paused" :
            _dashboardLine is { Leg: null } && active is "NavigationIntercept" or "Rendezvous" or "ApproachTo" ? "NavWaiting" : "Running";
        string? destination = DashboardContactId ?? _flightCard.Active?.TargetId;
        return Hint(active, destination == null ? FlightText(status) : $"{FlightText(status)}  ·  {destination}");
    }
}
