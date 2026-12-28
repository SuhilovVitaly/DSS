using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5835
{
    [Fact]
    public async Task KnownBeaconWithoutScannerKeepsDraft()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Session.Buffer.Latest!.Snapshot;
        var job = Alpha5832.Job("A");
        var beacon = new SurveySignal("17b", 44, 33, SurveySource.FleetBeacon);
        var scan = new WreckScan(beacon.Id, null, "scanner", RadiusKm: 10);
        var target = new AuroraTarget(beacon.Id, "beacon", "", beacon.X, beacon.Y, scan.RadiusKm);
        var campaign = new DemoCampaignSnapshot(1, 1, Transport: new() { StationJobs = new([], [job], 0) })
        {
            WreckScan = scan,
            Survey = new([], beacon, new("port", 0, 0, SurveySource.StationEmission))
        };
        f.Session.Buffer.Update(world with { SnapshotSequence = world.SnapshotSequence + 1, DemoCampaign = campaign });
        f.Session.JournalCourse = new(world.WorldRevision, world.PlayerShipObjectId!, job.Target!, job.ContractId);
        f.Render();
        f.Screen.AppendWaypoint(new(beacon.X, beacon.Y), target, null);
        var draft = Assert.IsType<FlightRequest>(f.Screen.CurrentFlightCard.Draft);
        Assert.False(f.Screen.ConsumeJournalReturn());
        Assert.Null(AuroraShopScreen.ScanCommand(scan, campaign.Revision));
        Assert.False(GameSessionScreen.CurrentCourse(new(world.WorldRevision, world.PlayerShipObjectId!, target),
            world with { DemoCampaign = campaign with { Survey = null } }));
        f.Screen.StartDraft(draft);
        var sent = Assert.Single(f.Commands).Flight!;
        Assert.Equal(new FlightPoint(44, 33), sent.Points[1]);
        Assert.Equal("A", Assert.Single(sent.ContractIds));
    }

    [Fact]
    public void EmptyDeparture()
    {
        StationJobsSnapshot jobs = new([], [], 0) { CompletedOrders = 2, CompletedTrips = 1 };
        Assert.Equal("choose", ChapterAction.Resolve(jobs, null).Key);
        Assert.Equal("return", ChapterAction.Resolve(jobs with { PaidThisTrip = true }, null).Key);
        Assert.Equal("restock", ChapterAction.Resolve(jobs with { DockedStationId = "port" }, null).Key);
    }
}
