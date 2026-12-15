using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053ChapterReviewTests
{
    private static string Scenario => Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json");

    [Theory]
    [InlineData("English", "towards debt")]
    [InlineData("Russian", "в счёт долга")]
    public void JournalShowsActualPayment(string language, string deduction)
    {
        var scope = ScenarioContent.Load(Scenario, "aurora")!;
        using var locale = Localization.UseLocaleForTests(language, language == "English" ? scope.English : scope.Russian);
        var job = new JobObligation("job", "offer", "passenger", "from", "to", 1, 0, 100, 0, 1, "completed", "safe");
        Assert.Equal("+100 ₮", AuroraShopScreen.PaymentText(job));
        Assert.Equal($"+75 ₮ (100 − 25 {deduction})",
            AuroraShopScreen.PaymentText(job with { Payment = new("job", 25, 75) }));
    }

    [Fact]
    public async Task FailedPurchaseIsOnlyPublishedAfterRetry()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            var settings = Path.Combine(TestPaths.ClientOutput, "Settings.json");
            using var source = SimulationEngine.CreateFromScenarioFile(settings, Scenario);
            foreach (string id in new[] { "display", "protocol", "check", "enter", "hail", "retry", "report", "launch" })
            {
                var node = source.CaptureSnapshot().ActiveDialogue!;
                source.ReceiveDialogueCommand(new(id, DialogueAction.Choose, node.InstanceId, node.Revision, id));
            }
            Assert.Null(source.CaptureSnapshot().ActiveDialogue);
            await using var original = new LocalGameSessionConnection(source, dir.FullName, true);
            var state = await original.ListScenarioPointsAsync();
            var result = await original.PrepareScenarioPointAsync(new(Guid.NewGuid(), state.SessionEpoch, state.Revision, Number: 8));
            Assert.Null(result.Failure);
            await using var point = result.Prepared!;
            await point.CommitAsync();
            var local = Assert.IsType<LocalGameSessionConnection>(point.Candidate);
            await using var session = new GameSessionHandle(local, true);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            while (session.DemoCampaign == null) await Task.Delay(10, timeout.Token);
            var store = session.DemoCampaign.Shop!;
            long credits = session.Buffer.Latest!.Snapshot.PlayerCredits;
            var order = new ShopCommand("buy", store.Revision, store.VisitId, "fuel", ShopAction.Refill, null, 1);
            local.SaveStageForTests = stage => { if (stage == "before_replace") throw new IOException(); };
            var failed = session.ExecuteDemoCampaignAsync(order).AsTask();
            Assert.Equal(DemoCampaignReasons.Unavailable, (await failed).Reason);
            Assert.True(GameSessionHandle.NeedsCheckpointRetry(failed));
            Assert.Equal(store.FuelKg, session.DemoCampaign.Shop!.FuelKg);
            Assert.Equal(credits, session.Buffer.Latest!.Snapshot.PlayerCredits);

            local.SaveStageForTests = null;
            var retry = session.ExecuteDemoCampaignAsync(order).AsTask();
            var receipt = await retry;
            Assert.True(receipt.Applied);
            Assert.False(GameSessionHandle.NeedsCheckpointRetry(retry));
            while (session.DemoCampaign.Revision < receipt.Revision) await Task.Delay(10, timeout.Token);
            Assert.Equal(store.FuelKg + 1, session.DemoCampaign.Shop!.FuelKg);
            var slot = SaveSlotRepository.DebugPath(dir.FullName, local.DebugScenario!, SaveSlotNaming.ContinuationSlotId);
            using var saved = SimulationEngine.CreateFromSaveFile(settings, slot);
            Assert.Equal(store.FuelKg + 1, saved.CaptureSnapshot().DemoCampaign!.Shop!.FuelKg);
            Assert.Equal(credits - 2, saved.PlayerCredits);
        }
        finally { dir.Delete(true); }
    }
}
