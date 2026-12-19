using System.Collections.Concurrent;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Portraits.Packed;

/// <summary>Sizes and choices of one packing run, measured on the same inputs.</summary>
internal sealed record W10PortraitPackReport(
    int Frames, int FullFrames, int DiffFrames, int DiffsWithErase, int Mismatches,
    long PngBytes, long FullWebpZipBytes, long HybridZipBytes, int Packs)
{
    public double SavingVsPng => PngBytes == 0 ? 0 : 1 - (double)HybridZipBytes / PngBytes;
    public double SavingVsFullWebp => FullWebpZipBytes == 0 ? 0 : 1 - (double)HybridZipBytes / FullWebpZipBytes;
}

/// <summary>
/// Packs W10/M10 busts or W11/M11 full-length masters and their registered dialogue crops
/// into one stored ZIP per character plus <c>manifest.json</c>. The neutral <c>indifference.png</c> of every costume
/// is a full frame; every other emotion keeps the smaller of a full frame and a diff against that neutral frame.
/// The previous packs are replaced only after every frame of the new set has been read back exactly.
/// </summary>
internal static class W10PortraitPackBuilder
{
    public const string NeutralFrame = "indifference.png";
    public const string PinFile = "packs.sha256";
    private static readonly DateTimeOffset EntryTime = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private sealed record SourceFrame(string Id, string Path, string Costume, string FileName);
    private sealed record PackedFrame(PackedPortraitFrame Frame, byte[] Payload, byte[] FullPayload, bool Erases);
    private sealed record PackResult(PackedPortraitPack Pack, PackedFrame[] Frames, long PngBytes, long FullZipBytes);

    /// <summary>Rebuild only the selected edition. Existing callers keep W10.</summary>
    public static W10PortraitPackReport Build(string sourceRoot, string contentRoot, TextWriter? log = null,
        PortraitEdition edition = PortraitEdition.W10)
    {
        string folder = PackedPortraitCatalog.FolderFor(edition);
        string source = Path.Combine(Path.GetFullPath(sourceRoot), edition.ToString());
        var groups = Discover(source, edition);
        if (groups.Count == 0) throw new InvalidDataException($"No {edition} portraits found under {source}.");
        string target = Path.GetFullPath(Path.Combine(contentRoot, folder));
        // The staging folder mirrors a content root, so the game reader verifies it unchanged.
        string stagingRoot = target + ".staging";
        if (Directory.Exists(stagingRoot)) Directory.Delete(stagingRoot, true);
        string staging = Path.Combine(stagingRoot, folder);
        Directory.CreateDirectory(staging);
        try
        {
            var results = new ConcurrentBag<PackResult>();
            try
            {
                Parallel.ForEach(groups, new ParallelOptions { MaxDegreeOfParallelism = edition is PortraitEdition.W11 or PortraitEdition.M11 ? 2 : Environment.ProcessorCount },
                    group => results.Add(BuildPack(group.Key, group.Value, staging)));
            }
            catch (AggregateException error)
            {
                // Report the frame failure itself, and the same one on every run when several packs fail at once.
                var first = error.Flatten().InnerExceptions.OrderBy(e => e.Message, StringComparer.Ordinal).First();
                System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(first).Throw();
                throw;
            }
            var ordered = results.OrderBy(r => r.Pack.File, StringComparer.Ordinal).ToArray();
            var manifest = new PackedPortraitManifest(PackedPortraitCatalog.FormatName, PackedPortraitCatalog.CurrentVersion,
                ordered.Select(r => r.Pack).ToArray(),
                ordered.SelectMany(r => r.Frames).Select(f => f.Frame).OrderBy(f => f.Id, StringComparer.Ordinal).ToArray());
            PackedPortraitCatalog.Validate(manifest, edition);
            File.WriteAllBytes(Path.Combine(staging, PackedPortraitCatalog.ManifestFile),
                JsonSerializer.SerializeToUtf8Bytes(manifest, PackedPortraitCatalog.JsonOptions));

            int mismatches = VerifyStaging(stagingRoot, manifest, sourceRoot, edition);
            if (mismatches != 0) throw new InvalidDataException($"{mismatches} packed portraits differ from their PNG sources.");
            WritePins(staging);

            Replace(staging, target);
            var frames = ordered.SelectMany(r => r.Frames).ToArray();
            var report = new W10PortraitPackReport(frames.Length,
                frames.Count(f => f.Frame.Kind == PackedPortraitCatalog.FullKind),
                frames.Count(f => f.Frame.Kind == PackedPortraitCatalog.DiffKind),
                frames.Count(f => f.Erases), mismatches,
                ordered.Sum(r => r.PngBytes), ordered.Sum(r => r.FullZipBytes), ordered.Sum(r => r.Pack.Bytes), ordered.Length);
            log?.WriteLine($"Packed {report.Frames} frames into {report.Packs} packs: {report.HybridZipBytes} bytes.");
            return report;
        }
        finally
        {
            if (Directory.Exists(stagingRoot)) Directory.Delete(stagingRoot, true);
        }
    }

    /// <summary>Source frames grouped by pack file (<c>&lt;branch&gt;/&lt;character&gt;.zip</c>).</summary>
    private static SortedDictionary<string, SourceFrame[]> Discover(string source, PortraitEdition edition)
    {
        if (!Directory.Exists(source)) throw new DirectoryNotFoundException($"{edition} source folder not found: {source}");
        var groups = new SortedDictionary<string, SourceFrame[]>(StringComparer.Ordinal);
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string branch in Directory.EnumerateDirectories(source).Order(StringComparer.Ordinal))
        foreach (string character in Directory.EnumerateDirectories(branch).Order(StringComparer.Ordinal))
        {
            var frames = new List<SourceFrame>();
            foreach (string costume in Directory.EnumerateDirectories(character).Order(StringComparer.Ordinal))
            {
                bool master = edition is PortraitEdition.W11 or PortraitEdition.M11;
                string portrait = Path.Combine(costume, master ? "full" : "portrait");
                if (master)
                {
                    foreach (string required in new[] { NeutralFrame, "rage.png", "fear.png" })
                        if (!File.Exists(Path.Combine(portrait, required)))
                            throw new InvalidDataException($"Missing master {required} in {portrait}.");
                }
                if (!Directory.Exists(portrait)) continue;
                foreach (string file in Directory.EnumerateFiles(portrait).Order(StringComparer.Ordinal))
                {
                    string name = Path.GetFileName(file);
                    if (!name.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
                    string[] parts = [Path.GetFileName(branch), Path.GetFileName(character), Path.GetFileName(costume), Path.GetFileNameWithoutExtension(name)];
                    if (!name.EndsWith(".png", StringComparison.Ordinal) || parts.Any(p => !IsAssetName(p)))
                        throw new InvalidDataException($"Unsupported portrait name: {file}");
                    string id = $"Images/Persons/{edition}/{parts[0]}/{parts[1]}/{parts[2]}/portrait/{name}";
                    if (!ids.Add(id)) throw new InvalidDataException($"Ambiguous portrait ID {id}: {file}");
                    frames.Add(new SourceFrame(id, file, parts[2], name));
                    if (master)
                    {
                        string full = $"Images/Persons/{edition}/{parts[0]}/{parts[1]}/{parts[2]}/full/{name}";
                        if (!ids.Add(full)) throw new InvalidDataException($"Ambiguous master {full}.");
                        frames.Add(new SourceFrame(full, file, parts[2] + "/full", name));
                    }
                }
            }
            if (frames.Count > 0) groups[$"{Path.GetFileName(branch)}/{Path.GetFileName(character)}.zip"] = frames.ToArray();
        }
        return groups;
    }

    private static PackResult BuildPack(string packFile, SourceFrame[] sources, string staging)
    {
        var packed = new List<PackedFrame>();
        long pngBytes = 0;
        foreach (var costume in sources.GroupBy(s => s.Costume, StringComparer.Ordinal))
        {
            var decoded = costume.ToDictionary(s => s.FileName, s => Read(s), StringComparer.Ordinal);
            if (!costume.Key.EndsWith("/full", StringComparison.Ordinal))
                pngBytes += costume.Sum(s => new FileInfo(s.Path).Length);
            var neutral = costume.FirstOrDefault(s => s.FileName == NeutralFrame);
            var basePixels = neutral is null ? default : decoded[neutral.FileName];
            foreach (var source in costume)
            {
                var (pixels, width, height) = decoded[source.FileName];
                byte[] full = W10PortraitCodec.EncodeFull(pixels, width, height);
                byte[] payload = full;
                string? baseId = null;
                bool erases = false;
                if (neutral is not null && source != neutral && basePixels.Width == width && basePixels.Height == height)
                {
                    byte[] diff = W10PortraitCodec.EncodeDiff(pixels, basePixels.Pixels, width, height);
                    // Equal sizes keep the self-contained frame.
                    if (diff.Length < full.Length)
                    {
                        payload = diff;
                        baseId = neutral.Id;
                        erases = Erases(pixels, basePixels.Pixels);
                    }
                }
                byte[] restored = W10PortraitCodec.Decode(payload, width, height, baseId is null ? null : basePixels.Pixels);
                if (!restored.AsSpan().SequenceEqual(pixels)) throw new InvalidDataException($"Lossless round trip failed for {source.Path}.");
                string kind = baseId is null ? PackedPortraitCatalog.FullKind : PackedPortraitCatalog.DiffKind;
                packed.Add(new PackedFrame(new PackedPortraitFrame(source.Id, packFile, kind, baseId, width, height,
                    W10PortraitCodec.PixelHash(pixels)), payload, full, erases));
            }
        }
        string path = Path.Combine(staging, packFile);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var ordered = packed.OrderBy(p => p.Frame.Id, StringComparer.Ordinal).ToArray();
        File.WriteAllBytes(path, Zip(ordered.Select(p => (p.Frame.Id, p.Payload))));
        long fullZip = Zip(ordered.Select(p => (p.Frame.Id, p.FullPayload))).LongLength;
        byte[] bytes = File.ReadAllBytes(path);
        var pack = new PackedPortraitPack(packFile, bytes.LongLength, Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
        return new PackResult(pack, ordered, pngBytes, fullZip);
    }

    /// <summary>A stored (uncompressed) ZIP with ordinal entry order and a fixed time, so equal inputs give equal bytes.</summary>
    private static byte[] Zip(IEnumerable<(string Name, byte[] Payload)> entries)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, payload) in entries)
            {
                var entry = archive.CreateEntry(name, CompressionLevel.NoCompression);
                entry.LastWriteTime = EntryTime;
                using var output = entry.Open();
                output.Write(payload);
            }
        }
        return stream.ToArray();
    }

    /// <summary>Reads every packed frame through the game reader in a shuffled order and compares it with its PNG.</summary>
    private static int VerifyStaging(string stagingRoot, PackedPortraitManifest manifest, string sourceRoot, PortraitEdition edition)
    {
        var catalog = PackedPortraitCatalog.Load(stagingRoot, edition) ?? throw new InvalidDataException("Staged manifest missing.");
        var store = new W10PortraitStore(catalog, baseCacheCapacity: 8);
        var order = manifest.Frames.ToArray();
        new Random(46).Shuffle(order);
        int mismatches = 0;
        foreach (var frame in order)
        {
            string relative = frame.Id["Images/Persons/".Length..];
            if (edition is PortraitEdition.W11 or PortraitEdition.M11)
            {
                var parts = relative.Split('/');
                parts[4] = "full";
                relative = string.Join('/', parts);
            }
            var (expected, _, _) = Read(new SourceFrame(frame.Id, Path.Combine(sourceRoot, relative), "", ""));
            if (!store.Pixels(frame).AsSpan().SequenceEqual(expected)) mismatches++;
        }
        return mismatches;
    }

    private static (byte[] Pixels, int Width, int Height) Read(SourceFrame source)
    {
        using var bitmap = SKBitmap.Decode(source.Path) ?? throw new InvalidDataException($"Unreadable PNG: {source.Path}");
        if (PackedPortraitCatalog.EditionFor(source.Id) is PortraitEdition.W11 or PortraitEdition.M11)
        {
            if (bitmap.Width != 1024 || bitmap.Height != 2048)
                throw new InvalidDataException($"Expected 1024 x 2048 master: {source.Path}");
            if (source.Id.Split('/')[6] == "portrait")
            {
                using var crop = new SKBitmap();
                if (!bitmap.ExtractSubset(crop, SKRectI.Create(241, 247, 512, 512)))
                    throw new InvalidDataException($"Cannot extract portrait: {source.Path}");
                return (W10PortraitCodec.PixelsOf(crop), crop.Width, crop.Height);
            }
        }
        return (W10PortraitCodec.PixelsOf(bitmap), bitmap.Width, bitmap.Height);
    }

    private static bool Erases(byte[] frame, byte[] basePixels)
    {
        var target = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(frame);
        var source = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(basePixels);
        for (int i = 0; i < target.Length; i++)
            if (target[i] == 0 && source[i] != 0) return true;
        return false;
    }

    /// <summary>
    /// Pins every shipped file of the set as <c>&lt;sha256&gt;  &lt;relative path&gt;</c>; the client build refuses a set
    /// whose files are missing, altered or not pinned.
    /// </summary>
    private static void WritePins(string folder)
    {
        var lines = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(folder, f).Replace('\\', '/'))
            .Where(f => f != PinFile)
            .Order(StringComparer.Ordinal)
            .Select(f => $"{Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(folder, f)))).ToLowerInvariant()}  {f}\n");
        File.WriteAllText(Path.Combine(folder, PinFile), string.Concat(lines));
    }

    /// <summary>Swaps the verified staged folder in; the previous packs stay until the swap.</summary>
    private static void Replace(string staged, string target)
    {
        string old = target + ".previous";
        if (Directory.Exists(old)) Directory.Delete(old, true);
        if (Directory.Exists(target)) Directory.Move(target, old);
        Directory.Move(staged, target);
        if (Directory.Exists(old)) Directory.Delete(old, true);
    }

    private static bool IsAssetName(string name) => name.Length > 0 && name.All(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-');
}
