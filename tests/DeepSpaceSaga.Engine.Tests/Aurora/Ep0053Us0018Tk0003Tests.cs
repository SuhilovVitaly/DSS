using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0018Tk0003Tests
{
    [Fact]
    public void OutcomeAcceptance()
    {
        foreach (var destroyed in new[] { false, true })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.BuyHull(game);
            ChapterFlow.Drone(game);
            ChapterFlow.Drone(game, "shmel");
            Assert.True(game.ExecuteDemoCampaign(ChapterFlow.Order(game, "pilot", ShopAction.Hire)).Applied);
            var job = ChapterFlow.Accept(game, "base", "AR-BASE");
            ChapterFlow.At(game, job.Target!.X, job.Target.Y);
            long before = game.PlayerCredits;
            int loyalty = ChapterFlow.Board(game).Loyalty;
            var battle = game.StartTacticalBattle(ChapterFlow.BaseRequest(game));
            Assert.True(battle.Accepted);
            var session = game.TacticalBattleSessionForTests!;
            Assert.Equal(2, session.Battle.Drones.Count(d => d.Side == session.PlayerSide));
            if (destroyed) session.Battle.Carriers.Single(c => c.Id == job.ObjectiveId).Hull = 0;
            var enemy = session.Battle.Drones.Single(d => d.Side != session.PlayerSide);
            var finish = new DebugDestroyTacticalUnitRequest("defense", session.Id, session.Revision, enemy.Id);
            Assert.True(game.DebugDestroyTacticalUnit(finish).Accepted);
            Assert.True(game.DebugDestroyTacticalUnit(finish).Accepted);
            var board = ChapterFlow.Board(game);
            Assert.Equal(destroyed ? "completed" : "failed", board.Obligations.Single(c => c.Type == "base").Status);
            Assert.Equal(before + (destroyed ? job.Payout : -25), game.PlayerCredits);
            Assert.Equal(loyalty + (destroyed ? job.LoyaltyDelta : 0), board.Loyalty);
            AuroraFlow.Reload(game);
            Assert.Equal(before + (destroyed ? job.Payout : -25), game.PlayerCredits);
        }
    }
}
