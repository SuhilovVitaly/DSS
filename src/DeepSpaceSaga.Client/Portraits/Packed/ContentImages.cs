using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Portraits.Packed;

/// <summary>
/// Decodes a content image by its relative ID (for example <c>Images/Persons/W10/.../portrait/fear.png</c>).
/// Packed W10 bust frames come from their archive, every other image from its file.
/// </summary>
internal static class ContentImages
{
    private const string PackedPrefix = "Images/Persons/W10/";

    /// <summary>A new caller-owned bitmap, or null when the image is absent, unsafe or damaged.</summary>
    public static SKBitmap? Decode(string contentRoot, string relativeId)
    {
        string id = PackedPortraitCatalog.Normalize(relativeId);
        if (!PackedPortraitCatalog.IsSafeRelative(id)) return null;
        if (id.StartsWith(PackedPrefix, StringComparison.Ordinal))
        {
            try
            {
                var store = W10PortraitStore.For(contentRoot);
                if (store?.Contains(id) == true) return store.Decode(id);
            }
            catch (Exception ex) when (IsContentFailure(ex))
            {
                // A damaged frame never falls back to another frame; only the same ID as a file may still load.
                InterfaceLog.Write($"Packed portrait {id} unavailable: {ex.Message}");
            }
        }
        try
        {
            string path = Path.Combine(contentRoot, id);
            return File.Exists(path) ? SKBitmap.Decode(path) : null;
        }
        catch (Exception ex) when (IsContentFailure(ex))
        {
            InterfaceLog.Write($"Content image {id} unavailable: {ex.Message}");
            return null;
        }
    }

    /// <summary>True when the image exists as a file or as a packed frame whose archive is present.</summary>
    public static bool Exists(string contentRoot, string relativeId)
    {
        try { return PackedPortraitCatalog.ContentImageExists(contentRoot, relativeId); }
        catch (Exception ex) when (IsContentFailure(ex))
        {
            InterfaceLog.Write($"Content image {relativeId} unavailable: {ex.Message}");
            return false;
        }
    }

    private static bool IsContentFailure(Exception ex) =>
        ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException;
}
