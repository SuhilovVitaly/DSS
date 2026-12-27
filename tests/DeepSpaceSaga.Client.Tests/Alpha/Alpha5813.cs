using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5813
{
    internal static SimulationEngine Opening(bool win)
    {
        var root = TestPaths.ClientOutput;
        var engine = EngineContentLoader.CreateEngineFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
        foreach (var answer in new[] { "enter", "scan", "hail", "report", "launch" })
        {
            var d = engine.CaptureSnapshot().ActiveDialogue!;
            engine.ReceiveDialogueCommand(new(answer, DialogueAction.Choose, d.InstanceId, d.Revision, answer));
        }
        var snap = engine.CaptureSnapshot();
        Assert.True(engine.StartTacticalBattle(SkiaWindow.OpeningBattleRequest(snap.DemoCampaign!.Opening, snap.CarrierOperations!)!).Accepted);
        var session = engine.TacticalBattleSessionForTests!;
        var drones = session.Battle.Drones.Where(d => (d.Side != session.PlayerSide) == win).ToArray();
        foreach (var drone in drones.Skip(1)) drone.Status = win ? TacticalDroneStatus.Disabled : TacticalDroneStatus.Destroyed;
        Assert.True(engine.DebugDestroyTacticalUnit(new("end", session.Id, session.Revision, drones[0].Id)).Accepted);
        var campaign = engine.CaptureSnapshot().DemoCampaign!;
        Assert.True(engine.ExecuteDemoCampaign(new OpenBattleResultsCommand("open", campaign.Revision, campaign.BattleResults!.BattleId)).Applied);
        return engine;
    }

    [Fact]
    public void LossWithIntactHull()
    {
        using var game = Opening(false);
        var snapshot = game.CaptureSnapshot();
        var campaign = snapshot.DemoCampaign!;
        Assert.False(snapshot.Objects.Single(o => o.ObjectId == snapshot.PlayerShipObjectId).IsDestroyed);
        Assert.True(campaign.Aurora!.Terminal);
        string id = campaign.BattleResults!.BattleId;
        Assert.Equal("loss", BattleResultsScreen.AmbushResult(campaign, id));
        Assert.True(game.ExecuteDemoCampaign(new AcknowledgeBattleResultsCommand("leave", campaign.Revision, id, false)).Applied);
        Assert.True(SkiaWindow.ReturnsToMenu(snapshot.Scenario, true, false));
    }

    [Fact]
    public void OneCaptiveAfterRetry()
    {
        using var game = Opening(true);
        var campaign = game.CaptureSnapshot().DemoCampaign!;
        string id = campaign.BattleResults!.BattleId;
        Assert.Equal("victory", BattleResultsScreen.AmbushResult(campaign, id));
        var command = new AcknowledgeBattleResultsCommand("leave", campaign.Revision, id, true);
        var receipt = game.ExecuteDemoCampaign(command);
        Assert.True(receipt.Applied);
        Assert.Equal(receipt, game.ExecuteDemoCampaign(command));
        var snapshot = game.CaptureSnapshot();
        var prisoner = Assert.Single(snapshot.DemoCampaign!.Company!.Prisoners!.Prisoners);
        Assert.Equal(prisoner.Id, snapshot.ActiveDialogue!.ParticipantId);
    }

    [Fact]
    public void BaseUnaffected()
    {
        using var game = Opening(true);
        var campaign = game.CaptureSnapshot().DemoCampaign!;
        Assert.Null(BattleResultsScreen.AmbushResult(campaign, "base/123"));
        Assert.Null(BattleResultsScreen.AmbushResult(campaign with { Opening = null }, campaign.BattleResults!.BattleId));
    }
}
