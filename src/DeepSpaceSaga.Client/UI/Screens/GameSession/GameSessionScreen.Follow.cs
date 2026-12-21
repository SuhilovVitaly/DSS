using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Client.UI.Controls;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    private (string Target, FlightRequest Request)? _fallback;
    private SKRect _offerBounds;

    internal static FlightRequest? Fallback(string? error, FlightRequest request) =>
        error == "no_heading" && request.Mode == FlightModes.Follow ? request with { Mode = FlightModes.KeepDistance } : null;

    internal static FlightPoint? AftMarker(AuthoritativeSnapshot world) =>
        world.Flight is { Status: FlightStatus.Running, Request.Mode: FlightModes.Follow, LeaderHeading: double a, Request.DistanceKm: double km } s &&
        ObservedContact(world, s.TargetId) is { } t ? FormationPlan.Astern(t, a, km) : null;

    private void DrawAstern(SKCanvas canvas, int w, int h)
    {
        if (_buffer.Latest?.Snapshot is { } world && AftMarker(world) is { } p)
            DrawNavigationTargetMarker(canvas, p.X!.Value, p.Y!.Value, w, h);
    }

    internal static string FormationDetail(FlightState s) => FlightText(s.Correcting ? "Joining" : "Holding") + " · " +
        string.Format(FlightText("AftError"), s.Request.DistanceKm, s.ErrorKm);

    internal static SKRect EscortBounds(SKRect card, SKRect limit, SKRect actions)
    {
        float top = limit.IsEmpty ? card.Top : limit.Top;
        if (!actions.IsEmpty) top = Math.Min(top, actions.Top);
        return SKRect.Create(card.Left, top - 35, card.Width, 33);
    }

    private SKRect DrawEscortSummary(SKCanvas canvas, AuthoritativeSnapshot world, SKRect anchor, SKRect suspended)
    {
        _offerBounds = SKRect.Empty;
        if (_flightCard.Draft != null) return SKRect.Empty;
        var r = EscortBounds(anchor, _limitRect, suspended);
        if (_fallback is { } old && Fallback(_flightCard.Error, old.Request) != null)
        {
            _offerBounds = r;
            MenuStyle.DrawButton(canvas, r, FlightText("NoHeading"), ButtonState.Normal);
        }
        else if (world.Flight is { Status: FlightStatus.Running, Request.Mode: FlightModes.Follow or FlightModes.KeepDistance or FlightModes.OrbitObject } order &&
            ObservedContact(world, order.TargetId) is { } t && FindPlayerShipMotion(world) is { } p)
        {
            using var bg = new SKPaint { Color = new SKColor(12, 31, 44, 245) };
            canvas.DrawRect(r, bg);
            FlightLine(canvas, string.Format(FlightText("EscortLive"), ArrivalPlan.Range(p, t.X, t.Y),
                ResidualMps(order), order.Request.DistanceKm), r.Left + 6, r.Top + 22, r.Width - 12);
        }
        else return SKRect.Empty;
        return r;
    }
}
