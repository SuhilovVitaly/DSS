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
            var scanner = ScenarioLoader.LoadFromFile(slot);
            Assert.Equal("scanner", scanner.GameState.DialogueState!.ActiveDialogue!.CurrentNodeId);
            await Choose(connection, engine, "enter-battle");
            using var loaded = SimulationEngine.CreateFromSaveFile(Path.Combine(Root, "Settings.json"), slot);
            Assert.Null(loaded.CaptureSnapshot().ActiveDialogue);
            Assert.Equal(DemoOpeningPhase.ReadyForAmbush, loaded.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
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
