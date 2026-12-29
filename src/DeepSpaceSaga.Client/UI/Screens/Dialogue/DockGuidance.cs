using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal readonly record struct DockGuidance(double? Eta, double? Forecast, bool Centered, bool Stable, string? Alert, int Steps)
{
    internal static DockGuidance Read(DockPermit permit, DockPose pose)
    {
        double? eta = pose.V10 > 0 ? pose.Range * 10 / pose.V10 : null;
        bool centered = double.Hypot(pose.X, pose.Y) <= .42;
        bool stable = double.Hypot(pose.Vx10, pose.Vy10) < 2.4;
        int delta = DockMotion.RelativeSpin(permit, pose);
        double? forecast = eta is double t && (pose.Range <= 5 || pose.V10 <= 6 && t <= 18) ?
            DockMotion.RollError(pose.Angle + delta * t) : null;
        string? alert = eta < 2.5 && (!centered || !stable || delta != 0 || Math.Abs(forecast ?? DockMotion.RollError(pose.Angle)) > 6) ? "danger" :
            pose.V10 > 6 ? eta <= 1.5 ? "slow" : "brake" : null;
        return new(eta, forecast, centered, stable, alert, Math.Max(0, pose.V10 - 6));
    }
}
