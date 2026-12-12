namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0008Tk0002MoveJobsTests
{
    [Fact]
    public void VerifyMoveJobs()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios/Demo/Dialogues/jobs.json");
        var rows = DemoContentProbe.Read(path).GetProperty("dialogues").EnumerateArray().ToArray();
        Assert.Equal(3, rows.Length);
        Assert.Equal(new[] { "contact", "company", "captain" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-campaign-intro").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
        Assert.Equal(new[] { "brief" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-first-job").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
        Assert.Equal(new[] { "brief" },
            DemoContentProbe.Find(rows, "dialogueId", "dialogue.demo-dangerous-job").GetProperty("nodes").EnumerateArray().Select(n => n.GetProperty("nodeId").GetString()));
    }
}
