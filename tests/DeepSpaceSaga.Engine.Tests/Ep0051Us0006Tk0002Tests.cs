using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0006Tk0002Tests
{
    [Fact]
    public void RoutesAndReload()
    {

        using var pair = new ScenarioPair(); var file = Ep0051Us0006Tk0001Tests.Install(pair);
        Ep0051Us0006Tk0001Tests.Install(pair, "b");
        using var first = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        using var second = EngineContentLoader.CreateEngineFromScenarioFile(pair.Settings, pair.FileFor("b"));
        Assert.NotEqual(first.PointCatalog.Revision, second.PointCatalog.Revision);
        string slot = Path.Combine(pair.Folder("a"), "slot.json");
        var saved = first.CaptureSaveState();
        File.WriteAllText(slot, ScenarioLoader.Serialize(saved));
        using var resumed = EngineContentLoader.CreateEngineFromSaveFile(pair.Settings, slot);
        Assert.Equal(first.PointCatalog.Revision, resumed.PointCatalog.Revision);
        var raw = File.ReadAllText(file);
        foreach (var invalid in new[] { raw.Replace("\"end\"", "\"missing\""), raw.Replace("\"version\":1", "\"version\":3") })
        {
            File.WriteAllText(file, invalid);
            Assert.Throws<ContentException>(() => EngineContentLoader.CreateEngineFromSaveFile(pair.Settings, slot));
            Assert.Throws<ContentException>(() => EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings));
        }
        Assert.Equal("a", first.PointCatalog.ScenarioId);
    }
}
