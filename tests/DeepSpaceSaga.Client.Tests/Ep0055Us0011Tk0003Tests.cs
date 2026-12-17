using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0011Tk0003Tests
{
    [Fact]
    public void LocalizedLabelsAndUnits()
    {
        foreach (string key in new[] { "Flight.KeepDistance", "Flight.RangeInput", "Flight.Correcting", "Flight.Holding", "Flight.RangeError", "Flight.RangeLost", "Flight.NumberHint" })
        {
            string ru = Strings("Russian")[key], en = Strings("English")[key];
            Assert.False(string.IsNullOrWhiteSpace(ru));
            Assert.False(string.IsNullOrWhiteSpace(en));
            Assert.DoesNotContain("Flight.", ru);
            Assert.DoesNotContain("Flight.", en);
        }
    }

    [Fact]
    public void ReasonKeysAndArgumentsMatch()
    {
        foreach (string key in new[] { "Flight.KeepDistance", "Flight.RangeInput", "Flight.Correcting", "Flight.Holding", "Flight.RangeError", "Flight.RangeLost", "Flight.NumberHint" })
        {
            string[] Args(string lang) => Regex.Matches(Strings(lang)[key], @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
            Assert.Equal(Args("Russian"), Args("English"));
        }
    }

    [Fact]
    public void FreePositionLabels()
    {
        foreach (string lang in new[] { "Russian", "English" })
        {
            var text = Strings(lang);
            string[] keys = ["Flight.KeepDistance", "Flight.Escort", "Flight.GoTo", "Flight.Correcting", "Flight.Holding"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
