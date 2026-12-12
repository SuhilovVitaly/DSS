using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0006Tk0003Tests
{
    [Fact]
    public async Task RescueRoundtrip()
    {
        foreach (string failure in new[] { "before_rescue", "after_rescue" })
        {
            string folder = Directory.CreateDirectory(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ?? Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
            try
            {
                using var e = AuroraFlow.Start();
                await using var local = new LocalGameSessionConnection(e, folder);

                var command = AuroraFlow.Escape(e); var prior = e.CaptureSaveState();
                await local.SaveAsync(SaveSlotNaming.ContinuationSlotId);
                var previous = Assert.Single(Directory.GetFiles(folder));
                var bytes = File.ReadAllBytes(previous);
                local.SaveStageForTests = stage => { if (stage == failure) throw new IOException("injected"); };
                await local.SendDialogueCommandAsync(command);
                Assert.Equal(RescueCheckpointStatus.Failed, local.RescueStatus);
                Assert.Equal(bytes, File.ReadAllBytes(previous));
                await Assert.ThrowsAsync<InvalidOperationException>(() => local.SetSimulationSpeedAsync(SimulationSpeed.Speed1).AsTask());
                local.SaveStageForTests = null;
                await local.RetryRescueWriteAsync();
                Assert.Equal(RescueCheckpointStatus.Ready, local.RescueStatus);
                var file = Assert.Single(Directory.GetFiles(folder, "campaign-rescue.json", SearchOption.AllDirectories));
                var original = File.ReadAllBytes(file);
                Assert.Single(SaveSlotRepository.ListSlots(folder));
                await local.SaveAsync("manual");
                Assert.Equal(original, File.ReadAllBytes(file));
                await using var restarted = LocalGameSessionConnection.CreateFromSaveFile(AuroraFlow.Settings, previous, folder);
                await using var candidate = await restarted.OpenRescueAsync();
                await using var stream = candidate.ReadSnapshotsAsync().GetAsyncEnumerator();
                Assert.True(await stream.MoveNextAsync()); Assert.Equal(125m, stream.Current.RescueShuttle!.FuelKg);
                Assert.Equal(12, stream.Current.RescueShuttle.EmergencyRations); Assert.Null(stream.Current.ActiveDialogue);
                using var fork = AuroraFlow.Start();
                fork.LoadScenario(prior, true);
                await using var other = new LocalGameSessionConnection(fork, folder);
                await other.SendDialogueCommandAsync(command with { CommandId = "second-evacuation" });
                Assert.Equal(RescueCheckpointStatus.Ready, other.RescueStatus);
                Assert.NotEqual(e.RescueIdentity, fork.RescueIdentity);
                var paths = Directory.GetFiles(folder, "campaign-rescue.json", SearchOption.AllDirectories);
                Assert.Equal(2, paths.Length);
                File.WriteAllBytes(file, File.ReadAllBytes(paths.Single(p => p != file)));
                await Assert.ThrowsAsync<InvalidDataException>(() => local.OpenRescueAsync().AsTask());
                File.WriteAllText(file, "{");
                await Assert.ThrowsAnyAsync<Exception>(() => local.OpenRescueAsync().AsTask());
                Assert.Equal("rescued", e.CaptureSnapshot().DemoCampaign!.Aurora!.Phase);
            }
            finally { Directory.Delete(folder, true); }
        }
    }
}
