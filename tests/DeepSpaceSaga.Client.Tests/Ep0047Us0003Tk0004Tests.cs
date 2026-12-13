using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Ship;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0003Tk0004Tests
{
    [Fact]
    public void ReserveDoesNotFillCargo()
    {
        var s = new CarrierOperationsSnapshot("s", "ship.rescue-shuttle", "Rescue", 1, 60, 60, false);
        var w = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [], "s", CarrierOperations: s, InstalledModules: [new("a", "hold", "", 0, [], AvailableCapacityKg: 500, CargoCapacityKg: 500)]);
        foreach (string lang in new[] { "English", "Russian" })
        {
            using var locale = Localization.UseLocaleForTests(lang);
            var plain = ShipScreen.RescueRows(w).ToArray();
            foreach (int count in new[] { 12, 11, 0 })
            {
                var supplies = new RescueShuttleSnapshot("s", count, 125, 1250, true);
                Assert.Equal(plain, ShipScreen.RescueRows(w with { RescueShuttle = supplies with { ShipId = "other" } }));
                var rows = ShipScreen.RescueRows(w with { RescueShuttle = supplies, DemoCampaign = new(0, 0, Transport: new() { PassengerCapacity = new(2, 1, 0, 0, 1, PassengerCapacityReasons.InsufficientFoodRations) }) }).ToArray();
                Assert.Contains(string.Format(Localization.Get("Ship.Rescue.Reserve"), count), rows);
                Assert.Contains(Localization.Get("Ship.Rescue.FoodShortage"), rows);
                Assert.Equal(plain.Last(), rows.Last());
            }
        }
    }
}
