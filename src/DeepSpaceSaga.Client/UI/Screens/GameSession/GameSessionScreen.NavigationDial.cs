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
        using var paint = new SKPaint { IsAntialias = true, Typeface = _panelTextPaint.Typeface, TextAlign = SKTextAlign.Center };
        using var restore = new SKAutoCanvasRestore(canvas, true);
        canvas.Translate(dial.MidX, dial.MidY);
        canvas.Scale(dial.Width / 164f);

        void Disc(float radius, SKColor color)
        {
            paint.Color = color;
            canvas.DrawCircle(0, 0, radius, paint);
        }

        Disc(82, focused ? TabletopStyle.Gold : TabletopStyle.Edge);
        Disc(80, TabletopStyle.Steel);
        Disc(72, TabletopStyle.Secondary);
        Disc(71, TabletopStyle.Inset);
        Disc(39, TabletopStyle.Background);

        bool compact = dial.Width < 110;
        int divisions = speed ? (compact ? 20 : 40) : (compact ? 24 : 72);
        int majorEvery = divisions / (speed ? 4 : 12);
        using (new SKAutoCanvasRestore(canvas, true))
        {
            if (speed) canvas.RotateDegrees((float)-SpeedHalfArc);
            float step = (speed ? (float)(2 * SpeedHalfArc) : 360) / divisions;
            for (int i = 0; i < divisions + (speed ? 1 : 0); i++)
            {
                bool major = i % majorEvery == 0;
                paint.Color = major ? TabletopStyle.Ink : TabletopStyle.Secondary;
                paint.StrokeWidth = major ? 2 : 1;
                canvas.DrawLine(0, -70, 0, major ? -61 : -66, paint);
                canvas.RotateDegrees(step);
            }
        }
        if (changing)
        {
            paint.Style = SKPaintStyle.Stroke;
            paint.StrokeWidth = 2;
            paint.Color = TabletopStyle.Gold;
            canvas.DrawArc(new(-71, -71, 71, 71), (float)currentAngle - 90, (float)sweep, false, paint);
            paint.Style = SKPaintStyle.Fill;
        }

        // Opposite pointers meet at the ring even when the two values coincide.
        using var pointer = new SKPath();
        void Pointer(double heading, float outer, SKColor color)
        {
            using var rotation = new SKAutoCanvasRestore(canvas, true);
            canvas.RotateDegrees((float)heading);
            pointer.Reset();
            pointer.MoveTo(-6, outer);
            pointer.LineTo(0, -71);
            pointer.LineTo(6, outer);
            pointer.Close();
            paint.Color = color;
            canvas.DrawPath(pointer, paint);
        }
        Pointer(targetAngle, -80, TabletopStyle.Gold);
        Pointer(currentAngle, -60, TabletopStyle.Ink);

        if (speed)
        {
            paint.Color = TabletopStyle.Secondary;
            paint.TextSize = compact ? 15 : 12;
            canvas.DrawText(FlightText("Mps"), 0, 60, paint);
            if (!compact)
            {
                paint.TextSize = 11;
                canvas.DrawText(FlightText("SliderMin"), -36, 40, paint);
                canvas.DrawText("25", -47, -15, paint);
                canvas.DrawText("50%", 0, -46, paint);
                canvas.DrawText("75", 47, -15, paint);
                canvas.DrawText(FlightText("SliderMax"), 36, 40, paint);
            }
        }
        else if (!compact)
        {
            paint.Color = TabletopStyle.Secondary;
            paint.TextSize = 11;
            canvas.DrawText("0", 0, -46, paint);
            canvas.DrawText("90", 50, 4, paint);
            canvas.DrawText("180", 0, 54, paint);
            canvas.DrawText("270", -50, 4, paint);
        }
        void Readout(string value, float y, float size, SKColor color)
        {
            paint.Color = color;
            paint.TextSize = size;
            paint.TextScaleX = 1;
            paint.TextScaleX = Math.Min(1, 72 / paint.MeasureText(value));
            canvas.DrawText(value, 0, y, paint);
        }
        Readout(currentLabel, changing ? -1 : 7, 20, TabletopStyle.Ink);
        if (changing) Readout(targetLabel, 19, 15, TabletopStyle.Gold);
    }
}
