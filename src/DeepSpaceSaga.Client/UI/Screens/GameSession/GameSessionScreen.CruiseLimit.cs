using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;
using Silk.NET.Input;
using System.Globalization;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private string? _numberInput;
    private Func<double, bool>? _acceptNumber;
    private SKRect _limitRect;
    private bool _percent;

    private string? _numberTitle;
    private void NumberEdit(Func<double, bool> apply, string? title = null)
    {
        CancelManeuverInput();
        _angleInput = _speedInput = null;
        _numberInput = "";
        _acceptNumber = apply;
        _numberTitle = title;
    }

    private bool NumberKey(Key key)
    {
        if (_numberInput == null) return false;
        if (key == Key.Escape) _numberInput = null;
        else if (key is Key.Enter or Key.KeypadEnter)
        {
            if (double.TryParse(_numberInput, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value) &&
                _acceptNumber?.Invoke(value) == true) _numberInput = null;
        }
        else if (key == Key.Backspace && _numberInput.Length > 0) _numberInput = _numberInput[..^1];
        else if (_numberInput.Length < 9)
        {
            if (key is >= Key.Number0 and <= Key.Number9) _numberInput += key - Key.Number0;
            if (key is >= Key.Keypad0 and <= Key.Keypad9) _numberInput += key - Key.Keypad0;
            if (key is Key.Comma or Key.Period or Key.KeypadDecimal && !_numberInput.Contains('.')) _numberInput += ".";
        }
        return true;
    }

    internal static FlightRequest? LimitEdit(FlightRequest source, string? activeId, double? value, bool percent)
    {
        var changed = source with { LimitPercent = percent ? value : null, LimitMps = percent ? null : value };
        if (!CruiseLimit.Automatic(source) || CruiseLimit.Resolve(changed, 1) == null) return null;
        return activeId == null ? changed : new(FlightModes.EditLimit, ExpectedId: activeId,
            LimitMps: changed.LimitMps, LimitPercent: changed.LimitPercent);
    }

    private bool LimitClick(float x, float y)
    {
        _numberInput = null;
        if (!_limitRect.Contains(x, y)) return false;
        string? id = _flightCard.Draft == null ? _flightCard.Active?.Id : null;
        var source = _flightCard.Draft ?? _flightCard.Active?.Request;
        if (source == null || !CruiseLimit.Automatic(source)) return true;
        bool Apply(double? value)
        {
            if (_flightCard.Pending != null || LimitEdit(source, id, value, _percent) is not { } change) return false;
            if (id == null)
            {
                if (_flightCard.Draft != source) return false;
                _flightCard.Draft = change;
            }
            else SubmitFlight(change);
            return true;
        }
        float scale = _flightCard.Draft == null ? _shipControlsTransform.ScaleX : 1;
        if (x >= _limitRect.Right - 60 * scale) Apply(null);
        else { _percent = x >= _limitRect.Right - 110 * scale; NumberEdit(value => Apply(value)); }
        return true;
    }

    private void DrawLimit(SKCanvas canvas)
    {
        _limitRect = SKRect.Empty;
        var source = _flightCard.Draft ?? (_flightCard.Active is { Status: FlightStatus.Running or FlightStatus.Paused } active ? active.Request : null);
        if (source == null || PanelEngine?.EngineMotion is not { } limits) return;
        var anchor = _flightCard.Draft == null ? _flightBounds : _draftBounds;
        if (anchor.IsEmpty || (!CruiseLimit.Automatic(source) && !CruiseLimit.FixedPass(source))) return;
        var r = _limitRect = SKRect.Create(anchor.Left, _flightCard.Draft == null ? anchor.Top - 36 : anchor.Bottom + 2, anchor.Width, 34);
        using var bg = new SKPaint { Color = new SKColor(12, 31, 44, 246) };
        canvas.DrawRect(r, bg);
        if (CruiseLimit.FixedPass(source))
        {
            canvas.DrawText(FlightText("FixedPass"), r.Left + 5, r.Top + 23, _panelTextPaint);
            return;
        }
        double? cap = CruiseLimit.Resolve(source, limits.MaxSpeedKmS);
        string label = string.Format(FlightText("CapValue"), cap * 1000);
        if (_numberInput != null && _numberTitle == null)
            label = _numberInput + "_ " + FlightText(_percent ? "Percent" : "Mps");
        MenuStyle.DrawButton(canvas, SKRect.Create(r.Left, r.Top, r.Width - 112, 34), label, ButtonState.Normal);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.Right - 110, r.Top, 48, 34), "%", ButtonState.Normal);
        MenuStyle.DrawButton(canvas, SKRect.Create(r.Right - 60, r.Top, 60, 34), FlightText("Max"), ButtonState.Normal);
    }
}
