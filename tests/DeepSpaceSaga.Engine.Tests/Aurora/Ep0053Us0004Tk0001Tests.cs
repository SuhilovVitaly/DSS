using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0004Tk0001Tests
{
    [Fact]
    public void ProtocolAcceptance()
    {
        ScenarioContext entry = new("aurora", 2, "run", "cross", "SPC-0001", 1, [new("start", "1")]);
        Assert.True(PassageData.Matches(entry, null));
        var crossed = entry with { Revision = 2, AppliedEventIds = entry.AppliedEventIds.Add(new("choice/abc", "2")) };
        var passage = PassageData.Cross("run", "choice/abc");
        Assert.Equal(passage, PassageData.Cross("run", "choice/abc"));
        Assert.True(PassageData.Matches(crossed, passage));
        Assert.Null(passage.Fleet.X);
        Assert.Null(passage.Fleet.Y);
        Assert.Equal(160000, passage.Local.X);
        Assert.Equal(490240, passage.Local.Y);
        Assert.NotEqual(passage.Local.Id, passage.Fleet.Id);
        Assert.False(PassageData.Matches(entry, passage));
        Assert.False(PassageData.Matches(crossed, passage with { Local = passage.Fleet }));
        Assert.False(PassageData.Matches(crossed, passage with { RunId = "other" }));
    }
}
