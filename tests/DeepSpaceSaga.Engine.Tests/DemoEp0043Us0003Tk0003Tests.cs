using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Tests.Demo;

namespace DeepSpaceSaga.Engine.Tests;

public class DemoEp0043Us0003Tk0003Tests
{
    internal static DemoCampaignSnapshot Open(SimulationEngine engine)
    {
        var campaign = engine.CaptureSnapshot().DemoCampaign!;
        Assert.True(engine.ExecuteDemoCampaign(new OpenBattleResultsCommand("open", campaign.Revision, campaign.BattleResults!.BattleId)).Applied);
        return engine.CaptureSnapshot().DemoCampaign!;
    }

    internal static DemoCampaignSnapshot Arrest(SimulationEngine engine, DemoCampaignSnapshot campaign)
    {
        var loot = campaign.Rewards!.Loot!;
        var pilot = loot.Objects.First(o => o.Pilot is { Alive: true, Captured: false });
        var receipt = engine.ExecuteDemoCampaign(new ArrestPilotCommand("arrest/" + pilot.ObjectId, campaign.Revision, loot.BattleId, pilot.ObjectId));
        Assert.True(receipt.Applied, receipt.Reason);
        return engine.CaptureSnapshot().DemoCampaign!;
    }

    [Fact]
    public void ConfirmDiscardCannotBypassCapture()
    {
        using var engine = DemoEp0043Us0003Tk0002Tests.Won();
        var campaign = Open(engine);
        Assert.True(campaign.Rewards!.Loot!.RequiresPrisonerBeforeExit);
        var response = engine.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("exit", campaign.Revision, campaign.BattleResults!.BattleId, true));
        Assert.Equal(BattleLootReasons.PrisonerRequired, response.Reason);
        Assert.Equal(BattleResultsStage.Open, engine.CaptureSnapshot().DemoCampaign!.BattleResults!.Stage);
    }

    [Fact]
    public void CaptureUnblocksFinishAndKeepsFirstPrisoner()
    {
        using var engine = DemoEp0043Us0003Tk0002Tests.Won();
        var campaign = Arrest(engine, Open(engine));
        Assert.False(campaign.Rewards!.Loot!.RequiresPrisonerBeforeExit);
        var id = Assert.Single(campaign.Company!.Prisoners!.Prisoners).Id;
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("exit", campaign.Revision, campaign.BattleResults!.BattleId, true)).Applied);
        Assert.Equal(id, engine.CaptureSnapshot().DemoCampaign!.Company!.Prisoners!.Prisoners[0].Id);
    }

    [Fact]
    public void DefeatDoesNotEnforceCapture()
    {
        using var engine = DemoEp0033Us0001Tk0003Tests.Demo();
        DialogueTests.Choose(engine, "continue");
        DialogueTests.Choose(engine, "sound-alarm");
        DialogueTests.Choose(engine, "enter-battle");
        var battle = engine.StartTacticalBattle(DemoEp0043Us0002Tk0003Tests.Request(engine, "ambush")).State!;
        foreach (var drone in battle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side == battle.PlayerSide))
        {
            var current = engine.GetTacticalBattleState()!;
            if (current.Phase == TacticalBattlePhase.Over) break;
            Assert.True(engine.DebugDestroyTacticalUnit(new("destroy/" + drone.Id, current.BattleId, current.Revision, drone.Id)).Accepted);
        }
        var campaign = Open(engine);
        Assert.False(campaign.BattleResults!.CanLoot);
        Assert.Null(campaign.Opening);
        Assert.True(engine.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("exit", campaign.Revision, battle.BattleId)).Applied);
    }
}
