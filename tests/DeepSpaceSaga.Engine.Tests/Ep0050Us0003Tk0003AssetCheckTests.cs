using DeepSpaceSaga.Engine.Content;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0003Tk0003AssetCheckTests
{
    [Fact]
    public void VerifyAssetCheck()
    {
        var demo = ScenarioContent.Load(TestPaths.Repository + "/src/DeepSpaceSaga.Client/Scenarios/Demo/scenario.json", "demo")!;
        Assert.Contains("astrid", demo.Manifest.Assets!.Keys);
        Assert.Contains("Demo.Opening.Next", demo.English.Keys);
        const string key = "Demo.Opening.RefuelAt";
        Assert.Contains(key, Assert.Throws<ContentException>(() =>
            demo.ValidateText(demo.Russian.Remove(key), demo.English.Remove(key))).Message);
        using var pair = new ScenarioPair();
        var file = pair.Manifest("a");
        var node = JsonNode.Parse(File.ReadAllText(file))!;
        node.AsObject().Remove("locales");
        File.WriteAllText(file, node.ToJsonString());
        Assert.Throws<ContentException>(() => ScenarioContent.Load(pair.FileFor("a"), "a"));
        node["locales"] = new JsonObject { ["ru"] = "ru.json", ["en"] = "en.json" };
        var ru = Path.Combine(pair.Folder("a"), "ru.json");
        File.WriteAllText(ru, """{"line":"{crew}"}""");
        void Reject(string key)
        {
            File.WriteAllText(file, node.ToJsonString());
            var error = Assert.Throws<ContentException>(() => ScenarioContent.Load(pair.FileFor("a"), "a"));
            Assert.Contains(pair.Folder("a"), error.Message);
            Assert.Contains(key, error.Message);
        }
        string en = Path.Combine(pair.Folder("a"), "en.json");
        File.WriteAllText(en, "{}");
        Reject("line");
        File.WriteAllText(en, """{"line":"{ship}"}""");
        Reject("line");
        node["assets"] = new JsonObject { ["frame"] = "shared:Images/Persons/W10/not-a-frame.png" };
        Reject("frame");
        node["assets"]!["frame"] = "../b/x.png";
        Reject("frame");
    }
}
