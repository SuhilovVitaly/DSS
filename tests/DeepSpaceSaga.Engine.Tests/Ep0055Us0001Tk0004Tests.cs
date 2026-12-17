using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0001Tk0004Tests
{
    [Fact]
    public void PendingAppliedOnce()
    {
        using var engine = CreateEngine(1000);
        engine.ReceiveCommand(Pass);
        var saved = engine.CaptureSaveState();
        using var loaded = CreateEngine();
        loaded.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(saved), true), true);
        var replay = Send(loaded, Pass);
        Assert.Equal("a", replay.Flight!.Id);
        Assert.Empty(replay.CommandResults);
    }

    [Fact]
    public void SaveMidTurn()
    {
        using var engine = CreateEngine(1000);
        Send(engine, Pass);
        var save = engine.CaptureSaveState();
        using var loaded = CreateEngine();
        loaded.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true), true);
        var a = engine.CaptureSnapshotForTests(300000, SimulationSpeed.Speed1, 1000);
        var b = loaded.CaptureSnapshotForTests(300000, SimulationSpeed.Speed1, 1000);
        Assert.Equal(a.Objects[0].Direction, b.Objects[0].Direction, 8);
        Assert.Equal(a.Flight!.Id, b.Flight!.Id);
    }

    [Fact]
    public void RejectedStateIsAtomic()
    {
        using var engine = CreateEngine(1000);
        Send(engine, Pass);
        var save = engine.CaptureSaveState();
        var broken = save.GameState.Flight! with { Index = 5 };
        Assert.Throws<ScenarioException>(() => engine.LoadScenario(save with
        {
            GameState = save.GameState with { Flight = broken }
        }, true));
        Assert.Equal("a", engine.CaptureSnapshot().Flight!.Id);
    }

    [Fact]
    public void SingleIntentEngine()
    {
        using var engine = CreateEngine(1000);
        var save = engine.CaptureSaveState();
        Assert.Null(save.GameState.Flight);
        engine.LoadScenario(ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(save), true), true);
        Assert.Null(engine.CaptureSnapshot().Flight);
    }
}
