using DeepSpaceSaga.Engine.Content;

namespace DeepSpaceSaga.Performance.Tests;

public sealed class Ep0048Us0005Tk0002MatrixTests
{
    [Fact]
    public async Task VerifyMatrix()
    {
        string build = Environment.GetEnvironmentVariable("DSS_CLIENT_OUTPUT") ?? AppContext.BaseDirectory;
        string publish = Environment.GetEnvironmentVariable("DSS_PACKAGE_PUBLISH") ?? build;
        bool pub = Environment.GetEnvironmentVariable("DSS_PACKAGE_PUBLIC") == "1";
        var first = ScenarioPackageCheck.Inspect(build, pub);
        Assert.Equal(first.ToArray(), ScenarioPackageCheck.Inspect(publish, pub).ToArray());
        var profile = Directory.CreateTempSubdirectory();
        try
        {
            using var cancel = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            foreach (var root in new[] { build, publish }.Distinct())
            {
                await ScenarioPackageCheck.RestoreTwice(root, profile.FullName, pub, cancel.Token, true);
            }
            var scenarios = Path.Combine(profile.FullName, "Scenarios");
            if (!pub)
            {
                foreach (var key in first.Keys.Where(k => k.StartsWith("Scenarios/")))
                {
                    var dest = Path.Combine(profile.FullName, key); Directory.CreateDirectory(Path.GetDirectoryName(dest)!); File.Copy(Path.Combine(build, key), dest);
                }
                var manifest = Path.Combine(scenarios, "Aurora", "ScenarioContent.json");
                File.WriteAllText(manifest, File.ReadAllText(manifest).Replace("shared:Images/Persons/Background/Tetrarch-Comic/bridge.png", "missing-frame.png"));
                var ex = Assert.Throws<ContentException>(() => ScenarioPackageCheck.CheckAurora(Path.Combine(scenarios, "Aurora", "scenario.json")));
                Assert.Contains("missing-frame.png", ex.Message);
            }
            Directory.CreateDirectory(Path.Combine(scenarios, "Aurora"));
            Assert.Contains("Aurora", Assert.Throws<InvalidDataException>(() => ScenarioPackageCheck.CheckRoots(scenarios, true)).Message);
        }
        finally { profile.Delete(true); }
    }
}
