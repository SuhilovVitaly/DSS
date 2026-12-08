using System.Globalization;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Controls;

public static class GameTimeDisplay
{
    public static string Minutes(long? gameTimeMs)
    {
        if (gameTimeMs is null) return Localization.Get("Demo.Port.EmptyMinutes");
        var time = GameCalendar.FromGameTime(gameTimeMs.Value);
        return string.Format(CultureInfo.InvariantCulture, Localization.Get("Demo.Port.Minutes"), time.Day, time.Hour, time.Minute);
    }

    public static string Hours(long? gameTimeMs)
    {
        if (gameTimeMs is null) return Localization.Get("Demo.Port.EmptyHours");
        var time = GameCalendar.FromGameTime(gameTimeMs.Value);
        return string.Format(CultureInfo.InvariantCulture, Localization.Get("Demo.Port.Hours"), time.Day, time.Hour);
    }

    public static string Status(SimulationSpeed speed) => speed == SimulationSpeed.Speed0
        ? Localization.Get("Demo.Port.Pause") : string.Create(CultureInfo.InvariantCulture, $"×{(int)speed}");
}
