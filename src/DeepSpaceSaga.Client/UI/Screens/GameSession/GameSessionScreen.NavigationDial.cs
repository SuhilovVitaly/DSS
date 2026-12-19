using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private const double SpeedHalfArc = 135;

    private static bool DialHit(SKRect dial, float x, float y) =>
        !dial.IsEmpty && double.Hypot(x - dial.MidX, y - dial.MidY) <= dial.Width / 2;

    // Dragging beyond the rim allows finer aiming. The centre has no bearing.
    private static double? DialAngle(SKRect dial, float x, float y)
    {
        float dx = x - dial.MidX, dy = y - dial.MidY;
        return dial.IsEmpty || dx * dx + dy * dy < 25 ? null : ArrivalPlan.Bearing(dx, dy);
    }

    private void DrawNavigationDial(SKCanvas canvas, SKRect dial, NavigationDrag axis,
        double currentAngle, double targetAngle, string currentLabel, string targetLabel)
    {
        bool speed = axis == NavigationDrag.Speed;
        bool focused = _flightCard.Pending == null &&
            (_navigationDrag == axis || DialHit(dial, _uiMouseX, _uiMouseY));
        // Speed has two end stops, so only heading can wrap around the dial.
        double sweep = speed ? targetAngle - currentAngle : ArrivalPlan.Delta(currentAngle, targetAngle);
        bool changing = Math.Abs(sweep) > 1e-8;
        using var paint = new SKPaint { IsAntialias = true };
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.Translate(dial.MidX, dial.MidY);
        canvas.Scale(dial.Width / 126f);
        var color = speed ? NavigationBlue : TabletopStyle.Success;
        void Disc(float radius, SKColor fill)
        {
            paint.Color = fill;
            canvas.DrawCircle(0, 0, radius, paint);
        }

        Disc(64, TabletopStyle.Edge);
        Disc(62, focused ? NavigationGold : new(76, 89, 103));
        Disc(60, TabletopStyle.Background);
        Disc(58, new(29, 39, 50));
        Disc(50, TabletopStyle.Background);
        float start = speed ? (float)-SpeedHalfArc : 0;
        paint.Style = SKPaintStyle.Stroke;
        paint.Color = color;
        paint.StrokeWidth = 5;
        canvas.DrawArc(new(-54, -54, 54, 54), start - 90, (float)currentAngle - start, false, paint);
        paint.Style = SKPaintStyle.Fill;

        int n = speed ? 60 : 72;
        using (new SKAutoCanvasRestore(canvas, true))
        {
            canvas.RotateDegrees(start);
            for (int i = 0; i < n + (speed ? 1 : 0); i++)
            {
                bool major = i % (speed ? 5 : 9) == 0;
                paint.Color = major ? TabletopStyle.Ink : TabletopStyle.Secondary;
                paint.StrokeWidth = major ? 1.6f : 1;
                canvas.DrawLine(0, -57, 0, major ? -49 : -53, paint);
                canvas.RotateDegrees((speed ? 270f : 360f) / n);
            }
        }
        var compass = FlightText("Cardinal");
        for (int i = 0; i < (speed ? 5 : 4); i++)
        {
            float angle = (start + i * (speed ? 67.5f : 90)) * MathF.PI / 180;
            string tick = speed ? (i * 25).ToString() : compass[i].ToString();
            DashboardText(canvas, paint, tick, 41 * MathF.Sin(angle), -41 * MathF.Cos(angle),
                10, 24, TabletopStyle.Secondary, SKTextAlign.Center);
        }

        using var pointer = new SKPath();
        void Pointer(double heading, float outer, SKColor ink)
        {
            using var rotation = new SKAutoCanvasRestore(canvas, true);
            canvas.RotateDegrees((float)heading);
            pointer.Reset();
            pointer.MoveTo(-5, outer);
            pointer.LineTo(0, -56);
            pointer.LineTo(5, outer);
            pointer.Close();
            paint.Color = ink;
            canvas.DrawPath(pointer, paint);
        }
        // A pilot setpoint always takes precedence over the selected contact's reference.
        if (changing || _navigationDrag == axis) Pointer(targetAngle, -66, NavigationGold);
        else if (SelectedNavigationMotion() is { } contact)
        {
            if (!speed) Pointer(CourseOf(contact), -66, NavigationGold);
            else if (PanelEngine?.EngineMotion is { } motor && contact.SpeedKmS <= motor.MaxSpeedKmS)
                Pointer((2 * contact.SpeedKmS / motor.MaxSpeedKmS - 1) * SpeedHalfArc, -66, NavigationGold);
        }
        Pointer(currentAngle, -46, TabletopStyle.Ink);
        DashboardText(canvas, paint, currentLabel, 0, -3, speed ? 18 : 23, 69, TabletopStyle.Ink, SKTextAlign.Center);
        string unit = speed ? FlightText("Mps") : FlightText("Heading").ToUpperInvariant();
        DashboardText(canvas, paint, changing ? targetLabel : unit, 0, 16, changing ? 13 : 11,
            62, changing ? NavigationGold : color, SKTextAlign.Center);
        if (speed)
            DashboardText(canvas, paint, $"{CurrentSpeedFraction * 100:0}%", 0, 50, 11, 45, TabletopStyle.Secondary, SKTextAlign.Center);
    }
}
