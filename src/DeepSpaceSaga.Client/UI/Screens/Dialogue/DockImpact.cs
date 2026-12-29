using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

using static DockingView;

internal static class DockImpact
{
    internal static string Cause(DockResult hit) => hit.Reason == "roll" ? "angle" : hit.Reason ?? "gate";
    internal static bool Flash(DockResult hit, long age) => hit.Status == "impact" && age >= 0 && age < 1250;
    internal static void Draw(SKCanvas c, DockResult hit, long age, int assigned)
    {
        if (Flash(hit, age))
        {
            // Contact is the intersection of the pilot's sight line with the dock plane.
            float t = age / 1250f;
            using var glow = new SKPaint { IsAntialias = true };
            for (int i = 0; i < 64; i++)
            {
                float a = i * 2.4f, r = (45 + i % 11 * 16) * MathF.Sqrt(t);
                glow.Color = new SKColor(255, (byte)(98 + i % 6 * 25), 50, (byte)(220 * (1 - t)));
                c.DrawCircle(r * MathF.Cos(a), r * MathF.Sin(a), (6 + i % 7 * 3) * (1 - t), glow);
            }
            glow.Color = new SKColor(255, 246, 178, (byte)(255 * (1 - t)));
            c.DrawCircle(0, 0, 65 * (1 - t), glow);
        }
        string number = (hit.NearDock ?? assigned).ToString("00");
        Label(c, 0, -90, T(hit.Status == "impact" ? "impact" : "expired").Replace("{dock}", number), 24, Gold, 430);
        string reason = T(Cause(hit)).Replace("{dock}", number);
        if (hit.Reason == "speed") reason += $"  {hit.Pose.V10 / 10d:F1} > 0.65 " + T("mps");
        if (hit.Reason is "busy" or "closed") reason += " · " + T("recenter").Replace("{dock}", assigned.ToString("00"));
        Label(c, 0, 60, reason, 21, SKColors.White, 560);
        Label(c, 450, 238, "1 · " + T("retry"), 23, Mint, 328);
    }
}
