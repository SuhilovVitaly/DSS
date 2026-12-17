using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Engine.LocalClient;

internal sealed class DebugBranchStorage(string normal, string scenario, string generation, string run)
{
    internal static string BranchKey(ScenarioContext owner, string revision) =>
        owner is { ScenarioId: "aurora", StoryVersion: 2 }
            ? $"aurora-v2-{Key(owner.CampaignRunId)}-{revision}" : owner.ScenarioId;

    internal static readonly object PublishGate = new();
    internal static string Base(string normal)
    {
        var dir = new DirectoryInfo(normal);
        return Path.Combine(dir.Name.Equals("Saves", StringComparison.OrdinalIgnoreCase) ? dir.Parent!.FullName : dir.FullName, "DebugSaves");
    }
    internal static string RootFor(string normal, string id)
    {
        if (string.IsNullOrWhiteSpace(id) || id.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '-' or '_'))) throw new InvalidDataException("Invalid scenario key.");
        var path = Path.Combine(Base(normal), id);
        for (var d = new DirectoryInfo(path); d != null && d.FullName != Directory.GetParent(Base(normal))!.FullName; d = d.Parent)
            if (d.Exists && d.Attributes.HasFlag(FileAttributes.ReparsePoint)) throw new InvalidDataException();
        return path;
    }
    internal static string Key(string? value) => Guid.TryParseExact(value, "N", out var key) && key != Guid.Empty ? key.ToString("N") : throw new InvalidDataException("Invalid branch key.");
    // A malformed pointer cannot be used as a path. Keep its exact text for
    // compare-and-swap when an independent manual save recovers the branch.
    internal static string PointerVersion(string root)
    {
        string path = Path.Combine(root, "current");
        return File.Exists(path) ? "+" + File.ReadAllText(path) : "-";
    }
    internal static string? PublishedKey(string version) => version.Length == 33 && Guid.TryParseExact(version[1..], "N", out var key) && key != Guid.Empty ? key.ToString("N") : null;
    internal static string? Current(string root) => PublishedKey(PointerVersion(root));
    internal string ScenarioId => scenario;
    internal string Generation => Key(generation);
    internal string Root => RootFor(normal, scenario);
    internal string DirectoryPath => Path.Combine(Root, Generation);
    private string? _forkFrom;
    private string? _inheritedRescue;
    internal DebugBranchStorage Fork(bool rescued) => new(normal, scenario, Guid.NewGuid().ToString("N"), run)
    {
        _forkFrom = PointerVersion(Root),
        _inheritedRescue = rescued ? Rescue : null
    };
    internal bool Writable => PointerVersion(Root) == (_forkFrom ?? "+" + Generation);
    internal string Rescue => _inheritedRescue ?? OwnRescue;
    private string OwnRescue => Path.Combine(DirectoryPath, "Checkpoints", Key(run), SaveSlotNaming.RescueSlot + ".json");
    internal string PathFor(string slot) => Path.Combine(slot == SaveSlotNaming.ContinuationSlotId ? DirectoryPath : Root, SaveSlotNaming.ToFileName(slot));
    internal ScenarioFile Stamp(ScenarioFile file)
    {
        if (file.GameState.ScenarioContext is not { BranchKind: "debug" } c || BranchKey(c, c.PointRevision ?? "") != scenario || c.CampaignRunId != run) throw new InvalidDataException("Foreign debug save.");
        return file with { GameState = file.GameState with { ScenarioContext = c with { DebugGeneration = Generation } } };
    }
    internal void PrepareWrite()
    {
        lock (PublishGate)
        {
            if (!Writable) throw new IOException("Stale debug generation.");
            if (_forkFrom == null) return;
            Directory.CreateDirectory(DirectoryPath);
            if (_inheritedRescue != null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(OwnRescue)!);
                var file = ScenarioLoader.LoadFromFile(_inheritedRescue, allowNonZeroGameTime: true, isSave: true);
                File.WriteAllText(OwnRescue, ScenarioLoader.Serialize(Stamp(file)));
                _inheritedRescue = null;
            }
        }
    }
    internal void Replace(string temp, string target)
    {
        lock (PublishGate)
        {
            if (!Writable) throw new IOException("Stale debug generation.");
            File.Move(temp, target, true);
            if (_forkFrom != null && target == PathFor(SaveSlotNaming.ContinuationSlotId))
            {
                Publish(_forkFrom, default);
                _forkFrom = null;
            }
        }
    }

    internal void WriteRescue(ScenarioFile file, string settings, SimulationEngine target, CancellationToken token)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Rescue)!);
        token.ThrowIfCancellationRequested();
        File.WriteAllText(Rescue, ScenarioLoader.Serialize(Stamp(file)));
        using var check = SimulationEngine.CreateFromSaveFile(settings, Rescue);
        if (check.RescueIdentity != target.RescueIdentity || !check.MatchesRescueOrigin(target.PointOwner!.ScenarioId, run, "debug", target.PointOwner!.StoryVersion)) throw new InvalidDataException("Invalid checkpoint.");
    }
    internal sealed record Receipt(ScenarioPointRequest Request, int Number);
    internal static ScenarioPointResult? Retry(string root, string? current, ScenarioPointRequest request)
    {
        if (current == null) return null;
        var file = Path.Combine(root, current, "receipt");
        if (!File.Exists(file)) return null;
        var saved = System.Text.Json.JsonSerializer.Deserialize<Receipt>(File.ReadAllText(file)) ?? throw new InvalidDataException();
        if (saved.Request.CommandId != request.CommandId) return null;
        return saved.Request == request ? ScenarioPointResult.Committed(saved.Number) : ScenarioPointResult.Reject(PointFailure.Stale);
    }
    internal void Publish(string? expected, CancellationToken token)
    {
        lock (PublishGate)
        {
            if (PointerVersion(Root) != expected) throw new PointException(PointFailure.Stale);
            string temp = Path.Combine(DirectoryPath, "pointer");
            File.WriteAllText(temp, Generation);
            token.ThrowIfCancellationRequested();
            File.Move(temp, Path.Combine(Root, "current"), true);
        }
    }
    internal void Discard()
    {
        lock (PublishGate)
        {
            if (Directory.Exists(DirectoryPath) && Current(Root) != Generation) Directory.Delete(DirectoryPath, true);
        }
    }
}
