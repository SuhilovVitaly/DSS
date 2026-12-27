using System.Diagnostics;

public sealed class Alpha5734(AlphaPublish publish) : IClassFixture<AlphaPublish>
{
    [Fact]
    public async Task RejectReportsAndPersonalOutput()
    {
        string install = publish.Folder;
        string commit = FileVersionInfo.GetVersionInfo(Path.Combine(install, "DeepSpaceSaga.Client.dll")).ProductVersion!.Split('+').Last();
        var files = AlphaPackage.Inventory(install);
        foreach (string path in new[] { "PilotProtocol.txt", "Report.html", "Scenarios/AuroraV2/other/scenario.json",
            "Data/notes.md", "spurious.dll", "TestResults.json", "Other/Instructions.txt" })
            Assert.Contains(path, Assert.Throws<InvalidDataException>(() =>
                AlphaPackage.Inspect(install, [.. files, new(path, 20, "x", "extra")], commit)).Message);

        string profile = Environment.GetEnvironmentVariable("DSS_ALPHA_PROFILE_ROOT") ??
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DeepSpaceSaga", "AuroraAlpha");
        string output = Path.Combine(profile, Guid.NewGuid().ToString("N"));
        await Assert.ThrowsAsync<InvalidDataException>(() => AlphaPackage.Run(
            ["alpha-package", "--package", install, "--commit", commit, "--output", output], AlphaPackage.VerifyInProcess));
        Assert.False(Directory.Exists(output));
    }
}
