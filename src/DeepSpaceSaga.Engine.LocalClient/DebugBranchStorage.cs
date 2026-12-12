using DeepSpaceSaga.Engine.Scenario;
namespace DeepSpaceSaga.Engine.LocalClient;

internal sealed class DebugBranchStorage(string normal, string scenario, string generation, string run)
{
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
    internal static string? Current(string root)
    {
        string path = Path.Combine(root, "current");
        return File.Exists(path) ? Key(File.ReadAllText(path)) : null;
    }
    internal string ScenarioId => scenario;
    internal string Generation => Key(generation);
    internal string Root => RootFor(normal, scenario);
    internal string DirectoryPath => Path.Combine(Root, Generation);
    internal string Rescue => Path.Combine(DirectoryPath, "Checkpoints", Key(run), SaveSlotNaming.RescueSlot + ".json");
    internal string PathFor(string slot) => Path.Combine(slot == SaveSlotNaming.ContinuationSlotId ? DirectoryPath : Root, SaveSlotNaming.ToFileName(slot));
    internal ScenarioFile Stamp(ScenarioFile file)
    {
        if (file.GameState.ScenarioContext is not { BranchKind: "debug" } c || c.ScenarioId != scenario || c.CampaignRunId != run) throw new InvalidDataException("Foreign debug save.");
        return file with { GameState = file.GameState with { ScenarioContext = c with { DebugGeneration = Generation } } };
    }
    internal void Replace(string temp, string target)
    {
        lock (PublishGate)
        {
            if (Current(Root) != Generation) throw new IOException("Stale debug generation.");
            File.Move(temp, target, true);
        }
    }
}
