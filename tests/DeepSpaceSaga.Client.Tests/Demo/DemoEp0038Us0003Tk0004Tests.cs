using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0038Us0003Tk0004Tests
{
    private static readonly string[] Keys = ["Demo.CrewHistory.Live", "Demo.CrewHistory.Memorial", "Demo.CrewHistory.EmptyLive", "Demo.CrewHistory.EmptyMemorial", "Demo.CrewHistory.Assigned", "Demo.CrewHistory.Available", "Demo.CrewHistory.Lost", "Demo.CrewHistory.AtTime", "Demo.CrewHistory.Skills", "Demo.CrewHistory.Attained", "Demo.CrewHistory.None", "Demo.CrewHistory.Other"];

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
