using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal readonly record struct DockHint(string Key, string? Command = null);

    private static bool TeachingDock(AuthoritativeSnapshot? snapshot) =>
        snapshot?.DemoCampaign?.Aurora is { Phase: "rescued", ArrivalReached: true };

    private DockHint? CurrentDockHint(AuthoritativeSnapshot? snapshot)
    {
        if (snapshot?.DemoCampaign?.Aurora is not { StationId: { } station } chapter ||
            snapshot.ActiveDialogue != null || FindPlayerShipMotion(snapshot) is not { IsDocked: false } ship)
            return null;
        bool selected = _selectedObjectId == station;
        if (chapter.Phase == "freeport")
        {
            if (chapter.AutoDock) return new("Running");
            return selected ? new("Auto", NavigationComputerCommandTypes.Dock) : null;
        }
        if (!TeachingDock(snapshot) || snapshot.DemoCampaign.Survey?.StationSignal is not { } port) return null;
        return ManualDockHint(ship, double.Hypot(ship.X - port.X, ship.Y - port.Y) / 10,
            selected, snapshot.CurrentSpeed);
    }

    internal static DockHint ManualDockHint(ObjectMotionSnapshot ship, double distanceKm, bool selected, SimulationSpeed speed)
    {
        if (distanceKm > 200 + 1e-9) return new("Return");
        if (ship.ActiveEngineCommandType is ShipEngineCommandTypes.SpeedSynchronization or ShipEngineCommandTypes.DirectionSynchronization)
            return new(speed == SimulationSpeed.Speed0 ? "Resume" : "Wait");
        if (!selected) return new("Select");
        if (ship.SpeedKmS > 1e-6) return new("Speed", ShipEngineCommandTypes.SpeedSynchronization);
        if (Math.Abs((ship.Direction + 540) % 360 - 180) > 1e-6)
            return new("Direction", ShipEngineCommandTypes.DirectionSynchronization);
        return new("Request", NavigationComputerCommandTypes.Dock);
    }

    private void DrawDockHint(SKCanvas canvas, DockHint hint)
    {
        float width = Math.Min(570, _uiViewportW - 32);
        if (width < 100) return;
        using var paint = new SKPaint
        {
            Color = TacticalMapPalette.Target, IsAntialias = true, TextSize = 15,
            TextAlign = SKTextAlign.Center, Typeface = MenuStyle.TextStatus.Typeface
        };
        var lines = ControlText.Wrap(Localization.Get("Aurora.Dock." + hint.Key), width - 28, paint);
        float left = (_uiViewportW - width) / 2;
        var box = SKRect.Create(left, 112, width, 16 + 21 * lines.Length);
        TabletopStyle.Panel(canvas, box);
        for (int i = 0; i < lines.Length; ++i)
            canvas.DrawText(lines[i], box.MidX, box.Top + 24 + i * 21, paint);
    }
}
