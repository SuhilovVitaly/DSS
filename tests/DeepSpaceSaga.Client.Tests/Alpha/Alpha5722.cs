using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Alpha5722 : IDisposable
{
    private readonly DirectoryInfo _profile = Directory.CreateTempSubdirectory();
    private static string Install => Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
    private string Saves => Path.Combine(_profile.FullName, "Saves");
    private Program.LocalGameSessionFactory Factory => new(Install, _profile.FullName, true);
    private string FileFor(string slot) => Path.Combine(Saves, SaveSlotNaming.ToFileName(slot));

    private async Task Foreign(string slot, string scenario)
    {
        await using var other = LocalGameSessionConnection.CreateFromScenarioFile(Path.Combine(Install, "Settings.json"),
            Path.Combine(Install, "Scenarios", scenario, "scenario.json"), Saves, "");
        await other.SaveAsync(slot);
    }

    [Fact]
    public async Task SkipForeignAndBroken()
    {
        await using var good = Factory.CreateSession();
        await good.SaveAsync("good");
        File.SetLastWriteTimeUtc(FileFor("good"), DateTime.UtcNow.AddHours(-1));
        await Foreign("other", "Demo");
        await Foreign("old", "Aurora");
        await Foreign("legacy", "Default");
        File.WriteAllText(FileFor("broken"), "{");
        Assert.Equal("good", Factory.GetLatestValidSave()!.SlotId);
        Assert.Equal(5, Directory.GetFiles(Saves, "*.json").Length);
        string run = ((IScenarioResourceSource)good).ScenarioResources!.Owner.CampaignRunId;
        File.WriteAllText(Path.Combine(Saves, ".aurora-defeat-" + run), "");
        Assert.Null(Factory.GetLatestValidSave());
        Assert.Throws<InvalidDataException>(() => Factory.CreateSessionFromSave("good"));
    }

    [Fact]
    public async Task RejectManualAndQuick()
    {
        await using var current = Factory.CreateSession();
        var owner = ((IScenarioResourceSource)current).ScenarioResources!.Owner;
        await Foreign("manual", "Demo");
        await Foreign(SaveSlots.Quicksave, "Aurora");
        foreach (string slot in new[] { "manual", SaveSlots.Quicksave })
        {
            var bytes = File.ReadAllBytes(FileFor(slot));
            Assert.Throws<InvalidDataException>(() => Factory.CreateSessionFromSave(slot));
            Assert.Equal(bytes, File.ReadAllBytes(FileFor(slot)));
            Assert.Equal(owner, ((IScenarioResourceSource)current).ScenarioResources!.Owner);
        }
        await using (var other = Factory.CreateSession()) await other.SaveAsync("another");
        await using var loaded = Factory.CreateSessionFromSave("another");
        Assert.NotEqual(owner.CampaignRunId, ((IScenarioResourceSource)loaded).ScenarioResources!.Owner.CampaignRunId);
    }

    [Fact]
    public void EmptyDirectorySafe()
    {
        Assert.Empty(Factory.ListSaveSlots());
        Assert.Null(Factory.GetLatestValidSave());
        Assert.False(Factory.HasQuickSave());
        Assert.False(Directory.Exists(Saves));
    }

    [Fact]
    public void RejectMarkedKeyBeforeOpenAndDelete()
    {
        Directory.CreateDirectory(Saves);
        string marked = SaveSlotRepository.DebugPath(Saves, "aurora", "manual");
        Directory.CreateDirectory(Path.GetDirectoryName(marked)!);
        File.WriteAllText(marked, "debug");
        File.WriteAllText(FileFor("manual"), "normal");
        foreach (var key in new[] { "@debug/aurora/manual", "@DEBUG/aurora/manual" })
        {
            Assert.Throws<InvalidDataException>(() => Factory.CreateSessionFromSave(key));
            Assert.Throws<InvalidDataException>(() => Factory.DeleteSaveSlot(key));
        }
        Assert.Equal("debug", File.ReadAllText(marked));
        Assert.Equal("normal", File.ReadAllText(FileFor("manual")));
        Factory.DeleteSaveSlot("manual");
        Assert.False(File.Exists(FileFor("manual")));
    }

    public void Dispose() => _profile.Delete(true);
}
