using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5836
{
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
