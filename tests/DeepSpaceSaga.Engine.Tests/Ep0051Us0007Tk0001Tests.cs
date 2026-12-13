using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0007Tk0001Tests
{
    [Fact]
    public async Task TwoIndependentRoots()
    {

        using var pair = new ScenarioPair(); Ep0051Us0006Tk0001Tests.Install(pair);
        string normal = Path.Combine(pair.Folder("a"), "Saves");
        using var e = SimulationEngine.CreateFromSettingsFile(pair.Settings);
        var saved = e.CaptureSaveState(); var owner = saved.GameState.ScenarioContext!;
        var storage = new DebugBranchStorage(normal, "a", Guid.NewGuid().ToString("N"), owner.CampaignRunId);
        Directory.CreateDirectory(storage.DirectoryPath); File.WriteAllText(Path.Combine(storage.Root, "current"), storage.Generation);
        var debug = storage.Stamp(saved with { GameState = saved.GameState with { ScenarioContext = owner with { BranchKind = "debug", PointRevision = e.PointCatalog.Revision } } });
        File.WriteAllText(storage.PathFor("manual"), ScenarioLoader.Serialize(debug));
        await using var a = LocalGameSessionConnection.CreateFromSettingsFile(pair.Settings, normal);
        await using var b = LocalGameSessionConnection.OpenDebug(pair.Settings, normal, "a", "manual");
        foreach (var slot in new[] { "manual", "quicksave", SaveSlotNaming.ContinuationSlotId })
        {
            await a.SaveAsync(slot); string file = Path.Combine(normal, slot + ".json"); var bytes = File.ReadAllBytes(file); var time = File.GetLastWriteTimeUtc(file);
            await b.SaveAsync(slot); Assert.Equal(bytes, File.ReadAllBytes(file)); Assert.Equal(time, File.GetLastWriteTimeUtc(file));
            Assert.Throws<InvalidDataException>(() => LocalGameSessionConnection.CreateFromSaveFile(pair.Settings, SaveSlotRepository.DebugPath(normal, "a", slot), normal));
            File.Copy(SaveSlotRepository.DebugPath(normal, "a", slot), file, true);
        }
        Assert.Equal(3, SaveSlotRepository.DebugSlots(normal).Count());
        string pointer = Path.Combine(storage.Root, "current");
        foreach (bool missing in new[] { true, false })
        {
            if (missing) File.Delete(pointer); else File.WriteAllText(pointer, "broken");
            Assert.Equal(2, SaveSlotRepository.DebugSlots(normal).Count());
            await using var old = LocalGameSessionConnection.OpenDebug(pair.Settings, normal, "a", "quicksave");
            File.WriteAllText(pointer, "changed");
            await Assert.ThrowsAsync<IOException>(() => old.SaveAsync(SaveSlotNaming.ContinuationSlotId).AsTask());
            Assert.Equal("changed", File.ReadAllText(pointer));
            if (missing) File.Delete(pointer);
            await using var recovered = LocalGameSessionConnection.OpenDebug(pair.Settings, normal, "a", "manual");
            await recovered.SaveAsync(SaveSlotNaming.ContinuationSlotId);
            Assert.NotNull(DebugBranchStorage.Current(storage.Root));
            Assert.Equal(3, SaveSlotRepository.DebugSlots(normal).Count());
        }
        Assert.Null(SaveSlotRepository.GetLatestValidSlot(normal, pair.Settings));
        Assert.Throws<InvalidDataException>(() => SaveSlotRepository.DebugPath(normal, "..", "manual"));
        await Assert.ThrowsAsync<ArgumentException>(() => b.SaveAsync("campaign.-continuation").AsTask());
    }
}
