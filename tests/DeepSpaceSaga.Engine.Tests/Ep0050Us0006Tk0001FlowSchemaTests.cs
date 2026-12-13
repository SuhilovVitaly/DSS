using System.Text.Json.Nodes;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0006Tk0001FlowSchemaTests
{
    internal static void Story(ScenarioPair pair, string id, string json)
    {
        var manifest = JsonNode.Parse(File.ReadAllText(pair.Manifest(id)))!;
        manifest["story"] = "story.json";
        File.WriteAllText(pair.Manifest(id), manifest.ToJsonString());
        File.WriteAllText(Path.Combine(pair.Folder(id), "story.json"), json);
    }

    [Fact]
    public void VerifyFlowSchema()
    {
        using var pair = new ScenarioPair();
        const string valid = """
            {"entry":"first","nodes":[
              {"id":"first","when":"start","actions":[{"type":"dialogue","args":{"dialogueId":"x"}}],"next":"choose"},
              {"id":"choose","when":"choice","guard":{"type":"flag","args":{"key":"known"}},"actions":[],"next":"auto","onFailure":"end"},
              {"id":"auto","when":"immediate","actions":[],"next":"choose"},
              {"id":"end","when":"immediate","actions":[{"type":"pause","args":{}}]}]}
            """;
        foreach (var json in new[] { valid, valid.Replace("pause", "finish") })
        {
            Story(pair, "a", json);
            Assert.Equal(4, ScenarioContent.Load(pair.FileFor("a"), "a")!.Graph!.Nodes.Length);
        }
        foreach (var json in new[] { valid.Replace("flag", "run"), valid.Replace("pause", "unknown"),
            valid.Replace("choice", "immediate"), valid.Replace("\"x\"", "\"bad\""),
            valid.Replace("\"next\":\"auto\"", "\"next\":\"missing\""),
            valid.Replace("\"onFailure\":\"end\"", "\"onFailure\":\"auto\""),
            valid.Replace("\"id\":\"auto\"", "\"id\":\"choose\"") })
        {
            Story(pair, "a", json);
            Assert.Contains("story.json", Assert.Throws<ContentException>(() =>
                ScenarioContent.Load(pair.FileFor("a"), "a")).Message);
        }
    }
}
