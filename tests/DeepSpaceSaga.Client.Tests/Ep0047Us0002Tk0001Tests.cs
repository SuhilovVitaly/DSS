using System.Text.Json;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0002Tk0001Tests
{
    [Fact]
    public void RescueHoldIsHalfTonne()
    {
        var data = JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(TestPaths.ClientOutput, "Data/Modules/Container/modules-container.json")));
        foreach (var (kind, kg) in new[] { ("basic", 100000), ("rescue", 500) })
        {
            var def = data.GetProperty("moduleImplementations").EnumerateArray().Single(x => x.GetProperty("typeId").GetString() == "module.container." + kind);
            Assert.Equal("module.container", def.GetProperty("type").GetString());
            Assert.Equal(kg, def.GetProperty("cargoCapacityKg").GetInt32());
        }
    }
}
