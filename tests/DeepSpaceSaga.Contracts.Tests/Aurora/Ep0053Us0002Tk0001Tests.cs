using System.Collections.Immutable;
using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0053Us0002Tk0001Tests
{
    [Fact]
    public void FrameAcceptance()
    {
        DialogueChoiceSnapshot[] choices = [new("back", "ask", true) { NextNodeId = "1" }, new("exit", "go", true) { EndsScene = true }];
        DialogueState state = new("a", "s", null, "a", "2", 1, false, [.. choices], "hi", "captain", "A", "a.png", ImmutableDictionary<string, string>.Empty);
        var legacy = JsonSerializer.SerializeToNode(state)!.AsObject();
        legacy.Remove("Frame");
        Assert.Null(legacy.Deserialize<DialogueState>()!.Frame);
        foreach (var byRole in new[] { true, false })
        {
            DialogueFrame frame = new("s", "2", byRole ? null : "a", byRole ? "captain" : null, "a", "A", "a.png", "deck", "hi", [.. choices]);
            var saved = JsonSerializer.Serialize(state with { Frame = frame });
            var copy = JsonSerializer.Deserialize<DialogueState>(saved)!.Frame!;
            Assert.Equal(frame, copy with { Choices = frame.Choices });
            Assert.Equal(choices, copy.Choices.ToArray());
        }
    }
}
