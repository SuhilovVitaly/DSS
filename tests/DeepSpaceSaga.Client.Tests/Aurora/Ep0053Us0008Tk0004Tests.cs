using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0008Tk0004Tests
{
    [Fact]
    public void MapAcceptance()
    {
        var package = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        foreach (var locale in new[] { package.Russian, package.English })
        {
            Assert.NotEqual(locale["Aurora.Map.StationEmission"], locale["Aurora.Map.FleetBeacon"]);
            Assert.DoesNotContain("AR-WRECKS", locale["Aurora.Map.FleetBeacon"]);
        }
        Assert.Equal(GameSessionScreen.SignalDistance(10000, 20000, 10000, 30640),
            GameSessionScreen.SignalDistance(10640, 0, 0, 0));
        Assert.NotEqual(GameSessionScreen.SignalDistance(0, 0, 0, 0), GameSessionScreen.SignalDistance(10640, 0, 0, 0));
    }
}
