using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession.Controls;

// Column order in navigation-amber.png. The first twelve follow the dashboard from left to right.
internal enum NavigationIcon
{
    Stop, MatchSpeed, FullSpeed, HoldSpeed,
    Approach, Intercept, Rendezvous, Cancel,
    Left, MatchCourse, Right, HoldCourse,
    Route, Escort, MatchVelocity, Dock, Brake, Accelerate, SetSpeed
}

internal static class NavigationButtons
{
    private const int Tile = 64;
    private static readonly SKBitmap? Atlas = ObjectInfoPanel.LoadImage(
        Path.Combine(AppContext.BaseDirectory, "Skins", "tabletop", "assets", "ui", "navigation-amber.png"));
    private static readonly SKPaint Sampling = new() { FilterQuality = SKFilterQuality.Low, IsAntialias = true };

    internal static NavigationIcon? ForCommand(string command) => command switch
    {
        FlightModes.Route => NavigationIcon.Route,
        FlightModes.Intercept => NavigationIcon.Intercept,
        "Escort" => NavigationIcon.Escort,
        FlightModes.MatchVelocity => NavigationIcon.MatchVelocity,
        NavigationComputerCommandTypes.Dock => NavigationIcon.Dock,
        ShipEngineCommandTypes.TurnLeftStep => NavigationIcon.Left,
        ShipEngineCommandTypes.TurnRightStep => NavigationIcon.Right,
        ShipEngineCommandTypes.Brake => NavigationIcon.Brake,
        ShipEngineCommandTypes.Accelerate => NavigationIcon.Accelerate,
        FlightModes.SetSpeed => NavigationIcon.SetSpeed,
        ShipEngineCommandTypes.SpeedSynchronization => NavigationIcon.MatchSpeed,
        ShipEngineCommandTypes.DirectionSynchronization => NavigationIcon.MatchCourse,
        _ => null
    };

    internal static bool TryDraw(SKCanvas canvas, SKRect rect, NavigationIcon icon, ButtonState state, bool active = false)
    {
        if (Atlas == null) return false;
        int row = state switch
        {
            ButtonState.Disabled => 4,
            ButtonState.Pressed => 2,
            _ when active => 3,
            ButtonState.Hovered => 1,
            _ => 0
        };
        var source = SKRect.Create((int)icon * Tile, row * Tile, Tile, Tile);
        canvas.DrawBitmap(Atlas, source, rect, Sampling);
        return true;
    }
}
