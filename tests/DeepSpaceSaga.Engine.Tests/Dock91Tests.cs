using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Dock91Tests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void IncompleteDockDialogueCannotReplacePlayableWorld(bool assigned)
    {
        using var game = Dock65Tests.Pending();
        if (assigned) Dock71Tests.Send(game, "accept_fee", null);
        var save = game.CaptureSaveState();
        var dialogue = save.GameState.DialogueState!;
        var active = dialogue.ActiveDialogue!;
        var current = Dock71Tests.Send(game, "accept_fee", assigned
            ? new("retry", active.Docking!.AttemptId, []) : null)!.Docking!;
        foreach (var broken in new[]
        {
            dialogue with { ActiveDialogue = active with { Parameters = null! } },
            dialogue with { Progress = null! },
            dialogue with { Progress = dialogue.Progress with { StationAccessStates = null! } }
        })
        {
            var json = ScenarioLoader.Serialize(save with { GameState = save.GameState with { DialogueState = broken } });
            Assert.Throws<ScenarioException>(() => game.LoadScenario(ScenarioLoader.LoadFromJson(json, true, true), true));
            Assert.Equal(current, game.CaptureSnapshot().ActiveDialogue!.Docking);
        }
        Assert.Equal("security", Dock71Tests.Send(game, "accept_fee", DockingReferenceRun.Finish(current))?.DialogueDefinitionId);
    }

    [Fact]
    public void RestoredPermitIsBoundToItsWorld()
    {
        using var game = Dock65Tests.Pending();
        var old = game.CaptureSaveState();
        game.LoadScenario(old, true);
        Assert.Null(game.CaptureSnapshot().ActiveDialogue!.Docking);
        var p = Dock71Tests.Send(game, "accept_fee", null)!.Docking!;
        var save = game.CaptureSaveState();
        game.LoadScenario(save, true);
        var state = save.GameState;
        var dialogue = state.DialogueState!;
        foreach (var invalid in new[] { p with { AttemptId = "old" }, p with { ShipId = "other" }, p with { StationId = "spc-0002" }, p with { Fee = 1 }, p with { OffsetSign = -p.OffsetSign }, p with { AngleMilliDeg = p.AngleMilliDeg + 1 }, p with { StationDegPerSec = 0 }, p with { Dock = 7 }, p with { BusyMask = 0 } })
        {
            var altered = dialogue.ActiveDialogue! with { Docking = invalid };
            Assert.Throws<ScenarioException>(() => game.LoadScenario(save with { GameState = state with { DialogueState = dialogue with { ActiveDialogue = altered } } }, true));
            Assert.Equal(p, game.CaptureSnapshot().ActiveDialogue!.Docking);
        }
        Assert.Throws<ScenarioException>(() => game.LoadScenario(save with { GameState = state with { CurrentSpeed = "Speed1" } }, true));
        Assert.Equal("security", Dock71Tests.Send(game, "accept_fee", DockingReferenceRun.Finish(p))?.DialogueDefinitionId);
        game.LoadScenario(game.CaptureSaveState(), true);
        Assert.Null(game.CaptureSnapshot().ActiveDialogue!.Docking);
    }
}
