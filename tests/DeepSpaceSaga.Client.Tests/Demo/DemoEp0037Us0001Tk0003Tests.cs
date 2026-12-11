using System.Text.RegularExpressions;
using DeepSpaceSaga.Client.UI.Screens.Trade;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0001Tk0003Tests
{
    private static readonly string[] Keys = ["VoyageLocalQuote", "VoyageObserved", "VoyageEstimate", "VoyageStale", "VoyageUnknown", "VoyageFuel"];

    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void StoryKeysExistInBothLocales(string language)
    {
        using var scope = Localization.UseLocaleForTests(language);
        foreach (string key in Keys)
            Assert.NotEqual("TradeUX." + key, TradeScreen.L(key));
    }

    [Fact]
    public void FormatArgumentsMatch()
    {
        foreach (string key in Keys)
        {
            string Arguments(string language)
            {
                using var scope = Localization.UseLocaleForTests(language);
                return string.Join(",", Regex.Matches(TradeScreen.L(key), @"\{(\d+)\}").Select(match => match.Groups[1].Value).Order());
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
        foreach (string code in new[] { CommandReasonCodes.StationBudgetExceeded, CommandReasonCodes.InsufficientStationStock,
            CommandReasonCodes.InsufficientPlayerCredits, CommandReasonCodes.StationCapacityExceeded, CommandReasonCodes.StaleQuote })
        {
            string label = TradeScreen.L(TradeQuote.QuoteReasonKey(code));
            Assert.DoesNotContain("TradeUX.", label);
            Assert.DoesNotContain(code, label);
        }
    }
}
