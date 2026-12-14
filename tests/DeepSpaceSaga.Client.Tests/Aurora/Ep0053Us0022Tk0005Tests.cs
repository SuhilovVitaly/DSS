using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0022Tk0005Tests
{
    [Fact]
    public void ActivateAcceptance()
    {
        var root = Environment.GetEnvironmentVariable("DSS_EP0053_PACKAGES")!;
        foreach (bool demo in new[] { false, true })
        {
            var install = Path.GetFullPath(Path.Combine(root, demo ? "public" : "working"));
            var expected = Path.Combine(install, "Scenarios", demo ? "Demo" : "AuroraV2", "scenario.json");
            Assert.Equal(expected, PublicDemoProfile.StartPath(install, demo));
            using var game = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(install, "Settings.json"), expected);
            var state = game.CaptureSnapshot();
            Assert.Equal(demo ? "demo" : "aurora", state.Scenario!.ScenarioId);
            if (!demo) Assert.Equal("Aurora.passage.bridge", state.ActiveDialogue!.TextKey);
        }
    }
}
