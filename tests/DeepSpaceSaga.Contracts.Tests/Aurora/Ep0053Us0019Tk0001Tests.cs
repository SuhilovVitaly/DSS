using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0053Us0019Tk0001Tests
{
    [Fact]
    public void SignalAcceptance()
    {
        var request = new ScanWrecksCommand("key", 5, "beacon", "slot");
        var payload = JsonSerializer.Serialize(request);
        Assert.DoesNotContain("FieldId", payload);
        Assert.DoesNotContain("ChapterComplete", payload);
        var before = new WreckScan("beacon", null, "scanner");
        Assert.Null(before.FieldId);
        Assert.False(before.ChapterComplete);
        Assert.Equal(request, JsonSerializer.Deserialize<ScanWrecksCommand>(payload));
    }
}
