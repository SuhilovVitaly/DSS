using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Client.UI.Screens.Station;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using SkiaSharp;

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

    [Theory]
    [InlineData("return", true, null)]
    [InlineData("choose", false, null)]
    [InlineData("restock", false, "port")]
    public async Task EndingShowsJournalAction(string action, bool paid, string? port)
    {
        await using var session = new GameSessionHandle(new ShopScreenConnection(), deferDebugTuningWrites: true);
        var jobs = new StationJobsSnapshot([], [], 0, port) { CompletedOrders = 1, PaidThisTrip = paid };
        var done = new DemoCampaignSnapshot(1, 1, Transport: new() { StationJobs = jobs })
        {
            WreckScan = new("17b", "module", "complete", "field", true)
        };
        session.Buffer.Update(new(1, 100, SimulationSpeed.Speed0, [], DemoCampaign: done));
        var journal = new AuroraShopScreen(session, "orders", alpha: true);
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        canvas.Scale(1.5f);
        foreach (var language in new[] { "Russian", "English" })
        {
            var strings = Alpha5811.Read(language);
            SKColor[] Render()
            {
                using var locale = Localization.UseLocaleForTests(language, strings);
                canvas.Clear();
                journal.Render(canvas, 1280, 720);
                return bitmap.Pixels;
            }
            var actual = Render();
            // Changing just the action must affect the footer, leaving the ending and buttons intact.
            strings["Aurora.Alpha.journal." + action] = "X";
            var probe = Render();
            int start = 852 * bitmap.Width; // (40 + 528) at 150%
            int end = start + 51 * bitmap.Width;
            Assert.True(actual.AsSpan(0, start).SequenceEqual(probe.AsSpan(0, start)));
            Assert.False(actual.AsSpan(start, end - start).SequenceEqual(probe.AsSpan(start, end - start)));
            Assert.True(actual.AsSpan(end).SequenceEqual(probe.AsSpan(end)));
        }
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
