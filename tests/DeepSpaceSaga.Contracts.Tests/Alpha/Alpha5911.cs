using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class Alpha5911
{
    [Fact]
    public void OptionalPayload()
    {
        var old = JsonSerializer.Deserialize<StationJobsSnapshot>("{}")!;
        Assert.Null(old.TripEstimate);
        Assert.DoesNotContain("TripEstimate", JsonSerializer.Serialize(old));
    }

    [Fact]
    public void SingleAndMixedRoundTrip()
    {
        ChapterTripEstimate[] estimates = [
            new("pier", 30, 20, 6.1m, .8m, 19, -9, "fuel"),
            new(null, null, null, null, null, null, null, "mixed")
        ];
        foreach (var estimate in estimates)
        {
            var board = new StationJobsSnapshot([], [], 1) { TripEstimate = estimate };
            Assert.Equal(estimate, JsonSerializer.Deserialize<StationJobsSnapshot>(JsonSerializer.Serialize(board))!.TripEstimate);
        }
    }
}
