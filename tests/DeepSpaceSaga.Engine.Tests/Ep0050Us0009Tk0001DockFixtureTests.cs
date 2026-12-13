using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0050Us0009Tk0001DockFixtureTests
{
    [Fact]
    public void VerifyDockFixture()
    {
        foreach (bool pay in new[] { true, false })
        {
            using var engine = DockCommandTests.CreateEngine();
            var start = DialogueTests.Start(engine);
            Assert.Equal("dialogue.station-docking", start.ActiveDialogue!.DialogueDefinitionId);
            Assert.Equal(SimulationSpeed.Speed0, start.CurrentSpeed);
            DialogueTests.Choose(engine, "truthful_id");
            var result = DialogueTests.Choose(engine, pay ? "accept_fee" : "refuse_fee");
            Assert.Equal(pay ? 900 : 1000, result.PlayerCredits);
            Assert.Equal(pay, result.Objects.Single(o => o.ObjectId == "SPC-0001").IsDocked);
        }
        var root = Directory.CreateTempSubdirectory();
        try
        {
            var folder = root.CreateSubdirectory("src/DeepSpaceSaga.Client/Scenarios/_Shared/Dialogues");
            string target = Path.Combine(folder.FullName, "renamed.json");
            File.Copy(DialogueTests.ContentPath, target);
            Assert.Equal(target, DialogueTests.ResolveDocking(root.FullName));
            File.WriteAllText(target, """{"dialogues":[]}""");
            Assert.Throws<InvalidOperationException>(() => DialogueTests.ResolveDocking(root.FullName));
        }
        finally { root.Delete(true); }
    }
}
