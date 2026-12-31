using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Dock71Tests
{
    [Fact]
    public void StaleFinishCannotDockAfterRetry()
    {
        using var game = Dock65Tests.Pending();
        var before = game.CaptureSnapshot();
        long credits = game.PlayerCredits;
        var first = Send(game, "accept_fee", null)!;
        var p = first.Docking!;
        var next = Send(game, "accept_fee", new("retry", p.AttemptId, []))!;
        Assert.NotEqual(p.AttemptId, next.Docking!.AttemptId);
        Assert.Equal((p.Dock, p.BusyMask, p.Fee), (next.Docking.Dock, next.Docking.BusyMask, next.Docking.Fee));
        Assert.Equal(next.Docking, Send(game, "accept_fee", DockingReferenceRun.Finish(p))!.Docking);
        var retried = Send(game, "accept_fee", new("retry", next.Docking.AttemptId, []))!;
        Assert.Null(Send(game, "refuse_fee", new("cancel", retried.Docking!.AttemptId, [])));
        Assert.False(game.RescueOrigin!.FirstDocked);
        Assert.Equal(before.GameTimeMs, game.CaptureSnapshot().GameTimeMs);
        Assert.Equal(credits, game.PlayerCredits);
        Assert.False(game.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == game.PlayerShipObjectId).IsDocked);
        ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Dock, "SPC-0002");
        Assert.NotEqual(first.InstanceId, game.CaptureSnapshot().ActiveDialogue!.InstanceId);
    }
    internal static DialogueState? Send(SimulationEngine game, string choice, DockRequest? request)
    {
        var frame = game.CaptureSnapshot().ActiveDialogue!;
        game.ReceiveDialogueCommand(new(Guid.NewGuid().ToString("N"), DialogueAction.Choose, frame.InstanceId, frame.Revision, choice) { Docking = request });
        return game.CaptureSnapshot().ActiveDialogue;
    }
}
