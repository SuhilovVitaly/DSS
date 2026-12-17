using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0006Tk0002Tests
{
    [Fact]
    public void ConcealAcceptance()
    {
        foreach (int count in new[] { 0, 3 })
        {
            using var engine = ChapterFlow.Start();
            var prisoner = ChapterFlow.Interrogate(engine, count);
            var answer = DialogueTests.Choose(engine, "wait").ActiveDialogue!;
            Assert.Equal(prisoner.Id, answer.Frame!.ParticipantId);
            Assert.Equal(prisoner.PortraitAssetId, answer.Frame.Portrait);
            Assert.Equal(prisoner.DisplayName, answer.Frame.Caption);
            AuroraFlow.Reload(engine);
            var restored = engine.CaptureSnapshot().ActiveDialogue!.Frame!;
            Assert.Equal(prisoner.DisplayName, restored.Caption);
            Assert.Equal(prisoner.PortraitAssetId, restored.Portrait);
            var close = DialogueTests.Choose(engine, count == 0 ? "orders" : "waiting").ActiveDialogue!;
            Assert.Equal("silence", close.CurrentNodeId);
            var snapshot = DialogueTests.Choose(engine, "cell");
            Assert.Null(snapshot.DemoCampaign!.Story?.OpeningInvestigation);
            Assert.NotEqual("sabotage", snapshot.DemoCampaign.Aurora?.Phase);
            var saved = engine.CaptureSaveState().GameState;
            Assert.Equal(prisoner.Id, saved.DemoCampaign!.Confinement!.PrisonerId);
            Assert.Null(saved.DemoCampaign.AuroraMotionMs);
        }
    }
}
