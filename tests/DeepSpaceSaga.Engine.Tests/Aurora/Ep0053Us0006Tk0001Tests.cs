using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0006Tk0001Tests
{
    [Fact]
    public void ReplayOfSameCampaignKeepsIdentityAcrossRescueSources()
    {
        using var game = ChapterFlow.Start();
        var save = game.CaptureSaveState();
        var fromPod = Assert.Single(ChapterFlow.Win(game, 0).Company!.Prisoners!.Prisoners);
        using var replay = ChapterFlow.Start();
        replay.LoadScenario(save, true);
        var fromDrone = Assert.Single(ChapterFlow.Win(replay, 1).Company!.Prisoners!.Prisoners);
        Assert.NotEqual(fromPod.SourceDroneId, fromDrone.SourceDroneId);
        Assert.Equal(fromPod.PortraitAssetId, fromDrone.PortraitAssetId);
        Assert.Equal(fromPod.DisplayName, fromDrone.DisplayName);
    }

    [Fact]
    public void CaptureAcceptance()
    {
        foreach (int count in new[] { 0, 1, 3 })
        {
            using var game = ChapterFlow.Start();
            var result = ChapterFlow.Win(game, count);
            var survivor = Assert.Single(result.Company!.Prisoners!.Prisoners);
            Assert.Equal(CrewGender.Female, survivor.Gender);
            Assert.NotNull(survivor.PortraitAssetId);
            Assert.StartsWith("Images/Persons/W10/Whole/", survivor.PortraitAssetId);
            Assert.True(PackedPortraitCatalog.ContentImageExists(AuroraFlow.Root, survivor.PortraitAssetId));
            var person = survivor.PortraitAssetId.Split('/')[4];
            Assert.DoesNotContain(person, new[] { "Marek_Havel", "Astrid_Lind", "Vera_Lisova", "Ada_Ferrer",
                "Eleanor_Pike", "Haruka_Senda", "Milagros_Vidal" });
            Assert.Equal(person.Replace('_', ' '), survivor.DisplayName);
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
