using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0047Us0002Tk0002Tests
{
    [Fact]
    public void RoundTripsIndependentHolds()
    {
        using var e = RescueFixture.Create();
        var s = RescueFixture.Ship(e, 0);
        var guest = new ShipPassengerData("p", "Passenger");
        foreach (int n in new[] { 0, 1 })
        {
            e.LoadScenario(RescueFixture.World(s with { Passengers = n == 0 ? [] : [guest] }));
            Assert.Equal(1 - n, e.CaptureSnapshotForTests().DemoCampaign!.Transport!.PassengerCapacity!.FreeCabins);
        }
        Assert.Throws<ScenarioException>(() => e.LoadScenario(RescueFixture.World(s with { Passengers = [guest, new("p2", "Too many")] })));
        const string food = "item.food-rations";
        var world = RescueFixture.World(RescueFixture.Ship(e, 150) with { IsDocked = true, DockedStationObjectId = "port", SpeedMps = 0, PositionY = -12000, MovementType = "Stationary" });
        var port = world.GameState.SpaceObjects.Last() with { Credits = 1000000, Inventory = [new(food, 2000)] };
        e.LoadScenario(world with { GameState = world.GameState with { PlayerTokens = 1000000, SpaceObjects = [world.GameState.SpaceObjects.First(), port] } });
        ulong seq = 0;
        CommandResult Trade(string hold, long kg, string action = TradeCommandTypes.Buy)
        {
            seq++;
            e.ReceiveCommand(new PlayerCommand("trade" + seq, seq, "escape", hold, action, ItemTypeId: food, Quantity: kg));
            return e.CaptureSnapshotForTests().CommandResults.Last();
        }
        Assert.Equal(CommandResultStatus.Executed, Trade("rescue-a", 500).Status);
        long balance = e.PlayerCredits;
        Assert.Equal(CommandReasonCodes.CargoCapacityExceeded, Trade("rescue-a", 1).ReasonCode);
        Assert.Equal(balance, e.PlayerCredits);
        Assert.Equal(CommandResultStatus.Executed, Trade("rescue-b", 500).Status);
        Assert.Equal(CommandReasonCodes.CargoCapacityExceeded, Trade("rescue-b", 1).ReasonCode);
        Assert.Equal(CommandResultStatus.Executed, Trade("rescue-a", 100, TradeCommandTypes.Sell).Status);
        var save = e.CaptureSaveStateForTests(0, SimulationSpeed.Speed0);
        using var copy = RescueFixture.Create();
        copy.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true), true);
        var modules = copy.CaptureSnapshotForTests().InstalledModules;
        Assert.Equal(100, modules.Single(m => m.ModuleId == "rescue-a").AvailableCapacityKg);
        Assert.Equal(0, modules.Single(m => m.ModuleId == "rescue-b").AvailableCapacityKg);
        Assert.Equal(150, modules.Single(m => m.ModuleId == "rescue-engine").FuelAmountKg);
    }
}
