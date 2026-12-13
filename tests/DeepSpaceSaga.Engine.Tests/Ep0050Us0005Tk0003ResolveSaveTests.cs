using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0005Tk0003ResolveSaveTests
{
    [Fact]
    public void VerifyResolveSave()
    {
        using var pair = new ScenarioPair();
        using var active = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        var save = active.CaptureSaveState();
        var owner = save.GameState.ScenarioContext!;
        string path = Path.Combine(pair.Folder("a"), "slot.json");
        void Reject(ScenarioContext context)
        {
            string json = ScenarioLoader.Serialize(save with { GameState = save.GameState with { ScenarioContext = context } });
            File.WriteAllText(path, json);
            Assert.Throws<ContentException>(() => EngineContentLoader.CreateEngineFromSaveFile(pair.Settings, path));
            Assert.Equal(json, File.ReadAllText(path));
            Assert.Equal(owner.View, active.CaptureSnapshotForTests().Scenario);
        }
        Reject(owner with { ScenarioId = "A" });
        Reject(owner with { StoryVersion = 9 });
        Reject(owner with { NodeId = "missing" });
        File.Copy(pair.FileFor("a"), pair.FileFor("b"), true);
        Reject(owner);
        File.WriteAllText(pair.FileFor("b"), "{");
        File.WriteAllText(path, ScenarioLoader.Serialize(save));
        using var valid = EngineContentLoader.CreateEngineFromSaveFile(pair.Settings, path);
        Assert.Equal(owner.View, valid.CaptureSnapshotForTests().Scenario);

        foreach (int version in new[] { 18, 19 })
        {
            var archive = Path.Combine(TestPaths.Project(), "Fixtures", "Saves", $"Default-Save{version}.json");
            var bytes = File.ReadAllBytes(archive);
            Assert.Null(ScenarioLoader.LoadFromFile(archive, true, true).GameState.ScenarioContext);
            Assert.Equal(bytes, File.ReadAllBytes(archive));
        }
        foreach (int version in new[] { 20, 21, 22 })
        {
            var old = save with
            {
                SaveFormatVersion = version,
                GameState = save.GameState with { ScenarioContext = null, DemoCampaign = null }
            };
            var migrated = ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(old), true, true);
            Assert.Equal(22, migrated.SaveFormatVersion);
            Assert.Null(migrated.GameState.ScenarioContext);
        }
    }

    [Fact]
    public void LegacyDemoUsesOriginalFiveStations()
    {
        string settings = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client", "Settings.json");
        using var demo = EngineContentLoader.CreateEngineFromScenarioFile(settings,
            Path.Combine(Path.GetDirectoryName(settings)!, "Scenarios", "Demo", "scenario.json"));
        var save = demo.CaptureSaveState();
        string path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, ScenarioLoader.Serialize(save with
            { GameState = save.GameState with { ScenarioContext = null } }));
            using var restored = EngineContentLoader.CreateEngineFromSaveFile(settings, path);
            Assert.Equal(5, restored.CaptureSaveState().GameState.SpaceObjects.Count(o => o.ObjectType == "Station"));
            Assert.Equal(demo.CaptureSnapshotForTests().ActiveDialogue?.TextKey, restored.CaptureSnapshotForTests().ActiveDialogue?.TextKey);
        }
        finally { File.Delete(path); }
    }
}
