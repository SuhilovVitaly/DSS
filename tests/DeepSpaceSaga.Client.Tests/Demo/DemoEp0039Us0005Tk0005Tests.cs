using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0005Tk0005Tests
{
    private static readonly string[] Keys = ["Demo.CampaignStory.Title", "Demo.CampaignStory.intro", "Demo.CampaignStory.first-job", "Demo.CampaignStory.dangerous-job", "Demo.CampaignStory.captain", "Demo.CampaignStory.WrongStage", "Demo.CampaignStory.Seen", "Demo.CampaignStory.Stale", "Demo.CampaignStory.Pending"];

    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void StoryKeysExistInBothLocales(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        foreach (string key in Keys) Assert.NotEqual(key, Localization.Get(key));
    }

    [Fact]
    public void FormatArgumentsMatch()
    {
        string[] Slots(string key, string lang)
        {
            using var locale = Localization.UseLocaleForTests(lang);
            return Regex.Matches(Localization.Get(key), @"\{\d+\}").Select(m => m.Value).Order().ToArray();
        }
        foreach (string key in Keys) Assert.Equal(Slots(key, "English"), Slots(key, "Russian"));
    }
}
