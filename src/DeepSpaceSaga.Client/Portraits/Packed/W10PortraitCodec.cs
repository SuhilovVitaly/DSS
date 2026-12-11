using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Portraits.Packed;

/// <summary>
/// Lossless payloads of packed W10 frames over tight BGRA8888 premultiplied buffers.
/// <para><c>F</c> + WebP: a self-contained frame.</para>
/// <para><c>D</c> + x, y, width, height (UInt16 LE) + WebP: changes against the full base frame. In the change
/// image a pixel with zero alpha keeps the base pixel, <see cref="EraseMarker"/> clears it and any other value
/// replaces it. The marker cannot occur in valid premultiplied data, where colour never exceeds alpha.</para>
/// The premultiplied bytes are carried through WebP as if unpremultiplied, so nothing is multiplied twice.
/// </summary>
internal static class W10PortraitCodec
{
    public const byte FullTag = (byte)'F';
    public const byte DiffTag = (byte)'D';
    public const uint EraseMarker = 0x01FF00FF;
    public const int DiffHeaderLength = 9;
    // Lossless WebP: quality selects encoder effort, 100 gives the smallest files.
    public const int LosslessEffort = 100;

    public static byte[] EncodeFull(byte[] pixels, int width, int height)
    {
        byte[] webp = EncodeWebp(pixels, width, height);
        var payload = new byte[1 + webp.Length];
        payload[0] = FullTag;
        webp.CopyTo(payload, 1);
        return payload;
    }

    public static byte[] EncodeDiff(byte[] frame, byte[] basePixels, int width, int height)
    {
        CheckBuffer(frame, width, height);
        CheckBuffer(basePixels, width, height);
        var target = MemoryMarshal.Cast<byte, uint>(frame);
        var source = MemoryMarshal.Cast<byte, uint>(basePixels);
        int minX = width, minY = height, maxX = -1, maxY = -1;
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int i = y * width + x;
            if (target[i] == source[i]) continue;
            minX = Math.Min(minX, x); maxX = Math.Max(maxX, x);
            minY = Math.Min(minY, y); maxY = Math.Max(maxY, y);
        }
        if (maxX < 0) return Header(0, 0, 0, 0, []);
        int w = maxX - minX + 1, h = maxY - minY + 1;
        var changes = new uint[w * h];
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            int i = (minY + y) * width + minX + x;
            uint value = target[i];
            changes[y * w + x] = value == source[i] ? 0 : value == 0 ? EraseMarker : value;
        }
        return Header(minX, minY, w, h, EncodeWebp(MemoryMarshal.AsBytes(changes.AsSpan()).ToArray(), w, h));
    }

    /// <summary>Restores the premultiplied buffer of a frame; a diff needs the decoded pixels of its base.</summary>
    /// <exception cref="InvalidDataException">The payload is damaged, does not fit the canvas or lacks its base.</exception>
    public static byte[] Decode(ReadOnlySpan<byte> payload, int width, int height, byte[]? basePixels)
    {
        if (payload.Length == 0) throw new InvalidDataException("Empty portrait payload.");
        if (payload[0] == FullTag)
        {
            byte[] pixels = DecodeWebp(payload[1..], width, height);
            // Lossless WebP may rewrite the colour of fully transparent pixels; premultiplied colour is zero there.
            var values = MemoryMarshal.Cast<byte, uint>(pixels.AsSpan());
            for (int i = 0; i < values.Length; i++)
                if ((values[i] >> 24) == 0) values[i] = 0;
            return pixels;
        }
        if (payload[0] != DiffTag) throw new InvalidDataException($"Unknown portrait payload tag 0x{payload[0]:X2}.");
        if (payload.Length < DiffHeaderLength) throw new InvalidDataException("Truncated portrait diff header.");
        if (basePixels is null) throw new InvalidDataException("Portrait diff has no base frame.");
        CheckBuffer(basePixels, width, height);
        int x0 = BinaryPrimitives.ReadUInt16LittleEndian(payload[1..]);
        int y0 = BinaryPrimitives.ReadUInt16LittleEndian(payload[3..]);
        int w = BinaryPrimitives.ReadUInt16LittleEndian(payload[5..]);
        int h = BinaryPrimitives.ReadUInt16LittleEndian(payload[7..]);
        byte[] result = (byte[])basePixels.Clone();
        if (w == 0 || h == 0)
        {
            if (w != 0 || h != 0 || x0 != 0 || y0 != 0 || payload.Length != DiffHeaderLength)
                throw new InvalidDataException("Invalid empty portrait diff.");
            return result;
        }
        if (x0 + w > width || y0 + h > height) throw new InvalidDataException("Portrait diff leaves the canvas.");
        var changes = MemoryMarshal.Cast<byte, uint>(DecodeWebp(payload[DiffHeaderLength..], w, h).AsSpan());
        var output = MemoryMarshal.Cast<byte, uint>(result.AsSpan());
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            uint value = changes[y * w + x];
            if ((value >> 24) == 0) continue;
            output[(y0 + y) * width + x0 + x] = value == EraseMarker ? 0 : value;
        }
        return result;
    }

    public static string PixelHash(byte[] pixels) => Convert.ToHexString(SHA256.HashData(pixels)).ToLowerInvariant();

    /// <summary>The tight BGRA8888 premultiplied buffer of a decoded image, the reference the packs reproduce.</summary>
    public static byte[] PixelsOf(SKBitmap bitmap)
    {
        SKBitmap source = bitmap;
        SKBitmap? converted = null;
        try
        {
            if (bitmap.ColorType != SKColorType.Bgra8888 || bitmap.AlphaType != SKAlphaType.Premul)
            {
                converted = new SKBitmap(new SKImageInfo(bitmap.Width, bitmap.Height, SKColorType.Bgra8888, SKAlphaType.Premul));
                if (!bitmap.CopyTo(converted, SKColorType.Bgra8888)) throw new InvalidDataException("Image cannot be converted to BGRA8888.");
                source = converted;
            }
            int row = source.Width * 4;
            var pixels = new byte[row * source.Height];
            IntPtr start = source.GetPixels();
            for (int y = 0; y < source.Height; y++)
                Marshal.Copy(start + y * source.RowBytes, pixels, y * row, row);
            return pixels;
        }
        finally
        {
            converted?.Dispose();
        }
    }

    /// <summary>A new, caller-owned bitmap holding a copy of the buffer.</summary>
    public static SKBitmap ToBitmap(byte[] pixels, int width, int height)
    {
        CheckBuffer(pixels, width, height);
        var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul));
        IntPtr start = bitmap.GetPixels();
        int row = width * 4;
        for (int y = 0; y < height; y++)
            Marshal.Copy(pixels, y * row, start + y * bitmap.RowBytes, row);
        bitmap.NotifyPixelsChanged();
        return bitmap;
    }

    private static byte[] Header(int x, int y, int w, int h, byte[] webp)
    {
        var payload = new byte[DiffHeaderLength + webp.Length];
        payload[0] = DiffTag;
        BinaryPrimitives.WriteUInt16LittleEndian(payload.AsSpan(1), checked((ushort)x));
        BinaryPrimitives.WriteUInt16LittleEndian(payload.AsSpan(3), checked((ushort)y));
        BinaryPrimitives.WriteUInt16LittleEndian(payload.AsSpan(5), checked((ushort)w));
        BinaryPrimitives.WriteUInt16LittleEndian(payload.AsSpan(7), checked((ushort)h));
        webp.CopyTo(payload, DiffHeaderLength);
        return payload;
    }

    private static byte[] EncodeWebp(byte[] pixels, int width, int height)
    {
        CheckBuffer(pixels, width, height);
        var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            using var pixmap = new SKPixmap(info, handle.AddrOfPinnedObject(), width * 4);
            using var data = pixmap.Encode(new SKWebpEncoderOptions(SKWebpEncoderCompression.Lossless, LosslessEffort))
                ?? throw new InvalidDataException("WebP encoding failed.");
            return data.ToArray();
        }
        finally
        {
            handle.Free();
        }
    }

    private static byte[] DecodeWebp(ReadOnlySpan<byte> webp, int width, int height)
    {
        using var data = SKData.CreateCopy(webp);
        using var codec = SKCodec.Create(data) ?? throw new InvalidDataException("Unreadable WebP portrait payload.");
        if (codec.Info.Width != width || codec.Info.Height != height)
            throw new InvalidDataException($"Portrait payload is {codec.Info.Width}×{codec.Info.Height}, expected {width}×{height}.");
        var pixels = new byte[width * height * 4];
        var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Unpremul);
        var handle = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            var result = codec.GetPixels(info, handle.AddrOfPinnedObject());
            if (result != SKCodecResult.Success) throw new InvalidDataException($"WebP portrait decoding failed: {result}.");
        }
        finally
        {
            handle.Free();
        }
        return pixels;
    }

    private static void CheckBuffer(byte[] pixels, int width, int height)
    {
        if (width <= 0 || height <= 0 || width > ushort.MaxValue || height > ushort.MaxValue || pixels.Length != width * height * 4)
            throw new InvalidDataException("Portrait buffer does not match its size.");
    }
}
