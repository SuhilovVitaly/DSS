using System.Collections.Concurrent;
using System.IO.Compression;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Portraits.Packed;

/// <summary>
/// Reads packed W10 bust frames by their former PNG path. Only the requested entry and, when it is not cached,
/// its full base are read; decoded bases stay in a bounded cache and are never handed out. Every frame is
/// checked against its pixel hash, so a damaged entry yields no image instead of a wrong face.
/// </summary>
internal sealed class W10PortraitStore
{
    public const int DefaultBaseCacheCapacity = 24;
    private const long MaxEntryLength = 64L * 1024 * 1024;

    private static readonly ConcurrentDictionary<string, W10PortraitStore> Stores = new(StringComparer.OrdinalIgnoreCase);

    private readonly object _sync = new();
    private readonly LinkedList<(string Id, byte[] Pixels)> _order = new();
    private readonly Dictionary<string, LinkedListNode<(string Id, byte[] Pixels)>> _bases = new(StringComparer.Ordinal);

    internal W10PortraitStore(PackedPortraitCatalog catalog, int baseCacheCapacity = DefaultBaseCacheCapacity)
    {
        Catalog = catalog;
        BaseCacheCapacity = Math.Max(1, baseCacheCapacity);
    }

    public PackedPortraitCatalog Catalog { get; }
    public int BaseCacheCapacity { get; }
    /// <summary>Archive entries read so far; lets checks prove addressed access.</summary>
    public int EntryReads { get; private set; }
    public int CachedBases { get { lock (_sync) return _bases.Count; } }

    /// <summary>The store of a content root, or null when the root ships no packed portraits.</summary>
    /// <exception cref="InvalidDataException">The manifest is damaged.</exception>
    public static W10PortraitStore? For(string contentRoot, PortraitEdition edition = PortraitEdition.W10)
    {
        var catalog = PackedPortraitCatalog.Load(contentRoot, edition);
        if (catalog is null) return null;
        return Stores.AddOrUpdate(PackedPortraitCatalog.ManifestPath(catalog.ContentRoot, edition), _ => new W10PortraitStore(catalog),
            (_, existing) => ReferenceEquals(existing.Catalog, catalog) ? existing : new W10PortraitStore(catalog));
    }

    public bool Contains(string relativeId) => Catalog.TryGetFrame(relativeId, out _);

    /// <summary>A new caller-owned bitmap of a packed frame.</summary>
    /// <exception cref="InvalidDataException">The ID is not packed or its data is missing or damaged.</exception>
    public SKBitmap Decode(string relativeId)
    {
        if (!Catalog.TryGetFrame(relativeId, out var frame)) throw new InvalidDataException($"Unknown packed portrait '{relativeId}'.");
        byte[] pixels = Pixels(frame);
        return W10PortraitCodec.ToBitmap(pixels, frame.Width, frame.Height);
    }

    /// <summary>The verified premultiplied buffer of a frame; the caller owns the returned array.</summary>
    public byte[] Pixels(PackedPortraitFrame frame)
    {
        lock (_sync)
        {
            if (frame.Kind == PackedPortraitCatalog.FullKind) return (byte[])FullPixels(frame).Clone();
            if (!Catalog.TryGetFrame(frame.Base!, out var baseFrame)) throw new InvalidDataException($"Missing base of '{frame.Id}'.");
            byte[] basePixels = FullPixels(baseFrame);
            byte[] pixels = W10PortraitCodec.Decode(ReadEntry(frame), frame.Width, frame.Height, basePixels);
            Verify(frame, pixels);
            return pixels;
        }
    }

    private byte[] FullPixels(PackedPortraitFrame frame)
    {
        if (_bases.TryGetValue(frame.Id, out var node))
        {
            _order.Remove(node);
            _order.AddFirst(node);
            return node.Value.Pixels;
        }
        byte[] pixels = W10PortraitCodec.Decode(ReadEntry(frame), frame.Width, frame.Height, null);
        Verify(frame, pixels);
        _bases[frame.Id] = _order.AddFirst((frame.Id, pixels));
        while (_bases.Count > BaseCacheCapacity)
        {
            var last = _order.Last!;
            _order.RemoveLast();
            _bases.Remove(last.Value.Id);
        }
        return pixels;
    }

    private byte[] ReadEntry(PackedPortraitFrame frame)
    {
        string path = Catalog.PackPath(frame.Pack);
        using var archive = ZipFile.OpenRead(path);
        var entry = archive.GetEntry(frame.Id) ?? throw new InvalidDataException($"Pack '{frame.Pack}' has no entry '{frame.Id}'.");
        if (entry.Length > MaxEntryLength) throw new InvalidDataException($"Packed portrait '{frame.Id}' is too large.");
        var payload = new byte[entry.Length];
        using (var stream = entry.Open())
            stream.ReadExactly(payload);
        EntryReads++;
        byte expected = frame.Kind == PackedPortraitCatalog.FullKind ? W10PortraitCodec.FullTag : W10PortraitCodec.DiffTag;
        if (payload.Length == 0 || payload[0] != expected) throw new InvalidDataException($"Packed portrait '{frame.Id}' has an unexpected kind.");
        return payload;
    }

    private static void Verify(PackedPortraitFrame frame, byte[] pixels)
    {
        if (!string.Equals(W10PortraitCodec.PixelHash(pixels), frame.Pixels, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Packed portrait '{frame.Id}' does not match its pixel hash.");
    }
}
