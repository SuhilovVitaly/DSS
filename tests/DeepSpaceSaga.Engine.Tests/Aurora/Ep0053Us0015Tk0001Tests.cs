using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0015Tk0001Tests
{
    [Fact]
    public void VisitsAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Freeport(game);
        Assert.Null(ChapterFlow.Store(game).Invitation);
        ChapterFlow.Trip(game);
        var first = ChapterFlow.Store(game).Invitation!;
        AuroraFlow.Reload(game);
        Assert.Equal(first, ChapterFlow.Store(game).Invitation);
        Assert.True(game.ExecuteDemoCampaign(ChapterFlow.Order(game, first.Id, ShopAction.Defer)).Applied);
        Assert.Null(ChapterFlow.Store(game).Invitation);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        ChapterFlow.Return(game);
        Assert.Null(ChapterFlow.Store(game).Invitation);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Undock);
        ChapterFlow.Return(game);
        Assert.NotEqual(first.SpeakerId, ChapterFlow.Store(game).Invitation!.SpeakerId);
    }
}
