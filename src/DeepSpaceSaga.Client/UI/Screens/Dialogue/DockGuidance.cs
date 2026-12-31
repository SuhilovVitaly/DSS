using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal readonly record struct DockGuidance(double? Eta, double? Forecast, bool Centered, bool Stable, string? Alert, int Steps)
{
    internal string Advice(DockPermit permit, DockPose p)
    {
        if (Alert != null) return DockingView.T(Alert).Replace("{count}", Steps.ToString());
        string Cue(string key, string button) => DockingView.T(key).Replace("{key}", button);
        static string Direction(bool x, double d) => x ? d > 0 ? "A" : "D" : d > 0 ? "W" : "S";
        foreach (bool x in new[] { true, false })
        {
            var (offset, speed) = x ? (p.X, p.Vx10) : (p.Y, p.Vy10);
            if (speed != 0 && (offset * speed >= 0 || Math.Abs(offset) < .2 + Math.Abs(speed) * .08))
                return Cue("counter", Direction(x, speed));
        }
        double error = DockMotion.RollError(p.Angle);
        int relative = DockMotion.RelativeSpin(permit, p);
        if (Math.Abs(error) > 6)
        {
            if (relative * error > 0) return DockingView.T("match");
            return Cue("turn", error < 0 ? "E" : "Q");
        }
        if (relative != 0) return DockingView.T("match");
        if (!Centered)
        {
            bool x = Math.Abs(p.X) >= Math.Abs(p.Y);
            if ((x ? p.Vx10 : p.Vy10) != 0) return DockingView.T("wait");
            return Cue("align", Direction(x, x ? p.X : p.Y));
        }
        return DockingView.T(p.V10 <= 0 ? "approach" : "hold");
    }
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
