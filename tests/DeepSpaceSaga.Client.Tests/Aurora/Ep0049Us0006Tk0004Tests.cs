using DeepSpaceSaga.Engine.Content;
using DeepSpaceSaga.Contracts;
using System.Text.Json.Nodes;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0049Us0006Tk0004Tests
{
    [Fact]
    public void RetryLocale()
    {
        var dir = Path.Combine(TestPaths.ClientOutput, "Scenarios/Aurora");
        var package = ScenarioContent.Load(Path.Combine(dir, "scenario.json"), "aurora")!;
        foreach (var suffix in new[] { "Title", "Confirm", "Cancel", "Failed", "WriteAgain", "NoThrust", "Warning", "Pending", "Unavailable", "Error" })
        {
            var key = "Aurora.Retry." + suffix;
            Assert.NotEqual(package.Russian[key], package.English[key]);
            Assert.DoesNotContain("{", package.English[key]); Assert.DoesNotContain("{", package.Russian[key]);
        }
        Assert.Contains("потерян", package.Russian["Aurora.Retry.Warning"]); Assert.Contains("lost", package.English["Aurora.Retry.Warning"]);
    }
}
