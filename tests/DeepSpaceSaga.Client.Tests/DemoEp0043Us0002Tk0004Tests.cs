using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0002Tk0004Tests
{
    private static string Root => Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
    private static SimulationEngine Demo() => SimulationEngine.CreateFromScenarioFile(
        Path.Combine(Root, "Settings.json"), Path.Combine(Root, "Scenarios/Demo/scenario.json"));

    private static async Task Choose(LocalGameSessionConnection connection, SimulationEngine engine, string choice)
    {
        var node = engine.CaptureSnapshot().ActiveDialogue!;
        await connection.SendDialogueCommandAsync(new("command-" + choice, DialogueAction.Choose, node.InstanceId, node.Revision, choice));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DialogueChoiceMakesNextSnapshotAvailableBeforePeriodicTick(bool saveCheckpoint)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            using var engine = Demo();
            await using var connection = new LocalGameSessionConnection(engine, saveCheckpoint ? directory.FullName : null);
            // Drive the single producer directly so the periodic wait cannot expire during the save.
            await using var stream = engine.RunAsync().GetAsyncEnumerator();
            Assert.True(await stream.MoveNextAsync());
            var node = stream.Current.ActiveDialogue!;
            var command = new DialogueCommand("next-line", DialogueAction.Choose, node.InstanceId, node.Revision, "continue");
            await connection.SendDialogueCommandAsync(command);
            var next = stream.MoveNextAsync();
            bool alreadyAvailable = next.IsCompletedSuccessfully;
            Assert.True(await next);
            Assert.True(alreadyAvailable);
            Assert.Equal("scanner", stream.Current.ActiveDialogue!.CurrentNodeId);
            Assert.Contains(stream.Current.DialogueEvents, e => e.CommandId == command.CommandId);
            if (saveCheckpoint)
            {
                var saved = ScenarioLoader.LoadFromFile(Path.Combine(directory.FullName, SaveSlotNaming.ContinuationSlotId + ".json"), allowNonZeroGameTime: true, isSave: true);
                Assert.Equal(stream.Current.ActiveDialogue.CurrentNodeId, saved.GameState.DialogueState!.ActiveDialogue!.CurrentNodeId);
            }
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task ContinueRestoresCorrectOpeningPhase()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            using var engine = Demo();
            await using var connection = new LocalGameSessionConnection(engine, directory.FullName);
            string slot = Path.Combine(directory.FullName, SaveSlotNaming.ContinuationSlotId + ".json");
            await Choose(connection, engine, "continue");
            var scanner = ScenarioLoader.LoadFromFile(slot, allowNonZeroGameTime: true, isSave: true);
            Assert.Equal("demo", scanner.GameState.ScenarioContext!.ScenarioId);
            Assert.Equal("scanner", scanner.GameState.DialogueState!.ActiveDialogue!.CurrentNodeId);
            await Choose(connection, engine, "sound-alarm");
            using (var resumed = SimulationEngine.CreateFromSaveFile(Path.Combine(Root, "Settings.json"), slot))
            {
                var paused = resumed.CaptureSnapshot();
                Assert.Equal("captain", paused.ActiveDialogue!.CurrentNodeId);
                var crew = paused.CarrierOperations!.Crew;
                Assert.Equal("Navigator", crew.Single(member => member.DisplayName == "Astrid Lind").DialogueDuty);
                Assert.Equal("Scanner", crew.Single(member => member.DisplayName == "Vera Lisova").DialogueDuty);
                Assert.Equal(DemoOpeningPhase.Intro, paused.DemoCampaign!.Opening!.Phase);
            }
            await Choose(connection, engine, "enter-battle");
            using var loaded = SimulationEngine.CreateFromSaveFile(Path.Combine(Root, "Settings.json"), slot);
            Assert.Null(loaded.CaptureSnapshot().ActiveDialogue);
            Assert.Equal(DemoOpeningPhase.ReadyForAmbush, loaded.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task RetryFinalChoicePersistsOriginalCommandAndPreservesWorldReceipts()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            using var engine = Demo();
            await using var connection = new LocalGameSessionConnection(engine, directory.FullName);
            await Choose(connection, engine, "continue");
            await Choose(connection, engine, "sound-alarm");
            var state = engine.CaptureSnapshot();
            var captain = state.ActiveDialogue!;
            var command = new DialogueCommand("durable-enter", DialogueAction.Choose, captain.InstanceId, captain.Revision, "enter-battle");
            engine.ReceiveCommand(new("keep-world-receipt", 1, state.PlayerShipObjectId!, "unknown-module", "unknown-command"));
            connection.SaveStageForTests = stage => { if (stage == "before_replace") throw new IOException("interrupted"); };
            await Assert.ThrowsAsync<IOException>(async () => await connection.SendDialogueCommandAsync(command));
            Assert.Contains(engine.CaptureSnapshot().CommandResults, result => result.CommandId == "keep-world-receipt");
            string slot = Path.Combine(directory.FullName, SaveSlotNaming.ContinuationSlotId + ".json");
            Assert.Equal("captain", ScenarioLoader.LoadFromFile(slot, allowNonZeroGameTime: true, isSave: true).GameState.DialogueState!.ActiveDialogue!.CurrentNodeId);
            connection.SaveStageForTests = null;
            await connection.SendDialogueCommandAsync(command);
            using var restored = SimulationEngine.CreateFromSaveFile(Path.Combine(Root, "Settings.json"), slot);
            Assert.Equal(DemoOpeningPhase.ReadyForAmbush, restored.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task LeavingUnfinishedAmbushPreservesPlayableContinuation()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            string slot = Path.Combine(directory.FullName, SaveSlotNaming.ContinuationSlotId + ".json");
            StartTacticalBattleRequest start;
            string battleId;
            using (var engine = Demo())
            {
                await using var connection = new LocalGameSessionConnection(engine, directory.FullName);
                await Choose(connection, engine, "continue");
                await Choose(connection, engine, "sound-alarm");
                await Choose(connection, engine, "enter-battle");
                var carrier = engine.CaptureSnapshot().CarrierOperations!;
                start = new("opening/restart", 1, "initial") { SourceShipId = carrier.ShipId, ExpectedCarrierRevision = carrier.Revision, RequireBattleResults = true };
                var started = await connection.StartTacticalBattleAsync(start);
                battleId = started.State!.BattleId;
                Assert.Equal(TacticalBattleRejectionCode.WrongPhase, (await connection.ExitTacticalBattleAsync(new("abort", battleId))).Code);
            }
            using var restored = SimulationEngine.CreateFromSaveFile(Path.Combine(Root, "Settings.json"), slot);
            Assert.Equal(DemoOpeningPhase.ReadyForAmbush, restored.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
            var checkpoint = restored.CaptureSaveState();
            var invalid = checkpoint with
            {
                GameState = checkpoint.GameState with
                {
                    DemoCampaign = checkpoint.GameState.DemoCampaign! with
                    { Opening = new(DemoOpeningPhase.Ambush, battleId) }
                }
            };
            Assert.Throws<ScenarioException>(() => restored.LoadScenario(invalid, true));
            await using var resumedConnection = new LocalGameSessionConnection(restored, directory.FullName);
            var resumed = await resumedConnection.StartTacticalBattleAsync(start);
            Assert.True(resumed.Accepted);
            Assert.Equal(battleId, resumed.State!.BattleId);
        }
        finally { directory.Delete(true); }
    }

    [Fact]
    public async Task FailedCheckpointCanBeRetriedWithoutSecondBattle()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            using var engine = Demo();
            await using var connection = new LocalGameSessionConnection(engine, directory.FullName);
            await Choose(connection, engine, "continue");
            await Choose(connection, engine, "sound-alarm");
            await Choose(connection, engine, "enter-battle");
            var carrier = engine.CaptureSnapshot().CarrierOperations!;
            var start = new StartTacticalBattleRequest("opening/initial", 1, "initial")
            { SourceShipId = carrier.ShipId, ExpectedCarrierRevision = carrier.Revision, RequireBattleResults = true };
            connection.SaveStageForTests = _ => throw new IOException("injected write failure");
            await Assert.ThrowsAsync<IOException>(async () => await connection.StartTacticalBattleAsync(start));
            Assert.Null(engine.GetTacticalBattleState());
            connection.SaveStageForTests = null;
            var first = await connection.StartTacticalBattleAsync(start);
            Assert.True(first.Accepted, first.Code.ToString());
            Assert.Equal(first.State!.BattleId, (await connection.StartTacticalBattleAsync(start)).State!.BattleId);
        }
        finally { directory.Delete(true); }
    }
}
