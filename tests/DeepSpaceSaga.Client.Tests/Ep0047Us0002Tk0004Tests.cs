using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Ship;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0002Tk0004Tests
{
    [Fact]
    public void ShipShowsTwoHolds()
    {
        var s = new CarrierOperationsSnapshot("s", "ship.rescue-shuttle", "Rescue", 1, 60, 60, false, Crew: [new("id", "Alex", CrewGender.Male, Role: CrewRole.Captain)], CabinReservation: new(2, 1, 0, 1, 0));
        foreach (string lang in new[] { "English", "Russian" })
        {
            using var locale = Localization.UseLocaleForTests(lang);
            foreach (long fuel in new long[] { 25, 125 })
            {
                InstalledModuleSnapshot Hold(string id, long free) => new(id, "hold", "", 0, [], AvailableCapacityKg: free, CargoCapacityKg: 500);
                var world = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, [], "s", CarrierOperations: s, InstalledModules: [Hold("a", 100), Hold("b", 0), new("motor", "engine", "", 0, [], FuelAmountKg: fuel, FuelCapacityKg: 150)]);
                var rows = ShipScreen.RescueRows(world).ToArray();
                Assert.Contains("Alex", rows[1]); Assert.Contains("400/500", rows[2]); Assert.Contains("100", rows[2]);
                Assert.Contains("500/500", rows[3]); Assert.Contains(fuel + "/150", rows[4]);
                Assert.Contains("0/500", ShipScreen.RescueRows(world with { InstalledModules = [Hold("a", 500), Hold("b", 500)] }).ElementAt(2));
                Assert.Empty(ShipScreen.RescueRows(world with { CarrierOperations = s with { ShipClassId = "ship.tetrarch" } }));
            }
        }
    }
}
