using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0002Tk0002Tests
{
    [Fact]
    public void ValidateAcceptance()
    {
        DialogueNode one = new("1", "Captain", "hi", [new("next", "ask", "2")], "asset:deck");
        DialogueNode two = new("2", null!, "reply", [new("back", "ask", "1"), new("done", "bye", EndsScene: true)], "asset:deck", "crew");
        DialogueDefinition scene = new("talk", "Talk", "1", false, [one, two]);
        DialogueContentLoader.ValidateFrames(scene);
        void Invalid(DialogueDefinition d, string id)
        {
            var error = Assert.Throws<ContentException>(() => DialogueContentLoader.ValidateFrames(d));
            Assert.Contains("talk/" + id, error.Message);
        }
        Invalid(scene with { Nodes = [one, two with { SpeakerRole = "Captain" }] }, "2");
        Invalid(scene with { Nodes = [one, two with { Choices = [new("go", "ask", "3")] }] }, "2");
        Invalid(scene with { Nodes = [one, two, two with { NodeId = "3" }] }, "3");
        Invalid(scene with { Nodes = [one, two with { Choices = [two.Choices[0]] }] }, "1");
        Invalid(scene with { Nodes = [one, two with { Choices = [new("go", "ask")] }] }, "2");
        DialogueContentLoader.Validate(scene with { Nodes = [one with { Choices = [] }] });
    }
}
