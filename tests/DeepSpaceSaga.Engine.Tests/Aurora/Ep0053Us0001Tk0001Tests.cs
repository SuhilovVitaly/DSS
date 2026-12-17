using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0001Tk0001Tests
{
    [Fact]
    public void ProfileAcceptance()
    {
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            string Create(string dir, int version, string owner = "aurora")
            {
                string folder = temp.CreateSubdirectory(dir).FullName;
                string file = Path.Combine(folder, "scenario.json");
                File.Copy(AuroraFlow.Root + "Scenarios/Aurora/scenario.json", file, true);
                File.WriteAllText(Path.Combine(folder, "ScenarioContent.json"),
                    JsonSerializer.Serialize(new { scenarioId = owner, storyVersion = version }));
                return file;
            }
            string legacy = Create("Aurora", 1);
            string chapter = Create("AuroraV2", 2);
            string Find(int version) => ScenarioContent.ResolveUniquePath(temp.FullName, "aurora", version);
            Assert.Equal(legacy, Find(1));
            Assert.Equal(chapter, Find(2));
            Assert.Throws<ContentException>(() => Find(3));
            Create("AuroraV2", 3);
            Assert.Throws<ContentException>(() => Find(2));
            Create("AuroraV2", 2, "demo");
            Assert.Throws<ContentException>(() => Find(2));
            Create("AuroraV2", 2);
            Create("duplicate", 2);
            Assert.Throws<ContentException>(() => Find(2));
        }
        finally { temp.Delete(true); }
    }
}
