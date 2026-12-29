using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.Dialogue;

internal readonly record struct DockStation(DockPermit Permit, float X, float Y, float Scale, float Angle)
{
    internal string Status(int number) => number == Permit.Dock ? "assigned" : (Permit.BusyMask & (1 << (number - 1))) != 0 ? "busy" : "closed";
    internal SKPoint Center(int number)
    {
        float dx = (number - Permit.Dock) * 5.8f * Scale, a = Angle * MathF.PI / 180;
        return new(X + dx * MathF.Cos(a), Y + dx * MathF.Sin(a));
    }
    internal int Hit(SKPoint p)
    {
        for (int i = 1; i <= 6; i++) if ((Center(i) - p).Length <= Scale * 2.5f) return i;
        return 0;
    }

    internal void Draw(SKCanvas canvas)
    {
        using var p = new SKPaint { IsAntialias = true };
        canvas.Save();
        canvas.Translate(X, Y);
        canvas.RotateDegrees(Angle);
        canvas.Scale(Scale / 24);
        canvas.Translate((1 - Permit.Dock) * 139.2f, 0);
        void Plate(float x, float y, float w, float h, uint color)
        {
            p.Color = new SKColor(color);
            canvas.DrawRect(x, y, w, h, p);
        }
        foreach (int sign in new[] { -1, 1 })
        {
            Plate(-95, sign * 89 - 5, 890, 11, 0xff415261);
            for (int i = 0; i < 4; i++)
            {
                float x = i * 218;
                Plate(x - 5, sign * 129 - 52, 10, 104, 0xff82929a);
                for (int j = -3; j <= 3; j++)
                    for (int k = 0; k < 4; k++)
                        Plate(x + 16 * j - 7, sign * (116 + 15 * k) - 6, 14, 13, (j + k) % 2 == 0 ? 0xff224466 : 0xff193855);
            }
        }
        Plate(-88, -53, 872, 106, 0xff243444);
        for (int i = 1; i <= 6; i++)
        {
            canvas.Save();
            canvas.Translate((i - 1) * 139.2f, 0);
            string state = Status(i);
            SKColor tone = state == "assigned" ? DockingView.Mint : state == "busy" ? DockingView.Gold : new SKColor(0xffadbcc9);
            Plate(-64, -77, 128, 154, 0xff485868);
            for (int j = 0; j < 8; j++)
            {
                Plate(-63 + j * 16, -75, 13, 147, j % 2 == 0 ? 0xff778b99 : 0xff657685);
                Plate(-59 + j * 16, -70, 6, 3, 0xffd4f5ff);
            }
            p.Color = new SKColor(0xff111a29); canvas.DrawCircle(0, 0, 62, p);
            for (int j = 0; j < 24; j++)
            {
                p.Color = j % 3 == 0 ? tone : new SKColor(0xff778391);
                canvas.DrawRect(-6, -60, 12, 8, p); canvas.RotateDegrees(15);
            }
            p.Color = state == "assigned" ? new SKColor(0xff001218) : new SKColor(0xff334454);
            canvas.DrawCircle(0, 0, 48, p);
            if (state == "closed")
            {
                for (int j = -3; j <= 3; j++) Plate(-32, j * 10, 64, 6, 0xff596877);
                Plate(-3, -40, 6, 80, 0xff142439);
            }
            else if (state == "busy")
            {
                using var hull = new SKPath();
                hull.MoveTo(0, -46); hull.LineTo(40, 24); hull.LineTo(15, 16); hull.LineTo(0, 34); hull.LineTo(-15, 16); hull.LineTo(-40, 24); hull.Close();
                p.Color = new SKColor(0xffc7ccd2); canvas.DrawPath(hull, p);
                Plate(-8, -20, 16, 28, 0xff132941);
                foreach (int sign in new[] { -1, 1 }) { Plate(sign * 19 - 6, -6, 12, 37, 0xffb37748); Plate(sign * 19 - 5, 29, 10, 5, 0xff87edff); }
            }
            else
            {
                for (int j = 0; j < 3; j++) { Plate(-5, -48, 10, 12, 0xff69ffca); canvas.RotateDegrees(120); }
            }
            canvas.Translate(0, 72); canvas.RotateDegrees(-Angle);
            DockingView.Label(canvas, 0, 0, i.ToString("00"), 22, tone, 46);
            canvas.Restore();
        }
        canvas.Restore();
    }
}
