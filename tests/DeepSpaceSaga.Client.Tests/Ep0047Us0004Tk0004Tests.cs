using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.Ship;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0004Tk0004Tests
{
    [Fact]
    public void ShowsRangeWithoutRecalculation()
    {
        using var locale = Localization.UseLocaleForTests("English");
        var w = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [], "s", CarrierOperations: new("s", "ship.rescue-shuttle", "Rescue", 1, 60, 60, false), InstalledModules: [new("motor", "engine", "", 0, [], FuelAmountKg: 125, FuelCapacityKg: 150)]);
        string Rows(decimal kg, decimal km) => string.Join(" ", ShipScreen.RescueRows(w with { RescueShuttle = new("s", 12, kg, km, true) })).Replace(',', '.');
        Assert.Contains("124.75/150", Rows(124.75m, 1247.5m));
        Assert.Contains("1247.5", Rows(124.75m, 1247.5m));
        Assert.Contains("<0.01", Rows(.001m, .01m));
        var dry = w with { RescueShuttle = new("s", 6, 0, 0, false) };
        Assert.Contains(GameSessionScreen.DriftStatus(dry)!, ShipScreen.RescueRows(dry));
        Assert.Null(GameSessionScreen.DriftStatus(dry with { PlayerShipObjectId = "other" }));
        Assert.Null(GameSessionScreen.DriftStatus(w));
    }
}
