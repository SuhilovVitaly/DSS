using System.Text.Json;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0008Tk0005Tests
{
    [Fact]
    public void VisibilityAcceptance()
    {
        using var game = ChapterFlow.Start();
        var world = game.CaptureSaveState().GameState.AuroraSystem!;
        var hidden = world.Satellites.Select(m => m.Id).Append(world.Base.Id).Append(world.Wrecks.Id).ToArray();
        void Check(bool revealed)
        {
            var snapshot = game.CaptureSnapshot();
            var json = JsonSerializer.Serialize(snapshot);
            foreach (string id in hidden) Assert.DoesNotContain(id, json);
            foreach (var body in world.Bodies)
            {
                Assert.Equal(revealed, snapshot.Objects.Any(o => o.ObjectId == body.Id));
                Assert.Equal(revealed, snapshot.SolarSystemMap?.Orbits.Any(o => o.ObjectId == body.Id) == true);
                Assert.Equal(revealed, snapshot.DemoCampaign!.Survey?.RevealedBodies.Any(o => o.Id == body.Id) == true);
            }
            var saved = game.CaptureSaveState().GameState.AuroraSystem!;
            Assert.Equal(JsonSerializer.Serialize(world), JsonSerializer.Serialize(saved));
        }
        Check(false);
        ChapterFlow.Interrogate(game);
        Check(true);
        AuroraFlow.Reload(game);
        Check(true);
    }
}
