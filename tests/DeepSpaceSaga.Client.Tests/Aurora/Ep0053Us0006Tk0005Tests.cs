using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.Content;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0006Tk0005Tests
{
    [Fact]
    public void CellAcceptance()
    {
        var root = Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2");
        var scope = ScenarioContent.Load(Path.Combine(root, "scenario.json"), "aurora")!;
        var scene = scope.Dialogues.Single(d => d.DialogueId == "interrogation");
        var actor = scope.Speaker(scene.DialogueId, scene.Node("reply"));
        Assert.Equal(SimulationEngine.ReservePilot, actor.Name);
        Assert.Equal("shared:" + SimulationEngine.ReservePortrait, scope.Manifest.Assets!["reserve"]);
        Assert.True(PackedPortraitCatalog.ContentImageExists(TestPaths.ClientOutput, SimulationEngine.ReservePortrait));
        using var image = SKBitmap.Decode(Path.Combine(root, scope.Manifest.Assets["cell"]));
        Assert.NotNull(image);
        foreach (var n in scene.Nodes)
        {
            Assert.DoesNotContain("андроид", scope.Russian[n.TextKey], StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("android", scope.English[n.TextKey], StringComparison.OrdinalIgnoreCase);
        }
    }
}
