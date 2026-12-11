using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0038Us0002Tk0004Tests
{
    private static readonly string[] Keys = ["Demo.PilotRank.Rank", "Demo.PilotRank.Skills", "Demo.PilotRank.NextBattle", "Demo.PilotRank.Choice", "Demo.PilotRank.gunner", "Demo.PilotRank.navigator", "Demo.PilotRank.Preview", "Demo.PilotRank.Locked", "Demo.PilotRank.Selected", "Demo.PilotRank.Pending", "Demo.PilotRank.Confirmed", "Demo.PilotRank.Already", "Demo.PilotRank.Unknown", "Demo.PilotRank.Invalid", "Demo.PilotRank.Stale", "Demo.PilotRank.Unavailable", "Demo.PilotRank.Busy"];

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
