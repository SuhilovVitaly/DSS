using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Client.Tests.Ep0055Us0001Tk0002Tests;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0055Us0004Tk0003Tests
{
    [Fact]
    public void LegacyOrbitIdStable()
    {
        var defs = Data("Commands/Engine/commands.json").GetProperty("commandDefinitions").EnumerateArray();
        var fly = Assert.Single(defs, d => d.GetProperty("typeId").GetString() == "engine.orbit");
        Assert.Equal("Fly Through", fly.GetProperty("displayName").GetString());
        Assert.Equal("point", fly.GetProperty("target").GetString());
    }

    [Fact]
    public void PassLabelsDistinct()
    {
        foreach (var lang in new[] { "Russian", "English" })
        {
            var text = Strings(lang);
            Assert.NotEqual(text["Flight.FlyThrough"], text["Flight.OrbitObject"]);
            Assert.NotEmpty(text["Flight.NeedSpeed"]);
        }
    }

    [Fact]
    public void PassEntryParityLabels()
    {
        Assert.Contains("Ctrl+ЛКМ", Strings("Russian")["Flight.PassHint"]);
        Assert.Contains("Ctrl+LMB", Strings("English")["Flight.PassHint"]);
    }
}
