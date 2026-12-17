using System.Text.Json;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0008Tk0003Tests
{
    [Fact]
    public void ScanAcceptance()
    {
        using var game = ChapterFlow.Start();
        var startTime = game.CaptureSnapshot().GameTimeMs;
        Assert.Null(game.CaptureSaveState().GameState.DemoCampaign!.Knowledge);
        ChapterFlow.Interrogate(game);
        var state = game.CaptureSaveState().GameState;
        Assert.Equal(startTime, state.GameTimeMs);
        var survey = state.DemoCampaign!.Knowledge!;
        Assert.Equal(state.AuroraSystem!.Bodies.Select(b => b.Id), survey.Bodies);
        Assert.DoesNotContain(state.AuroraSystem.Base.Id, survey.Bodies);
        Assert.Equal("aurora-17b", survey.Beacon.Id);
        Assert.Equal("SPC-0002", survey.Freeport.Id);
        var port = survey.Freeport;
        var start = survey.Beacon;
        Assert.Equal(160000, start.X);
        Assert.Equal(490240, start.Y);
        Assert.Equal(10640, double.Hypot(port.X - start.X, port.Y - start.Y), 7);
        Assert.Equal(double.Hypot(start.X, start.Y), double.Hypot(port.X, port.Y), 7);
        Assert.True(start.X * port.Y - start.Y * port.X > 0);
        foreach (var choice in new[] { "wait", "orders", "cell" }) DialogueTests.Choose(game, choice);
        AuroraFlow.Reload(game);
        Assert.Equal(JsonSerializer.Serialize(survey), JsonSerializer.Serialize(game.CaptureSaveState().GameState.DemoCampaign!.Knowledge));
    }
}
