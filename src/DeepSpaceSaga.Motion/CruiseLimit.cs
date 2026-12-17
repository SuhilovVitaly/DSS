using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Motion;

public static class CruiseLimit
{
    public static bool Automatic(FlightRequest request) => request.Mode is not
        (FlightModes.AlignTo or FlightModes.SetSpeed) && !request.PilotSpeed && !FixedPass(request) && request.InterceptKind != FlightRequest.CoastIntercept;

    public static bool FixedPass(FlightRequest request) => !request.PilotSpeed && request.Mode == FlightModes.Route &&
        request.FinalMode == FlightFinal.Pass && !request.Points.IsDefaultOrEmpty && request.Points.Length == 1;

    public static double? Resolve(FlightRequest request, double maximum)
    {
        if (!double.IsFinite(maximum) || maximum <= 0) return null;
        if (request.LimitMps == null && request.LimitPercent == null) return maximum;
        if (!Automatic(request) || request.LimitMps != null && request.LimitPercent != null) return null;
        if (request.LimitPercent is double percent)
            return percent is > 0 and <= 100 ? maximum * (percent / 100) : null;
        return request.LimitMps is > 0 and < double.PositiveInfinity ? Math.Min(maximum, request.LimitMps.Value / 1000) : null;
    }

    public static SpeedPlan Reduce(FlightFrame frame, double cap) =>
        SpeedPlan.Create(frame.Ship.SpeedKmS, 1000 * Math.Min(frame.Ship.SpeedKmS, cap),
            frame.MaxSpeedKmS, frame.AccelerationKmS2, frame.BrakeKmS2);
}
