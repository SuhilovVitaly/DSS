using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.LocalClient;

/// <summary>One working installation, shared by main-menu preloading and picker activations.</summary>
public sealed class WorkingScenarioCatalog(string directory)
{
    private readonly object _gate = new();
    private Stamp[]? _packages;
    private List<Stamp> _starters = [];
    private ScenarioInfo[] _rows = [];

    private readonly record struct Stamp(string Path, long Length, DateTime Modified, FileAttributes Attributes)
    {
        internal static Stamp Read(string path)
        {
            var file = new FileInfo(path);
            return file.Exists
                ? new(path, file.Length, file.LastWriteTimeUtc, file.Attributes)
                : new(path, -1, default, default);
        }
    }

    public ScenarioInfo[] List()
    {
        lock (_gate)
        {
            var packages = Packages().ToArray();
            if (_packages == null || !packages.SequenceEqual(_packages) || _starters.Any(s => Stamp.Read(s.Path) != s))
            {
                // Record inputs before reading them. A concurrent edit invalidates the next lookup.
                var starters = new List<Stamp>();
                _rows = ScenarioRepository.ListWorkingScenarios(directory, demoProfile: false,
                    path => starters.Add(Stamp.Read(path)));
                _packages = packages;
                _starters = starters;
            }
            return [.. _rows];
        }
    }

    private IEnumerable<Stamp> Packages()
    {
        yield return Stamp.Read(Path.Combine(directory, "..", "Settings.json"));
        // ResolveUniquePath inspects immediate siblings, including duplicates and hidden versions.
        if (!Directory.Exists(directory)) yield break;
        foreach (string folder in Directory.EnumerateDirectories(directory).Order(StringComparer.Ordinal))
        {
            if (Path.GetFileName(folder) == "_Shared") continue;
            // Package resolution rejects linked directories without reading their contents.
            if ((File.GetAttributes(folder) & FileAttributes.ReparsePoint) != 0) continue;
            yield return Stamp.Read(Path.Combine(folder, "scenario.json"));
            yield return Stamp.Read(Path.Combine(folder, "ScenarioContent.json"));
        }
    }
}
