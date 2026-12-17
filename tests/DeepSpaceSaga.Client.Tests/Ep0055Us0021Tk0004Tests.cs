using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;
using System.Text.RegularExpressions;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0021Tk0004Tests
{
    [Fact]
    public void LocalizedInputs()
    {
        foreach (string key in new[] { "Flight.Estimate", "Flight.EstimateZone", "Flight.EstimateEnd", "Flight.EstimateTrip", "Flight.EstimateLeg", "Flight.EstimateTime", "Flight.EstimateFree", "Flight.EstimateCost", "Flight.EstimateReserve", "Flight.EstimateShort", "Flight.EstimateUnknown", "Flight.EstimateFuelUnknown", "Flight.EstimateCoverage", "Flight.EstimateDraft", "Flight.EstimateActive" })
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
        foreach (string key in new[] { "Flight.Estimate", "Flight.EstimateZone", "Flight.EstimateEnd", "Flight.EstimateTrip", "Flight.EstimateLeg", "Flight.EstimateTime", "Flight.EstimateFree", "Flight.EstimateCost", "Flight.EstimateReserve", "Flight.EstimateShort", "Flight.EstimateUnknown", "Flight.EstimateFuelUnknown", "Flight.EstimateCoverage", "Flight.EstimateDraft", "Flight.EstimateActive" })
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
            string[] keys = ["Flight.EstimateZone", "Flight.EstimateEnd", "Flight.EstimateLeg", "Flight.EstimateTrip", "Flight.EstimateDraft", "Flight.EstimateActive", "Flight.EstimateUnknown", "Flight.EstimateCoverage"];
            Assert.Equal(keys.Length, keys.Select(key => text[key]).Distinct().Count());
        }
    }
}
