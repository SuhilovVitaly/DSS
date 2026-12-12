using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;
using DeepSpaceSaga.Engine.LocalClient;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0051Us0001Tk0002Tests
{
    [Fact]
    public void ProgressWithoutMutation()
    {

        using var pair = new ScenarioPair(); Ep0051Us0006Tk0001Tests.Install(pair);
        using var e = EngineContentLoader.CreateEngineFromSettingsFile(pair.Settings);
        e.CaptureSnapshot();
        var before = ScenarioLoader.Serialize(e.CaptureSaveState());
        var list = e.ListScenarioPoints(); Assert.Equal(PointPosition.Before, list.Position); Assert.Equal(1, list.Next);
        Assert.Equal(list.Revision, e.ListScenarioPoints().Revision);
        Assert.Equal(before, ScenarioLoader.Serialize(e.CaptureSaveState()));
        DialogueTests.Choose(e, "continue");
        Assert.Null(e.ListScenarioPoints().LastReached);
        DialogueTests.Choose(e, "continue");
        Assert.Equal(1, e.ListScenarioPoints().LastReached); Assert.Null(e.ListScenarioPoints().Next);
        Assert.Single(e.ListScenarioPoints().Entries);
    }
}
