using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

public sealed class AlphaPublish : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory();
    public string Folder { get; }

    public AlphaPublish()
    {
        Folder = Environment.GetEnvironmentVariable("DSS_ALPHA_PUBLISH") ?? Path.Combine(_temp.FullName, "publish");
        if (Environment.GetEnvironmentVariable("DSS_ALPHA_PUBLISH") != null) return;
        var start = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = TestPaths.Repository,
            ArgumentList = { "publish", "src/DeepSpaceSaga.Client", "-c", "Release", "-r", "win-x64", "--self-contained", "true",
                "-p:DssAuroraAlpha=true", "-m:1", "-nr:false", "--artifacts-path", Path.Combine(_temp.FullName, "build"), "-o", Folder }
        };
        using var process = Process.Start(start)!;
        process.WaitForExit();
        if (process.ExitCode != 0) throw new IOException("Aurora publish failed.");
    }

    public void Dispose() => _temp.Delete(true);
}

public sealed class Alpha5732(AlphaPublish publish) : IDisposable, IClassFixture<AlphaPublish>
{
    private readonly DirectoryInfo _root = Directory.CreateTempSubdirectory();
    private string Package => publish.Folder;
    private string Commit => FileVersionInfo.GetVersionInfo(Path.Combine(Package, "DeepSpaceSaga.Client.dll")).ProductVersion!.Split('+').Last();
    private string At(string path) => Path.Combine(_root.FullName, path);
    private string[] Args(string package, string output) =>
        ["alpha-package", "--package", package, "--commit", Commit, "--output", output];

    [Fact]
    public void MissingAssetFails()
    {
        var files = AlphaPackage.Inventory(Package);
        foreach (var file in new[] { "Scenarios/AuroraV2/DebugPoints/points.json", "Scenarios/AuroraV2/Story/opening.json", "hostfxr.dll", "System.Runtime.dll",
            files.First(e => e.Path.StartsWith("Images/Persons/M11.pack/") && e.Path.EndsWith(".zip")).Path })
        {
            var error = Assert.Throws<InvalidDataException>(() => AlphaPackage.Inspect(Package,
                files.Where(e => e.Path != file).ToArray(), Commit));
            Assert.Contains(file, error.Message);
        }
    }

    [Fact]
    public void ExtraDebugPathFails()
    {
        var files = AlphaPackage.Inventory(Package);
        foreach (string path in new[] { "Scenarios/AuroraV2/DebugPoints/extra.json", "Scenarios/_Shared/DebugPoints/points.json", "Scenarios/_Shared/Tests/x.json", "Settings.Public.json" })
            Assert.Contains(path, Assert.Throws<InvalidDataException>(() =>
                AlphaPackage.Inspect(Package, [.. files, new(path, 1, "x", "extra")], Commit)).Message);
        using var invalid = new MemoryStream();
        using (var zip = new ZipArchive(invalid, ZipArchiveMode.Create, true))
        {
            zip.CreateEntry("Settings.json");
            zip.CreateEntry("settings.JSON");
        }
        invalid.Position = 0;
        Assert.Throws<InvalidDataException>(() => AlphaPackage.Archive(invalid));
    }

    [Fact]
    public async Task WrongBuildFails()
    {
        var files = AlphaPackage.Inventory(Package);
        Assert.Contains("Client.dll", Assert.Throws<InvalidDataException>(() =>
            AlphaPackage.Inspect(Package, files, new string('0', 40))).Message);
        await Assert.ThrowsAsync<IOException>(() => AlphaPackage.Run(Args(Package, At("bad")), (_, _) => throw new IOException("failed verifier")));
        Assert.False(File.Exists(At("bad/package.json")));
        await Assert.ThrowsAsync<ArgumentException>(() => AlphaPackage.Run([.. Args(Package, At("bad")), "--archive", "x"]));
    }

    [Fact]
    public async Task RoundTripManifest()
    {
        await AlphaPackage.Run(Args(Package, At("ref")), AlphaPackage.VerifyInProcess);
        byte[] baseline = File.ReadAllBytes(At("ref/package.json"));
        using var publish = JsonDocument.Parse(baseline);
        Assert.Equal(JsonValueKind.Null, publish.RootElement.GetProperty("archive").ValueKind);
        ZipFile.CreateFromDirectory(Package, At("game.zip"), CompressionLevel.NoCompression, false);
        ZipFile.ExtractToDirectory(At("game.zip"), At("install"));
        string[] Check(string name) => [.. Args(At("install"), At(name)), "--reference", At("ref/package.json"), "--archive", At("game.zip")];
        await AlphaPackage.Run(Check("ok"), AlphaPackage.VerifyInProcess);
        using var result = JsonDocument.Parse(File.ReadAllBytes(At("ok/package.json")));
        Assert.Equal("TEST", result.RootElement.GetProperty("status").GetString());
        Assert.Equal(publish.RootElement.GetProperty("files").GetRawText(), result.RootElement.GetProperty("files").GetRawText());
        using var source = File.OpenRead(At("game.zip"));
        Assert.Equal(Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant(), result.RootElement.GetProperty("archive").GetString());
        File.Delete(At("install/Scenarios/AuroraV2/Images/beacon.png"));
        File.WriteAllText(At("install/extra.txt"), "extra");
        var failure = await Assert.ThrowsAsync<InvalidDataException>(() => AlphaPackage.Run(Check("bad"), AlphaPackage.VerifyInProcess));
        Assert.Contains("beacon.png", failure.Message);
        Assert.Contains("extra.txt", failure.Message);
        Assert.Equal(baseline, File.ReadAllBytes(At("ref/package.json")));
        Assert.False(File.Exists(At("bad/package.json")));
    }

    [Fact]
    public async Task DifferentZipSameCommit()
    {
        await AlphaPackage.Run(Args(Package, At("ref")), AlphaPackage.VerifyInProcess);
        ZipFile.CreateFromDirectory(Package, At("game.zip"), CompressionLevel.NoCompression, false);
        async Task<string> Inspect(string name)
        {
            await AlphaPackage.Run([.. Args(Package, At(name)), "--reference", At("ref/package.json"), "--archive", At("game.zip")],
                AlphaPackage.VerifyInProcess);
            using var result = JsonDocument.Parse(File.ReadAllBytes(At(name + "/package.json")));
            Assert.Equal(Commit, result.RootElement.GetProperty("commit").GetString());
            return result.RootElement.GetProperty("archive").GetString()!;
        }
        string first = await Inspect("first");
        using (var zip = ZipFile.Open(At("game.zip"), ZipArchiveMode.Update)) zip.Comment = "different container";
        Assert.NotEqual(first, await Inspect("second"));
        using (var zip = ZipFile.Open(At("game.zip"), ZipArchiveMode.Update)) zip.GetEntry("Settings.json")!.Delete();
        var failure = await Assert.ThrowsAsync<InvalidDataException>(() => Inspect("missing"));
        Assert.Contains("ZIP: Settings.json", failure.Message);
    }

    public void Dispose() => _root.Delete(true);
}
