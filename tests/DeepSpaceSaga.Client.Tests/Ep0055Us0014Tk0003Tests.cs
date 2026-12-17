using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0014Tk0003Tests
{
    [Fact]
    public void LocalizedLabelsAndUnits()
    {
        foreach (string key in new[] { "Flight.PortApproach", "Flight.PortReady", "Flight.PortRelease", "Flight.Permit", "Flight.FirstManual", "Flight.PortDeclined", "Flight.PortDenied", "Flight.PortWrong", "Flight.PortManual", "Flight.PortWait" })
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
        foreach (string key in new[] { "Flight.PortApproach", "Flight.PortReady", "Flight.PortRelease", "Flight.Permit", "Flight.FirstManual", "Flight.PortDeclined", "Flight.PortDenied", "Flight.PortWrong", "Flight.PortManual", "Flight.PortWait" })
        {
            string[] Args(string lang) => Regex.Matches(Strings(lang)[key], @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
            Assert.Equal(Args("Russian"), Args("English"));
        }
    }

    [Fact]
    public void OnePortRequestLabels()
    {
        foreach (string lang in new[] { "Russian", "English" })
        {
            var text = Strings(lang);
            string[] keys = ["Flight.PortApproach", "Flight.PortReady", "Flight.PortRelease", "Flight.FirstManual", "Flight.PortManual", "Flight.PortWait", "Flight.Permit", "Flight.OutOfFuel"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
