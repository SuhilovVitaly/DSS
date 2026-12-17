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
    private SKRect _speedStrip, _speedField;
    private readonly SKRect[] _presets = new SKRect[5];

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
        if (!_speedStrip.Contains(x, y)) { _speedInput = null; return false; }
        if (_speedField.Contains(x, y))
        {
            if (_speedInput == null) EditSpeed();
            else ApplySpeedInput();
            return true;
        }
        for (int i = 0; i < _presets.Length; i++)
            if (_presets[i].Contains(x, y) && PanelEngine?.EngineMotion is { } limits)
            {
                _speedInput = null;
                SubmitFlight(SpeedPreset(i, limits.MaxSpeedKmS));
                break;
            }
        return true;
    }

    internal SKRect SpeedStripRect => _speedStrip;

    private void DrawSpeedStrip(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        if (PanelEngine is not { EngineMotion: { AccelerationKmS2: > 0, MaxSpeedKmS: > 0 } limits } module ||
            !ManeuverEngineReady(module) || world.ActiveDialogue != null ||
            FindPlayerShipMotion(world) is not { IsDocked: false, IsDestroyed: false } player)
        {
            _speedInput = null;
            return;
        }
        float width = Math.Min(460, Math.Max(296, _uiViewportW - 2 * (Controls.CommandsPanel.PanelWidth + PanelMargin)));
        _speedStrip = SpeedBounds(_uiViewportW, ComputeScaleSpeedRowY(), width);
        float x = _speedStrip.Left, y = _speedStrip.Top;
        using var bg = new SKPaint { Color = new SKColor(9, 22, 32, 235) };
        canvas.DrawRoundRect(_speedStrip, 5, 5, bg);
        _speedField = SKRect.Create(x + 4, y + 4, width * .46f - 6, 30);
        void Button(SKRect rect, string text) => MenuStyle.DrawButton(canvas, rect, text,
            rect.Contains(_uiMouseX, _uiMouseY) ? ButtonState.Hovered : ButtonState.Normal);
        Button(_speedField, _speedInput == null ? FlightText("SetSpeed") : $"{_speedInput}_  {FlightText("Apply")}");
        double max = limits.MaxSpeedKmS;
        var speed = world.Flight is { Status: FlightStatus.Running, PilotTargetMps: double target }
            ? $"{player.SpeedKmS * 1000:0} → {target:0}" : $"{player.SpeedKmS * 1000:0} / {max * 1000:0}";
        canvas.DrawText($"{speed} {FlightText("Mps")}", _speedField.Right + 8, y + 24, _panelTextPaint);
        for (int i = 0; i < 5; i++)
        {
            float w = (width - 8) / 5;
            _presets[i] = SKRect.Create(x + 5 + i * w, y + 38, w - 2, 34);
            Button(_presets[i], i == 0 ? FlightText("Stop") : i == 4 ? FlightText("Max") : $"{i * 25}%");
        }
        var plan = SpeedPlan.Create(player.SpeedKmS, 0, max, limits.AccelerationKmS2, limits.AccelerationKmS2);
        var text = _speedInput is { Length: > 0 } input && SpeedValue(input, max) == null
            ? string.Format(FlightText("SpeedRange"), max * 1000)
            : string.Format(FlightText("BrakePath"), plan.DistanceKm, plan.DurationMs / 1000);
        FlightLine(canvas, text, x + 8, y + 94, width - 90);
    }
}
