using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private SKRect _quoteBounds, _helpBounds, _continueBounds;
    internal static FlightRequest ToggleHelp(FlightRequest draft, bool slow) => slow ?
        draft with { SlowOnArrival = !draft.SlowOnArrival } : draft with { PauseInZone = !draft.PauseInZone };

    internal static string? PaceReason(AuthoritativeSnapshot? world)
    {
        if (world?.ActiveDialogue != null || world?.DemoCampaign?.PendingSensorReport != null ||
            LockedByEncounter(world?.DemoCampaign?.WorldEncounter)) return null;
        return (world?.CurrentSpeed, world?.Flight?.TimeReason) switch
        {
            (SimulationSpeed.Speed0, "TimeFailure" or "TimeZone") => world.Flight.TimeReason,
            (SimulationSpeed.Speed1, "TimeSlow") => "TimeSlow",
            _ => null
        };
    }

    private bool ArrivalClick(float x, float y)
    {
        if (_mapPoint != null) return false;
        if (_quoteBounds.Contains(x, y)) return true;
        if (!_helpBounds.Contains(x, y)) return false;
        if (_flightCard.Draft is { } draft && _flightCard.Pending == null)
            _flightCard.Draft = ToggleHelp(draft, x < _helpBounds.MidX);
        else if (_continueBounds.Contains(x, y) && _buffer.Latest?.Snapshot is { CurrentSpeed: SimulationSpeed.Speed0 } world && PaceReason(world) != null)
            ApplySpeed(SimulationSpeed.Speed1);
        return true;
    }

    private void DrawTimeToggles(SKCanvas canvas, FlightRequest draft, SKRect b)
    {
        void Toggle(string label, bool on, float x) => MenuStyle.DrawButton(canvas, SKRect.Create(x, b.Top, b.Width / 2 - 1, 34),
                FlightText(label) + " · " + FlightText(on ? "TimeOn" : "TimeOff"), on ? ButtonState.Hovered : ButtonState.Normal);
        Toggle("SlowToggle", draft.SlowOnArrival, b.Left);
        Toggle("ZoneToggle", draft.PauseInZone, b.MidX);
    }

    private void DrawArrivalHelp(SKCanvas canvas, AuthoritativeSnapshot world)
    {
        _helpBounds = _continueBounds = SKRect.Empty;
        if (_proposal != null) return;
        if (_flightCard.Draft is { } draft)
        {
            var b = _helpBounds = SKRect.Create(_draftBounds.Left, _draftBounds.Bottom + 38, _draftBounds.Width, 34);
            DrawTimeToggles(canvas, draft, b);
            return;
        }
        if (PaceReason(world) is not { } reason || FindPlayerShipMotion(world) is not { } ship) return;
        float width = Math.Min(420, _uiViewportW - 16);
        var r = _helpBounds = SKRect.Create((_uiViewportW - width) / 2, Math.Max(6, _quoteBounds.Bottom + 3), width, 54);
        using var bg = new SKPaint { Color = new SKColor(12, 31, 44, 246) };
        canvas.DrawRoundRect(r, 4, 4, bg);
        canvas.DrawText(FlightText(reason), r.Left + 6, r.Top + 20, _panelTextPaint);
        canvas.DrawText(string.Format(FlightText("TimeVector"), ship.SpeedKmS * 1000), r.Left + 6, r.Top + 42, _panelTextPaint);
        if (world.CurrentSpeed == SimulationSpeed.Speed0)
        {
            _continueBounds = SKRect.Create(r.Right - 145, r.Top + 4, 141, 46);
            MenuStyle.DrawButton(canvas, _continueBounds, FlightText("TimeContinue"), ButtonState.Normal);
        }
    }
}
