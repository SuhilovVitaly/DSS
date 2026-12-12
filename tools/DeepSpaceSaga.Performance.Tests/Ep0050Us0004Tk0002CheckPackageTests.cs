using DeepSpaceSaga.Engine.Content;

public sealed class Ep0050Us0004Tk0002CheckPackageTests
{
    [Fact]
    public async Task VerifyCheckPackage()
    {
        string build = Environment.GetEnvironmentVariable("DSS_CLIENT_OUTPUT") ?? AppContext.BaseDirectory;
        string? publish = Environment.GetEnvironmentVariable("DSS_PACKAGE_PUBLISH");
        bool publicDemo = Environment.GetEnvironmentVariable("DSS_PACKAGE_PUBLIC") == "1";
        var manifest = ScenarioPackageCheck.Inspect(build, publicDemo);
        if (publish != null) Assert.Equal(manifest.ToArray(), ScenarioPackageCheck.Inspect(publish, publicDemo).ToArray());
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(60));
            await ScenarioPackageCheck.RestoreTwice(publish ?? build, temp.FullName, publicDemo, timeout.Token);
            foreach (string id in manifest.Keys.Where(p => p.StartsWith("Scenarios/")))
            {
                string target = Path.Combine(temp.FullName, id);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(Path.Combine(publish ?? build, id), target);
            }
            File.Delete(Path.Combine(temp.FullName, "Scenarios/Demo/Dialogues/opening.json"));
            var error = Assert.Throws<ContentException>(() =>
                ScenarioPackageCheck.CheckDemo(temp.FullName));
            Assert.Contains("opening.json", error.Message);
        }
        finally { temp.Delete(true); }
    }
}
