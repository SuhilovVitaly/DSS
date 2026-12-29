using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Dock81Tests
{
    [Fact]
    public void ComputerCannotBypassFirstVisit()
    {
        using var game = Dock65Tests.Pending();
        DialogueState? Choose(string op) => Dock71Tests.Send(game, "accept_fee", new(op, null, []));
        var denied = Choose("auto")!;
        Assert.False(denied.Parameters.ContainsKey("sightAuto"));
        Assert.Null(denied.Docking);
        Assert.False(game.RescueOrigin!.FirstDocked);
        Assert.Equal("security", ChapterFlow.Choose(game, "accept_fee").ActiveDialogue?.DialogueDefinitionId);
        foreach (string choice in new[] { "passage", "origin", "home", "orders" }) ChapterFlow.Choose(game, choice);
        foreach (bool manual in new[] { true, false })
        {
            ChapterFlow.Pier(game);
            game.ReceiveCommand(new(Guid.NewGuid().ToString("N"), 1, game.PlayerShipObjectId!, "rescue-bridge", NavigationComputerCommandTypes.Dock, TargetObjectId: "SPC-0002"));
            game.CaptureSnapshot();
            ChapterFlow.Advance(game, 50000);
            Assert.Equal("1", game.CaptureSnapshot().ActiveDialogue!.Parameters["sightAuto"]);
            long before = game.PlayerCredits;
            if (manual)
            {
                var permit = Choose("manual")!.Docking!;
                Assert.Null(Dock71Tests.Send(game, "accept_fee", DockingReferenceRun.Finish(permit)));
            }
            else Assert.Null(Choose("auto"));
            Assert.Equal(before, game.PlayerCredits);
            Assert.True(game.RuntimeObjects.Single(o => o.InitialMotion.ObjectId == game.PlayerShipObjectId).IsDocked);
        }
    }
}
