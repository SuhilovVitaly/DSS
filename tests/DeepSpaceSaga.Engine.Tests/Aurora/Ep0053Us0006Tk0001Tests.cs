using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0006Tk0001Tests
{
    [Fact]
    public void CaptureAcceptance()
    {
        foreach (int count in new[] { 0, 1, 3 })
        {
            using var game = ChapterFlow.Start();
            var result = ChapterFlow.Win(game, count);
            var survivor = Assert.Single(result.Company!.Prisoners!.Prisoners);
            Assert.Equal(CrewGender.Female, survivor.Gender);
            Assert.Equal(count == 0, survivor.SourceDroneId == SimulationEngine.ChapterPodId);
            var loot = result.Rewards!.Loot!;
            var captured = Assert.Single(loot.Objects, o => o.Pilot?.Captured == true);
            Assert.Equal(survivor.PortraitAssetId, captured.Pilot!.PortraitAssetId);
            var another = loot.Objects.FirstOrDefault(o => o.Pilot is { Captured: false }) ?? captured;
            Assert.False(game.ExecuteDemoCampaign(new ArrestPilotCommand("duplicate", result.Revision, loot.BattleId, another.ObjectId)).Applied);
            AuroraFlow.Reload(game);
            Assert.Equal(survivor, Assert.Single(game.CaptureSnapshot().DemoCampaign!.Company!.Prisoners!.Prisoners));
        }
    }
}
