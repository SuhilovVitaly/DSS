using DeepSpaceSaga.Motion;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.Screens.Dialogue;
using Silk.NET.Input;
using System.Collections.Immutable;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Dock82Tests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(2, false)]
    public async Task ReturnChoiceReachesThePort(int row, bool mouse)
    {
        await using var visit = new Alpha6012.Visit();
        await visit.Enter();
        ChapterFaultCases.Pier(visit.Game);
        Alpha6012.Send(visit.Game, ShipEngineCommandTypes.SpeedSynchronization);
        Alpha6012.Advance(visit.Game, 10000);
        Alpha6012.Send(visit.Game, NavigationComputerCommandTypes.Dock);
        await using var handle = new GameSessionHandle(visit.Local);
        var offer = await Dock93Tests.WaitFor(handle, s => s.ActiveDialogue?.CurrentNodeId == "permit");
        var screen = new DialogueScreen(handle.Buffer, handle, offer.ActiveDialogue!);
        using var image = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(image);
        try
        {
            screen.Render(canvas, image.Width, image.Height);
            Assert.Equal(3, screen.State.Choices.Length);
            screen.OnKeyDown(Key.Enter);
            Assert.False(screen.IsPending);
            if (mouse)
            {
                var button = screen.ChoiceRect(row);
                screen.OnMouseDown(button.MidX, button.MidY, MouseButton.Left);
            }
            else screen.OnKeyDown(row == 0 ? Key.Number1 : Key.Number3);
            var after = await Dock93Tests.WaitFor(handle, s => s.ActiveDialogue == null || s.ActiveDialogue.Docking != null);
            Assert.Equal(row == 1, after.Objects.Single(o => o.ObjectId == after.PlayerShipObjectId).IsDocked);
            Assert.Equal(offer.PlayerCredits, after.PlayerCredits);
            if (row == 0)
            {
                await Dock93Tests.WaitFor(handle, _ => !Dock93Tests.Pending(screen));
                Assert.False(screen.Sight!.Started);
            }
            else Assert.Null(after.ActiveDialogue);
        }
        finally { screen.OnDeactivated(); }
    }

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
