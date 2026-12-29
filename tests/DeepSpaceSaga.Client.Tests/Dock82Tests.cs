using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;
using System.Collections.Immutable;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock82Tests
{
    [Fact]
    public void CaptainChoosesFinalApproach()
    {
        var d = new DialogueState("id", "freeport", "SPC-0002", "p", "permit", 0, false, [new("accept_fee", "yes", true), new("refuse_fee", "no", true)], "ask", "operator", null, null, ImmutableDictionary<string, string>.Empty);
        Assert.Same(d, DialogueScreen.Present(d));
        var visit = d with { Parameters = d.Parameters.Add("sightAuto", "1") };
        var choices = DialogueScreen.Present(visit).Choices;
        Assert.Equal(new[] { "manual", "auto", "refuse_fee" }, choices.Select(c => c.ChoiceId));
        Assert.Equal(2, DialogueScreen.Present(visit with { StationObjectId = "other" }).Choices.Length);
        Assert.Equal(2, visit.Choices.Length);
    }
}
