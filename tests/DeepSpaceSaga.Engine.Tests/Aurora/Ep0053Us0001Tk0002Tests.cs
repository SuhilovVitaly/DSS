using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0001Tk0002Tests
{
    [Fact]
    public void LegacyAcceptance()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var slots = dir.CreateSubdirectory("slots").FullName;
            var good = Path.Combine(slots, "earlier.json");
            var bad = Path.Combine(slots, "later.json");
            foreach (bool rescued in new[] { false, true })
            {
                using var game = AuroraFlow.Start();
                if (rescued)
                {
                    game.ReceiveDialogueCommand(AuroraFlow.Escape(game));
                    Assert.Equal("rescued", game.CaptureSnapshot().DemoCampaign!.Aurora!.Phase);
                }
                else AuroraFlow.Capture(game);
                var save = game.CaptureSaveState();
                var context = save.GameState.ScenarioContext!;
                File.WriteAllText(good, ScenarioLoader.Serialize(save));
                File.WriteAllText(bad, ScenarioLoader.Serialize(save with
                {
                    GameState = save.GameState with { ScenarioContext = context with { StoryVersion = 99 } }
                }));
                File.SetLastWriteTimeUtc(good, DateTime.UtcNow.AddMinutes(-1));
                var before = File.ReadAllBytes(bad);
                var selected = SaveSlotRepository.GetLatestValidSlot(slots, AuroraFlow.Settings, view =>
                {
                    Assert.Equal(1, view.Owner.StoryVersion);
                    Assert.Equal("Aurora", Path.GetFileName(view.PackageRoot));
                    Assert.NotEmpty(view.Russian);
                });
                Assert.Equal("earlier", selected?.SlotId);
                using var restored = EngineContentLoader.CreateEngineFromSaveFile(AuroraFlow.Settings, good);
                Assert.Equal(game.CaptureSnapshot().ActiveDialogue?.CurrentNodeId, restored.CaptureSnapshot().ActiveDialogue?.CurrentNodeId);
                Assert.Equal(context.CampaignRunId, restored.PointOwner!.CampaignRunId);
                Assert.Throws<ContentException>(() => EngineContentLoader.CreateEngineFromSaveFile(AuroraFlow.Settings, bad));
                Assert.Equal(before, File.ReadAllBytes(bad));
            }
        }
        finally { dir.Delete(true); }
    }
}
