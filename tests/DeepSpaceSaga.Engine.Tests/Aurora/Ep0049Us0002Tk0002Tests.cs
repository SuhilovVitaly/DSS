using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Engine.Tests.Demo;
using DeepSpaceSaga.Engine.TacticalBattle;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0049Us0002Tk0002Tests
{
    [Fact]
    public void ReportWithoutRefuel()
    {
        using var e = AuroraFlow.Start();
        var save = e.CaptureSaveState();
        var all = save.GameState.SpaceObjects.Select(o => o.ObjectType == "Station" ? o with { Inventory = o.Inventory!.Select(i => i with { Quantity = 0 }).ToArray() } : o).ToArray();
        e.LoadScenario(save with { GameState = save.GameState with { SpaceObjects = all, PlayerTokens = 0 } }, true);
        var report = AuroraFlow.Report(e);
        Assert.Equal("report", report.DemoCampaign!.Aurora!.Phase);
        Assert.Equal("Astrid Lind", report.ActiveDialogue!.SpeakerDisplayName);
        long Fuel() => e.CaptureSaveState().GameState.SpaceObjects.Single(o => o.ObjectId == "SPC-0001").Modules!.Sum(m => m.FuelAmountKg ?? 0);
        long before = Fuel();
        AuroraFlow.Reload(e);
        Assert.Equal(report.ActiveDialogue.InstanceId, e.CaptureSnapshot().ActiveDialogue!.InstanceId);
        var course = DialogueTests.Choose(e, "continue");
        Assert.Equal("course", course.DemoCampaign!.Aurora!.Phase); Assert.Equal(SimulationSpeed.Speed0, course.CurrentSpeed);
        AuroraFlow.Reload(e);
        Assert.Equal(course.DemoCampaign.Aurora, e.CaptureSnapshot().DemoCampaign!.Aurora); Assert.Equal(before, Fuel());
    }
}
