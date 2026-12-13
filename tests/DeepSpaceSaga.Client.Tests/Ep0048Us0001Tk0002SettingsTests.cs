using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0001Tk0002SettingsTests
{
    [Fact]
    public void VerifySettings()
    {
        var dir = TestPaths.Repository + "/src/DeepSpaceSaga.Client/";
        JsonObject Read(string file) => JsonNode.Parse(File.ReadAllText(dir + file))!.AsObject();
        var working = Read("Settings.json"); var demo = Read("Settings.Public.json");
        foreach (var (settings, id) in new[] { (working, "aurora"), (demo, "demo") })
            Assert.Equal(id, Read(settings["defaultScenario"]!.GetValue<string>())["scenarioMetadata"]!["scenarioId"]!.GetValue<string>());
        working.Remove("defaultScenario"); demo.Remove("defaultScenario");
        Assert.True(JsonNode.DeepEquals(working, demo));
    }
}
