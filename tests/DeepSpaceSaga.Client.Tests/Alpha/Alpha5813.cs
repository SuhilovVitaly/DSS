using System.Threading.Channels;
using DeepSpaceSaga.Client.Tests.Demo;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens;
using Silk.NET.Input;
using SkiaSharp;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5813
{
    private sealed class ResultsConnection(SimulationEngine game) : IGameSessionConnection
    {
        private readonly Channel<AuthoritativeSnapshot> _updates = Channel.CreateUnbounded<AuthoritativeSnapshot>();

        internal async Task Publish(GameSessionHandle session, AuthoritativeSnapshot world)
        {
            await _updates.Writer.WriteAsync(world);
            await DemoEp0036Us0007Tk0004Tests.WaitFor(() => ReferenceEquals(session.DemoCampaign, world.DemoCampaign));
        }

        public IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync(CancellationToken cancellationToken = default) =>
            _updates.Reader.ReadAllAsync(cancellationToken);
        public ValueTask<DemoCampaignResponse> ExecuteDemoCampaignAsync(DemoCampaignCommand command, CancellationToken cancellationToken = default) =>
            ValueTask.FromResult(game.ExecuteDemoCampaign(command));
        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SetObjectInteractionStateAsync(string? activeObjectId, string? selectedObjectId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default) => throw new NotSupportedException();
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    [Fact]
    public async Task LossWaitsForMatchingResultsRevision()
    {
        using var game = Opening(false, open: false);
        var connection = new ResultsConnection(game);
        await using var session = new GameSessionHandle(connection);
        await connection.Publish(session, game.CaptureSnapshot());
        var flow = new TacticalBattleFlow(session) { RequireBattleResults = true, IsOpeningAmbush = true };
        Assert.True(flow.AdoptRecoveredEncounter(game.GetTacticalBattleState()!));
        Assert.True(await flow.OpenResultsAsync());
        Assert.True(session.DemoCampaign!.Revision < flow.OpenedResultsReceipt!.Revision);
        var view = new BattleResultsScreen(flow, 1);
        using var bitmap = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(bitmap);
        void Waiting()
        {
            view.Render(canvas, 1280, 720);
            Assert.False(view.CanSaveLoad);
            Assert.Equal(ScreenEvent.None, view.OnKeyDown(Key.F5));
            Assert.Equal(ScreenEvent.None, view.OnKeyDown(Key.F9));
            Assert.Equal(ScreenEvent.None, view.OnKeyDown(Key.Enter));
            Assert.True(view.ExitBounds.IsEmpty);
            Assert.False(view.ConsumeAcknowledgeRequest());
        }
        Waiting();
        var world = game.CaptureSnapshot();
        var campaign = world.DemoCampaign!;
        await connection.Publish(session, world with
        {
            DemoCampaign = campaign with { BattleResults = campaign.BattleResults! with { BattleId = "other" } }
        });
        Waiting();
        await connection.Publish(session, game.CaptureSnapshot());
        view.Render(canvas, 1280, 720);
        Assert.False(view.ExitBounds.IsEmpty);
        Assert.False(view.CanSaveLoad);
        Assert.Equal(ScreenEvent.AcknowledgeBattleResults, view.OnKeyDown(Key.Enter));
    }

    internal static SimulationEngine Opening(bool win, bool open = true)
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
        if (!open) return engine;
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
