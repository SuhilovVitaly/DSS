using DeepSpaceSaga.Client.Portraits.Packed;
using DeepSpaceSaga.Contracts;
using SkiaSharp;

namespace DeepSpaceSaga.Client;

/// <summary>One immutable owner per accepted world. Decode the complete candidate before replacing that owner.</summary>
internal sealed class ScenarioResources : IDisposable
{
    private static ScenarioResources? _current;
    private static readonly AsyncLocal<ScenarioResources?> TestOwner = new();
    internal static ScenarioResources? Current => TestOwner.Value ?? Volatile.Read(ref _current);
    internal ScenarioResourcesView View { get; }
    private readonly Dictionary<string, SKBitmap> _images = new(StringComparer.Ordinal);

    internal ScenarioResources(ScenarioResourcesView view)
    {
        View = view;
        try
        {
            foreach (var (key, path) in view.Assets)
            {
                bool shared = path.StartsWith("shared:Images/", StringComparison.Ordinal);
                var image = ContentImages.Decode(shared ? view.ContentRoot : view.PackageRoot, shared ? path[7..] : path);
                if (image == null) throw new InvalidDataException($"{view.Owner.ScenarioId}: cannot decode assets.{key} ({path}).");
                _images.Add("asset:" + key, image);
            }
        }
        catch { Dispose(); throw; }
    }

    internal string? Text(string key, string language) =>
        (language == "Russian" ? View.Russian : View.English).GetValueOrDefault(key);

    // Consumers own their copy, including screens closing after a world replacement.
    internal SKBitmap? Copy(string reference) => _images.GetValueOrDefault(reference)?.Copy();

    internal static Task<ScenarioResources?> PrepareAsync(GameSessionHandle session) =>
        Task.Run(() => session.Connection is IScenarioResourceSource { ScenarioResources: { } view } ? new ScenarioResources(view) : null);

    internal static void Accept(ScenarioResources? candidate)
    {
        var previous = Interlocked.Exchange(ref _current, candidate);
        if (!ReferenceEquals(previous, candidate)) previous?.Dispose();
    }

    internal IDisposable UseForTests()
    {
        var previous = TestOwner.Value;
        TestOwner.Value = this;
        return new Restore(previous);
    }

    private sealed class Restore(ScenarioResources? previous) : IDisposable
    {
        public void Dispose() => TestOwner.Value = previous;
    }

    public void Dispose()
    {
        foreach (var frame in _images.Values) frame.Dispose();
        _images.Clear();
    }
}
