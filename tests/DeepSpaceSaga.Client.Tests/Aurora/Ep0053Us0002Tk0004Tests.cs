using System.Collections.Immutable;
using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Client.UI.Controls;
using DeepSpaceSaga.Client.UI.Screens;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using DeepSpaceSaga.Client.UI.Screens.GameSession;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Motion;
using Silk.NET.Input;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0002Tk0004Tests
{
    private sealed class RecordingConnection : IGameSessionConnection
    {
        public List<DialogueCommand> Commands { get; } = [];
        public Task SendTask { get; set; } = Task.CompletedTask;
        public ValueTask SendDialogueCommandAsync(DialogueCommand command, CancellationToken cancellationToken = default)
        { Commands.Add(command); return new(SendTask); }
        public ValueTask SendCommandAsync(PlayerCommand command, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SetSimulationSpeedAsync(SimulationSpeed speed, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask SetObjectInteractionStateAsync(string? activeObjectId, string? selectedObjectId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public async IAsyncEnumerable<AuthoritativeSnapshot> ReadSnapshotsAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
        { await Task.CompletedTask; yield break; }
        public ValueTask SaveAsync(string slotId, CancellationToken cancellationToken = default) => ValueTask.CompletedTask;
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
    [Theory]
    [InlineData(1280, 720, 2, false)]
    [InlineData(1920, 1080, 2, false)]
    [InlineData(1920, 1080, 2, true)]
    [InlineData(2560, 1440, 4, false)]
    public async Task AdditionalRowsHandleClicksAndScroll(int w, int h, int visible, bool abort)
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        var connection = new RecordingConnection();
        await using var handle = new GameSessionHandle(connection);
        DialogueState state = new("a", "talk", null, "p", "1", 0, true,
            [new("a", "A", true), new("b", "B", true), new("c", "C", true), new("d", "D", true)],
            "Dialogue.Docking.RequestShipId", "Navigator", "Astrid Lind", null, ImmutableDictionary<string, string>.Empty);
        state = state with { Frame = new("talk", "1", null, "Navigator", "p", "Astrid Lind", null, "asset:deck", state.TextKey, state.Choices) };
        handle.Buffer.Update(new(1, 0, SimulationSpeed.Speed0, [new("player", 0, 0, 0, 0)], "player", ActiveDialogue: state));
        var screen = new DialogueScreen(handle.Buffer, handle, state);
        using var bitmap = new SKBitmap(w, h);
        using var canvas = new SKCanvas(bitmap);
        screen.Render(canvas, w, h);
        var last = screen.ChoiceRect(visible - 1);
        for (int i = visible; i < state.Choices.Length; i++)
            screen.OnMouseWheel(last.MidX, last.MidY, -1);
        screen.Render(canvas, w, h);
        var target = abort ? ComicPanel.ScreenButton(visible, visible + 1, w, h) : last;
        Assert.True(SKRect.Create(w, h).Contains(target));
        Assert.True(screen.OnMouseMove(target.MidX, target.MidY));
        screen.OnMouseDown(target.MidX, target.MidY, MouseButton.Left);
        var command = Assert.Single(connection.Commands);
        Assert.Equal(abort ? DialogueAction.Abort : DialogueAction.Choose, command.Action);
        if (!abort) Assert.Equal("d", command.ChoiceId);
        screen.OnDeactivated();
    }

    [Fact]
    public async Task RenderAcceptance()
    {
        foreach (var (w, h) in new[] { (1280, 720), (1920, 1080) })
            foreach (var language in new[] { "Russian", "English" })
            {
                using var locale = Localization.UseLocaleForTests(language);
                var connection = new RecordingConnection();
                await using var handle = new GameSessionHandle(connection);
                DialogueState state = new("a", "talk", null, "p", "1", 0, false,
                    [new("a", "Dialogue.Docking.AnswerTruthfulId", true), new("b", "Dialogue.Docking.AnswerFalseId", true)],
                    "Dialogue.Docking.RequestShipId", "Navigator", "Astrid Lind", null, ImmutableDictionary<string, string>.Empty);
                state = state with { Frame = new("talk", "1", null, "Navigator", "p", "Astrid Lind", null, "asset:deck", state.TextKey, state.Choices) };
                AuthoritativeSnapshot snapshot = new(1, 0, SimulationSpeed.Speed0, [new("player", 0, 0, 0, 0)], "player", ActiveDialogue: state);
                handle.Buffer.Update(snapshot);
                var screen = new DialogueScreen(handle.Buffer, handle, state);
                using var bitmap = new SKBitmap(w, h);
                using var canvas = new SKCanvas(bitmap);
                screen.Render(canvas, w, h);
                Assert.NotEmpty(screen.VisibleSpeechLines);
                Assert.False(screen.SpeechHasMoreBelow);
                screen.OnKeyDown(Key.Escape);
                Assert.Empty(connection.Commands);
                var rect = screen.ChoiceRect(1);
                Assert.True(SKRect.Create(w, h).Contains(rect));
                screen.OnMouseDown(rect.MidX, rect.MidY, MouseButton.Left);
                screen.OnKeyDown(Key.Number2);
                Assert.Equal("b", Assert.Single(connection.Commands).ChoiceId);
                handle.Buffer.Update(new(2, 0, SimulationSpeed.Speed0, snapshot.Objects, "player", ActiveDialogue: state with { Revision = 1 }));
                screen.Render(canvas, w, h);
                screen.OnKeyDown(Key.Number2);
                Assert.Equal(2, connection.Commands.Count);
                Assert.Equal("b", connection.Commands[1].ChoiceId);
                screen.OnDeactivated();
            }
    }
}
