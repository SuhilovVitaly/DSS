using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0019Tk0003Tests
{
    [Fact]
    public void LocalizedInputs()
    {
        foreach (string key in new[] { "Flight.Closing", "Flight.Near", "Flight.PickDistance", "Flight.Objective", "Flight.ObjectiveLost", "Flight.ArrivalRange", "Flight.ReachOnce", "Flight.MeetMenu" })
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
        foreach (string key in new[] { "Flight.Closing", "Flight.Near", "Flight.PickDistance", "Flight.Objective", "Flight.ObjectiveLost", "Flight.ArrivalRange", "Flight.ReachOnce", "Flight.MeetMenu" })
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
            string[] keys = ["Flight.Centre", "Flight.Fast", "Flight.Rendezvous", "Flight.PickDistance", "Flight.Objective", "Flight.KeepDistance"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
