using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

using static DockingView;

internal static class DockInstruments
{
    internal static DockStation Project(DockPermit permit, DockPose pose)
    {
        float scale = 768f / ((float)Math.Max(0, pose.Range) + 6);
        return new(permit, -(float)pose.X * scale, -(float)pose.Y * scale, scale, (float)pose.Angle);
    }

    internal static string Arrow(int speed, bool x) => speed == 0 ? "•" : x ? speed > 0 ? "→" : "←" : speed > 0 ? "↓" : "↑";
    internal static void Draw(SKCanvas c, DockPermit permit, DockPose p, bool live)
    {
        void Axis(bool x, double distance, int speed)
        {
            float column = (x ? -1 : 1) * (live ? 356 : 450);
            float row = live ? 0 : -246;
            Label(c, column, row - 21, $"{(x ? "X" : "Y")}  {distance:F2} " + T("m"), 21, Math.Abs(distance) <= .42 ? Mint : Gold, 190);
            Label(c, column, row + 18, $"{Arrow(speed, x)}  {speed / 10d:F1} " + T("mps"), 21, speed == 0 ? Mint : Gold, 190);
        }
        Axis(true, p.X, p.Vx10); Axis(false, p.Y, p.Vy10);
        Label(c, -196, -234, $"{p.Range:F2} " + T("m"), 24, SKColors.White, 186);
        Label(c, 196, -234, $"{p.V10 / 10d:F1} " + T("mps"), 24, p.V10 > 6 ? Gold : Mint, 186);
        var info = DockGuidance.Read(permit, p);
        Label(c, 0, 240, T("eta") + "  " + (info.Eta is double eta ? $"{eta:F1} " + T("s") : "—"), 19, SKColors.White, 310);
        Label(c, 0, 276, T("limit").Replace("{limit}", T("m") == "м" ? "0,65" : "0.65"), 18, p.V10 > 6 ? Gold : Mint, 310);
        if (!live) return;
        Label(c, -80, 314, T("position") + " ≤ 0.42", 16, info.Centered ? Mint : Gold, 150);
        Label(c, 80, 314, T("drifting") + " < 0.24", 16, info.Stable ? Mint : Gold, 150);
        if (info.Alert is { } alert) Label(c, -430, -145, T(alert).Replace("{count}", info.Steps.ToString()), 21, Gold, 348);
        if (info.Forecast is double roll) Label(c, 425, -145, T("forecast").Replace("{value}", roll.ToString("F1")), 19, Math.Abs(roll) <= 6 ? Mint : Gold, 300);
        double error = DockMotion.RollError(p.Angle);
        int delta = DockMotion.RelativeSpin(permit, p);
        SKColor level = Math.Abs(error) <= 6 ? Mint : Gold;
        Label(c, 0, -234, $"{T("roll")} {error:+0.0;-0.0;0}°", 22, level, 188);
        void Rate(float x, string title, int rate) => Label(c, x, -288, T(title) + $" {rate:+0;-0;0}°/" + T("s"), 18, delta == 0 ? Mint : Gold, 232);
        Rate(-305, "station", permit.StationDegPerSec);
        Rate(305, "ship", p.Spin);
        Label(c, 0, -331, delta == 0 ? T("matched") : T("delta") + $" {delta:+0;-0;0}°/" + T("s"), 18, delta == 0 ? Mint : Gold, 260);
        using var index = new SKPaint { IsAntialias = true, Color = level, StrokeWidth = 4 };
        c.Save();
        for (int i = 0; i < 3; i++)
        {
            c.DrawLine(-10, -189, 0, -174, index); c.DrawLine(0, -174, 10, -189, index);
            c.Save(); c.RotateDegrees((float)p.Angle);
            index.Color = Mint; c.DrawLine(-10, -156, 0, -171, index); c.DrawLine(0, -171, 10, -156, index);
            index.Color = level; c.Restore(); c.RotateDegrees(120);
        }
        c.Restore();
        var target = Project(permit, p);
        using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = Gold, StrokeWidth = 2 };
        c.DrawLine(0, 0, target.X, target.Y, paint);
        c.DrawCircle(target.X, target.Y, 9, paint);
        if (p.Vx10 != 0 || p.Vy10 != 0)
        {
            paint.Color = Mint;
            float x = target.X - p.Vx10 * target.Scale / 10, y = target.Y - p.Vy10 * target.Scale / 10;
            c.DrawLine(target.X, target.Y, x, y, paint);
            c.DrawCircle(x, y, 7, paint);
        }
    }
}
