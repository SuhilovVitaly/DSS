using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Dock91Tests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OnlyOriginalOfferMayOmitPermit(bool returning)
    {
        using var game = Dock65Tests.Pending();
        if (returning)
        {
            foreach (string choice in new[] { "accept_fee", "passage", "origin", "home", "orders" })
                ChapterFlow.Choose(game, choice);
            ChapterFlow.Pier(game);
            ChapterFlow.Send(game, "rescue-engine", ShipEngineCommandTypes.SpeedSynchronization, "SPC-0002");
            ChapterFlow.Advance(game, 10000);
            ChapterFlow.Send(game, "rescue-bridge", NavigationComputerCommandTypes.Dock, "SPC-0002");
        }
        AuroraFlow.Reload(game);
        var offer = game.CaptureSnapshot().ActiveDialogue!;
        Assert.Equal(0, offer.Revision);
        Assert.Null(offer.Docking);
        Assert.Equal(returning, offer.Parameters.ContainsKey("sightAuto"));
        var first = Dock71Tests.Send(game, "accept_fee", new("manual", null, []))!.Docking!;
        foreach (bool retry in new[] { false, true })
        {
            if (retry) Dock71Tests.Send(game, "accept_fee", new("retry", first.AttemptId, []));
            AuroraFlow.Reload(game);
            var save = game.CaptureSaveState();
            var dialogue = save.GameState.DialogueState!;
            var active = dialogue.ActiveDialogue!;
            Assert.NotNull(active.Docking);
            var broken = dialogue with { ActiveDialogue = active with { Docking = null } };
            var json = ScenarioLoader.Serialize(save with { GameState = save.GameState with { DialogueState = broken } });
            Assert.Throws<ScenarioException>(() => game.LoadScenario(ScenarioLoader.LoadFromJson(json, true, true), true));
            Assert.Equal(active.Docking, game.CaptureSnapshot().ActiveDialogue!.Docking);
        }
    }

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
