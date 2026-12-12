using System.Text.Json;
using System.Text.Json.Nodes;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0048Us0004Tk0002PrologueTests
{
    [Fact]
    public void VerifyPrologue()
    {
        JsonNode Read(string path) => JsonNode.Parse(File.ReadAllText(Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora", path)))!;
        var nodes = Read("Story/opening.json")["nodes"]!.AsArray().ToDictionary(o => o!["id"]!.ToString(), o => o!);
        var scenes = new[] { "ambush", "interrogation", "navigator", "sabotage" }.Select(f => Read("Dialogues/" + f + ".json")["dialogues"]![0]!["dialogueId"]!.ToString()).ToArray();
        foreach (bool win in new[] { false, true })
        {
            string? cursor = "beacon"; var actions = new List<string>();
            while (cursor != null)
            {
                Assert.True(actions.Count < 16);
                var n = nodes[cursor];
                if (!win && n["guard"]?["type"]?.ToString() == "hasCaptive") { cursor = n["onFailure"]!.ToString(); continue; }
                foreach (var op in n["actions"]!.AsArray())
                {
                    actions.Add(op!["type"]!.ToString());
                    if (op["args"]?["dialogueId"] is { } id) Assert.Contains(id.ToString(), scenes);
                }
                cursor = n["next"]?.ToString();
            }
            Assert.Contains("enterAmbush", actions);
            Assert.Equal(win, actions.Contains("interrogate"));
            Assert.Equal(win, actions.Contains("setRescueCourse"));
            Assert.Equal(win ? "handOverShuttle" : "finish", actions.Last());
        }
    }
}
