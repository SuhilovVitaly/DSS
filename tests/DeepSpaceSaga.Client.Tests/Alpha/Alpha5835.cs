using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5835
{
    [Fact]
    public void EmptyDeparture()
    {
        StationJobsSnapshot jobs = new([], [], 0) { CompletedOrders = 2, CompletedTrips = 1 };
        Assert.Equal("choose", ChapterAction.Resolve(jobs, null).Key);
        Assert.Equal("return", ChapterAction.Resolve(jobs with { PaidThisTrip = true }, null).Key);
        Assert.Equal("restock", ChapterAction.Resolve(jobs with { DockedStationId = "port" }, null).Key);
    }
}
