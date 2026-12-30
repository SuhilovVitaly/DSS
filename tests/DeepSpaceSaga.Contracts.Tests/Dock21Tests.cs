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
        var request = old with
        {
            Docking = new("finish", permit.AttemptId,
                [new(0, "stop"), new(0, "c"), new(100, "d"), new(500, "a"), new(500, "set", 5)])
        };
        var data = JsonSerializer.Serialize(request);
        Assert.DoesNotContain("Fee", data);
        Assert.DoesNotContain("Success", data);
        var restored = JsonSerializer.Deserialize<DialogueCommand>(data)!;
        Assert.Equal(old, restored with { Docking = null });
        Assert.Equal("finish", restored.Docking!.Operation);
        Assert.Equal(permit.AttemptId, restored.Docking.AttemptId);
        Assert.Equal(request.Docking.Inputs.ToArray(), restored.Docking.Inputs.ToArray());
    }
}
