using System.Text.RegularExpressions;
using DeepSpaceSaga.Client.UI.Screens.Trade;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0037Us0002Tk0004Tests
{
    private static readonly string[] Keys = ["CashDelta", "AccruedCosts", "TotalDebt", "Receivables", "UnknownBasis", "Forecast", "Route", "NoRoute", "NoDeadline", "Deadline", "Capacity", "Estimate", "RouteBlocked", "Changed", "Pending", "RouteUnavailable", "NotDocked", "Stale", "Unavailable", "wages", "repair", "decoy", "hire", "drone", "equipment", "bounty", "Balance", "TradeAtDock", "Waiting", "NextFee", "PortDebt"];

    [Theory]
    [InlineData("Russian")]
    [InlineData("English")]
    public void StoryKeysExistInBothLocales(string language)
    {
        using var scope = Localization.UseLocaleForTests(language);
        foreach (string key in Keys)
            Assert.NotEqual("Finance.VoyageProfit." + key, Localization.Get("Finance.VoyageProfit." + key));
    }

    [Fact]
    public void FormatArgumentsMatch()
    {
        foreach (string key in Keys)
        {
            string Arguments(string language)
            {
                using var scope = Localization.UseLocaleForTests(language);
                return string.Join(",", Regex.Matches(Localization.Get("Finance.VoyageProfit." + key), @"\{(\d+)\}").Select(match => match.Groups[1].Value).Order());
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
        foreach (var key in new[] { "RouteUnavailable", "NotDocked", "Stale", "Unavailable" })
        {
            string message = Localization.Get("Finance.VoyageProfit." + key);
            Assert.DoesNotContain("Finance.", message);
            Assert.DoesNotContain('_', message);
        }
    }
}
