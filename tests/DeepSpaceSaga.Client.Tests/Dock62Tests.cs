using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;
using DeepSpaceSaga.Engine.LocalClient;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock62Tests
{
    [Fact]
    public async Task FailedFinishStaysOnScreenUntilTheSameCommandIsDurable()
    {
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var game = Alpha5813.Opening(true);
            Assert.True(game.ExecuteDemoCampaign(Alpha6012.Profile(game)).Applied);
            Alpha6012.Arrive(game);
            var local = new LocalGameSessionConnection(game, root.FullName);
            await using var handle = new GameSessionHandle(local);
            var offer = await Dock93Tests.WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId == "permit");
            var screen = new DialogueScreen(handle.Buffer, handle, offer.ActiveDialogue!);
            using var image = new SKBitmap(1280, 720);
            using var canvas = new SKCanvas(image);
            try
            {
                screen.OnKeyDown(Key.Number1);
                var ready = await Dock93Tests.WaitFor(handle, s => s.ActiveDialogue?.Docking != null && !Dock93Tests.Pending(screen));
                var permit = ready.ActiveDialogue!.Docking!;
                string slot = Path.Combine(root.FullName, SaveSlotNaming.ToFileName(ChapterFaultCases.Slot));
                var previous = File.ReadAllBytes(slot);
                var before = game.CaptureSaveState().GameState.DialogueState!.ProcessedCommandIds;
                local.SaveStageForTests = ChapterFaultCases.Fail;
                screen.OnKeyDown(Key.Space);
                var view = screen.Sight!;
                foreach (var input in Alpha6012.Pilot(permit).Inputs) view.Record(input);
                view.Update(150000);
                Assert.Equal("lock", view.Contact?.Status);
                await Dock93Tests.WaitFor(handle, _ =>
                {
                    screen.Render(canvas, image.Width, image.Height);
                    return screen.Error == "send_failed";
                });
                Assert.Null(screen.ActiveSight);
                Assert.Equal(permit, handle.Buffer.Latest!.Snapshot.ActiveDialogue!.Docking);
                Assert.Equal(previous, File.ReadAllBytes(slot));
                var applied = game.CaptureSaveState().GameState.DialogueState!.ProcessedCommandIds;
                string id = Assert.Single(applied.Except(before));
                local.SaveStageForTests = null;
                screen.OnKeyDown(Key.Enter);
                var after = await Dock93Tests.WaitFor(handle, s => s.ActiveDialogue?.DialogueDefinitionId == "security");
                Assert.Single(after.DialogueEvents, e => e.CommandId == id);
                Assert.True(applied.SetEquals(game.CaptureSaveState().GameState.DialogueState!.ProcessedCommandIds));
                Assert.Equal(UI.Screens.ScreenEvent.CloseDialogue, screen.Poll());
                var restored = await ChapterFaultCases.Restart(slot);
                Assert.Equal("security", restored.ActiveDialogue?.DialogueDefinitionId);
                Assert.True(restored.Objects.Single(o => o.ObjectId == restored.PlayerShipObjectId).IsDocked);
            }
            finally { screen.OnDeactivated(); }
        }
        finally { root.Delete(true); }
    }

    [Theory]
    [InlineData(36399, true)]
    [InlineData(36400, false)]
    [InlineData(36408, false)]
    public void CancelUsesClickTime(long now, bool canCancel)
    {
        var view = Approach();
        view.Update(36392);
        Assert.Null(view.Contact);
        var action = view.Decision(new(450, 122), now: now);
        Assert.Equal(canCancel ? "cancel" : null, action?.Operation);
        Assert.Equal(canCancel ? null : "lock", view.Contact?.Status);
    }

    [Fact]
    public void FlightButtonCannotRetryAnUnseenImpact()
    {
        var view = new DockingView(new("a", "s", "p", 4, 18, 1, 0, 2, 0));
        view.KeyDown(Key.Space);
        view.Update(14444);
        Assert.Null(view.Decision(new(450, 238), now: 14445));
        Assert.Equal("impact", view.Contact?.Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FullJournalAllowsCoastingButNotAnotherPulse(bool extra)
    {
        var view = Approach();
        while (view.Inputs.Count < 65_536) view.Record(new(6000, "capture"));
        view.Update(6001);
        Assert.Null(view.Contact);
        if (extra) view.Record(new(6002, "stop"));
        view.Update(36400);
        Assert.Equal(65_536, view.Inputs.Count);
        if (extra) Assert.Equal("invalid", view.Contact?.Status);
        else Assert.Equal(DockMotion.Replay(view.Permit, [.. view.Inputs]), view.Contact);
    }

    [Theory]
    [InlineData(0, "lock")]
    [InlineData(1, "invalid")]
    public void DelayedFrameRespectsPhysicalDeadline(int delay, string status)
    {
        var view = Approach();
        view.Record(new(6000, "stop"));
        view.Record(new(int.MaxValue - 30400L + delay, "capture"));
        view.Update(int.MaxValue + 10L);
        Assert.Equal(status, view.Contact?.Status);
        Assert.Equal(status, DockMotion.Replay(view.Permit, [.. view.Inputs]).Status);
    }

    private static DockingView Approach()
    {
        var v = new DockingView(new("a", "s", "p", 4, 18, 1, 0, 2, 0));
        v.KeyDown(Key.Space);
        foreach (char key in "cddddwwww") v.Record(new(0, key.ToString()));
        for (int i = 0; i < 4; i++) v.Record(new(4000, "s"));
        for (int i = 0; i < 4; i++) v.Record(new(6000, "a"));
        v.Record(new(6000, "capture"));
        return v;
    }

    [Fact]
    public void SealWaitsForAuthoritativeResult()
    {
        var v = Approach();
        v.Update(40000);
        Assert.Equal("lock", v.Contact?.Status);
        Assert.Equal(36400, v.Pose.AtMs);
        const long at = 40000;
        Assert.Null(v.Finish(at));
        Assert.Equal(0, v.PresentContact(at));
        for (int count = 1; count <= 3; count++)
        {
            v.PresentContact(at + count * 370);
            Assert.Equal(count, v.LocksShown);
        }
        Assert.Null(v.Finish(at + 1449));
        var report = v.Finish(at + 1450)!;
        Assert.Equal("finish", report.Operation);
        v.Record(new(at + 2000, "f")); Assert.Equal(report.Inputs.Length, v.Inputs.Count);
        Assert.Null(v.Finish(at + 2001));
    }

    [Fact]
    public void SkippedFramesCannotSkipLocks()
    {
        var view = Approach();
        view.Update(40000);
        view.PresentContact(40000);
        view.PresentContact(46000);
        Assert.Equal(1, view.LocksShown);
        Assert.Null(view.Finish(46000));
        view.PresentContact(46016);
        Assert.Equal(2, view.LocksShown);
        Assert.Null(view.Finish(46016));
        view.PresentContact(46032);
        Assert.Equal(3, view.LocksShown);
        Assert.NotNull(view.Finish(46032));
    }
}
