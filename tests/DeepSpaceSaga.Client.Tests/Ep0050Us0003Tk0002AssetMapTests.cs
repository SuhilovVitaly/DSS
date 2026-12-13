using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0003Tk0002AssetMapTests
{
    [Fact]
    public void VerifyAssetMap()
    {
        var root = AppContext.BaseDirectory;
        var demo = ScenarioContent.Load(Path.Combine(root, "Scenarios/Demo/scenario.json"), "demo")!;
        var opening = demo.Dialogues.Single(d => d.Beacon != null);
        Assert.Equal(4, opening.Beacon!.Count);
        foreach (var (role, reference) in opening.Beacon)
        {
            Assert.Equal("asset:" + role, reference);
            var id = demo.Manifest.Assets![role];
            Assert.StartsWith("shared:Images/Persons/", id);
            Assert.True(ContentImages.Exists(root, id[7..]), id);
        }
        Assert.EndsWith("/Vera_Lisova/IVORYFLIGHT/portrait/fear.png", demo.Manifest.Assets!["vera"]);
        Assert.EndsWith("/Astrid_Lind/IVORYFLIGHT/portrait/indifference.png", demo.Manifest.Assets!["astrid"]);
        Assert.Empty(Directory.EnumerateFiles(demo.Root, "*.png", SearchOption.AllDirectories));
        foreach (var node in opening.Nodes)
            Assert.Equal(node.NodeId == "scanner" ? "asset:scanner" : "asset:bridge", node.PortraitBackground);
    }
}
