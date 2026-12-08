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
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Dialogues", "demo-intro.json")));
        var dialogue = doc.RootElement.GetProperty("dialogues")[0];
        Assert.False(dialogue.GetProperty("allowManualStart").GetBoolean());
        var lines = dialogue.GetProperty("nodes").EnumerateArray().ToArray();
        Assert.Equal(3, lines.Length);
        foreach (var line in lines)
        {
            string key = line.GetProperty("textKey").GetString()!;
            Assert.NotEqual(key, Localization.Get(key));
            Assert.Contains(line.GetProperty("choices").EnumerateArray(), c => c.GetProperty("choiceId").GetString() == "skip");
        }
        using var quests = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Data", "Quests", "demo-main.json")));
        Assert.Equal(CampaignStoryIds.MainQuest, quests.RootElement.GetProperty("quests")[0].GetProperty("questId").GetString());
    }
}
