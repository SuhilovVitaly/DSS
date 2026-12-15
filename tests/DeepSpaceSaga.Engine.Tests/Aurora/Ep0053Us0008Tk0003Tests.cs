using System.Text.Json;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0008Tk0003Tests
{
    [Fact]
    public void ScanAcceptance()
    {
        using var game = ChapterFlow.Start();
        var start = game.CaptureSnapshot().GameTimeMs;
        Assert.Null(game.CaptureSaveState().GameState.DemoCampaign!.Knowledge);
        ChapterFlow.Interrogate(game);
        var state = game.CaptureSaveState().GameState;
        Assert.Equal(start, state.GameTimeMs);
        var survey = state.DemoCampaign!.Knowledge!;
        Assert.Equal(state.AuroraSystem!.Bodies.Select(b => b.Id), survey.Bodies);
        Assert.DoesNotContain(state.AuroraSystem.Base.Id, survey.Bodies);
        Assert.Equal("aurora-17b", survey.Beacon.Id);
        Assert.Equal("SPC-0002", survey.Freeport.Id);
        Assert.Equal(10000, survey.Freeport.X);
        Assert.Equal(20000, survey.Freeport.Y);
        Assert.Equal(10000, survey.Beacon.X);
        Assert.Equal(30640, survey.Beacon.Y);
        foreach (var choice in new[] { "wait", "orders", "cell" }) DialogueTests.Choose(game, choice);
        AuroraFlow.Reload(game);
        Assert.Equal(JsonSerializer.Serialize(survey), JsonSerializer.Serialize(game.CaptureSaveState().GameState.DemoCampaign!.Knowledge));
    }
}
