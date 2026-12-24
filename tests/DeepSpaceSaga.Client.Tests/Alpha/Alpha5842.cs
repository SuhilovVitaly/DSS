using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5842
{
    [Fact]
    public async Task FailedWriteNotFinal() => await Scan(true);

    [Fact]
    public async Task ScanShowsFinalOnce() => await Scan(false);

    private static async Task Scan(bool fail)
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            // Scenario point recipes are test inputs, deliberately absent from the alpha distribution.
            string root = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
            string settings = Path.Combine(root, "Settings.json");
            using var game = SimulationEngine.CreateFromScenarioFile(settings, Path.Combine(root, "Scenarios/AuroraV2/scenario.json"));
            foreach (string answer in new[] { "enter", "scan", "hail", "report", "launch" })
            {
                var node = game.CaptureSnapshot().ActiveDialogue!;
                game.ReceiveDialogueCommand(new(answer, DialogueAction.Choose, node.InstanceId, node.Revision, answer));
            }
            Assert.Null(game.CaptureSnapshot().ActiveDialogue);
            await using var original = new LocalGameSessionConnection(game, dir.FullName, true);
            var state = await original.ListScenarioPointsAsync();
            var result = await original.PrepareScenarioPointAsync(new(Guid.NewGuid(), state.SessionEpoch, state.Revision, Number: 10));
            Assert.Null(result.Failure);
            await using var point = result.Prepared!;
            await point.CommitAsync();
            var local = Assert.IsType<LocalGameSessionConnection>(point.Candidate);
            await using var session = new GameSessionHandle(local, true);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(25));
            while (session.DemoCampaign == null) await Task.Delay(10, timeout.Token);
            var before = session.DemoCampaign;
            var command = AuroraShopScreen.ScanCommand(before.WreckScan!, before.Revision)!;
            Assert.NotNull(command);
            var journal = new AuroraShopScreen(session, "orders", true);
            async Task Submit()
            {
                journal.Submit(command);
                while (journal.Writing)
                {
                    journal.Poll(session.DemoCampaign!);
                    await Task.Delay(10, timeout.Token);
                }
            }
            if (fail)
            {
                local.SaveStageForTests = stage => { if (stage == "before_replace") throw new IOException(); };
                await Submit();
                Assert.False(AuroraShopScreen.Finished(true, session.DemoCampaign));
                Assert.NotEqual("Alpha.ending.saved", journal.Message);
                Assert.Null(GameSessionScreen.JournalEnding(true, session.DemoCampaign));
                local.SaveStageForTests = null;
            }
            await Submit();
            Assert.Equal("Alpha.ending.saved", journal.Message);
            var done = session.DemoCampaign!;
            Assert.True(AuroraShopScreen.Finished(true, done));
            Assert.False(AuroraShopScreen.Finished(true, done, writing: true));
            Assert.Null(AuroraShopScreen.ScanCommand(done.WreckScan!, done.Revision));
            var reopened = new AuroraShopScreen(session, "orders", true);
            reopened.Poll(done);
            Assert.Null(reopened.Message);
            Assert.NotNull(GameSessionScreen.JournalEnding(true, done));
            string slot = SaveSlotRepository.DebugPath(dir.FullName, local.DebugScenario!, SaveSlotNaming.ContinuationSlotId);
            using var loaded = SimulationEngine.CreateFromSaveFile(settings, slot);
            Assert.True(AuroraShopScreen.Finished(true, loaded.CaptureSnapshot().DemoCampaign));
        }
        finally { dir.Delete(true); }
    }

    [Fact]
    public void LoadedFinalIsReadable()
    {
        DemoCampaignSnapshot loaded = new(8, 8) { WreckScan = new("17b", "module", "complete", "field", true) };
        Assert.Null(GameSessionScreen.JournalEnding(false, loaded));
        foreach (string language in new[] { "Russian", "English" })
        {
            using var locale = Localization.UseLocaleForTests(language, Alpha5811.Read(language).ToImmutableDictionary());
            Assert.Contains("Ctrl+J", GameSessionScreen.JournalEnding(true, loaded));
            Assert.Null(AuroraShopScreen.ScanCommand(loaded.WreckScan, loaded.Revision));
        }
    }
}
