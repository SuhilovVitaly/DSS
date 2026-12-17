using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0022Tk0003Tests
{
    [Fact]
    public void LocalizedInputs()
    {
        foreach (string key in new[] { "Flight.SlowToggle", "Flight.ZoneToggle", "Flight.TimeSlow", "Flight.TimeZone", "Flight.TimeFailure", "Flight.TimeVector", "Flight.TimeContinue", "Flight.TimeDeficit", "Flight.TimeOn", "Flight.TimeOff" })
        {
            string ru = Strings("Russian")[key], en = Strings("English")[key];
            Assert.False(string.IsNullOrWhiteSpace(ru));
            Assert.False(string.IsNullOrWhiteSpace(en));
            Assert.DoesNotContain("Flight.", ru);
            Assert.DoesNotContain("Flight.", en);
        }
    }

    [Fact]
    public void ResultKeysMatch()
    {
        foreach (string key in new[] { "Flight.SlowToggle", "Flight.ZoneToggle", "Flight.TimeSlow", "Flight.TimeZone", "Flight.TimeFailure", "Flight.TimeVector", "Flight.TimeContinue", "Flight.TimeDeficit", "Flight.TimeOn", "Flight.TimeOff" })
        {
            string[] Args(string lang) => Regex.Matches(Strings(lang)[key], @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
            Assert.Equal(Args("Russian"), Args("English"));
        }
    }

    [Fact]
    public void ReasonPlaceholdersMatch()
    {
        foreach (string lang in new[] { "Russian", "English" })
        {
            var text = Strings(lang);
            string[] keys = ["Flight.SlowToggle", "Flight.ZoneToggle", "Flight.TimeSlow", "Flight.TimeZone", "Flight.TimeFailure", "Flight.TimeContinue", "Flight.TimeDeficit"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
