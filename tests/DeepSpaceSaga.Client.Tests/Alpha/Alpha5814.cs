using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5814
{
    [Fact]
    public async Task BaseBattleReturnsToMap()
    {
        var root = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
        using var original = SimulationEngine.CreateFromScenarioFile(Path.Combine(root, "Settings.json"),
            Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
        foreach (var answer in new[] { "enter", "scan", "hail", "report", "launch" })
        {
            var d = original.CaptureSnapshot().ActiveDialogue!;
            original.ReceiveDialogueCommand(new(answer, DialogueAction.Choose, d.InstanceId, d.Revision, answer));
        }
        Assert.Null(original.CaptureSnapshot().ActiveDialogue);
        using var point = original.PreparePoint(new(Guid.NewGuid(), Guid.Empty, original.ListScenarioPoints().Revision, Number: 8));
        using var game = point.World;
        var docked = game.CaptureSaveState();
        game.LoadScenario(docked with { GameState = docked.GameState with { PlayerTokens = 5000 } }, true);
        var shop = game.CaptureSnapshot().DemoCampaign!.Shop!;
        var purchase = game.ExecuteDemoCampaign(new ShopCommand("drone", shop.Revision, shop.VisitId, "mukha", ShopAction.BuyDrone));
        Assert.True(purchase.Applied, purchase.Reason);
        var campaign = game.CaptureSnapshot().DemoCampaign!;
        var offer = Assert.Single(campaign.Transport!.StationJobs!.Offers, o => o.Type == "base");
        var accepted = game.ExecuteDemoCampaign(new AcceptJobOfferCommand("accept", campaign.Revision, offer.Id));
        Assert.True(accepted.Applied, accepted.Reason);
        game.ReceiveCommand(new("depart", 1, game.PlayerShipObjectId!, "rescue-bridge", NavigationComputerCommandTypes.Undock));
        var order = Assert.Single(game.CaptureSnapshot().DemoCampaign!.Transport!.StationJobs!.Obligations, j => j.Type == "base");
        var target = order.Target!;
        var flight = game.CaptureSaveState();
        var world = flight.GameState;
        game.LoadScenario(flight with
        {
            GameState = world with
            {
                SpaceObjects = world.SpaceObjects.Select(o => o.ObjectId == world.PlayerShipObjectId
                    ? o with { PositionX = target.X, PositionY = target.Y } : o).ToArray()
            }
        }, true);

        var connection = new Alpha5813.ResultsConnection(game);
        await using var session = new GameSessionHandle(connection);
        var ready = game.CaptureSnapshot();
        await connection.Publish(session, ready);
        var owner = ready.CarrierOperations!;
        var flow = new TacticalBattleFlow(session) { IsBaseOrder = true, RequireBattleResults = true };
        var start = await flow.StartAsync(new("sortie", 53, "aurora-belt")
            { SourceShipId = owner.ShipId, ExpectedCarrierRevision = owner.Revision });
        Assert.True(start?.Accepted);
        var battle = flow.State!;
        Assert.Equal("base/" + order.ContractId, battle.BattleId);
        var end = await flow.DebugDestroyAsync(new("finish", battle.BattleId, battle.Revision, "") { AllEnemies = true });
        Assert.True(end?.Accepted);
        Assert.Equal(TacticalBattlePhase.Over, flow.State!.Phase);
        await connection.Publish(session, game.CaptureSnapshot());
        Assert.True(await flow.OpenResultsAsync());
        var result = game.CaptureSnapshot();
        await connection.Publish(session, result);
        Assert.Equal(battle.BattleId, result.DemoCampaign!.BattleResults!.BattleId);
        Assert.Null(BattleResultsScreen.ChapterOutcome(result.Scenario, result.DemoCampaign, battle.BattleId));
        var view = new BattleResultsScreen(flow, 1);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        view.Render(canvas, 1280, 720);
        Assert.True(view.CanSaveLoad);
        Assert.Equal(ScreenEvent.AcknowledgeBattleResults, view.OnKeyDown(Key.Enter));
        Assert.True(view.ConsumeAcknowledgeRequest());
        Assert.True(await flow.AcknowledgeResultsAsync(view.ConfirmDiscard));
        var after = game.CaptureSnapshot();
        Assert.False(SkiaWindow.ReturnsToMenu(after.Scenario, after.DemoCampaign!.Aurora!.Terminal, false));
        Assert.Null(after.ActiveDialogue);
    }

    [Fact]
    public void LegacyLoss()
    {
        using var game = Alpha5813.Opening(false);
        var snapshot = game.CaptureSnapshot();
        var campaign = snapshot.DemoCampaign!;
        string id = campaign.BattleResults!.BattleId;
        ScenarioView legacy = new("aurora", 1, "loaded");
        Assert.Null(BattleResultsScreen.ChapterOutcome(legacy, campaign, id));
        Assert.False(SkiaWindow.ReturnsToMenu(legacy, campaign.Aurora!.Terminal, false));
        Assert.Equal("loss", BattleResultsScreen.ChapterOutcome(snapshot.Scenario, campaign, id));
        Assert.True(SkiaWindow.ReturnsToMenu(snapshot.Scenario, campaign.Aurora.Terminal, false));
    }
}
