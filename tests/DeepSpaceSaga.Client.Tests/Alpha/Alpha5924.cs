using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5924
{
    private static readonly JobObligation Order = Alpha5832.Job("a");
    private static readonly StationJobsSnapshot Board = new([], [Order], 100)
    {
        Cancellations = [new("a", 10, 15, true), new("b", 0, 0, false)]
    };

    [Fact]
    public void BackNeverSends()
    {
        var prompt = new CancelOrderPrompt();
        Assert.False(prompt.Begin(Board with { Cancellations = [] }, 3, Order));
        Assert.True(prompt.Begin(Board, 3, Order));
        prompt.Back();
        Assert.Null(prompt.Confirm(Board, 3));
        Assert.False(prompt.Open);
    }

    [Fact]
    public void DoubleClickSendsOnce()
    {
        var prompt = new CancelOrderPrompt();
        Assert.True(prompt.Begin(Board, 3, Order));
        var command = prompt.Confirm(Board, 3)!;
        Assert.Equal(Board.Cancellations[0], command.ExpectedCancellation);
        Assert.Equal("a", command.ContractId);
        Assert.Equal(3, command.ExpectedRevision);
        Assert.Null(prompt.Confirm(Board, 3));
    }

    [Fact]
    public void StalePromptCloses()
    {
        void Reject(StationJobsSnapshot board, long revision = 3)
        {
            var prompt = new CancelOrderPrompt();
            Assert.True(prompt.Begin(Board, 3, Order));
            Assert.Null(prompt.Confirm(board, revision));
            Assert.False(prompt.Open);
        }
        Reject(Board, 4);
        Reject(Board with { Obligations = [Alpha5832.Job("b")] });
        Reject(Board with { Obligations = [Order with { Status = "completed" }] });
        Reject(Board with { Cancellations = [new("a", 12, 13, true)] });
        Reject(Board with { Cancellations = [new("a", 10, 15, false)] });
    }
}
