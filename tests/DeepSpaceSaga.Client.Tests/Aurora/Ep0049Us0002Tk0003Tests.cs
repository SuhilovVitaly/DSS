using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0002Tk0003Tests
{
    [Fact]
    public void ReportLocale()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        var report = package.Graph!.Handler("reportDamage")!;
        var course = package.Graph.Handler("setRescueCourse")!;
        Assert.Equal("CHR-PLAYER-ENGINEER", report.Actions[0].Args["speakerId"]);
        Assert.Equal("SPC-0002", course.Actions[0].Args["stationId"]);
        Assert.Equal("course", course.Next);
        Assert.Contains("топлив", package.Russian["Aurora.Report.Damage"]);
        Assert.Contains("Aurora X", package.English["Aurora.Report.Damage"]);
        var file = Path.GetTempFileName();
        try
        {
            File.WriteAllText(file, File.ReadAllText(Path.Combine(dir, "Story/opening.json")).Replace("SPC-0002", "SPC-9999"));
            Assert.Throws<ContentException>(() => StoryGraph.Load(file, package));
        }
        finally { File.Delete(file); }
    }
}
