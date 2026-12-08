using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0039Us0003Tk0005Tests
{
    private static readonly string[] Keys = ["Demo.Captain.Brief", "Demo.Captain.Victory", "Demo.Captain.Defeat", "Demo.Captain.CarrierLost", "Demo.Captain.Signal", "Demo.Captain.SignalSent", "Demo.Captain.Pending", "Demo.Captain.Refused", "Demo.Captain.WrongPort", "Demo.Captain.Results", "Demo.Captain.Elapsed", "Demo.Captain.Income", "Demo.Captain.Losses", "Demo.Captain.Jobs", "Demo.Captain.Reward"];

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
