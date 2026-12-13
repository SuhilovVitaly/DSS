namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0008Tk0003MoveRadioTests
{
    [Fact]
    public void VerifyMoveRadio()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios/Demo/Dialogues/ending.json");
        var rows = DemoContentProbe.Read(path).GetProperty("dialogues").EnumerateArray().ToArray();
        Assert.Equal(3, rows.Length);
        Assert.Equal(new[] { "offer" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-radio-freight").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
        Assert.Equal(new[] { "offer" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-radio-bounty").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
        Assert.Equal(new[] { "brief", "victory", "defeat", "carrier_lost" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-finale").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
    }
}
