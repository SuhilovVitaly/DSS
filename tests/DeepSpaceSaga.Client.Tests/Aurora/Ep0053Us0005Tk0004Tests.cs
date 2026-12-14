using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0005Tk0004Tests
{
    [Fact]
    public async Task MenuAcceptance()
    {
        var root = TestPaths.ClientOutput;
        string settings = Path.Combine(root, "Settings.json");
        SimulationEngine Create() => EngineContentLoader.CreateEngineFromScenarioFile(settings, Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
        foreach (bool destroyed in new[] { true, false })
        {
            var temp = Directory.CreateTempSubdirectory();
            try
            {
                using var engine = Create();
                foreach (string answer in new[] { "display", "protocol", "confirm", "enter", "hail", "retry", "report", "launch" })
                {
                    var d = engine.CaptureSnapshot().ActiveDialogue!;
                    engine.ReceiveDialogueCommand(new(answer, DialogueAction.Choose, d.InstanceId, d.Revision, answer));
                }
                var snap = engine.CaptureSnapshot();
                var request = SkiaWindow.OpeningBattleRequest(snap.DemoCampaign!.Opening, snap.CarrierOperations!)!;
                await using var local = new LocalGameSessionConnection(engine, temp.FullName);
                var battle = (await local.StartTacticalBattleAsync(request)).State!;
                var checkpoint = Assert.Single(Directory.GetFiles(temp.FullName, "*.json"));
                using var resume = EngineContentLoader.CreateEngineFromSaveFile(settings, checkpoint);
                Assert.Equal(DemoOpeningPhase.ReadyForAmbush, resume.CaptureSnapshot().DemoCampaign!.Opening!.Phase);
                Assert.True(resume.StartTacticalBattle(request).Accepted);
                if (destroyed) engine.TacticalBattleSessionForTests!.Battle.Carriers.Single(c => c.Side == battle.PlayerSide).Hull = 0;
                foreach (var d in battle.Units.Where(u => u.Kind == TacticalUnitKind.Drone && u.Side == battle.PlayerSide))
                {
                    var state = engine.GetTacticalBattleState()!;
                    if (state.Phase == TacticalBattlePhase.Over) break;
                    Assert.True((await local.DebugDestroyTacticalUnitAsync(new("loss/" + d.Id, battle.BattleId, state.Revision, d.Id))).Accepted);
                }
                var owner = engine.CaptureScenarioResources()!.Owner;
                Assert.True(SkiaWindow.ReturnsToMenu(owner, engine.CaptureSnapshot().DemoCampaign!.Aurora!.Terminal, false));
                Assert.False(SkiaWindow.ReturnsToMenu(owner, true, true));
                Assert.False(SkiaWindow.ReturnsToMenu(owner with { StoryVersion = 1 }, true, false));
                Assert.Null(SaveSlotRepository.GetLatestValidSlot(temp.FullName, settings));
                Assert.Throws<InvalidDataException>(() => LocalGameSessionConnection.CreateFromSaveFile(settings, checkpoint));
                using var fresh = Create();
                Assert.NotEqual(owner.CampaignRunId, fresh.PointOwner!.CampaignRunId);
            }
            finally { temp.Delete(true); }
        }
    }
}
