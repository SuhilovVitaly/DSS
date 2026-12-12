namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0007Tk0002PortDialogueTests
{
    [Fact]
    public void VerifyPortDialogue()
    {
        string root = Path.Combine(TestPaths.Repository, "src/DeepSpaceSaga.Client");
        const string dialogue = "Dialogues/station-docking.json";
        const string quest = "Quests/station-arrival.json";
        Assert.False(File.Exists(Path.Combine(root, "Data", dialogue)));
        Assert.False(File.Exists(Path.Combine(root, "Data", quest)));
        var shared = Path.Combine(AppContext.BaseDirectory, "Scenarios/_Shared");
        var scene = Assert.Single(DemoContentProbe.Read(Path.Combine(shared, dialogue)).GetProperty("dialogues").EnumerateArray());
        Assert.Equal("dialogue.station-docking", scene.GetProperty("dialogueId").GetString());
        var nodes = scene.GetProperty("nodes").EnumerateArray().ToArray();
        Assert.Equal(new[] { "request_ship_id", "offer_port_fee", "welcome", "fee_refused", "pirate_warning" },
            nodes.Select(n => n.GetProperty("nodeId").GetString()));
        Assert.Equal(new[] { "truthful_id", "false_id", "accept_fee", "refuse_fee" },
            nodes.SelectMany(n => n.GetProperty("choices").EnumerateArray()).Select(c => c.GetProperty("choiceId").GetString()));
        var arrival = Assert.Single(DemoContentProbe.Read(Path.Combine(shared, quest)).GetProperty("quests").EnumerateArray());
        Assert.Equal("quest.station-arrival", arrival.GetProperty("questId").GetString());
        Assert.Equal("reach_station_legally", Assert.Single(arrival.GetProperty("objectives").EnumerateArray()).GetString());
    }
}
