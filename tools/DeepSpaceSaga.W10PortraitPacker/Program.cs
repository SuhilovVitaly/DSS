using System.Text.Json;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.Portraits.Packed;

// Packs the artist's W10, M10, W11 or M11 portrait or full-length PNGs into the versioned per-character archives of the client.
// Usage: dotnet run --project tools/DeepSpaceSaga.W10PortraitPacker -- --source D:/BackUp/Characters [--output src/DeepSpaceSaga.Client] [--report <dir>] [--edition W10|M10|W11|M11]
var edition = PortraitEdition.W10;
string? source = null, output = null, report = null;
for (int i = 0; i < args.Length; i++)
{
    string Value() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"{args[i]} needs a value.");
    switch (args[i])
    {
        case "--edition":
            string value = Value();
            if (value is not ("W10" or "M10" or "W11" or "M11")) { Console.Error.WriteLine("Expected W10, M10, W11 or M11."); return 2; }
            edition = Enum.Parse<PortraitEdition>(value);
            break;
        case "--source": source = Value(); break;
        case "--output": output = Value(); break;
        case "--report": report = Value(); break;
        default:
            Console.Error.WriteLine($"Unknown argument {args[i]}.");
            return 2;
    }
}
if (source is null)
{
    Console.Error.WriteLine("--source <artist folder containing W10, M10, W11 or M11> is required; the packer has no implicit artist path.");
    return 2;
}
output ??= Path.Combine(FindRepository(), "src", "DeepSpaceSaga.Client");
try
{
    var started = DateTime.UtcNow;
    var result = W10PortraitPackBuilder.Build(source, output, Console.Out, edition);
    var text = $"""
        {edition} portrait pack
        source: {Path.GetFullPath(source)}
        output: {Path.GetFullPath(Path.Combine(output, PackedPortraitCatalog.FolderFor(edition)))}
        frames: {result.Frames} (full {result.FullFrames}, diff {result.DiffFrames}, diffs with erased pixels {result.DiffsWithErase})
        packs: {result.Packs}
        mismatches: {result.Mismatches}
        PNG bytes: {result.PngBytes}
        ZIP of full WebP frames: {result.FullWebpZipBytes}
        hybrid ZIP packs: {result.HybridZipBytes}
        saving vs PNG: {result.SavingVsPng:P2}; vs full WebP: {result.SavingVsFullWebp:P2}
        elapsed: {DateTime.UtcNow - started:hh\:mm\:ss}
        """;
    Console.WriteLine(text);
    if (report is not null)
    {
        Directory.CreateDirectory(report);
        File.WriteAllText(Path.Combine(report, "pack-report.txt"), text);
        File.WriteAllText(Path.Combine(report, "pack-report.json"), JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
    }
    return 0;
}
catch (Exception error) when (error is IOException or InvalidDataException or UnauthorizedAccessException)
{
    Console.Error.WriteLine($"Packing failed, previous packs kept: {error.Message}");
    return 1;
}

static string FindRepository()
{
    var directory = new DirectoryInfo(AppContext.BaseDirectory);
    while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "DeepSpaceSaga.sln"))) directory = directory.Parent;
    return directory?.FullName ?? Directory.GetCurrentDirectory();
}
