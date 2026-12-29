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
        return new(permit, -(float)pose.X * scale, -(float)pose.Y * scale, scale, 0);
    }

    internal static string Arrow(int speed, bool x) => speed == 0 ? "•" : x ? speed > 0 ? "→" : "←" : speed > 0 ? "↓" : "↑";
    internal static void Draw(SKCanvas c, DockPermit permit, DockPose p, bool live)
    {
        void Axis(bool x, double distance, int speed)
        {
            float column = x ? -356 : 356;
            Label(c, column, -21, $"{(x ? "X" : "Y")}  {distance:F2} " + T("m"), 21, Math.Abs(distance) <= .42 ? Mint : Gold, 190);
            Label(c, column, 18, $"{Arrow(speed, x)}  {speed / 10d:F1} " + T("mps"), 21, speed == 0 ? Mint : Gold, 190);
        }
        Axis(true, p.X, p.Vx10); Axis(false, p.Y, p.Vy10);
        Label(c, -196, -234, $"{p.Range:F2} " + T("m"), 24, SKColors.White, 186);
        Label(c, 196, -234, $"{p.V10 / 10d:F1} " + T("mps"), 24, p.V10 > 6 ? Gold : Mint, 186);
        if (!live) return;
        var target = Project(permit, p);
        using var paint = new SKPaint { IsAntialias = true, Style = SKPaintStyle.Stroke, Color = Gold, StrokeWidth = 2 };
        c.DrawLine(0, 0, target.X, target.Y, paint);
        c.DrawCircle(target.X, target.Y, 9, paint);
    }
}
