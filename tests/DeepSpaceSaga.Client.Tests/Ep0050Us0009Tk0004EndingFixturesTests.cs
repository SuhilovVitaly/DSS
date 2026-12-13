namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0009Tk0004EndingFixturesTests
{
    [Fact]
    public void VerifyEndingFixtures()
    {
        var calls = DemoContentProbe.Quest("demo.side").GetProperty("radioCalls");
        string[] ids = ["dialogue.demo-radio-freight", "dialogue.demo-radio-bounty", "dialogue.demo-finale"];
        var rows = ids.Select(id => DemoContentProbe.Dialogue(id)).ToArray();
        Assert.Equal(ids.Take(2).Order(), calls.EnumerateObject().Select(c => c.Value.GetProperty("dialogueId").GetString()).Order());
        foreach (var id in ids)
        {
            Assert.Throws<InvalidOperationException>(() => DemoContentProbe.Find(
                rows.Where(row => row.GetProperty("dialogueId").GetString() != id), "dialogueId", id));
            var nodes = DemoContentProbe.Find(rows, "dialogueId", id).GetProperty("nodes").EnumerateArray().ToArray();
            if (id == "dialogue.demo-finale")
                Assert.Equal(new[] { "brief", "victory", "defeat", "carrier_lost" }, nodes.Select(n => n.GetProperty("nodeId").GetString()));
            else
                Assert.Equal(new[] { "accept", "decline" }, Assert.Single(nodes).GetProperty("choices").EnumerateArray()
                    .Select(c => c.GetProperty("choiceId").GetString()));
            foreach (string language in new[] { "Russian", "English" })
                foreach (var node in nodes)
                    foreach (var line in node.GetProperty("choices").EnumerateArray().Prepend(node))
                        Assert.False(string.IsNullOrWhiteSpace(DemoContentProbe.Text(language, line.GetProperty("textKey").GetString()!)));
        }
    }
}
