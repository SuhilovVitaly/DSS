using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class Alpha5921
{
    [Fact]
    public void MissingIsUnknown()
    {
        Assert.Empty(JsonSerializer.Deserialize<StationJobsSnapshot>("{}")!.Cancellations);
        var command = new CancelTransportCommand("id", 2, "one");
        var json = JsonSerializer.Serialize(command);
        Assert.DoesNotContain("ExpectedCancellation", json);
        Assert.Equal(command, JsonSerializer.Deserialize<CancelTransportCommand>(json));
    }

    [Fact]
    public void ZeroIsValid()
    {
        var board = new StationJobsSnapshot([], [], 123)
        {
            Cancellations = [new("one", 0, 0, false), new("two", 10, 15, true)]
        };
        var loaded = JsonSerializer.Deserialize<StationJobsSnapshot>(JsonSerializer.Serialize(board))!;
        Assert.Equal(board.Cancellations.ToArray(), loaded.Cancellations.ToArray());
        var cancel = new CancelTransportCommand("id", 2, "one") { ExpectedCancellation = loaded.Cancellations[0] };
        Assert.Equal(cancel, JsonSerializer.Deserialize<CancelTransportCommand>(JsonSerializer.Serialize(cancel)));
    }

    [Fact]
    public void OldJobShape()
    {
        var job = new JobObligation("one", "offer", "cargo", "port", "", 1, 1000, 300, 0, 100, "active", "normal");
        var json = JsonSerializer.Serialize(job);
        Assert.DoesNotContain("Cancellation", json);
        Assert.Equal(job, JsonSerializer.Deserialize<JobObligation>(json));
    }
}
