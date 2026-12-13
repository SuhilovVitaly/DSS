namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0008Tk0001MoveIntroTests
{
    [Fact]
    public void VerifyMoveIntro()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios/Demo/Dialogues/opening.json");
        var rows = DemoContentProbe.Read(path).GetProperty("dialogues").EnumerateArray().ToArray();
        Assert.Equal(3, rows.Length);
        Assert.Equal(new[] { "engineer", "scanner", "captain", "probe-greeting", "probe-reply", "probe-question" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-opening-ambush").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
        Assert.Equal(new[] { "beacon", "decoy", "pilots", "outpost" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-opening-interrogation").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
        Assert.Equal(new[] { "refuel" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-opening-refuel").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
    }
}
