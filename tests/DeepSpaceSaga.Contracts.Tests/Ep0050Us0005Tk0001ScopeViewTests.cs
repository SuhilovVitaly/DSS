using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0050Us0005Tk0001ScopeViewTests
{
    [Fact]
    public void VerifyScopeView()
    {
        var legacy = new AuthoritativeSnapshot(1, 0, SimulationSpeed.Speed0, []);
        string old = JsonSerializer.Serialize(legacy);
        Assert.DoesNotContain("\"Scenario\"", old);
        Assert.Null(JsonSerializer.Deserialize<AuthoritativeSnapshot>(old)!.Scenario);
        var current = legacy with { Scenario = new("aurora", 1, "run") };
        string json = JsonSerializer.Serialize(current);
        Assert.Equal(current.Scenario, JsonSerializer.Deserialize<AuthoritativeSnapshot>(json)!.Scenario);
        using var doc = JsonDocument.Parse(json);
        Assert.Equal(new[] { "CampaignRunId", "ScenarioId", "StoryVersion" },
            doc.RootElement.GetProperty("Scenario").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
    }
}
