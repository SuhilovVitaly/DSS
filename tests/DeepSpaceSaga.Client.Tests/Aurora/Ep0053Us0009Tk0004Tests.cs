using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0009Tk0004Tests
{
    [Fact]
    public void TeachAcceptance()
    {
        var content = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        Assert.False(GameSessionScreen.ShowFlightHint(null));
        foreach (var locale in new[] { content.Russian, content.English })
        {
            Assert.Contains("100×", locale["Aurora.SpeedHint"]);
            Assert.NotEqual(locale["Aurora.Retry.Confirm"], locale["Aurora.Retry.Cancel"]);
            Assert.NotEmpty(locale["Aurora.Retry.NoThrust"]);
            Assert.NotEmpty(locale["Aurora.Retry.Failed"]);
        }
    }
}
