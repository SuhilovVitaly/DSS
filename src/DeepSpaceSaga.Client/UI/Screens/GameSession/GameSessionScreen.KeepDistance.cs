using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private bool _escortOpen;
    internal static readonly string[] EscortOptions = [FlightModes.KeepDistance, FlightModes.Follow, FlightModes.OrbitObject];

    private void EditEscort(string mode, string target)
    {
        NumberEdit(value =>
        {
            if (value <= 0 || _flightCard.Pending != null) return false;
            SubmitFlight(new(mode, DistanceKm: value), target);
            return true;
        }, FlightText(mode) + " · " + FlightText("RangeInput"));
    }

    private void DrawNumberPrompt(SKCanvas canvas)
    {
        if (_numberInput == null || _numberTitle == null) return;
        float x = _uiViewportW / 2 - 184, y = _uiViewportH / 2 - 40;
        using var bg = new SKPaint { Color = new SKColor(9, 22, 32, 249) };
        canvas.DrawRoundRect(SKRect.Create(x, y, 368, 80), 5, 5, bg);
        canvas.DrawText(_numberTitle + "   " + _numberInput + "_", x + 10, y + 30, _panelTextPaint);
        canvas.DrawText(FlightText("NumberHint"), x + 10, y + 60, _panelTextPaint);
    }

    internal static string RangeText(FlightState s) => string.Format(FlightText("RangeError"), s.Request.DistanceKm, s.ErrorKm);
    internal static string EscortDetail(FlightState s) => FlightText(s.Correcting ? "Correcting" : "Holding") + " · " + RangeText(s);

    internal static (double X, double Y, double Inner, double Outer)? RangeBand(AuthoritativeSnapshot world, ObjectMotionSnapshot? displayed = null)
    {
        if (world.Flight is not { Status: FlightStatus.Running, Request.Mode: FlightModes.KeepDistance or FlightModes.OrbitObject, Request.DistanceKm: double d } s ||
            ObservedContact(world, s.TargetId) is not { } t) return null;
        if (displayed != null && displayed.ObjectId == t.ObjectId) t = displayed;
        double tolerance = RangePlan.Tolerance(d);
        return (t.X, t.Y, Math.Max(0, d - tolerance), d + tolerance);
    }

    private void DrawRange(SKCanvas canvas, int w, int h)
    {
        if (_mapPresentationSnapshot is not { Flight.Request.Mode: FlightModes.KeepDistance or FlightModes.OrbitObject } world ||
            RangeBand(world, DrawnContact(world.Flight.TargetId)) is not { } band) return;
        var (x, y) = _camera.WorldToScreen(band.X, band.Y, w, h);
        using var line = new SKPaint { Style = SKPaintStyle.Stroke, IsAntialias = true, Color = new SKColor(80, 220, 198, 165), StrokeWidth = 1.5f };
        foreach (double km in new[] { band.Inner, band.Outer })
        {
            float radius = (float)(km * 10 * _camera.PixelsPerWorldUnit);
            if (float.IsFinite(radius)) canvas.DrawCircle((float)x, (float)y, radius, line);
        }
    }
}
