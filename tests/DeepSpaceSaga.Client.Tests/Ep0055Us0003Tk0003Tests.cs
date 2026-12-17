using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0003Tk0003Tests
{
    [Fact]
    public void LocalizedLabelsAndUnits()
    {
        Assert.Equal("м/с", Strings("Russian")["Flight.Mps"]);
        Assert.Equal("m/s", Strings("English")["Flight.Mps"]);
        Assert.NotEqual(Strings("Russian")["Flight.SetSpeed"], Strings("English")["Flight.SetSpeed"]);
    }

    [Fact]
    public void ReasonKeysAndArgumentsMatch()
    {
        foreach (var lang in new[] { "English", "Russian" })
        {
            var text = Strings(lang);
            Assert.Contains("4000", string.Format(text["Flight.SpeedRange"], 4000));
            Assert.Contains("27", string.Format(text["Flight.BrakePath"], 27, 11));
            Assert.Contains("11", string.Format(text["Flight.BrakePath"], 27, 11));
        }
    }

    [Fact]
    public void StopMaxParityLabels()
    {
        foreach (var lang in new[] { "English", "Russian" })
        {
            var text = Strings(lang);
            Assert.Equal("MAX", text["Flight.Max"]);
            Assert.Equal(5, new[] { "Stop", "Max", "WorldRate", "SpeedLimit", "SetSpeed" }.Select(k => text["Flight." + k]).Distinct().Count());
        }
    }
}
