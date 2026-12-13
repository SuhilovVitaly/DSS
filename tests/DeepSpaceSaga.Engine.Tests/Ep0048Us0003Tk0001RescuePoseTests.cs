using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0048Us0003Tk0001RescuePoseTests
{
    [Fact]
    public void VerifyRescuePose()
    {
        var root = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
        string settings = root + "Settings.json", path = root + "Scenarios/Aurora/scenario.json";
        using var e = EngineContentLoader.CreateEngineFromScenarioFile(settings, path);

        foreach (var (x, y) in new[] { (10000d, 19982.5), (10150, 20000), (10000, 20150), (9850, 20000) })
        {
            var ship = e.BuildAuroraRescue("escape", new("solo", "Captain", Role: "Captain"), x, y);
            Assert.Equal(1000, ship.SpeedMps);
            Assert.Equal(125, ship.Modules!.Single(m => m.ModuleId == "rescue-engine").FuelAmountKg);
            var angle = ship.DirectionDegrees * Math.PI / 180;
            var distance = Math.Sqrt(Math.Pow(x - 10000, 2) + Math.Pow(y - 7982.5, 2));
            Assert.InRange(distance / 10 - 200, 0, 1250);
            Assert.Equal(10000, x + distance * Math.Sin(angle), 6);
            Assert.Equal(7982.5, y - distance * Math.Cos(angle), 6);
        }
        Assert.Throws<ScenarioException>(() => e.BuildAuroraRescue("escape", new("solo", "Captain", Role: "Captain"), 10000, 35000));
    }
}
