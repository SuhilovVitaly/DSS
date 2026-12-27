using System.Diagnostics;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using DeepSpaceSaga.Client;

internal static class AlphaPackage
{
    internal sealed record Entry(string Path, long Bytes, string Sha256, string Group);
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private static readonly string[] Assemblies = ["Client", "Contracts", "Engine", "Engine.LocalClient", "Motion"];
    private const string AlphaPoints = "Scenarios/AuroraV2/DebugPoints/points.json";
    private static readonly string[] Required =
    [
        "DeepSpaceSaga.Client.exe", "DeepSpaceSaga.Client.deps.json", "DeepSpaceSaga.Client.runtimeconfig.json",
        "coreclr.dll", "hostfxr.dll", "hostpolicy.dll", "glfw3.dll", "libSkiaSharp.dll", "System.Private.CoreLib.dll",
        "Settings.json", "Data/Locale/Russian.json", "Data/Locale/English.json", "Data/Audio/demo-audio.json",
        AlphaPoints, "Scenarios/AuroraV2/scenario.json", "Scenarios/AuroraV2/ScenarioContent.json", "Scenarios/AuroraV2/Story/opening.json",
        "Scenarios/AuroraV2/Locale/Russian.json", "Scenarios/AuroraV2/Locale/English.json", "Scenarios/AuroraV2/Ships/research.json",
        "Scenarios/_Shared/Dialogues/sensor-pirate-contact.json", "Scenarios/_Shared/Dialogues/station-docking.json",
        "Scenarios/_Shared/Quests/station-arrival.json", "UI/Fonts/DejaVuSans-Bold.ttf", "UI/Fonts/DejaVuSans.ttf",
        "UI/Fonts/humaroid.regular.otf", "UI/Fonts/LICENSE-DejaVu.txt"
    ];

    private static string Group(string path) => path.Split('/')[0] switch
    {
        "Images" or "Skins" => "art",
        "Audio" => "audio",
        "UI" => "fonts",
        "Scenarios" or "Data" or "Settings.json" => "content",
        _ when path.StartsWith("DeepSpaceSaga.", StringComparison.Ordinal) => "game",
        _ => "dependencies"
    };

    private static object Rights(string group)
    {
        var (source, owner) = group switch
        {
            "art" => ("src/DeepSpaceSaga.Client/Images, Skins", "DSS art team / asset authors"),
            "audio" => ("src/DeepSpaceSaga.Client/Data/Audio/demo-audio.json", "DSS audio team"),
            "fonts" => ("UI/Fonts (LICENSE-DejaVu.txt, Humaroid)", "DejaVu authors / Humaroid owner unconfirmed"),
            "content" => ("src/DeepSpaceSaga.Client scenarios and data", "DSS content team"),
            "game" => ("DSS src, SDK apphost", "DSS / Microsoft"),
            _ => ("DeepSpaceSaga.Client.deps.json, runtime, Licenses", "Microsoft / corresponding package authors")
        };
        return new { group, source, owner, permission = "OPEN", evidence = (string?)null };
    }

    internal static async Task Run(string[] args, Func<string, string, Task>? testVerifier = null)
    {
        if (args.Length is not (7 or 11) || args[0] != "alpha-package" || args[1] != "--package" || args[3] != "--commit" || args[5] != "--output" ||
            args.Length == 11 && (args[7] != "--reference" || args[9] != "--archive"))
            throw new ArgumentException("alpha-package --package <dir> --commit <sha> --output <dir> [--reference <package.json> --archive <zip>]");
        string commit = args[4];
        if (commit.Length != 40 || !commit.All(Uri.IsHexDigit)) throw new ArgumentException("Expected full Git SHA.");
        string install = Path.TrimEndingDirectorySeparator(Path.GetFullPath(args[2]));
        string output = Path.GetFullPath(args[6]);
        PublicDemoProfile.VerificationPath(install, output);
        string report = Path.Combine(output, "package.json");
        if (File.Exists(report)) throw new IOException("Refusing to replace " + report);
        Directory.CreateDirectory(output);
        var files = Inventory(install);
        string? archive = null;
        if (args.Length == 11)
        {
            using var reference = JsonDocument.Parse(File.ReadAllBytes(args[8]));
            var root = reference.RootElement;
            if (root.GetProperty("status").GetString() != (testVerifier == null ? "PASS" : "TEST") || root.GetProperty("archive").ValueKind != JsonValueKind.Null ||
                root.GetProperty("commit").GetString() != commit || root.GetProperty("mode").GetString() != (testVerifier == null ? "exe" : "test"))
                throw new InvalidDataException("Expected a matching publish reference: " + args[8]);
            ValidateReport(root.GetProperty("verification"), commit);
            var expected = root.GetProperty("files").Deserialize<Entry[]>(Json) ?? throw new InvalidDataException("Missing files");
            using var zip = File.OpenRead(args[10]);
            archive = Hash(zip);
            zip.Position = 0;
            var differences = Compare(expected, files, "installation").Concat(Compare(expected, Archive(zip), "ZIP")).ToArray();
            if (differences.Length != 0) throw new InvalidDataException(string.Join(Environment.NewLine, differences));
        }
        Inspect(install, files, commit);
        string profile = Path.Combine(output, "verification-" + Guid.NewGuid().ToString("N"));
        try { await (testVerifier ?? VerifyExecutable)(install, profile); }
        finally { CheckUnchanged(install, files); }
        using var verification = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(profile, "verification.json")));
        ValidateReport(verification.RootElement, commit);
        await using var stream = new FileStream(report, FileMode.CreateNew, FileAccess.Write);
        await JsonSerializer.SerializeAsync(stream, new
        {
            commit,
            archive,
            files,
            bytes = files.Sum(f => f.Bytes),
            verification = verification.RootElement,
            mode = testVerifier == null ? "exe" : "test",
            rights = files.Select(f => f.Group).Distinct().Order(StringComparer.Ordinal).Select(Rights),
            status = testVerifier == null ? "PASS" : "TEST"
        }, Json);
    }

    private static void CheckUnchanged(string install, Entry[] files)
    {
        var changes = Compare(files, Inventory(install), "modified during verification").ToArray();
        if (changes.Length > 0) throw new InvalidDataException(string.Join(Environment.NewLine, changes));
    }

    private static void ValidateReport(JsonElement report, string commit)
    {
        var owner = report.GetProperty("owner");
        var checks = report.GetProperty("checks");
        if (report.GetProperty("commit").GetString() != commit || report.GetProperty("status").GetString() != "PASS" ||
            owner.GetProperty("scenarioId").GetString() != "aurora" || owner.GetProperty("storyVersion").GetInt32() != 2 ||
            !Guid.TryParseExact(report.GetProperty("runId").GetString(), "N", out var run) || run == Guid.Empty ||
            report.GetProperty("slot").GetString() != "control" ||
            new[] { "journal", "paused", "locales", "resources", "fallback", "secondLoad" }.Any(k => !checks.GetProperty(k).GetBoolean()))
            throw new InvalidDataException("Failed Aurora profile verification.json");
    }

    private static async Task VerifyExecutable(string install, string profile)
    {
        var start = new ProcessStartInfo(Path.Combine(install, "DeepSpaceSaga.Client.exe"))
        {
            WorkingDirectory = install,
            ArgumentList = { "--verify-aurora-alpha", profile },
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var process = Process.Start(start) ?? throw new IOException("Could not start Aurora verification.");
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
        try { await process.WaitForExitAsync(timeout.Token); }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync();
            throw new TimeoutException("Aurora verification timed out.");
        }
        if (process.ExitCode != 0) throw new InvalidDataException("Aurora verification exit code " + process.ExitCode);
    }

    internal static Task VerifyInProcess(string install, string profile) => PublicDemoProfile.VerifyAlpha(install, profile);

    private static string Hash(Stream stream) => Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant();

    internal static Entry[] Inventory(string install)
    {
        var entries = new List<Entry>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var folders = new Stack<DirectoryInfo>();
        folders.Push(new(install));
        while (folders.TryPop(out var folder))
        {
            if (folder.Attributes.HasFlag(FileAttributes.ReparsePoint)) throw new InvalidDataException("Linked folder " + folder);
            foreach (var file in folder.EnumerateFileSystemInfos())
            {
                string path = Path.GetRelativePath(install, file.FullName).Replace('\\', '/');
                if (file.Attributes.HasFlag(FileAttributes.ReparsePoint) || !seen.Add(path))
                    throw new InvalidDataException("Duplicate or redirected file: " + path);
                if (file is DirectoryInfo dir) { folders.Push(dir); continue; }
                using var stream = File.OpenRead(file.FullName);
                entries.Add(new(path, stream.Length, Hash(stream), Group(path)));
            }
        }
        return entries.OrderBy(f => f.Path, StringComparer.Ordinal).ToArray();
    }

    internal static Entry[] Archive(Stream stream)
    {
        using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var files = new List<Entry>();
        foreach (var item in zip.Entries)
        {
            string path = item.FullName.Replace('\\', '/');
            bool directory = path.EndsWith('/');
            if (directory) path = path[..^1];
            if (!seen.Add(path) || path.Contains(':') || path.Split('/').Any(p => p.Length == 0 || p.EndsWith('.') || p.EndsWith(' ')) ||
                (item.ExternalAttributes >> 16 & 0xf000) == 0xa000 || (item.ExternalAttributes & (int)FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Unsafe or duplicate ZIP path: " + path);
            if (directory)
            {
                if (item.Length != 0 || !zip.Entries.Any(e => e.FullName.Replace('\\', '/').StartsWith(path + "/", StringComparison.Ordinal) && e.Name != ""))
                    throw new InvalidDataException("Unexpected ZIP directory: " + path);
                continue;
            }
            using var data = item.Open();
            files.Add(new(path, item.Length, Hash(data), Group(path)));
        }
        return files.OrderBy(f => f.Path, StringComparer.Ordinal).ToArray();
    }

    internal static IEnumerable<string> Compare(Entry[] expected, Entry[] actual, string context)
    {
        var left = expected.ToDictionary(f => f.Path, StringComparer.Ordinal);
        var right = actual.ToDictionary(f => f.Path, StringComparer.Ordinal);
        foreach (string key in left.Keys.Union(right.Keys).Order(StringComparer.Ordinal))
            if (left.GetValueOrDefault(key) != right.GetValueOrDefault(key))
                yield return $"{context}: {key} ({(!left.ContainsKey(key) ? "extra" : !right.ContainsKey(key) ? "missing" : "changed")})";
    }

    // The reference is created before we have a trusted file list. Keep external material out of it.
    private static bool Allowed(string path)
    {
        if (Required.Contains(path) || path is "gameinfo.json" or "createdump.exe" or "Licenses/CPython-LICENSE.txt") return true;
        string extension = Path.GetExtension(path);
        if (!path.Contains('/'))
            return extension == ".dll" || Assemblies.Any(name => path == $"DeepSpaceSaga.{name}.pdb");
        return path.Split('/')[0] switch
        {
            "Images" => extension is ".json" or ".png" or ".webp" or ".zip",
            "Data" => extension == ".json",
            "Audio" => extension == ".wav",
            "Skins" => extension is ".json" or ".png",
            "Scenarios" => extension is ".json" or ".png" or ".webp",
            _ => false
        };
    }

    internal static void Inspect(string install, Entry[] files, string commit)
    {
        var index = files.ToDictionary(f => f.Path, StringComparer.Ordinal);
        foreach (var file in files)
        {
            string path = file.Path;
            if (path.StartsWith("Scenarios/", StringComparison.OrdinalIgnoreCase) &&
                (path.EndsWith("/scenario.json", StringComparison.OrdinalIgnoreCase) && path != "Scenarios/AuroraV2/scenario.json" ||
                 path.EndsWith("/ScenarioContent.json", StringComparison.OrdinalIgnoreCase) && path != "Scenarios/AuroraV2/ScenarioContent.json"))
                throw new InvalidDataException("Unexpected scenario: " + path);
            if (path == AlphaPoints) continue;
            if (!Allowed(path) || path.Split('/').Any(part => part.ToLowerInvariant() is "debug" or "debugpoints" or "debugtuning" or "tests" or "fixtures" or "saves" or "debugsaves") ||
                path.EndsWith(".test.json", StringComparison.OrdinalIgnoreCase) || path.EndsWith("/DebugPoints.json", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("Settings.", StringComparison.OrdinalIgnoreCase) && path != "Settings.json" ||
                Path.GetFileName(path).StartsWith("debug", StringComparison.OrdinalIgnoreCase) ||
                Path.GetFileName(path).ToLowerInvariant() is "package.json" or "verification.json" || path.EndsWith(".md", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".log", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Private package file: " + path);
        }
        foreach (string path in Required)
            if (!index.TryGetValue(path, out var f) || f.Bytes == 0) throw new InvalidDataException("Missing or empty " + path);
        foreach (string assembly in Assemblies)
        {
            string path = "DeepSpaceSaga." + assembly + ".dll";
            if (!index.ContainsKey(path) || FileVersionInfo.GetVersionInfo(Path.Combine(install, path)).ProductVersion?.Split('+').Last() != commit)
                throw new InvalidDataException("Wrong build: " + path);
        }
        using var deps = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(install, "DeepSpaceSaga.Client.deps.json")));
        if (deps.RootElement.GetProperty("runtimeTarget").GetProperty("name").GetString()?.EndsWith("/win-x64", StringComparison.Ordinal) != true)
            throw new InvalidDataException("Expected win-x64 in DeepSpaceSaga.Client.deps.json");
        string target = deps.RootElement.GetProperty("runtimeTarget").GetProperty("name").GetString()!;
        var binaries = new HashSet<string>(StringComparer.Ordinal);
        foreach (var package in deps.RootElement.GetProperty("targets").GetProperty(target).EnumerateObject())
            foreach (string kind in new[] { "runtime", "native" })
                if (package.Value.TryGetProperty(kind, out var dependencies))
                    foreach (var dependency in dependencies.EnumerateObject())
                    {
                        string name = Path.GetFileName(dependency.Name);
                        binaries.Add(name);
                        if (!index.TryGetValue(name, out var binary) || binary.Bytes == 0)
                            throw new InvalidDataException("Missing runtime file: " + name);
                    }
        foreach (string path in index.Keys)
            if (path.EndsWith(".dll", StringComparison.Ordinal) && !binaries.Contains(path))
                throw new InvalidDataException("Undeclared runtime file: " + path);
        foreach (string edition in new[] { "W10", "M10", "W11", "M11" })
        {
            string folder = $"Images/Persons/{edition}.pack/";
            using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(install, folder + "manifest.json")));
            var packs = manifest.RootElement.GetProperty("packs");
            if (packs.GetArrayLength() == 0) throw new InvalidDataException("Empty " + folder);
            foreach (var pack in packs.EnumerateArray())
            {
                string path = folder + pack.GetProperty("file").GetString();
                if (!index.TryGetValue(path, out var f) || f.Bytes != pack.GetProperty("bytes").GetInt64() ||
                    f.Sha256 != pack.GetProperty("sha256").GetString()) throw new InvalidDataException("Missing or damaged " + path);
            }
        }
        ScenarioPackageCheck.CheckAlpha(install);
        DemoReleaseAcceptance.ValidateAudio(install);
    }
}
