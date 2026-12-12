using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0047Us0004Tk0002Tests
{
    [Fact]
    public void PreservesSubKilogramFuel()
    {
        using var e = RescueFixture.Create();
        var s = RescueFixture.Ship(e);
        foreach (var invalid in new[] { s with { RescueFuelUsedFraction = 1 }, s with { RescueFuelUsedFraction = null }, RescueFixture.Ship(e, 0) with { RescueFuelUsedFraction = 0.1m }, s with { Modules = s.Modules!.Select(m => m with { FuelAmountKg = null }).ToList() } })
            Assert.Throws<ScenarioException>(() => e.LoadScenario(RescueFixture.World(invalid)));
        e.LoadScenario(RescueFixture.World(s));
        decimal Fuel(long t) => e.CaptureSnapshotForTests(t * 300, SimulationSpeed.Speed0, t).RescueShuttle!.FuelKg;
        Assert.Equal(124m, Fuel(10000));
        e.LoadScenario(RescueFixture.World(s));
        for (long t = 2500; t <= 10000; t += 2500)
        {
            decimal expected = 125 - t / 10000m;
            Assert.Equal(expected, Fuel(t));
            var save = e.CaptureSaveStateForTests(t * 300, SimulationSpeed.Speed0, t);
            e.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true), true);
            Assert.Equal(expected, Fuel(t));
        }
    }
}
