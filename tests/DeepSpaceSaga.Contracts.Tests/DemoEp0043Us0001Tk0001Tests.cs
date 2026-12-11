using System.Collections.Immutable;
using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public class DemoEp0043Us0001Tk0001Tests
{
    private const string Legacy = """
        {"InstanceId":"one","DialogueDefinitionId":"scene","ParticipantId":"captain",
         "CurrentNodeId":"two","Choices":[],"TextKey":"second","SpeakerRole":"Captain","Parameters":{}}
        """;

    [Fact]
    public void OldDialogueJsonHasNoPreviousUtterance()
    {
        var dialogue = JsonSerializer.Deserialize<DialogueState>(Legacy)!;
        Assert.Equal("second", dialogue.TextKey);
        Assert.Null(dialogue.PreviousUtterance);
    }

    [Fact]
    public void RoundTripKeepsPreviousSpeakerAndText()
    {
        var dialogue = JsonSerializer.Deserialize<DialogueState>(Legacy)! with
        {
            PreviousUtterance = new("Engineer", "Mira", "mira.png", "first",
                ImmutableDictionary<string, string>.Empty.Add("station", "Beacon"))
        };
        var restored = JsonSerializer.Deserialize<DialogueState>(JsonSerializer.Serialize(dialogue))!;
        var previous = Assert.IsType<DialogueUtteranceSnapshot>(restored.PreviousUtterance);
        Assert.Equal(("Engineer", "Mira", "mira.png", "first"),
            (previous.SpeakerRole, previous.SpeakerDisplayName, previous.SpeakerPortraitImage, previous.TextKey));
        Assert.Equal("Beacon", previous.Parameters["station"]);
        Assert.Equal("Captain", restored.SpeakerRole);
    }
}
