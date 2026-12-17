namespace DeepSpaceSaga.Contracts;

/// <summary>Stable command type IDs for the first player ship bridge navigation computer module.</summary>
public static class NavigationComputerCommandTypes
{
    /// <remarks>
    /// Preconditions, enforced authoritatively by SimulationEngine.TryStartNavigationCommand:
    /// target must be a Station; distance &lt; the command definition's rangeKm (200 by
    /// default); ship speed and direction must already match the station's.
    /// </remarks>
    public const string Dock = "navigation.dock";

    /// <summary>Release the player ship from its current station without changing its motion.</summary>
    public const string Undock = "navigation.undock";

    public const string StationsList = "navigation.stationsList";
}
