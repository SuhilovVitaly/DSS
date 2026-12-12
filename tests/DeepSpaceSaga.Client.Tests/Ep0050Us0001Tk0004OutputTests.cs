namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0050Us0001Tk0004OutputTests
{
    [Fact]
    public void VerifyOutput()
    {
        string source = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client", "Scenarios");
        string output = Path.Combine(TestPaths.ClientOutput, "Scenarios");
        static IEnumerable<string> Files(string folder) =>
            Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                .Select(path => Path.GetRelativePath(folder, path).Replace('\\', '/'));
        var expected = Files(source)
            .Where(p => Path.GetExtension(p) is ".json" or ".png" or ".webp")
            .Where(p => !PublicDemoProfile.Enabled ||
                (p.Split('/')[0] is "Demo" or "_Shared" && !p.Contains("/DebugPoints/", StringComparison.Ordinal)))
            .Order(StringComparer.Ordinal).ToArray();
        var actual = Files(output).Order(StringComparer.Ordinal).ToArray();
        Assert.Contains("Demo/scenario.json", actual);
        Assert.Equal(expected, actual);
        Assert.Equal(actual.Length, actual.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        foreach (string path in expected)
            Assert.True(File.ReadAllBytes(Path.Combine(source, path)).AsSpan()
                .SequenceEqual(File.ReadAllBytes(Path.Combine(output, path))), path);
    }
}
