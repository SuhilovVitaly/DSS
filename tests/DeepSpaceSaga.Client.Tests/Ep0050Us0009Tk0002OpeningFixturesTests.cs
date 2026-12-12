namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0009Tk0002OpeningFixturesTests
{
    [Fact]
    public void VerifyOpeningFixtures()
    {
        string[] ids = ["dialogue.demo-opening-ambush", "dialogue.demo-opening-interrogation", "dialogue.demo-opening-refuel"];
        var scenes = ids.Select(id => DemoContentProbe.Dialogue(id)).Reverse().ToArray();
        foreach (string id in ids)
        {
            var scene = DemoContentProbe.Find(scenes, "dialogueId", id);
            Assert.Equal(id, scene.GetProperty("dialogueId").GetString());
            Assert.Throws<InvalidOperationException>(() => DemoContentProbe.Find(
                scenes.Where(x => x.GetProperty("dialogueId").GetString() != id), "dialogueId", id));
        }
    }
}
