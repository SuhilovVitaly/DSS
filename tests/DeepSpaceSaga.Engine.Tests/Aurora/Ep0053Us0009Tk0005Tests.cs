using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0009Tk0005Tests
{
    [Fact]
    public async Task RetryAcceptance()
    {
        string folder = Directory.CreateDirectory(Path.Combine(Environment.GetEnvironmentVariable("DSS_VALIDATION_ROOT") ??
            Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName;
        try
        {
            using var game = ChapterFlow.Start();
            var form = ChapterFlow.Form(game);
            await using var local = new LocalGameSessionConnection(game, folder);
            async Task Choose(string id)
            {
                var state = game.CaptureSnapshot().ActiveDialogue!;
                await local.SendDialogueCommandAsync(new(id, DialogueAction.Choose, state.InstanceId, state.Revision, id));
            }
            Assert.True((await local.ExecuteDemoCampaignAsync(form)).Applied);
            Assert.Equal(RescueCheckpointStatus.Unavailable, local.RescueStatus);
            await Choose("course");
            local.SaveStageForTests = stage => { if (stage == "before_rescue") throw new IOException(); };
            await Choose("fly");
            Assert.Equal(RescueCheckpointStatus.Failed, local.RescueStatus);
            Assert.Equal(form.Profile, game.CaptureSnapshot().DemoCampaign!.Lieutenant);
            local.SaveStageForTests = null;
            await local.RetryRescueWriteAsync();
            Assert.Equal(RescueCheckpointStatus.Ready, local.RescueStatus);
            var arrival = game.CaptureSaveStateForTests(259200000, SimulationSpeed.Speed0, 864000);
            Assert.True(arrival.GameState.ScenarioContext!.ArrivalReached);
            game.LoadScenario(arrival, true);
            await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await local.OpenRescueAsync(new CancellationToken(true)));
            Assert.Equal(38.6m, game.CaptureSnapshot().RescueShuttle!.FuelKg);
            await using var retry = await local.OpenRescueAsync();
            await using var stream = retry.ReadSnapshotsAsync().GetAsyncEnumerator();
            Assert.True(await stream.MoveNextAsync());
            var start = stream.Current;
            Assert.Equal(SimulationSpeed.Speed0, start.CurrentSpeed);
            Assert.Equal(form.Profile, start.DemoCampaign!.Lieutenant);
            Assert.NotNull(start.DemoCampaign.Survey);
            Assert.Equal(125m, start.RescueShuttle!.FuelKg);
            Assert.Equal(0, start.PlayerCredits);
            Assert.Null(start.ActiveDialogue);
        }
        finally { Directory.Delete(folder, true); }
    }
}
