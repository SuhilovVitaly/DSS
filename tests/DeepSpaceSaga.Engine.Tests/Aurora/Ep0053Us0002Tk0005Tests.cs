using System.Collections.Immutable;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0002Tk0005Tests
{
    [Fact]
    public void BindingsAcceptance()
    {
        DialogueNode node = new("2", "Navigator", "hi", [new("done", "hi", EndsScene: true)], "asset:bridge");
        SceneSpeaker role = new("n", "Navigator", "Ann", "asset:ann", "crew");
        var assets = ImmutableDictionary<string, string>.Empty.Add("bridge", "bridge.png").Add("ann", "ann.png");
        var text = ImmutableDictionary<string, string>.Empty.Add("hi", "Hello");
        ScenarioManifest manifest = new(1, "aurora", 2, [], [], Assets: assets, Speakers: [role]);
        ScenarioContent scope = new(".", manifest, [new("talk", "Talk", "2", false, [node])], []);
        scope.ValidateBindings(text, text);
        void Invalid(Action action) => Assert.Contains("talk/2", Assert.Throws<ContentException>(action).Message);
        Invalid(() => scope.ValidateBindings(text, text.Clear()));
        Invalid(() => (scope with { Manifest = manifest with { Assets = assets.Remove("bridge") } }).ValidateBindings(text, text));
        Invalid(() => scope.Speaker("talk", node with { SpeakerRole = null!, SpeakerId = "ghost" }));
        Invalid(() => scope.Speaker("talk", node with { SpeakerRole = "vacant" }));
        Invalid(() => SimulationEngine.ResolveParticipant("talk", node, role, []));
        Invalid(() => SimulationEngine.ResolveParticipant("talk", node, role, [role, role]));
        Assert.Equal("next", SimulationEngine.ResolveParticipant("talk", node, role, [role with { Id = "next" }]).Id);
        (scope with { Manifest = manifest with { StoryVersion = 1 } }).ValidateBindings(text.Clear(), text.Clear());
    }
}
