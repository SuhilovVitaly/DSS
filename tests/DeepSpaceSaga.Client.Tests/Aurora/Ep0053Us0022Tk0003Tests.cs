using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0022Tk0003Tests
{
    [Fact]
    public void PackageAcceptance()
    {
        var survey = new AuroraSurvey([], new("signal", 1, 2, SurveySource.FleetBeacon),
            new("port", 2, 3, SurveySource.StationEmission));
        var scan = new WreckScan("signal", "module", "complete", "field", true);
        Assert.Equal("signal", GameSessionScreen.BeaconTarget(survey, null));
        Assert.Equal("field", GameSessionScreen.BeaconTarget(survey, scan));
        Assert.True(GameSessionScreen.IsSurveyMarker(survey, scan, "field"));
        Assert.False(GameSessionScreen.IsSurveyMarker(survey, scan, "port"));
        string root = Environment.GetEnvironmentVariable("DSS_EP0053_PACKAGES")
            ?? throw new InvalidOperationException("Publish working and public packages as specified in EP-0053.");
        foreach (bool demo in new[] { true, false })
        {
            var path = Path.GetFullPath(Path.Combine(root, demo ? "public" : "working"));
            var scenarios = Path.Combine(path, "Scenarios");
            var options = ScenarioRepository.ListScenarios(scenarios, demo, !demo);
            Assert.Equal(demo ? new[] { "demo" } : new[] { "aurora", "default_500", "demo" }, options.Select(o => o.ScenarioId));
            Assert.Equal(PublicDemoProfile.StartPath(path, demo), options.Single(o => o.ScenarioId == (demo ? "demo" : "aurora")).ScenarioPath);
            var paths = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories)
                .Select(file => Path.GetRelativePath(path, file).Replace(Path.DirectorySeparatorChar, '/')).ToArray();
            Assert.DoesNotContain(paths, f => f.Contains("DialogueEditor") || f.EndsWith(".psd") || f.EndsWith(".kra"));
            Assert.Equal(!demo, paths.Contains("Scenarios/Default_500/scenario.json"));
            Assert.Equal(!demo, paths.Contains("Scenarios/Aurora/scenario.json"));
            Assert.Equal(!demo, paths.Contains("Scenarios/AuroraV2/scenario.json"));
            Assert.Equal(!demo, paths.Contains("Scenarios/AuroraV2/DebugPoints/points.json"));
            if (demo) Assert.DoesNotContain(paths, f => f.StartsWith("Scenarios/Aurora") || f.Contains("/DebugPoints/"));
        }
        foreach (var (w, h) in new[] { (1280, 720), (1920, 1080) })
        {
            var text = DialogueLayout.FrameSpeech(w, h);
            Assert.True(text.Left > DialogueLayout.Illustration(w, h).Right && text.Right <= w);
            float bottom = text.Bottom;
            for (int i = 0; i < DialogueLayout.VisibleChoices; i++)
            {
                var rect = DialogueLayout.Choice(i, w, h);
                Assert.True(rect.Top > bottom && rect.Bottom <= h && rect.Left >= 0 && rect.Right <= w);
                bottom = rect.Bottom;
            }
        }
    }
}
