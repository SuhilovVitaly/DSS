using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.GameMenu;
using Silk.NET.Input;
using SkiaSharp;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha6014
{
    [Fact]
    public async Task CancelKeepsProgress()
    {
        await using var v = new Alpha6012.Visit();
        await v.Enter();
        var slot = File.ReadAllBytes(v.Slot);
        foreach (var language in new[] { "Russian", "English" })
        {
            using var scope = Localization.UseLocaleForTests(language, Alpha5811.Read(language));
            using var bitmap = new SKBitmap(1280, 720);
            using var canvas = new SKCanvas(bitmap);
            var menu = new GameMenuScreen(freeport: () => v.Local.FreeportStatus);
            menu.Render(canvas, 1280, 720);
            var open = GameMenuLayout.ButtonRect(GameMenuLayout.Freeport, 1280, 720);
            var accept = GameMenuLayout.ButtonRect(GameMenuLayout.ConfirmReturn, 1280, 720);
            Assert.True(open.Bottom < accept.Top);
            Assert.Equal(ScreenEvent.None, menu.OnMouseDown(open.MidX, open.MidY));
            menu.Render(canvas, 1280, 720);
            Assert.Equal(ScreenEvent.None, menu.OnMouseDown(open.MidX, open.MidY));
            Assert.Equal(ScreenEvent.None, menu.OnKeyDown(Key.Escape));
            Assert.Equal(ScreenEvent.Resume, menu.OnKeyDown(Key.Escape));
            Assert.Equal(ScreenEvent.None, menu.OnMouseDown(open.MidX, open.MidY));
            Assert.Equal(ScreenEvent.None, menu.OnMouseDown(accept.MidX, accept.MidY));
            menu.Render(canvas, 1280, 720);
            Assert.Equal(ScreenEvent.ConfirmFreeportReturn, menu.OnMouseDown(accept.MidX, accept.MidY));
            Assert.Equal(ScreenEvent.None, menu.OnMouseDown(accept.MidX, accept.MidY));
        }
        Assert.Equal(slot, File.ReadAllBytes(v.Slot));
    }

    [Fact]
    public async Task RestartAtPort()
    {
        await using var v = new Alpha6012.Visit();
        await v.Enter();
        var c = v.Game.CaptureSnapshot().DemoCampaign!;
        Assert.True(v.Game.ExecuteDemoCampaign(new AcceptJobOfferCommand("passenger", c.Revision,
            c.Transport!.StationJobs!.Offers.First(o => o.Type == "passenger").Id)).Applied);
        await v.Local.SaveAsync("manual");
        await v.Local.SaveAsync(SaveSlotNaming.ContinuationSlotId);
        var path = Path.Combine(v.Root.FullName, SaveSlotNaming.ToFileName("manual"));
        var bytes = File.ReadAllBytes(path);
        var next = await v.Local.OpenFreeportAsync();
        await using var handle = new GameSessionHandle(next, true);
        await handle.SetSpeedAsync(SimulationSpeed.Speed0);
        using var resources = await ScenarioResources.PrepareAsync(handle);
        Assert.NotNull(resources);
        await SkiaWindow.CommitFreeportAsync(handle, () => true, default);
        using var restarted = SimulationEngine.CreateFromSaveFile(Alpha6012.Settings, v.Slot);
        Assert.True(restarted.CanReturnToFreeport(true));
        Assert.Equal(SimulationSpeed.Speed0, restarted.CaptureSnapshot().CurrentSpeed);
        Assert.Equal(bytes, File.ReadAllBytes(path));
        Assert.False(v.Game.CanReturnToFreeport(true));
        Assert.Null(SkiaWindow.FreeportAction(handle, false));
    }

    [Fact]
    public async Task BlockedForTerminal()
    {
        using var game = Alpha5813.Opening(false);
        Assert.False(game.CanReturnToFreeport());
        await using var v = new Alpha6012.Visit();
        await v.Enter();
        File.WriteAllText(SaveSlotRepository.DefeatFile(v.Root.FullName, v.Game.PointOwner!), "defeat");
        await Assert.ThrowsAsync<InvalidDataException>(() => v.Local.OpenFreeportAsync().AsTask());
    }

    [Fact]
    public async Task BadCandidateKeepsWorld()
    {
        await using var v = new Alpha6012.Visit();
        await v.Enter();
        var bytes = File.ReadAllBytes(v.Slot);
        var candidate = Assert.IsType<LocalGameSessionConnection>(await v.Local.OpenFreeportAsync());
        await using var next = new GameSessionHandle(candidate, true);
        await Assert.ThrowsAsync<InvalidDataException>(() => SkiaWindow.CommitFreeportAsync(next, () => false, default));
        candidate.SaveStageForTests = stage => { if (stage == "before_replace") throw new IOException(); };
        await Assert.ThrowsAsync<IOException>(() => SkiaWindow.CommitFreeportAsync(next, () => true, default));
        Assert.Equal(bytes, File.ReadAllBytes(v.Slot));
        await v.Local.SaveAsync("still-live");
        File.WriteAllText(v.Pin, "{");
        await Assert.ThrowsAnyAsync<Exception>(() => v.Local.OpenFreeportAsync().AsTask());
        Assert.Equal(RescueCheckpointStatus.Failed, v.Local.FreeportStatus);
    }
}
