using System.Text.Json;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0047Us0001Tk0001Tests
{
    [Fact]
    public void LoadsShuttleProfile()
    {
        foreach (string dir in new[] { Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client"), TestPaths.ClientOutput })
        {
            JsonElement Find(string file, string section, string id) => JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(dir, "Data", file))).GetProperty(section).EnumerateArray().Single(x => x.GetProperty("typeId").GetString() == id);
            JsonElement Hull(string id) => Find("Ships/ship-classes.json", "shipClasses", id);
            var hull = Hull("ship.rescue-shuttle");
            Assert.Equal(60, hull.GetProperty("hullMax").GetInt32());
            Assert.False(hull.TryGetProperty("tacticalManeuver", out _));
            Assert.Equal(400, Hull("ship.tetrarch").GetProperty("hullMax").GetInt32());
            var motor = Find("Modules/Engine/modules-engine.json", "moduleImplementations", "module.engine.rescue");
            Assert.Equal(150, motor.GetProperty("fuelCapacityKg").GetInt32());
            Assert.Equal(1000, motor.GetProperty("maxSpeedMps").GetInt32());
            Assert.Equal(10, motor.GetProperty("fuelEfficiencyKmPerKg").GetInt32());
        }
    }
}
