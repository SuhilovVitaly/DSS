using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0001Tk0001Tests
{
    [Fact]
    public void OneOfTwo()
    {
        foreach (bool pod in new[] { false, true })
        {
            using var e = AuroraFlow.Start();
            var prisoner = AuroraFlow.Capture(e, pod);
            var intro = e.CaptureSnapshot().ActiveDialogue!;
            Assert.Equal(prisoner.Id, intro.ParticipantId);
            var answer = DialogueTests.Choose(e, "continue").ActiveDialogue!;
            Assert.Equal(prisoner.DisplayName, answer.SpeakerDisplayName);
            Assert.Equal(prisoner.PortraitAssetId, answer.SpeakerPortraitImage);
            AuroraFlow.Reload(e);
            Assert.Equal(answer.CurrentNodeId, e.CaptureSnapshot().ActiveDialogue!.CurrentNodeId);
            Assert.Single(e.CaptureSnapshot().DemoCampaign!.Company!.Prisoners!.Prisoners);
        }
    }
}
