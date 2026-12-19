using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class EventPortraitTests
{
    [Theory]
    [InlineData(CrewGender.Female, PortraitEdition.W11, 10)]
    [InlineData(CrewGender.Male, PortraitEdition.M11, 2)]
    public void AllEventActorsAreReachableAndRepeatable(CrewGender gender, PortraitEdition edition, int count)
    {
        var seen = new HashSet<string>();
        var deck = new EventPortraits(42);
        var replay = new EventPortraits(42);
        for (int i = 0; i < count; i++)
        {
            var face = deck.Draw(gender);
            replay.Draw(gender == CrewGender.Male ? CrewGender.Female : CrewGender.Male);
            Assert.Equal(face, replay.Draw(gender));
            Assert.True(seen.Add(face.Name));
            Assert.Equal(edition, PackedPortraitCatalog.EditionFor(face.Portrait));
            Assert.True(PackedPortraitCatalog.ContentImageExists(AuroraFlow.Root, face.Portrait));
            Assert.Equal(face.Name, face.Portrait.Split('/')[4].Replace('_', ' '));
        }
        Assert.Contains(deck.Draw(gender).Name, seen);
        Assert.Equal(count, Enumerable.Range(0, 256).Select(i => new EventPortraits((ulong)i).Draw(gender).Name).Distinct().Count());
    }

    [Theory]
    [InlineData(CrewGender.Female, PortraitEdition.W11)]
    [InlineData(CrewGender.Male, PortraitEdition.M11)]
    public void ManualArrestKeepsPilotFromFrozenBattle(CrewGender gender, PortraitEdition edition)
    {
        using var game = AuroraFlow.Start();
        var campaign = AuroraFlow.Win(game);
        var loot = campaign.Rewards!.Loot!;
        var source = loot.Objects.First(o => o.Pilot?.Gender == gender);
        var pilot = source.Pilot!;
        Assert.Equal(edition, PackedPortraitCatalog.EditionFor(pilot.PortraitAssetId!));
        Assert.True(game.ExecuteDemoCampaign(new ArrestPilotCommand("capture", campaign.Revision, loot.BattleId, source.ObjectId)).Applied);
        AuroraFlow.Reload(game);
        var prisoner = Assert.Single(game.CaptureSnapshot().DemoCampaign!.Company!.Prisoners!.Prisoners);
        Assert.Equal(gender, prisoner.Gender);
        Assert.Equal(pilot.DisplayName, prisoner.DisplayName);
        Assert.Equal(pilot.PortraitAssetId, prisoner.PortraitAssetId);
    }

    [Fact]
    public void OnlyMaleSurvivorKeepsM11ThroughLootInterrogationAndReload()
    {
        using var game = ChapterFlow.Start();
        ChapterFlow.Ready(game);
        Assert.True(game.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(game, "male-captive")).Accepted);
        var session = game.TacticalBattleSessionForTests!;
        var enemies = session.Battle.Drones.Where(d => d.Side != session.PlayerSide).ToArray();
        var man = enemies.First(d => d.PilotGender == CrewGender.Male);
        foreach (var drone in enemies.Skip(1))
            drone.Status = drone == man ? TacticalDroneStatus.Disabled : TacticalDroneStatus.Destroyed;
        Assert.True(game.DebugDestroyTacticalUnit(new("last", session.Id, session.Revision, enemies[0].Id)).Accepted);
        var result = DemoEp0043Us0003Tk0003Tests.Open(game);
        var captive = Assert.Single(result.Company!.Prisoners!.Prisoners);
        Assert.Equal(man.Id, captive.SourceDroneId);
        Assert.Equal(CrewGender.Male, captive.Gender);
        Assert.Equal(PortraitEdition.M11, PackedPortraitCatalog.EditionFor(captive.PortraitAssetId!));
        var pilot = Assert.Single(result.Rewards!.Loot!.Objects, o => o.Pilot?.Captured == true).Pilot!;
        Assert.Equal(captive.PortraitAssetId, pilot.PortraitAssetId);
        Assert.True(game.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("close", result.Revision, result.BattleResults!.BattleId, true)).Applied);
        var reply = DialogueTests.Choose(game, "wait").ActiveDialogue!.Frame!;
        Assert.Equal(captive.PortraitAssetId, reply.Portrait);
        Assert.Equal(captive.DisplayName, reply.Caption);
        AuroraFlow.Reload(game);
        Assert.Equal(reply.Portrait, game.CaptureSnapshot().ActiveDialogue!.Frame!.Portrait);
    }
}
