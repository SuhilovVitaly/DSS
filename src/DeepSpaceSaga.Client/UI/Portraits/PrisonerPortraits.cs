using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client.UI.Portraits;

/// <summary>Owns one selected prisoner's image; never invents a head or reuses another person's face.</summary>
internal sealed class PrisonerPortraits(string root) : IDisposable
{
    private string? _key;
    private SKBitmap? _image;
    internal SKBitmap? Get(LootPilotSnapshot pilot)
    {
        string? asset = pilot.PortraitAssetId;
        if (_key == asset) return _image;
        Dispose();
        _key = asset;
        if (string.IsNullOrWhiteSpace(asset)) return null;

        try
        {
            SafePath(root, asset);
            _image = ContentImages.Decode(root, asset);
            _image?.SetImmutable();
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
        {
            InterfaceLog.Write("Prisoner portrait unavailable: " + ex.Message);
        }
        return _image;
    }

    private static string SafePath(string rootPath, string relative)
    {
        if (Path.IsPathRooted(relative) || relative.Contains(':') || relative.Split('/', '\\').Any(p => p is "" or "." or "..") ||
            !relative.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Invalid prisoner asset path.");
        string path = Path.GetFullPath(Path.Combine(rootPath, relative));
        if (Path.GetRelativePath(Path.GetFullPath(rootPath), path).StartsWith("..", StringComparison.Ordinal)) throw new InvalidDataException("Prisoner asset escaped content.");
        return path;
    }
    public void Dispose() { _image?.Dispose(); _image = null; _key = null; }
}
