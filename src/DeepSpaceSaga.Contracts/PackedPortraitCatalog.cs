using System.Collections.Concurrent;
using System.Text.Json;

namespace DeepSpaceSaga.Contracts;

public enum PortraitEdition { W10, M10, W11, M11 }

/// <summary>One per-character archive of the packed portrait frames.</summary>
public sealed record PackedPortraitPack(string File, long Bytes, string Sha256);

/// <summary>
/// One packed bust frame addressed by its former PNG path. A <c>full</c> frame is self-contained;
/// a <c>diff</c> frame is applied to the full <see cref="Base"/> frame of the same pack.
/// <see cref="Pixels"/> is the SHA-256 of the decoded BGRA8888 premultiplied buffer.
/// </summary>
public sealed record PackedPortraitFrame(string Id, string Pack, string Kind, string? Base, int Width, int Height, string Pixels);

public sealed record PackedPortraitManifest(string Format, int Version, PackedPortraitPack[] Packs, PackedPortraitFrame[] Frames);

/// <summary>
/// Reads the catalog of the packed portraits. It holds only names, pack hashes and pixel hashes,
/// so the engine can validate content references without graphics libraries.
/// </summary>
public sealed class PackedPortraitCatalog
{
    public const string Folder = "Images/Persons/W10.pack";
    public const string MaleFolder = "Images/Persons/M10.pack";
    public static string FolderFor(PortraitEdition edition) => edition switch
    {
        PortraitEdition.W10 => Folder,
        PortraitEdition.M10 => MaleFolder,
        PortraitEdition.W11 => "Images/Persons/W11.pack",
        PortraitEdition.M11 => "Images/Persons/M11.pack",
        _ => throw new ArgumentOutOfRangeException(nameof(edition))
    };

    public static PortraitEdition? EditionFor(string id) =>
        id.StartsWith("Images/Persons/W11/", StringComparison.Ordinal) ? PortraitEdition.W11 :
        id.StartsWith("Images/Persons/M11/", StringComparison.Ordinal) ? PortraitEdition.M11 :
        id.StartsWith("Images/Persons/M10/", StringComparison.Ordinal) ? PortraitEdition.M10 :
        id.StartsWith("Images/Persons/W10/", StringComparison.Ordinal) ? PortraitEdition.W10 : null;

    public const string ManifestFile = "manifest.json";
    public const string FormatName = "dss-w10-portrait-pack";
    public const int CurrentVersion = 1;
    public const string FullKind = "full";
    public const string DiffKind = "diff";
    public const int MaxDimension = 4096;

    public static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private static readonly ConcurrentDictionary<string, (DateTime Stamp, long Length, PackedPortraitCatalog? Catalog)> Cache =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, PackedPortraitFrame> _frames;
    private readonly Dictionary<string, PackedPortraitPack> _packs;

    private PackedPortraitCatalog(string contentRoot, PackedPortraitManifest manifest, PortraitEdition edition)
    {
        ContentRoot = contentRoot;
        Edition = edition;
        Manifest = manifest;
        _packs = manifest.Packs.ToDictionary(p => p.File, StringComparer.Ordinal);
        _frames = manifest.Frames.ToDictionary(f => f.Id, StringComparer.Ordinal);
    }

    public PortraitEdition Edition { get; }
    public string ContentRoot { get; }
    public PackedPortraitManifest Manifest { get; }
    public IReadOnlyCollection<PackedPortraitFrame> Frames => _frames.Values;

    public static string ManifestPath(string contentRoot, PortraitEdition edition = PortraitEdition.W10) =>
        Path.Combine(contentRoot, FolderFor(edition), ManifestFile);

    /// <summary>The catalog of a content root, or null when the root ships no packed portraits.</summary>
    /// <exception cref="InvalidDataException">The manifest exists but is unreadable, of an unknown version or inconsistent.</exception>
    public static PackedPortraitCatalog? Load(string contentRoot, PortraitEdition edition = PortraitEdition.W10)
    {
        string root = Path.GetFullPath(contentRoot);
        string path = ManifestPath(root, edition);
        var file = new FileInfo(path);
        if (!file.Exists)
        {
            Cache.TryRemove(path, out _);
            return null;
        }
        if (Cache.TryGetValue(path, out var cached) && cached.Stamp == file.LastWriteTimeUtc && cached.Length == file.Length)
            return cached.Catalog;
        PackedPortraitManifest manifest;
        try
        {
            manifest = JsonSerializer.Deserialize<PackedPortraitManifest>(File.ReadAllBytes(path), JsonOptions)
                ?? throw new InvalidDataException("Empty portrait pack manifest.");
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"Unreadable portrait pack manifest {path}: {error.Message}", error);
        }
        Validate(manifest, edition);
        var catalog = new PackedPortraitCatalog(root, manifest, edition);
        Cache[path] = (file.LastWriteTimeUtc, file.Length, catalog);
        return catalog;
    }

    /// <summary>Checks the manifest structure; pack contents are verified by the build and by the reader.</summary>
    public static void Validate(PackedPortraitManifest manifest, PortraitEdition edition = PortraitEdition.W10)
    {
        if (manifest.Format != FormatName) throw new InvalidDataException($"Unknown portrait pack format '{manifest.Format}'.");
        if (manifest.Version != CurrentVersion) throw new InvalidDataException($"Unsupported portrait pack version {manifest.Version}.");
        if (manifest.Packs is null || manifest.Frames is null) throw new InvalidDataException("Portrait pack manifest misses packs or frames.");
        var packs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pack in manifest.Packs)
        {
            if (!IsSafeRelative(pack.File) || !pack.File.EndsWith(".zip", StringComparison.Ordinal))
                throw new InvalidDataException($"Invalid portrait pack name '{pack.File}'.");
            if (!packs.Add(pack.File)) throw new InvalidDataException($"Duplicate portrait pack '{pack.File}'.");
            if (pack.Bytes <= 0 || pack.Sha256 is not { Length: 64 } || !pack.Sha256.All(Uri.IsHexDigit))
                throw new InvalidDataException($"Invalid size or SHA-256 of portrait pack '{pack.File}'.");
        }
        var frames = new Dictionary<string, PackedPortraitFrame>(StringComparer.OrdinalIgnoreCase);
        foreach (var frame in manifest.Frames)
        {
            if (!IsSafeRelative(frame.Id) || EditionFor(frame.Id) != edition ||
                !frame.Id.EndsWith(".png", StringComparison.Ordinal))
                throw new InvalidDataException($"Invalid packed portrait ID '{frame.Id}'.");
            if (!frames.TryAdd(frame.Id, frame)) throw new InvalidDataException($"Ambiguous packed portrait ID '{frame.Id}'.");
            if (!packs.Contains(frame.Pack)) throw new InvalidDataException($"Portrait '{frame.Id}' refers to unknown pack '{frame.Pack}'.");
            if (frame.Width is <= 0 or > MaxDimension || frame.Height is <= 0 or > MaxDimension)
                throw new InvalidDataException($"Invalid size of packed portrait '{frame.Id}'.");
            if (edition is PortraitEdition.W11 or PortraitEdition.M11)
            {
                bool valid = frame.Id.Split('/') switch
                {
                    [_, _, _, "Whole", _, _, "full", _] => frame is { Width: 1024, Height: 2048 },
                    [_, _, _, "Whole", _, _, "portrait", _] => frame is { Width: 512, Height: 512 },
                    _ => false
                };
                if (!valid) throw new InvalidDataException($"Invalid registered frame '{frame.Id}'.");
            }
            if (frame.Pixels is not { Length: 64 } || !frame.Pixels.All(Uri.IsHexDigit))
                throw new InvalidDataException($"Invalid pixel hash of packed portrait '{frame.Id}'.");
            if (frame.Kind == FullKind ? frame.Base is not null : frame.Kind != DiffKind || frame.Base is null)
                throw new InvalidDataException($"Invalid kind of packed portrait '{frame.Id}'.");
        }
        foreach (var frame in manifest.Frames.Where(f => f.Base is not null))
        {
            if (!frames.TryGetValue(frame.Base!, out var baseFrame) || baseFrame.Kind != FullKind ||
                baseFrame.Pack != frame.Pack || baseFrame.Width != frame.Width || baseFrame.Height != frame.Height)
                throw new InvalidDataException($"Portrait '{frame.Id}' has no full base '{frame.Base}' in its pack.");
        }
    }

    public bool TryGetFrame(string relativeId, out PackedPortraitFrame frame) =>
        _frames.TryGetValue(Normalize(relativeId), out frame!);

    public bool TryGetPack(string file, out PackedPortraitPack pack) => _packs.TryGetValue(file, out pack!);

    public string PackPath(string packFile) => Path.Combine(ContentRoot, FolderFor(Edition), packFile);

    /// <summary>The frame is listed and its archive (which also holds its base) is present.</summary>
    public bool IsAvailable(string relativeId) =>
        TryGetFrame(relativeId, out var frame) && File.Exists(PackPath(frame.Pack));

    /// <summary>
    /// A content image exists either as a file or as a packed portrait. Graphics are never decoded here.
    /// </summary>
    /// <exception cref="InvalidDataException">The packed catalog of the content root is damaged.</exception>
    public static bool ContentImageExists(string contentRoot, string relativeId)
    {
        if (!IsSafeRelative(Normalize(relativeId))) return false;
        if (File.Exists(Path.Combine(contentRoot, relativeId))) return true;
        return EditionFor(Normalize(relativeId)) is { } edition &&
            Load(contentRoot, edition)?.IsAvailable(relativeId) == true;
    }

    public static string Normalize(string relativeId) => relativeId.Replace('\\', '/');

    public static bool IsSafeRelative(string path) =>
        path.Length > 0 && !Path.IsPathRooted(path) && !path.Contains(':') && !path.Contains('\\') &&
        path.Split('/').All(s => s.Length > 0 && s is not "." and not "..");
}
