using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0053Us0007Tk0005Tests
{
    [Fact]
    public void WakingAcceptance()
    {
        var package = ScenarioContent.Load(Path.Combine(TestPaths.ClientOutput, "Scenarios/AuroraV2/scenario.json"), "aurora")!;
        foreach (var locale in new[] { package.Russian, package.English })
        {
            foreach (var frame in new[] { "wake", "identity", "course", "speed" })
                Assert.False(string.IsNullOrWhiteSpace(locale["Aurora.shuttle." + frame]));
            foreach (var specialty in Enum.GetNames<FleetSpecialty>())
                Assert.False(string.IsNullOrWhiteSpace(locale["Aurora.Form." + specialty]));
        }
        Assert.True(package.Manifest.Lieutenant!.Portraits.Length > 1);
    }
}
