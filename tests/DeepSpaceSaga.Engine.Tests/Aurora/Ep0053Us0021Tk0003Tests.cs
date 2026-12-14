using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0021Tk0003Tests
{
    [Fact]
    public async Task IsolateAcceptance()
    {
        var dir = Directory.CreateDirectory(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ??
            Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Freeport(game);
            var normal = Path.Combine(dir, "Saves");
            Directory.CreateDirectory(normal);
            var slot = Path.Combine(normal, SaveSlotNaming.ToFileName(SaveSlotNaming.ContinuationSlotId));
            File.WriteAllText(slot, ScenarioLoader.Serialize(game.CaptureSaveState()));
            var original = File.ReadAllText(slot);
            await using var local = new LocalGameSessionConnection(game, normal, true);
            var state = await local.ListScenarioPointsAsync();
            var request = new ScenarioPointRequest(Guid.NewGuid(), state.SessionEpoch, state.Revision, Number: 11);
            var key = DebugBranchStorage.BranchKey(game.PointOwner!, game.ScenarioPointRevision);
            var root = DebugBranchStorage.RootFor(normal, key);
            Assert.NotEqual("aurora", key);
            var first = await local.PrepareScenarioPointAsync(request);
            Assert.Null(first.Failure);
            await using (var failed = first.Prepared!)
            {
                local.SaveStageForTests = _ => throw new IOException();
                await Assert.ThrowsAsync<IOException>(() => failed.CommitAsync().AsTask());
            }
            Assert.Null(DebugBranchStorage.Current(root));
            Assert.False(game.CaptureSnapshot().DemoCampaign!.WreckScan!.ChapterComplete);
            local.SaveStageForTests = null;
            var result = await local.PrepareScenarioPointAsync(request);
            Assert.Null(result.Failure);
            await using var point = result.Prepared!;
            await point.CommitAsync();
            await using var adopted = point.Candidate;
            Assert.Equal(11, (await adopted.ListScenarioPointsAsync()).LastReached);
            Assert.Equal(original, File.ReadAllText(slot));
            await using var reload = LocalGameSessionConnection.OpenDebug(AuroraFlow.Settings, normal, key, SaveSlotNaming.ContinuationSlotId);
            Assert.Equal(11, (await reload.ListScenarioPointsAsync()).LastReached);
        }
        finally { Directory.Delete(dir, true); }
    }
}
