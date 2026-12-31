using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Contracts;
using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock92Tests
{
    [Fact]
    public async Task RetryAfterWriteFaultKeepsOneVisit()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var game = Alpha5813.Opening(true);
            Assert.True(game.ExecuteDemoCampaign(Alpha6012.Profile(game)).Applied);
            Alpha6012.Arrive(game);
            await using var local = new LocalGameSessionConnection(game, root.FullName);
            await local.SaveAsync("manual");
            string manual = root.GetFiles("*.json").Single().FullName;
            var untouched = File.ReadAllBytes(manual);
            await local.SaveAsync(ChapterFaultCases.Slot);
            string slot = root.GetFiles("*.json").Single(f => f.FullName != manual).FullName;
            async Task Retry(string id, DockRequest? request)
            {
                var d = game.CaptureSnapshot().ActiveDialogue!;
                var command = new DialogueCommand(id, DialogueAction.Choose, d.InstanceId, d.Revision, "accept_fee") { Docking = request };
                var previous = File.ReadAllBytes(slot);
                local.SaveStageForTests = ChapterFaultCases.Fail;
                await Assert.ThrowsAsync<IOException>(() => local.SendDialogueCommandAsync(command).AsTask());
                Assert.Equal(previous, File.ReadAllBytes(slot));
                local.SaveStageForTests = null;
                await Assert.ThrowsAsync<InvalidOperationException>(() => local.SendDialogueCommandAsync(command with { Docking = new("finish", request?.AttemptId, [new(1, "a")]) }).AsTask());
                await local.SendDialogueCommandAsync(JsonSerializer.Deserialize<DialogueCommand>(JsonSerializer.Serialize(command))!);
            }
            await Retry("ready", null);
            var ready = await ChapterFaultCases.Restart(slot);
            var p = Assert.IsType<DockPermit>(ready.ActiveDialogue!.Docking);
            await Retry("lock", Alpha6012.Pilot(p));
            var after = await ChapterFaultCases.Restart(slot);
            Assert.Equal("security", after.ActiveDialogue?.DialogueDefinitionId);
            Assert.Equal(ready.GameTimeMs, after.GameTimeMs);
            Assert.Equal(ready.PlayerCredits, after.PlayerCredits);
            Assert.Equal(untouched, File.ReadAllBytes(manual));
            Assert.True(after.Objects.Single(o => o.ObjectId == game.PlayerShipObjectId).IsDocked);
        }
        finally { root.Delete(true); }
    }
}
