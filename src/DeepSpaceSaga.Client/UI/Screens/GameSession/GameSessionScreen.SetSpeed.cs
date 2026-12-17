using System.Globalization;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private string? _speedInput;
    private SKRect _speedField;

    internal static FlightRequest? SpeedValue(string input, double maxKmS) =>
        double.TryParse(input, NumberStyles.None, CultureInfo.InvariantCulture, out var mps) && SpeedPlan.Valid(mps, maxKmS)
        ? new(FlightModes.SetSpeed, SpeedMps: mps) : null;

    internal static FlightRequest SpeedPreset(int index, double maxKmS) =>
        new(FlightModes.SetSpeed, SpeedMps: maxKmS * 1000 * index / 4);

    internal void EditSpeed()
    {
        if (PanelEngine?.EngineMotion == null) return;
        CancelManeuverInput();
        _speedInput = "";
    }

    private bool SpeedEditorKey(Key key)
    {
        if (_speedInput == null) return false;
        if (key == Key.Escape) _speedInput = null;
        else if (key is Key.Enter or Key.KeypadEnter) ApplySpeedInput();
        else if (key == Key.Backspace && _speedInput.Length > 0) _speedInput = _speedInput[..^1];
        else if (_speedInput.Length < 10)
        {
            if (key is >= Key.Number0 and <= Key.Number9) _speedInput += key - Key.Number0;
            if (key is >= Key.Keypad0 and <= Key.Keypad9) _speedInput += key - Key.Keypad0;
        }
        return true;
    }

    private void ApplySpeedInput()
    {
        if (PanelEngine?.EngineMotion is not { } limits || _speedInput == null ||
            SpeedValue(_speedInput, limits.MaxSpeedKmS) is not { } request || _flightCard.Pending != null) return;
        _speedInput = null;
        SubmitFlight(request);
    }

    private bool SpeedClick(float x, float y)
    {
        if (_speedInput == null || !_speedField.Contains(x, y)) { _speedInput = null; return false; }
        ApplySpeedInput();
        return true;
    }

    internal SKRect SpeedStripRect => _speedField;

    private void DrawSpeedInput(SKCanvas canvas)
    {
        if (_speedInput == null) return;
        if (!TryNavigationSpeed(out _, out double max))
        {
            _speedInput = null;
            return;
        }
        _speedField = SKRect.Create(_uiViewportW - PanelMargin - FlightPanelWidth, FlightPanelBottom - 30, FlightPanelWidth, 30);
        string label = _speedInput.Length > 0 && SpeedValue(_speedInput, max) == null
            ? string.Format(FlightText("SpeedRange"), max * 1000) : FlightText("Apply");
        MenuStyle.DrawButton(canvas, _speedField, $"{_speedInput}_  {label}",
            ShipControlRect(_speedField).Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal);
    }
}
