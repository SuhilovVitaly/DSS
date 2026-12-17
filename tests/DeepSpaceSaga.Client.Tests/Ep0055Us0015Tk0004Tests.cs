using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0015Tk0004Tests
{
    [Fact]
    public void LocalizedLabelsAndUnits()
    {
        foreach (string key in new[] { "Flight.StopAtEnd", "Flight.PassThrough", "Flight.Dock", "Flight.Pause", "Flight.Resume", "Flight.Remove", "Flight.Clear", "Flight.Zone", "Flight.Leg", "Flight.RouteHint", "Flight.RouteFull", "Flight.NeedObject", "Flight.JoinTime", "Flight.NoRoute" })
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
        foreach (string key in new[] { "Flight.StopAtEnd", "Flight.PassThrough", "Flight.Dock", "Flight.Pause", "Flight.Resume", "Flight.Remove", "Flight.Clear", "Flight.Zone", "Flight.Leg", "Flight.RouteHint", "Flight.RouteFull", "Flight.NeedObject", "Flight.JoinTime", "Flight.NoRoute" })
        {
            string[] Args(string lang) => Regex.Matches(Strings(lang)[key], @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
            Assert.Equal(Args("Russian"), Args("English"));
        }
    }

    [Fact]
    public void FinalActionLabels()
    {
        foreach (string lang in new[] { "Russian", "English" })
        {
            var text = Strings(lang);
            string[] keys = ["Flight.StopAtEnd", "Flight.PassThrough", "Flight.Near", "Flight.Dock", "Flight.Follow", "Flight.Pause", "Flight.Resume"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
