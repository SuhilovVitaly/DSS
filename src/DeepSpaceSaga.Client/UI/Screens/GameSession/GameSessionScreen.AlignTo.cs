using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using SkiaSharp;
using System.Globalization;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal static double? ParseAngle(string text) =>
        double.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? BearingPlan.Angle(number) : null;

    internal static (double? Bearing, double? Heading) Arrows(ObjectMotionSnapshot ship, FlightPoint point, ObjectMotionSnapshot? target)
        => (BearingPlan.Toward(ship, target?.X ?? point.X!.Value, target?.Y ?? point.Y!.Value), target?.Direction);

    private void DrawBearingMenu(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        if (_mapPoint is not { } point || FindPlayerShipMotion(world) is not { } ship) return;
        var target = ObservedContact(world, _pointObject);
        var angles = Arrows(ship, point, target);
        MenuStyle.DrawButton(canvas, SKRect.Create(_pointMenu.Left, _pointMenu.Top + 80, 210, 40), FlightText("AlignTo"), ButtonState.Normal);
        string text = _pointObject != null && target == null ? FlightText("TargetLost") :
            angles.Bearing == null ? FlightText("NoBearing") : $"{FlightText("Azimuth")} {angles.Bearing:0.#}°";
        if (angles.Heading != null) text += $" · {FlightText("Heading")} {angles.Heading:0.#}°";
        FlightLine(canvas, text, _pointMenu.Left + 7, _pointMenu.Top + 143, _pointMenu.Width - 14);
    }
}
