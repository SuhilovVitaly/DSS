using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0023Tk0003Tests
{
    [Fact]
    public void LocalizedInputs()
    {
        foreach (string key in new[] { "Flight.Cap", "Flight.CapValue", "Flight.BadLimit", "Flight.FixedPass", "Flight.Stale", "Flight.Percent" })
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
        foreach (string key in new[] { "Flight.Cap", "Flight.CapValue", "Flight.BadLimit", "Flight.FixedPass", "Flight.Stale", "Flight.Percent" })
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
            string[] keys = ["Flight.Speed", "Flight.SpeedLimit", "Flight.Mps", "Flight.Percent", "Flight.Max", "Flight.TargetFast"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
