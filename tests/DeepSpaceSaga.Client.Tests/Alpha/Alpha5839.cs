using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5839
{
    [Fact]
    public async Task AppendFromMenu()
    {
        await using var f = new ManualManeuverInputTests.Fixture();
        var buffer = f.Session.Buffer;
        var world = buffer.Latest!.Snapshot;
        var first = Alpha5832.Job("A");
        var second = Alpha5832.Job("B") with { Target = new("relay", "point", "name", 400, 500, 5), ObjectiveId = "relay" };
        void Publish(JobObligation job) => buffer.Update(world with
        {
            SnapshotSequence = buffer.Latest!.Snapshot.SnapshotSequence + 1,
            DemoCampaign = new(1, 1, Transport: new() { StationJobs = new([], [first, job], 0) })
        });
        Publish(second);
        f.Session.JournalCourse = new(world.WorldRevision, world.PlayerShipObjectId!, first.Target!, first.ContractId);
        f.Render();
        f.Screen.ShowPointMenu(300, 200, new(400, 500), goal: second.Target);
        Assert.True(f.Screen.ChoosePoint(315, 436));
        var draft = f.Screen.CurrentFlightCard.Draft!;
        Assert.Equal(2, draft.Points.Length);
        Publish(second with { Status = "cancelled" });
        f.Screen.StartDraft(draft);
        Assert.True(f.Screen.ConsumeJournalReturn());
        Assert.Empty(f.Commands);
    }
}
