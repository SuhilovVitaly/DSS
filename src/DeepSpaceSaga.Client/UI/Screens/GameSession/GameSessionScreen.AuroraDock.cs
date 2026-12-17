using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

public sealed partial class GameSessionScreen
{
    internal readonly record struct DockHint(string Key, string? Command = null);
    internal string? TutorialSettingsPath { get; init; }
    private DockingTutorial? _dockTutorial;
    internal DockingTutorial? ActiveDockTutorial { get; private set; }

    private void PrepareDockTutorial()
    {
        var snapshot = _buffer.Latest?.Snapshot;
        if (snapshot?.DemoCampaign is not { Survey: not null, Aurora: { Phase: "rescued" or "freeport", StationId: { } id } })
            return;
        _dockTutorial ??= new(TutorialSettingsPath);
        _dockTutorial.Activate(snapshot.Objects.FirstOrDefault(o => o.ObjectId == id));
    }

    private static bool TeachingDock(AuthoritativeSnapshot? snapshot) =>
        snapshot?.DemoCampaign?.Aurora is { Phase: "rescued", ArrivalReached: true };

    private DockHint? CurrentDockHint(AuthoritativeSnapshot? snapshot)
    {
        if (snapshot?.DemoCampaign?.Aurora is not { StationId: { } station } chapter ||
            snapshot.ActiveDialogue != null || FindPlayerShipMotion(snapshot) is not { IsDocked: false, IsDestroyed: false } ship)
            return null;
        bool selected = _selectedObjectId == station;
        if (chapter.Phase == "freeport")
        {
            if (chapter.AutoDock) return new("Running");
            return selected ? new("Auto", NavigationComputerCommandTypes.Dock) : null;
        }
        if (chapter.Phase != "rescued" || snapshot.DemoCampaign.Survey?.StationSignal is not { } port) return null;
        if (!chapter.ArrivalReached)
        {
            if (snapshot.RescueShuttle is { HasThrust: false } shuttle && shuttle.ShipId == ship.ObjectId)
                return null;
            return new(snapshot.CurrentSpeed == SimulationSpeed.Speed4 ? "Cruise" : "Approach");
        }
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

    private SKRect DockTarget(DockHint hint)
    {
        if (hint.Command != null)
        {
            foreach (var button in _commandsPanel.AllCommandButtons)
                if (button.CommandTypeId == hint.Command) return button.Rect;
        }
        if (hint.Key is "Resume" or "Approach")
        {
            var speed = hint.Key == "Approach" ? SimulationSpeed.Speed4 : SimulationSpeed.Speed1;
            return _speedButtonRects[Array.IndexOf(_renderedSpeedValues, speed)];
        }
        if (hint.Key is "Select" or "Return" && !OpeningStationLabel.IsEmpty)
            return new(OpeningStationLabel.Left / _uiScale, OpeningStationLabel.Top / _uiScale,
                OpeningStationLabel.Right / _uiScale, OpeningStationLabel.Bottom / _uiScale);
        return SKRect.Empty;
    }
}
