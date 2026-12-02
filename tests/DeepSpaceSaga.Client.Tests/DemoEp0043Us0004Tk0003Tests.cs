using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0004Tk0003Tests
{
    [Theory]
    [InlineData("Russian", "Показать на карте")]
    [InlineData("English", "Show on map")]
    public void InterrogationUsesBothLocalesAndRealSpeaker(string language, string action)
    {
        string root = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client/Data");
        using var locale = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "Locale", language + ".json")));
        using var scene = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "Dialogues/demo-opening-interrogation.json")));
        var nodes = scene.RootElement.GetProperty("dialogues")[0].GetProperty("nodes");
        foreach (var node in nodes.EnumerateArray())
            Assert.False(string.IsNullOrWhiteSpace(locale.RootElement.GetProperty(node.GetProperty("textKey").GetString()!).GetString()));
        Assert.Equal("Prisoner", nodes[3].GetProperty("speakerRole").GetString());
        Assert.Equal(action, locale.RootElement.GetProperty(nodes[3].GetProperty("choices")[0].GetProperty("textKey").GetString()!).GetString());
    }
}
