using System.Text.RegularExpressions;
using DeepSpaceSaga.Client.UI.Screens.Trade;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0003Tk0003Tests
{
    private static readonly string[] Keys = ["Demo.Replacement.equipment.shield", "Demo.Upgrade.Mass", "Demo.Upgrade.Weapon", "Demo.Upgrade.Armor", "Demo.Upgrade.Shield", "Demo.Upgrade.NoChange", "Demo.Upgrade.Select", "Demo.Upgrade.Confirmed", "Demo.Upgrade.Total", "Demo.Upgrade.Condition"];

    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void StoryKeysExistInBothLocales(string language)
    {
        using var scope = Localization.UseLocaleForTests(language);
        foreach (string key in Keys)
            Assert.NotEqual(key, Localization.Get(key));
    }

    [Fact]
    public void FormatArgumentsMatch()
    {
        foreach (string key in Keys)
        {
            string Arguments(string language)
            {
                using var scope = Localization.UseLocaleForTests(language);
                return string.Join(",", Regex.Matches(Localization.Get(key), @"\{(\d+)\}").Select(match => match.Groups[1].Value).Order());
            }

            Assert.Equal(Arguments("English"), Arguments("Russian"));
        }
    }

    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void NoRawReasonCodeLeaks(string language)
    {
        using var scope = Localization.UseLocaleForTests(language);
        foreach (var key in new[] { "Demo.Upgrade.NoChange", "Demo.Upgrade.Condition", "Demo.Upgrade.Select" })
        {
            string message = Localization.Get(key);
            Assert.NotEqual(key, message);
            Assert.DoesNotContain('_', message);
        }
    }
}
