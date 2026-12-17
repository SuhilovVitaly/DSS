using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0013Tk0004Tests
{
    [Fact]
    public void LocalizedLabelsAndUnits()
    {
        foreach (string key in new[] { "Flight.Clockwise", "Flight.Counterclockwise", "Flight.RadiusInput", "Flight.Circling", "Flight.OrbitBrake", "Flight.OrbitEntry", "Flight.OrbitImpossible", "Flight.OrbitThrust", "Flight.OrbitRate" })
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
        foreach (string key in new[] { "Flight.Clockwise", "Flight.Counterclockwise", "Flight.RadiusInput", "Flight.Circling", "Flight.OrbitBrake", "Flight.OrbitEntry", "Flight.OrbitImpossible", "Flight.OrbitThrust", "Flight.OrbitRate" })
        {
            string[] Args(string lang) => Regex.Matches(Strings(lang)[key], @"[{][^}]+[}]").Select(m => m.Value).Order().ToArray();
            Assert.Equal(Args("Russian"), Args("English"));
        }
    }

    [Fact]
    public void CircleModeLabels()
    {
        foreach (string lang in new[] { "Russian", "English" })
        {
            var text = Strings(lang);
            string[] keys = ["Flight.OrbitObject", "Flight.FlyThrough", "Flight.Clockwise", "Flight.Counterclockwise", "Flight.OrbitBrake", "Flight.OrbitEntry"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
