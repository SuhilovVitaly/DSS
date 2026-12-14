

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0010Tk0001Tests
{
    [Fact]
    public void PortAcceptance()
    {
        foreach (var section in new[] { "orders", "shop" })
        {
            using var game = ChapterFlow.Start();
            ChapterFlow.Dock(game);
            DialogueTests.Choose(game, "passage");
            AuroraFlow.Reload(game);
            var current = game.CaptureSnapshot();
            Assert.Equal("evidence", current.ActiveDialogue!.CurrentNodeId);
            Assert.Equal(0, current.PlayerCredits);
            DialogueTests.Choose(game, "origin");
            var last = DialogueTests.Choose(game, "home");
            Assert.Equal(last.DemoCampaign!.Lieutenant!.PortraitId, last.ActiveDialogue!.Frame!.Portrait);
            DialogueTests.Choose(game, section);
            AuroraFlow.Reload(game);
            Assert.Equal(section, game.CaptureSnapshot().DemoCampaign!.Aurora!.FreeportSection);
            Assert.Null(game.CaptureSnapshot().ActiveDialogue);
        }
    }
}
