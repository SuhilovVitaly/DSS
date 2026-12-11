using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0001Tk0005Tests
{
    private static readonly string[] Keys = ["Demo.FirstJob.Pinned", "Demo.FirstJob.FromTo", "Demo.FirstJob.Waiting", "Demo.FirstJob.Boarded", "Demo.FirstJob.Delivered", "Demo.FirstJob.SaleDue", "Demo.FirstJob.Sold"];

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
