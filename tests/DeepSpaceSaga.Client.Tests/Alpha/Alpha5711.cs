using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;

namespace DeepSpaceSaga.Client.Tests;

public class Alpha5711
{
    private static readonly string Source = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");

    [Fact]
    public void OnlyChapterShips()
    {
        string? package = Environment.GetEnvironmentVariable("DSS_ALPHA_PUBLISH");
        if (package == null)
        {
            package = Path.Combine(Path.GetTempPath(), "alpha-msbuild", "publish-" + Guid.NewGuid().ToString("N"));
            Run("Publish", false, "-restore", "-p:Configuration=Release", "-p:PublishDir=" + package + "/");
        }
        CheckPackage(package);
    }

    internal static void CheckPackage(string dir)
    {
        Assert.Equal(["AuroraV2", "_Shared"], Directory.GetDirectories(Path.Combine(dir, "Scenarios"))
            .Select(Path.GetFileName).Order(StringComparer.Ordinal));
        Assert.Single(Directory.GetFiles(dir, "Settings*.json"));
        Assert.DoesNotContain(Directory.GetFiles(Path.Combine(dir, "Scenarios"), "*", SearchOption.AllDirectories),
            f => f.EndsWith(".test.json") || f.Replace('\\', '/').Contains("/Fixtures/") || f.Replace('\\', '/').Contains("/Tests/"));
        using var settings = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "Settings.json")));
        Assert.Equal("Scenarios/AuroraV2/scenario.json", settings.RootElement.GetProperty("defaultScenario").GetString());
        Assert.Equal("demo", settings.RootElement.GetProperty("gameSettings").GetProperty("campaignProfile").GetString());
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(dir, "Scenarios/AuroraV2/ScenarioContent.json")));
        Assert.Equal("DebugPoints/points.json", json.RootElement.GetProperty("debugPoints").GetString());
        var scenarios = Path.Combine(dir, "Scenarios");
        Assert.Equal(Path.Combine(scenarios, "AuroraV2", "DebugPoints", "points.json"),
            Assert.Single(Directory.GetFiles(scenarios, "*", SearchOption.AllDirectories),
                p => Path.GetRelativePath(scenarios, p).Contains("DebugPoints", StringComparison.OrdinalIgnoreCase)));
    }

    [Fact]
    public void DoubleFlagFails() => Assert.Contains("mutually exclusive", Run("CheckAlphaChannel", true, "-p:DssPublicDemo=true"));

    [Fact]
    public void InputsUnchanged()
    {
        string[] inputs = ["Settings.json", "Scenarios/AuroraV2/ScenarioContent.json"];
        string[] Hashes() => inputs.Select(p => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(Source, p))))).ToArray();
        var original = Hashes();
        Run("PrepareAlphaContent", false);
        Assert.Equal(original, Hashes());
    }

    [Fact]
    public void StaleScenarioBlocksReuse()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        string stale = Path.Combine(path, "Scenarios", "Demo", "scenario.json");
        Directory.CreateDirectory(Path.GetDirectoryName(stale)!);
        File.WriteAllText(stale, "foreign");
        try
        {
            Assert.Contains("Unexpected alpha publish file", Run("CheckAlphaPublish", true, "-p:PublishDir=" + path + "/"));
            Assert.Equal("foreign", File.ReadAllText(stale));
        }
        finally { Directory.Delete(path, true); }
    }

    private static string Run(string target, bool fail, params string[] properties)
    {
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = TestPaths.Repository,
            RedirectStandardOutput = true,
            ArgumentList = { "msbuild", Path.Combine(Source, "DeepSpaceSaga.Client.csproj"), "-nr:false", "-m:1", "-t:" + target,
                "-p:DssAuroraAlpha=true", "-p:ArtifactsPath=" + Path.Combine(Path.GetTempPath(), "alpha-msbuild") }
        };
        foreach (string property in properties) start.ArgumentList.Add(property);
        using var process = Process.Start(start)!;
        string result = process.StandardOutput.ReadToEnd();
        process.WaitForExit();
        Assert.True(fail == (process.ExitCode != 0), result);
        return result;
    }
}
