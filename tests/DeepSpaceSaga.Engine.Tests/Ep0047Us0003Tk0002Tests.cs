using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0047Us0003Tk0002Tests
{
    [Fact]
    public void ConsumesReserveOnce()
    {
        using var engine = RescueFixture.Create();
        var s = RescueFixture.Ship(engine);
        foreach (int? bad in new int?[] { null, -1, 13 }) Assert.Throws<ScenarioException>(() => engine.LoadScenario(RescueFixture.World(s with { EmergencyRations = bad })));
        const long meal = 43200000;
        foreach (bool guest in new[] { false, true })
        {
            engine.LoadScenario(RescueFixture.World(s with { Passengers = guest ? [new("guest", "Guest")] : [] }));
            int count = guest ? 10 : 11;
            Assert.Equal(12, engine.CaptureSnapshotForTests(meal - 1, SimulationSpeed.Speed0, 0).RescueShuttle!.EmergencyRations);
            void Reload(long now)
            {
                var save = engine.CaptureSaveStateForTests(now, SimulationSpeed.Speed0, 0);
                engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true), true);
            }
            Reload(meal - 1);
            Assert.Equal(count, engine.CaptureSnapshotForTests(meal, SimulationSpeed.Speed0, 0).RescueShuttle!.EmergencyRations);
            Reload(meal);
            Assert.Equal(count, engine.CaptureSnapshotForTests(meal, SimulationSpeed.Speed0, 0).RescueShuttle!.EmergencyRations);
            var end = engine.CaptureSnapshotForTests(300000000, SimulationSpeed.Speed4, 1000000);
            Assert.Equal(guest ? 0 : 6, end.RescueShuttle!.EmergencyRations);
            Assert.Equal(1000, end.InstalledModules.Sum(m => m.AvailableCapacityKg ?? 0));
        }
    }
}
