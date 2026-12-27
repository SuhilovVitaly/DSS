using DeepSpaceSaga.Client.UI.Screens.MainMenu;
using SkiaSharp;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Alpha6033 : IDisposable
{
    private readonly DirectoryInfo _profile = Directory.CreateTempSubdirectory();
    private Program.LocalGameSessionFactory Factory => new(TestPaths.ClientOutput, _profile.FullName, true);
    private string Saves => Path.Combine(_profile.FullName, "Saves");
    private string FilePath(string slot) => Path.Combine(Saves, SaveSlotNaming.ToFileName(slot));
    public void Dispose() => _profile.Delete(true);

    [Fact]
    public async Task OlderSlotNotice()
    {
        await using var game = Factory.CreateSession();
        await game.SaveAsync("A");
        await game.SaveAsync("B");
        var when = new DateTime(2026, 12, 23, 13, 20, 45, DateTimeKind.Utc);
        File.SetLastWriteTimeUtc(FilePath("B"), when);
        File.SetLastWriteTimeUtc(FilePath("A"), when);
        Assert.Null(Factory.SelectAlphaSave().Message);
        File.WriteAllText(FilePath("latest"), "{");
        File.WriteAllText(FilePath(SaveSlots.Quicksave), "null");
        File.SetLastWriteTimeUtc(FilePath("latest"), when.AddHours(2));
        File.SetLastWriteTimeUtc(FilePath(SaveSlots.Quicksave), when.AddHours(1));
        var choice = Factory.SelectAlphaSave();
        Assert.Equal("A", choice.Slot!.SlotId);
        Assert.True(choice.Skipped);
        await using var loaded = new GameSessionHandle(Factory.OpenAlphaSave(choice), true);
        using var resources = await ScenarioResources.PrepareAsync(loaded);
        await choice.ValidateAsync(loaded, resources, default);
        foreach (string language in new[] { "Russian", "English" })
        {
            using var locale = Localization.UseLocaleForTests(language);
            Assert.Contains(when.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture), choice.Message);
            Assert.Contains("A", choice.Message);
            Assert.DoesNotContain(Saves, choice.Message);
            using var bitmap = new SKBitmap(1280, 720);
            using var canvas = new SKCanvas(bitmap);
            AlphaContinueNotice.Draw(canvas, 1280, choice.Message!);
            Assert.NotEqual(0, bitmap.GetPixel(32, 32).Alpha);
        }
        Assert.Equal("{", File.ReadAllText(FilePath("latest")));
        Assert.Equal("null", File.ReadAllText(FilePath(SaveSlots.Quicksave)));
        Assert.ThrowsAny<Exception>(() => Factory.CreateSessionFromSave(SaveSlots.Quicksave));
        Assert.Throws<InvalidDataException>(() => Factory.CreateSessionFromSave("@debug/aurora/test"));
    }

    [Fact]
    public async Task ChangedSlotIsRejected()
    {
        await using var original = Factory.CreateSession();
        await original.SaveAsync("manual");
        var choice = Factory.SelectAlphaSave();
        var file = FilePath("manual");
        var snapshot = await ChapterFaultCases.Restart(file);
        var d = snapshot.ActiveDialogue!;
        await original.SendDialogueCommandAsync(new("enter", DialogueAction.Choose, d.InstanceId, d.Revision, "enter"));
        await original.SaveAsync("manual");
        File.SetLastWriteTimeUtc(file, choice.Slot!.SavedAtUtc);
        var newer = Factory.SelectAlphaSave();
        Assert.Equal(choice.Owner, newer.Owner);
        Assert.NotEqual(choice.Version, newer.Version);
        Assert.Throws<InvalidDataException>(() => Factory.OpenAlphaSave(choice));
        await using var actual = Factory.OpenAlphaSave(newer);
    }

    [Fact]
    public void EmptyStaysInMenu()
    {
        var menu = new MainMenuScreen(true, false);
        var empty = Factory.SelectAlphaSave();
        Assert.Null(empty.Slot);
        Assert.False(empty.Skipped);
        menu.ShowRecoveryError(empty);
        Assert.Equal(Localization.Get("Alpha.recovery.empty"), menu.Status);
        Directory.CreateDirectory(Saves);
        File.WriteAllText(FilePath("bad"), "{");
        var rejected = Factory.SelectAlphaSave();
        Assert.Null(rejected.Slot);
        Assert.True(rejected.Skipped);
        menu.ShowRecoveryError(rejected);
        Assert.Equal(Localization.Get("Alpha.recovery.invalid"), menu.Status);
        Assert.Single(Directory.GetFiles(Saves));
    }

    [Fact]
    public async Task RejectedCandidateNotAdopted()
    {
        await using var original = Factory.CreateSession();
        await original.SaveAsync("older");
        var good = Factory.SelectAlphaSave();
        await using var fresh = Factory.CreateSession();
        await fresh.SaveAsync("newer");
        File.SetLastWriteTimeUtc(FilePath("newer"), good.Slot!.SavedAtUtc.AddHours(1));
        await using var changed = new GameSessionHandle(Factory.CreateSessionFromSave("newer"), true);
        using var resources = await ScenarioResources.PrepareAsync(changed);
        await Assert.ThrowsAsync<InvalidDataException>(() => good.ValidateAsync(changed, resources, default));
        var run = ((IScenarioResourceSource)fresh).ScenarioResources!.Owner.CampaignRunId;
        File.WriteAllText(Path.Combine(Saves, ".aurora-defeat-" + run), "lost");
        var choice = Factory.SelectAlphaSave();
        Assert.True(choice.Skipped);
        Assert.Equal(good.Owner, choice.Owner);
        Assert.Equal("older", choice.Slot!.SlotId);
        Assert.Throws<InvalidDataException>(() => Factory.CreateSessionFromSave("newer"));
    }
}
