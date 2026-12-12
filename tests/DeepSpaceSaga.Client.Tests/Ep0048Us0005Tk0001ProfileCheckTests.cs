using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0005Tk0001ProfileCheckTests
{
    [Fact]
    public void VerifyProfileCheck()
    {
        var root = TestPaths.ClientOutput;
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            var settings = Path.Combine(root, "Settings.json");
            PublicDemoProfile.Prepare(root, temp.FullName);
            var prefs = Path.Combine(temp.FullName, "Settings.json");
            var old = File.ReadAllText(prefs).Replace("Scenarios/Demo", "Scenarios/Aurora");
            File.WriteAllText(prefs, old);
            PublicDemoProfile.Prepare(root, temp.FullName);
            Assert.Equal(old, File.ReadAllText(prefs));
            using var active = EngineContentLoader.CreateEngineFromSettingsFile(settings);
            var current = active.CaptureSnapshot();
            Assert.Equal(PublicDemoProfile.Enabled ? "demo" : "aurora", current.Scenario!.ScenarioId);
            var resources = active.CaptureScenarioResources()!;
            foreach (string lang in new[] { "Russian", "English" })
            {
                var map = lang == "Russian" ? resources.Russian : resources.English;
                using var locale = Localization.UseLocaleForTests(lang, map);
                var key = current.ActiveDialogue!.TextKey;
                Assert.Equal(map[key], Localization.Get(key));
            }
            if (!PublicDemoProfile.Enabled)
            {
                var scenario = Path.Combine(temp.FullName, "Scenarios/Demo");
                foreach (var file in Directory.EnumerateFiles(Path.Combine(root, "Scenarios"), "*", SearchOption.AllDirectories))
                {
                    var rel = Path.GetRelativePath(root, file);
                    if (!rel.StartsWith("Scenarios" + Path.DirectorySeparatorChar + "Demo") && !rel.Contains("_Shared")) continue;
                    var dest = Path.Combine(temp.FullName, rel);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest)!); File.Copy(file, dest);
                }
                File.WriteAllText(Path.Combine(scenario, "Dialogues/opening.json"), "{");
                Assert.Throws<ContentException>(() => ScenarioContent.Load(Path.Combine(scenario, "scenario.json"), "demo"));
                Assert.Equal(current.ActiveDialogue!.InstanceId, active.CaptureSnapshot().ActiveDialogue!.InstanceId);
                Assert.Equal(old, File.ReadAllText(prefs));
            }
        }
        finally { temp.Delete(true); }
    }
}
