using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Screens.Station;
using Silk.NET.Input;
using SkiaSharp;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha6024
{
    [Fact]
    public void OriginalCommandRetry()
    {
        using var form = new LieutenantForm(new(18, 60, ["face"]));
        form.Insert("Ева");
        ConfirmLieutenantCommand? original = null;
        form.Submit("identity", 3, 5, command =>
        {
            original = command;
            return Task.FromResult(new DemoCampaignResponse(command.CommandId, false, DemoCampaignReasons.Unavailable, 5));
        });
        form.Poll();
        Assert.True(form.RetryPending);
        form.Insert("Мира");
        Assert.Equal("Ева", form.FirstName);
        form.Submit("changed", 4, 6, command =>
        {
            Assert.Same(original, command);
            return Task.FromResult(new DemoCampaignResponse(command.CommandId, true, null, 6));
        });
        form.Poll();
        Assert.False(form.Waiting);
        Assert.True(form.Busy);
    }

    private static async Task Wait(AuroraShopScreen screen, GameSessionHandle handle)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (screen.Writing || handle.DemoCampaign == null)
        {
            if (handle.DemoCampaign != null) screen.Poll(handle.DemoCampaign);
            await Task.Delay(10, timeout.Token);
        }
    }

    [Fact]
    public async Task DeclineThenRetry()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        await using var handle = new GameSessionHandle(v.Local, true);
        var screen = new AuroraShopScreen(handle, "shop", true);
        await Wait(screen, handle);
        using var locale = Localization.UseLocaleForTests("Russian", Alpha5811.Read("Russian"));
        using var surface = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(surface);
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        screen.Submit(order);
        Assert.True(SkiaWindow.ChapterStorageActive(screen));
        await Wait(screen, handle);
        Assert.True(SkiaWindow.ChapterStorageActive(screen));
        Assert.False(handle.DemoCampaign!.Shop!.LightCarrier);
        Assert.True(ChapterStoragePrompt.Failed(handle));
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Escape));
        screen.Render(canvas, 1280, 720);
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(800, 410, MouseButton.Left));
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(800, 410, MouseButton.Left));
        screen.Render(canvas, 1280, 720);
        Assert.Equal(ScreenEvent.None, screen.OnKeyDown(Key.Escape));
        screen.Render(canvas, 1280, 720);
        v.Local.SaveStageForTests = null;
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(460, 410, MouseButton.Left));
        Assert.True(screen.Writing);
        await Wait(screen, handle);
        Assert.True(handle.DemoCampaign!.Shop!.LightCarrier);
        Assert.Equal("Store.saved", screen.Message);
        Assert.False(ChapterStoragePrompt.Failed(handle));
        Assert.False(await SkiaWindow.DiscardChapterAsync(handle));
    }

    [Fact]
    public async Task ExitAfterDiskFull()
    {
        await using var v = new Alpha6012.Visit();
        var order = await ChapterFaultCases.Exchange(v);
        var bytes = File.ReadAllBytes(v.Slot);
        await using var handle = new GameSessionHandle(v.Local, true);
        var screen = new AuroraShopScreen(handle, "shop", true);
        await Wait(screen, handle);
        handle.ActivateAutosave(false);
        Assert.False(SkiaWindow.ChapterStorageActive(screen));
        using var locale = Localization.UseLocaleForTests("English", Alpha5811.Read("English"));
        using var surface = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(surface);
        v.Local.SaveStageForTests = ChapterFaultCases.Fail;
        screen.Submit(order);
        Assert.True(SkiaWindow.ChapterStorageActive(screen));
        await Wait(screen, handle);
        Assert.True(SkiaWindow.ChapterStorageActive(screen));
        screen.Render(canvas, 1280, 720);
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(800, 415, MouseButton.Left));
        screen.Render(canvas, 1280, 720);
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(800, 415, MouseButton.Left));
        Assert.Equal(ScreenEvent.DiscardFailedChapter, screen.OnMouseDown(800, 480, MouseButton.Left));
        Assert.Equal(ScreenEvent.None, screen.OnMouseDown(800, 415, MouseButton.Left));
        v.Local.SaveStageForTests = null;
        Assert.True(await SkiaWindow.DiscardChapterAsync(handle));
        Assert.True(v.Local.ChapterAbandoned);
        await handle.DisposeAsync();
        Assert.Null(handle.Failure);
        Assert.Equal(bytes, File.ReadAllBytes(v.Slot));
        Assert.False((await ChapterFaultCases.Restart(v.Slot)).DemoCampaign!.Shop!.LightCarrier);
    }

    [Fact]
    public async Task RuleRejection()
    {
        await using var v = new Alpha6012.Visit();
        await v.Enter();
        await using var handle = new GameSessionHandle(v.Local, true);
        var screen = new AuroraShopScreen(handle, "shop", true);
        await Wait(screen, handle);
        screen.Submit(ChapterFaultCases.Buy(v.Game, "hull", ShopAction.Exchange));
        await Wait(screen, handle);
        Assert.Equal("Alpha.storage.rejected", screen.Message);
        Assert.Equal(ScreenEvent.CloseContracts, screen.OnKeyDown(Key.Escape));
        Assert.False(await SkiaWindow.DiscardChapterAsync(handle));
        using var form = new LieutenantForm(new(18, 60, ["face"]));
        form.Submit("identity", 1, 1, cmd => Task.FromResult(new DemoCampaignResponse(cmd.CommandId, false, "invalid", 1)));
        form.Poll();
        Assert.False(form.Waiting);
        form.Insert("Мира");
        Assert.Equal("Мира", form.FirstName);
    }
}
