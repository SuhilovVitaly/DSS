using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0018Tk0002Tests
{
    [Fact]
    public void EngageAcceptance()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.BuyHull(game);
        Assert.Equal("wing", ChapterFlow.Board(game).Offers.Single(o => o.Type == "base").Reason);
        Assert.False(game.StartTacticalBattle(ChapterFlow.BaseRequest(game)).Accepted);
        ChapterFlow.Drone(game);
        var order = ChapterFlow.Accept(game, "base", "AR-BASE");
        Assert.False(game.StartTacticalBattle(ChapterFlow.BaseRequest(game)).Accepted);
        ChapterFlow.At(game, order.Target!.X, order.Target.Y);
        AuroraFlow.Reload(game);
        Assert.False(game.StartTacticalBattle(ChapterFlow.BaseRequest(game) with { Seed = 12 }).Accepted);
        var start = game.StartTacticalBattle(ChapterFlow.BaseRequest(game));
        Assert.True(start.Accepted, start.ToString());
        var map = start.State!;
        Assert.Equal("base/" + order.ContractId, map.BattleId);
        Assert.Single(map.Units, u => u.Kind == TacticalUnitKind.Carrier && u.Id == order.ObjectiveId);
        Assert.Single(map.Units, u => u.Kind == TacticalUnitKind.Drone && u.Side == map.PlayerSide);
        Assert.False(game.ExitTacticalBattle(new("abort", map.BattleId)).Accepted);
    }
}
