using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;
using System.Globalization;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private SKRect _headingField;
    private string? _angleInput;

    internal static double? ParseAngle(string text) =>
        double.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? BearingPlan.Angle(number) : null;

    private bool HeadingClick(float x, float y)
    {
        if (!_headingField.Contains(x, y)) { _angleInput = null; return false; }
        CancelManeuverInput();
        _speedInput = null;
        _angleInput = "";
        return true;
    }

    private bool AngleKey(Key key)
    {
        if (_angleInput == null) return false;
        if (key == Key.Escape) _angleInput = null;
        else if (key is Key.Enter or Key.KeypadEnter)
        {
            if (ParseAngle(_angleInput) is double angle)
            {
                SubmitFlight(new(FlightModes.AlignTo, HeadingDeg: angle));
                _angleInput = null;
            }
        }
        else if (key == Key.Backspace && _angleInput.Length > 0) _angleInput = _angleInput[..^1];
        else if (_angleInput.Length < 6)
        {
            if (key is >= Key.Number0 and <= Key.Number9) _angleInput += key - Key.Number0;
            if (key is >= Key.Keypad0 and <= Key.Keypad9) _angleInput += key - Key.Keypad0;
            if (key == Key.Minus) _angleInput += "-";
        }
        return true;
    }

    private void DrawHeading(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        _headingField = SKRect.Empty;
        if (_speedStrip.IsEmpty || FindPlayerShipMotion(world) is not { } ship) { _angleInput = null; return; }
        _headingField = SKRect.Create(_speedStrip.Right - 78, _speedStrip.Bottom - 31, 74, 28);
        var label = _angleInput == null ? $"↑ {ship.Direction:0}°" : _angleInput + "_°";
        MenuStyle.DrawButton(canvas, _headingField, label, ButtonState.Normal);
        if (_angleInput != null)
            canvas.DrawText(FlightText(_angleInput.Length > 0 && ParseAngle(_angleInput) == null ? "AngleRange" : "Angle"),
                _headingField.Left - 130, _headingField.Bottom + 20, _panelTextPaint);
    }

    internal static (double? Bearing, double? Heading) Arrows(ObjectMotionSnapshot ship, FlightPoint point, ObjectMotionSnapshot? target)
        => (BearingPlan.Toward(ship, target?.X ?? point.X!.Value, target?.Y ?? point.Y!.Value), target?.Direction);

    private void DrawBearingMenu(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        if (_mapPoint is not { } point || FindPlayerShipMotion(world) is not { } ship) return;
        var target = world.Objects.FirstOrDefault(o => o.ObjectId == _pointObject && !o.IsDestroyed);
        var angles = Arrows(ship, point, target);
        MenuStyle.DrawButton(canvas, SKRect.Create(_pointMenu.Left, _pointMenu.Top + 80, 210, 40), FlightText("AlignTo"), ButtonState.Normal);
        string text = _pointObject != null && target == null ? FlightText("TargetLost") :
            angles.Bearing == null ? FlightText("NoBearing") : $"↗ {angles.Bearing:0.#}°";
        if (angles.Heading != null) text += $"   → {angles.Heading:0.#}°";
        canvas.DrawText(text, _pointMenu.Left + 7, _pointMenu.Top + 143, _panelTextPaint);
    }
}
