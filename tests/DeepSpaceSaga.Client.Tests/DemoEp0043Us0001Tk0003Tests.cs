using System.Collections.Immutable;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Contracts;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0001Tk0003Tests
{
    private static DialogueState State() => new("scene", "definition", null, "crew", "second", 1, false,
        [], "{line}", "Captain", "Dunkan", CharacterPortraits.DefaultMale,
        ImmutableDictionary<string, string>.Empty.Add("line", "Current words"))
    {
        PreviousUtterance = new("Engineer", "Mira", CharacterPortraits.DefaultFemale, "{line}",
            ImmutableDictionary<string, string>.Empty.Add("line", "Previous words"))
    };

    private static AuthoritativeSnapshot Snapshot(DialogueState state, ulong sequence) =>
        new(sequence, 0, SimulationSpeed.Speed0, [new("ship", 0, 0, 0, 0)], "ship", ActiveDialogue: state);

    [Fact]
    public void TwoUtterancesUseIndependentPortraits()
    {
        var state = State();
        var buffer = new SnapshotBuffer();
        buffer.Update(Snapshot(state, 1));
        var screen = new DialogueScreen(buffer, null, state);
        using var bitmap = new SKBitmap(1600, 900);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1600, 900);
        var right = DialogueLayout.Captain(1600, 900);
        var left = DialogueLayout.Operator(1600, 900);
        SKColor Center(SKRect rect) => bitmap.GetPixel((int)rect.MidX, (int)rect.MidY);
        var current = Center(left);
        var previous = Center(right);
        Assert.NotEqual(current, previous);
        buffer.Update(Snapshot(state with { PreviousUtterance = null }, 2));
        screen.Render(canvas, 1600, 900);
        Assert.Equal(current, Center(left));
        Assert.NotEqual(previous, Center(right));
        screen.OnDeactivated();
    }

    [Fact]
    public void LongLocalizedUtterancesRemainReadable()
    {
        using var locale = Localization.UseLocaleForTests("English");
        var state = State();
        var earlier = state.PreviousUtterance!;
        var words = string.Join(" ", Enumerable.Repeat("длинная реплика", 100));
        state = state with { PreviousUtterance = earlier with { Parameters = earlier.Parameters.SetItem("line", words + " END") } };
        var buffer = new SnapshotBuffer();
        buffer.Update(Snapshot(state, 1));
        var screen = new DialogueScreen(buffer, null, state);
        using var bitmap = new SKBitmap(1600, 900);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, 1600, 900);
        Assert.Contains("Current words", screen.VisibleSpeechLines);
        Assert.Contains("Dunkan — Captain", screen.VisibleSpeechLines);
        Assert.Contains("Mira — Engineer", screen.VisibleSpeechLines);
        screen.OnKeyDown(Key.End);
        screen.Render(canvas, 1600, 900);
        Assert.EndsWith("END", screen.VisibleSpeechLines[^1]);
        screen.OnDeactivated();
    }
}
