using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using System.Collections.Immutable;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0003Tk0005StoryViewsTests
{
    [Fact]
    public void VerifyStoryViews()
    {
        using var demo = DemoContentProbe.Resources();
        var empty = ImmutableDictionary<string, string>.Empty;
        var state = new DialogueState("i", demo.View.Interrogation!, null, "captive", "decoy", 1, false, [],
            "Demo.Opening.BeaconDecoy", "Prisoner", "pilot", null, empty)
        { PreviousUtterance = new("Captain", null, null, "Demo.Opening.InterrogateBeacon", empty) };
        var screen = new DialogueScreen(new SnapshotBuffer(), null, state);
        var target = new OpeningInvestigationSnapshot(0, 0, DemoOpeningPhase.Guidance, "p", "Transit", "goal", "Demo.Opening.RefuelAt");
        using var en = Localization.UseLocaleForTests("English");
        using var selected = demo.UseForTests();
        Assert.Equal("captive", screen.State.ParticipantId);
        var english = screen.Text(state.TextKey);
        Assert.Contains("bait", english);
        Assert.Contains("beacon", screen.Text(state.PreviousUtterance.TextKey));
        Assert.Equal("Refuel at Transit", Localization.StationHint(target));
        using (Localization.UseLocaleForTests("Russian"))
        {
            Assert.NotEqual(english, screen.Text(state.TextKey));
            Assert.Contains("маяк", screen.Text(state.PreviousUtterance.TextKey), StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Transit", Localization.StationHint(target));
        }
        using var alternate = new ScenarioResources(demo.View with
        {
            Owner = new("other", 1, "B"),
            Assets = empty,
            English = empty.Add(state.TextKey, "Other").Add(state.PreviousUtterance.TextKey, "Before").Add(target.NextStepKey, "To {stationName}")
        });
        using (alternate.UseForTests())
        {
            Assert.Equal("Other", screen.Text(state.TextKey));
            Assert.Equal("Before", screen.Text(state.PreviousUtterance.TextKey));
            Assert.Equal("To Transit", Localization.StationHint(target));
        }
        Assert.Equal(english, screen.Text(state.TextKey));
    }
}
