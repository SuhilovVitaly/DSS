using DeepSpaceSaga.Contracts;
using System.Reflection;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Dock65Tests
{
    [Fact]
    public void FirstVisitRequiresVerifiedLock()
    {
        using var game = Pending();
        var original = game.CaptureSnapshot();
        var d = original.ActiveDialogue!;
        var objects = (List<SpaceObjectRuntime>)typeof(SimulationEngine).GetField("_objects", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(game)!;
        int station = objects.FindIndex(o => o.InitialMotion.ObjectId == "SPC-0002");
        long credits = objects[station].Credits;
        var accept = new DialogueCommand("accept", DialogueAction.Choose, d.InstanceId, d.Revision, "accept_fee");
        objects[station] = objects[station] with { PortFeeCreditsPerDay = game.PlayerCredits + 1 };
        game.ReceiveDialogueCommand(accept with { CommandId = "short" });
        Assert.Null(game.CaptureSnapshot().ActiveDialogue!.Docking);
        Assert.Equal(credits, objects[station].Credits);
        typeof(SimulationEngine).GetProperty(nameof(game.PlayerCredits))!.SetValue(game, 50L);
        objects[station] = objects[station] with { PortFeeCreditsPerDay = 7 };
        game.ReceiveDialogueCommand(accept);
        var frame = game.CaptureSnapshot().ActiveDialogue!;
        var p = Assert.IsType<DockPermit>(frame.Docking);
        Assert.Equal(7, p.Fee);
        game.ReceiveDialogueCommand(accept);
        game.ReceiveDialogueCommand(accept with { CommandId = "stale" });
        game.ReceiveDialogueCommand(accept with { CommandId = "again", ExpectedRevision = frame.Revision });
        game.ReceiveDialogueCommand(accept with { CommandId = "miss", ExpectedRevision = frame.Revision, Docking = new("finish", p.AttemptId, []) });
        Assert.Equal(p, game.CaptureSnapshot().ActiveDialogue!.Docking);
        Assert.False(game.RescueOrigin!.FirstDocked);
        Assert.Equal(50, game.PlayerCredits);
        Assert.Equal(credits, objects[station].Credits);
        var finish = accept with { CommandId = "success", ExpectedRevision = frame.Revision, Docking = DockingReferenceRun.Finish(p) };
        game.ReceiveDialogueCommand(finish);
        game.ReceiveDialogueCommand(finish);
        game.ReceiveDialogueCommand(finish with { CommandId = "late" });
        var after = game.CaptureSnapshot();
        Assert.Equal("security", after.ActiveDialogue?.DialogueDefinitionId);
        Assert.Equal(original.GameTimeMs, after.GameTimeMs);
        Assert.Equal(43, game.PlayerCredits);
        Assert.Equal(credits + 7, objects[station].Credits);
        Assert.True(game.RescueOrigin!.FirstDocked);
    }
    internal static SimulationEngine Pending()
    {
        var game = ChapterFlow.Start();
        ChapterFlow.Fly(game);
        ChapterFlow.Arrive(game, true);
        return game;
    }
}
