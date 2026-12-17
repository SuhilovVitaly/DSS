

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0013Tk0001Tests
{
    [Fact]
    public void InspectAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        var job = ChapterFlow.Accept(game, "inspection", "survey");
        Assert.Equal("distance", ChapterFlow.Inspect(game, job).Reason);
        ChapterFlow.Pier(game);
        Assert.False(ChapterFlow.Inspect(game, job).Applied);
        ChapterFlow.Advance(game, 10000);
        Assert.False(ChapterFlow.Inspect(game, job, "pier").Applied);
        var result = ChapterFlow.Inspect(game, job);
        Assert.True(result.Applied, result.Reason);
        AuroraFlow.Reload(game);
        Assert.False(ChapterFlow.Inspect(game, job).Applied);
        Assert.Equal(job.Payout, game.CaptureSnapshot().PlayerCredits);
        Assert.Equal("completed", Assert.Single(ChapterFlow.Board(game).Obligations).Status);
    }
}
