using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0009Tk0003Tests
{
    [Fact]
    public void LocalizedLabelsAndUnits()
    {
        foreach (string key in new[] { "Flight.Fast", "Flight.Rendezvous", "Flight.Horizon", "Flight.Unreachable", "Flight.ExitSpeed", "Flight.Early", "Flight.Captured" })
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
        foreach (string key in new[] { "Flight.Fast", "Flight.Rendezvous", "Flight.Horizon", "Flight.Unreachable", "Flight.ExitSpeed", "Flight.Early", "Flight.Captured" })
        {
            string[] Args(string lang) => Regex.Matches(Strings(lang)[key], @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
            Assert.Equal(Args("Russian"), Args("English"));
        }
    }

    [Fact]
    public void EarlierContactLabels()
    {
        foreach (string lang in new[] { "Russian", "English" })
        {
            var text = Strings(lang);
            string[] keys = ["Flight.Fast", "Flight.Rendezvous", "Flight.Early", "Flight.ExitSpeed", "Flight.Horizon", "Flight.Unreachable"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
