using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0002Tk0002Tests
{
    [Fact]
    public void OpeningDialogueHasExactSequenceAndRoles()
    {
        string client = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
        using var file = JsonDocument.Parse(File.ReadAllText(Path.Combine(client, "Data/Dialogues/demo-opening-ambush.json")));
        var scene = Assert.Single(file.RootElement.GetProperty("dialogues").EnumerateArray());
        Assert.Equal("engineer", scene.GetProperty("entryNodeId").GetString());
        Assert.False(scene.GetProperty("allowManualStart").GetBoolean());
        Assert.False(scene.GetProperty("canAbort").GetBoolean());
        var nodes = scene.GetProperty("nodes").EnumerateArray().ToArray();
        Assert.Equal(new[] { "Engineer", "Scanner", "Captain", "Captain", "Engineer", "Captain" },
            nodes.Select(n => n.GetProperty("speakerRole").GetString()));
        Assert.Equal("scanner", nodes[0].GetProperty("choices")[0].GetProperty("nextNodeId").GetString());
        Assert.Equal("Demo.Opening.Next", nodes[0].GetProperty("choices")[0].GetProperty("textKey").GetString());
        Assert.Equal("captain", nodes[1].GetProperty("choices")[0].GetProperty("nextNodeId").GetString());
        Assert.Equal("enter-battle", nodes[2].GetProperty("choices")[0].GetProperty("choiceId").GetString());
        using var ship = JsonDocument.Parse(File.ReadAllText(Path.Combine(client, "Data/Ships/demo-starter-carrier.json")));
        var engineer = ship.RootElement.GetProperty("crew").EnumerateArray().Single(c => c.GetProperty("role").GetString() == "Engineer");
        string portrait = engineer.GetProperty("portraitAssetId").GetString()!;
        using var scenario = JsonDocument.Parse(File.ReadAllText(Path.Combine(client, "Scenarios/Demo/scenario.json")));
        var captain = scenario.RootElement.GetProperty("gameState").GetProperty("spaceObjects")[0].GetProperty("captainPortraitImage").GetString();
        Assert.NotEqual(captain, portrait);
        Assert.True(DeepSpaceSaga.Contracts.PackedPortraitCatalog.ContentImageExists(client, portrait), portrait);
    }
}
