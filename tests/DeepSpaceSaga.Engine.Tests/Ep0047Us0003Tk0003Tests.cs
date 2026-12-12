using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0047Us0003Tk0003Tests
{
    [Fact]
    public void ChecksReserveBeforeBoarding()
    {
        using var e = RescueFixture.Create();
        var offer = new JobOffer("fixture", StationJobTypes.Passenger, "port", "end", 1, 0, 1000, 50000, 0, 10000, "safe", 1, new(0, 0, 0, 1000, 1000));
        foreach (var (count, cargo) in new[] { (4, 0), (3, 1), (3, 0) })
        {
            var s = RescueFixture.Ship(e);
            var ship = s with
            {
                IsDocked = true,
                DockedStationObjectId = "port",
                SpeedMps = 0,
                MovementType = "Stationary",
                PositionY = -12000,
                EmergencyRations = count,
                Modules = s.Modules!.Select(m => m.ModuleId == "rescue-a" && cargo > 0 ? m with { Cargo = [new("item.food-rations", cargo)] } : m).ToArray()
            };
            e.LoadScenario(RescueFixture.World(ship));
            var snapshot = e.CaptureSnapshotForTests();
            var capacity = snapshot.DemoCampaign!.Transport!.PassengerCapacity!;
            Assert.Equal(1, capacity.FreeCabins);
            string? reason = count + cargo < 4 ? PassengerCapacityReasons.InsufficientFoodRations : null;
            Assert.Equal(reason, capacity.LifeSupportReason);
            Assert.Equal(reason, e.StationJobBlocker(offer, new(0, [offer], []), 0));
            Assert.Equal(count, e.CaptureSnapshotForTests().RescueShuttle!.EmergencyRations);
        }
    }
}
