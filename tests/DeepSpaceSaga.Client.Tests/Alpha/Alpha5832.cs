using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5832
{
    internal static JobObligation Job(string id, string type = "cargo") =>
        new(id, id, type, "port", "", 1, 0, 40, 0, 100, "active", "normal")
        {
            Target = new("pier", "point", "target", 756, 130, 5),
            ObjectiveId = "pier"
        };

    [Fact]
    public void TwoHandoffs()
    {
        var a = Job("a") with { ContactAtMs = 90 };
        var b = Job("b", "passenger") with { ContactAtMs = 85 };
        StationJobsSnapshot board = new([], [b, a], 95);
        Assert.Equal(new ChapterAction(a, "handoff", 2), ChapterAction.Resolve(board, null));
        Assert.Equal(b, ChapterAction.Resolve(board, "b").Job);
        var paid = board with { Obligations = [a, b with { Status = "completed" }], CompletedOrders = 1 };
        Assert.Equal(new ChapterAction(a, "handoff", 1), ChapterAction.Resolve(paid, "b"));
        var done = paid with { Obligations = [.. paid.Obligations.Select(j => j with { Status = "completed" })], CompletedOrders = 2, PaidThisTrip = true };
        var step = ChapterAction.Resolve(done, null);
        Assert.Equal(new ChapterAction(null, "return", 0), step);
        using var locale = Localization.UseLocaleForTests("English", Alpha5811.Read("English").ToImmutableDictionary());
        Assert.Equal("Jobs 2 · Trips 0 · Ready 0", step.Totals(done));
        Assert.Equal("restock", ChapterAction.Resolve(done with { DockedStationId = "port", CompletedTrips = 1, PaidThisTrip = false }, null).Key);
    }

    [Fact]
    public void InspectionAndReturn()
    {
        var failed = Job("old") with { ReturnRequired = true, Status = "failed" };
        var scan = Job("scan", "inspection");
        StationJobsSnapshot jobs = new([], [failed, scan], 99);
        Assert.Equal("inspect", ChapterAction.Resolve(jobs, null).Key);
        var late = jobs with { Obligations = [failed, scan with { Reason = "expired", FirstContactMs = 90 }], ObservedAtGameTimeMs = 105 };
        Assert.Equal("unpaid", ChapterAction.Resolve(late, null).Key);
        Assert.Equal("Job.expired", ChapterAction.Resolve(late, "scan").Key);
        var sortie = Job("battle", "base") with { ObjectiveId = "AR-BASE" };
        Assert.Equal("Job.launch", ChapterAction.Resolve(new([], [sortie], 90), null).Key);
    }

    [Fact]
    public void SelectionAfterLoad()
    {
        var a = Job("a");
        var b = Job("b") with { DeadlineGameTimeMs = 95 };
        StationJobsSnapshot board = new([], [a, b], 78);
        Assert.Equal(a, ChapterAction.Resolve(board, "a").Job);
        Assert.Equal(b, ChapterAction.Resolve(board, null).Job);
        Assert.Equal(b, ChapterAction.Resolve(board, "old").Job);
        Assert.Equal("undock", ChapterAction.Resolve(board with { DockedStationId = "port" }, null).Key);
        Assert.Equal("choose", ChapterAction.Resolve(new([], [], 0, "port"), null).Key);
    }

    [Fact]
    public void TimelyContactPastDeadline()
    {
        var a = Job("a") with { ContactAtMs = 90 };
        var b = Job("b") with { FirstContactMs = 80 };
        StationJobsSnapshot board = new([], [a, b], 111);
        Assert.Equal(new ChapterAction(a, "handoff", 1), ChapterAction.Resolve(board, null));
        Assert.Equal("confirm", ChapterAction.Resolve(board with { ObservedAtGameTimeMs = 95 }, "b").Key);
        Assert.Equal(0, ChapterAction.Remaining(b, board));
        foreach (string language in new[] { "English", "Russian" })
        {
            using var locale = Localization.UseLocaleForTests(language, Alpha5811.Read(language).ToImmutableDictionary().Add("target", new string('W', 256)));
            Assert.StartsWith(language == "Russian" ? "Передать" : "Hand over", ChapterAction.Resolve(board, null).Instruction());
        }
    }
}
