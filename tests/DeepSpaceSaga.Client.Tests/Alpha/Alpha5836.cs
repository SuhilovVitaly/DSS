using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5836
{
    [Fact]
    public async Task EditingKeepsOnlyRemainingContracts()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var world = f.Session.Buffer.Latest!.Snapshot;
        var past = Alpha5832.Job("past") with { Status = "completed" };
        var first = Alpha5832.Job("A") with { Target = new("relay", "point", "name", 400, 500, 5), ObjectiveId = "relay" };
        var next = Alpha5832.Job("B") with { Target = new("site", "point", "name", 800, 200, 5), ObjectiveId = "site" };
        var request = new FlightRequest(FlightModes.Route, Points: [new(756, 130), new(400, 500)], ContractIds: ["past", "A"]);
        f.Session.Buffer.Update(world with
        {
            SnapshotSequence = world.SnapshotSequence + 1,
            Flight = new("route", world.PlayerShipObjectId!, "rescue-engine", request, X: 400, Y: 500, Index: 1),
            DemoCampaign = new(1, 1, Transport: new() { StationJobs = new([], [past, first, next], 0) })
        });
        f.Render();
        f.Screen.ShowPointMenu(300, 200, new(800, 200), goal: next.Target);
        Assert.True(f.Screen.ChoosePoint(315, 436));
        f.Screen.StartDraft(f.Screen.CurrentFlightCard.Draft!);
        var sent = Assert.Single(f.Commands).Flight!;
        Assert.Equal(2, sent.Points.Length);
        Assert.False(sent.ContractIds.IsDefaultOrEmpty);
        Assert.Equal(new[] { "A", "B" }, sent.ContractIds.ToArray());
    }

    [Fact]
    public async Task EditedRoute()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var buffer = f.Session.Buffer;
        var world = buffer.Latest!.Snapshot;
        var first = Alpha5832.Job("A");
        var second = Alpha5832.Job("B", "inspection") with
        {
            Target = new("survey", "point", "site", 800, 200, 5),
            ObjectiveId = "survey",
            Reason = "distance"
        };
        void Publish(JobObligation job) => buffer.Update(world with
        {
            SnapshotSequence = buffer.Latest!.Snapshot.SnapshotSequence + 1,
            DemoCampaign = new(1, 1, Transport: new() { StationJobs = new([], [first, job], 0) })
        });
        void Open(JobObligation job)
        {
            f.Session.JournalCourse = new(world.WorldRevision, world.PlayerShipObjectId!, job.Target!, job.ContractId);
            f.Render();
            Assert.NotNull(f.Screen.CurrentFlightCard.Draft);
        }
        Publish(second);
        Open(second);
        var card = f.Screen.CurrentFlightCard;
        card.Sent("rejected");
        card.Observe(world, new("rejected", "ship", "module", "order", CommandResultStatus.Rejected, 0, "invalid"));
        Assert.Equal("invalid", card.Error);
        Open(first);
        Assert.Null(f.Screen.CurrentFlightCard.Error);
        Assert.Equal(Localization.Get("Flight.BrakingDistance"), GameSessionScreen.PreviewHint("BrakingDistance", true));
        f.Screen.AppendWaypoint(new(800, 200), second.Target, null);
        var draft = f.Screen.CurrentFlightCard.Draft!;
        Assert.Equal(2, draft.Points.Length);
        Publish(second with { Status = "cancelled" });
        f.Screen.StartDraft(draft);
        Assert.Null(f.Screen.CurrentFlightCard.Draft);
        Assert.Empty(f.Commands);
        Assert.True(f.Screen.ConsumeJournalReturn());
    }
}
