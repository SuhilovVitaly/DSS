using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private bool _meetOpen;
    private AuroraTarget? _pointGoal;

    private AuroraTarget? ObjectiveAt(float x, float y)
    {
        var campaign = _buffer.Latest?.Snapshot.DemoCampaign;
        bool Hit(double wx, double wy)
        {
            var (sx, sy) = _camera.WorldToScreen(wx, wy, _viewportW, _viewportH);
            return double.Hypot(x - sx, y - sy) < 15;
        }
        if (campaign?.Transport?.StationJobs is { } board)
            foreach (var job in board.Obligations)
                if (job is { Status: "active", Target: { } goal } && Hit(goal.X, goal.Y)) return goal;
        if (campaign?.Survey?.LocalBeacon is { } beacon && campaign.WreckScan is { } scan && Hit(beacon.X, beacon.Y))
            return new(beacon.Id, "beacon", "", beacon.X, beacon.Y, scan.RadiusKm);
        return null;
    }

    internal static FlightRequest NearRequest(FlightPoint point, double km, AuroraTarget? goal = null) =>
        new(FlightModes.Route, Points: [point], DistanceKm: goal?.RadiusKm ?? km, FinalMode: FlightFinal.Near,
            RadiusSource: goal == null ? "Manual" : "Objective", ObjectiveId: goal?.Id);

    internal static FlightRequest MeetingRequest(double? km = null) => new(FlightModes.Intercept, DistanceKm: km, InterceptKind: "Match");

    private bool ChooseMeeting(string action, FlightPoint point)
    {
        string? target = _pointObject;
        if (action == "MeetMenu")
        {
            _mapPoint = point; _meetOpen = true; _pointMenu.Bottom = _pointMenu.Top + PointMenuHeight;
        }
        else if (action == "Rendezvous") SubmitFlight(MeetingRequest(), target);
        else if (action == "Objective" && _pointGoal is { } goal) SubmitFlight(NearRequest(point, goal.RadiusKm, goal));
        else if (action == "PickDistance")
        {
            NumberEdit(km =>
            {
                if (km <= 0 || _flightCard.Pending != null) return false;
                if (target == null) SubmitFlight(NearRequest(point, km));
                else SubmitFlight(MeetingRequest(km), target);
                return true;
            }, FlightText("RangeInput"));
        }
        else return false;
        return true;
    }
}
