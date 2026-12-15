using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0004Tk0003Tests
{
    [Fact]
    public void IntroAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var scene = Assert.Single(DialogueContentLoader.Load(Path.Combine(root, "Dialogues/passage.json")));
        DialogueContentLoader.ValidateFrames(scene);
        var log = Assert.Single(scene.Nodes);
        Assert.Equal("ShipLog", log.SpeakerRole);
        Assert.Equal("log", log.Comic);
        Assert.True(Assert.Single(log.Choices).EndsScene);
        foreach (var (language, name, system, signature) in new[] { ("English", "Longley", "Arethusa-701", "AXX-018"),
            ("Russian", "Лонгли", "Аретуза-701", "АХХ-018") })
        {
            using var locale = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "Locale", language + ".json")));
            var text = locale.RootElement.GetProperty(log.TextKey).GetString();
            foreach (string part in new[] { "2718", "12:23", name, system, signature }) Assert.Contains(part, text);
        }
    }
}
