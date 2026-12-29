using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Dock21Tests
{
    [Fact]
    public void PermitRoundTripsWithoutVerdict()
    {
        var old = new DialogueCommand("id", DialogueAction.Choose, "frame", 1, "accept_fee");
        var json = JsonSerializer.Serialize(old);
        Assert.DoesNotContain("Docking", json);
        Assert.Equal(old, JsonSerializer.Deserialize<DialogueCommand>(json));
        var permit = new DockPermit("a", "s", "p", 4, 18, -1, 359999, -3, 14);
        Assert.Equal(permit, JsonSerializer.Deserialize<DockPermit>(JsonSerializer.Serialize(permit)));
        var request = old with { Docking = new("finish", "a", [new(0, "start"), new(0, "speed", 5)]) };
        var data = JsonSerializer.Serialize(request);
        Assert.DoesNotContain("Fee", data);
        Assert.DoesNotContain("Success", data);
        Assert.Equal(request.Docking.Inputs.ToArray(), JsonSerializer.Deserialize<DialogueCommand>(data)!.Docking!.Inputs.ToArray());
    }
}
