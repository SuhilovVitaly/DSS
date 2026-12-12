namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0008Tk0004MoveQuestsTests
{
    [Fact]
    public void VerifyMoveQuests()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Scenarios/Demo/Quests/jobs.json");
        var rows = DemoContentProbe.Read(path).GetProperty("quests").EnumerateArray().ToArray();
        Assert.Equal(2, rows.Length);
        Assert.Equal(new[] { "intro", "first-job", "dangerous-job", "captain" },
            DemoContentProbe.Find(rows, "questId", "demo.main").GetProperty("objectives").EnumerateArray().Select(o => o.GetString()));
        Assert.Equal(new[] { "freight", "bounty" },
            DemoContentProbe.Find(rows, "questId", "demo.side").GetProperty("objectives").EnumerateArray().Select(o => o.GetString()));
    }
}
