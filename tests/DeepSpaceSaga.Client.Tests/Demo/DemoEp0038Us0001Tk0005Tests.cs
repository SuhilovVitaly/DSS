using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0038Us0001Tk0005Tests
{
    private static readonly string[] Keys = ["Demo.PilotXp.Title", "Demo.PilotXp.Rules", "Demo.PilotXp.Total", "Demo.PilotXp.Next", "Demo.PilotXp.Max", "Demo.PilotXp.Never", "Demo.PilotXp.Win", "Demo.PilotXp.Participation", "Demo.PilotXp.Empty", "Demo.PilotXp.Previous", "Demo.PilotXp.Following"];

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
