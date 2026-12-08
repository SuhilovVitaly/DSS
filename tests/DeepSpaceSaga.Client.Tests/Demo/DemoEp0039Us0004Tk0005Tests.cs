using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0004Tk0005Tests
{
    private static readonly string[] Keys = ["Demo.Radio.FreightBrief", "Demo.Radio.BountyBrief", "Demo.Radio.FreightAccept", "Demo.Radio.BountyAccept", "Demo.Radio.Decline", "Demo.Radio.NoChange", "Demo.Radio.Pickup", "Demo.Radio.Tracked", "Demo.Radio.Incoming", "Demo.Radio.Opening", "Demo.Radio.Terms", "Demo.Radio.Destination", "Demo.Radio.Gone", "Demo.Radio.Stale", "Demo.Radio.FreightDone", "Demo.Radio.BountyDone", "Demo.Radio.Reject"];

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
