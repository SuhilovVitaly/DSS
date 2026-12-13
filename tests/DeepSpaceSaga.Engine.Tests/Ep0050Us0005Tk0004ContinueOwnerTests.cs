using System.Text.Json.Nodes;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0005Tk0004ContinueOwnerTests
{
    [Fact]
    public async Task VerifyContinueOwner()
    {
        using var pair = new ScenarioPair();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(45));
        var token = timeout.Token;
        var slots = Directory.CreateDirectory(Path.Combine(pair.Folder("a"), "saves")).FullName;
        async Task<AuthoritativeSnapshot> Save(string id)
        {
            pair.Select(id);
            await using var session = LocalGameSessionConnection.CreateFromSettingsFile(pair.Settings, slots);
            await using var stream = session.ReadSnapshotsAsync(token).GetAsyncEnumerator();
            Assert.True(await stream.MoveNextAsync());
            await session.SendDialogueCommandAsync(ScenarioPair.Start, token);
            while (stream.Current.ActiveDialogue == null) Assert.True(await stream.MoveNextAsync());
            var first = stream.Current.ActiveDialogue;
            await session.SendDialogueCommandAsync(new("choose", DialogueAction.Choose, first.InstanceId, first.Revision, "continue"), token);
            while (stream.Current.ActiveDialogue?.Revision == first.Revision) Assert.True(await stream.MoveNextAsync());
            Assert.Equal(id + "2", stream.Current.ActiveDialogue?.CurrentNodeId);
            await session.SaveAsync(id, token);
            return stream.Current;
        }
        var a = await Save("a");
        var b = await Save("b");
        string file = Path.Combine(slots, "a.json");
        File.SetLastWriteTimeUtc(file, DateTime.UtcNow.AddMinutes(-5));
        Assert.NotEqual(a.Scenario, b.Scenario);
        string original = File.ReadAllText(pair.Manifest("b"));
        var changed = JsonNode.Parse(original)!;
        changed["storyVersion"] = 2;
        File.WriteAllText(pair.Manifest("b"), changed.ToJsonString());
        Assert.Equal("a", SaveSlotRepository.GetLatestValidSlot(slots, pair.Settings)?.SlotId);
        await using var restored = LocalGameSessionConnection.CreateFromSaveFile(pair.Settings, file, slots);
        await using var snapshots = restored.ReadSnapshotsAsync(token).GetAsyncEnumerator();
        Assert.True(await snapshots.MoveNextAsync());
        var current = snapshots.Current;
        Assert.Equal(a.Scenario, current.Scenario);
        Assert.Equal(a.ActiveDialogue!.CurrentNodeId, current.ActiveDialogue!.CurrentNodeId);
        Assert.Equal(a.ActiveDialogue.ParticipantId, current.ActiveDialogue.ParticipantId);
        Assert.Equal(a.ActiveDialogue.Revision, current.ActiveDialogue.Revision);
        Assert.Equal(a.Quests.ToArray(), current.Quests.ToArray());
        await restored.SendDialogueCommandAsync(ScenarioPair.Start, token);
        Assert.True(await snapshots.MoveNextAsync());
        Assert.Equal(current.ActiveDialogue.Revision, snapshots.Current.ActiveDialogue?.Revision);
        File.WriteAllText(pair.Manifest("b"), original);
        Assert.Equal("b", SaveSlotRepository.GetLatestValidSlot(slots, pair.Settings)?.SlotId);
        Assert.Equal("a", SaveSlotRepository.GetLatestValidSlot(slots, pair.Settings, view =>
        {
            if (view.Owner.ScenarioId == "b") throw new InvalidDataException("broken PNG");
        })?.SlotId);
        Assert.Equal(original, File.ReadAllText(pair.Manifest("b")));
    }
}
