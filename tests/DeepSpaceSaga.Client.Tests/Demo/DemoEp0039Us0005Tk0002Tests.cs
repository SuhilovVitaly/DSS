using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0005Tk0002Tests
{
    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void BriefingAndSkipHaveLocalizedTextAndTheQuestOwnsOneChain(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        var dialogue = DemoContentProbe.Dialogue("dialogue.demo-campaign-intro");
        Assert.False(dialogue.GetProperty("allowManualStart").GetBoolean());
        var lines = dialogue.GetProperty("nodes").EnumerateArray().ToArray();
        Assert.Equal(3, lines.Length);
        foreach (var line in lines)
        {
            string key = line.GetProperty("textKey").GetString()!;
            Assert.NotEqual(key, Localization.Get(key));
            Assert.Contains(line.GetProperty("choices").EnumerateArray(), c => c.GetProperty("choiceId").GetString() == "skip");
        }
        Assert.Equal(CampaignStoryIds.MainQuest, DemoContentProbe.Quest("demo.main").GetProperty("questId").GetString());
    }
}
