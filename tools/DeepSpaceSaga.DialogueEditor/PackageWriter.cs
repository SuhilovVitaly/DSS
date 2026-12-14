using System.Text.Json;
using DeepSpaceSaga.Engine.Content;

namespace DialogueEditor;

public static class PackageWriter
{
    private const string Journal = ".dialogue-rollback";
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static string Target(string root, string name)
    {
        if (Path.IsPathRooted(name) || name.Contains(':') || !name.EndsWith(".json", StringComparison.Ordinal) ||
            name.Replace('\\', '/').Split('/').Any(s => s.Length == 0 || s.EndsWith('.') || s.EndsWith(' ')))
            throw new InvalidDataException("Недопустимый путь " + name);
        var path = Path.Combine(root, name);
        if (File.Exists(path)) return ScenarioContent.Resolve(root, name, "write");
        if ((File.GetAttributes(root) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException(root);
        string dir = root;
        foreach (var segment in name.Replace('\\', '/').Split('/').SkipLast(1))
        {
            dir = Path.Combine(dir, segment);
            if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException(dir);
        }
        return path;
    }

    private static void Replace(string path, byte[] bytes)
    {
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".writing";
        try
        {
            using (var stream = new FileStream(temp, FileMode.CreateNew, FileAccess.Write))
            {
                stream.Write(bytes);
                stream.Flush(true);
            }
            File.Move(temp, path, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    internal static void Recover(string root)
    {
        string journal = Path.Combine(root, Journal);
        if (!File.Exists(journal)) return;
        var backup = JsonSerializer.Deserialize<Dictionary<string, byte[]?>>(File.ReadAllBytes(ScenarioContent.Resolve(root, Journal, "recovery")))
            ?? throw new InvalidDataException("Нет журнала восстановления.");
        var manifest = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(ScenarioContent.Resolve(root, "ScenarioContent.json", "recovery")))!;
        var allowed = manifest["dialogues"]!.AsArray().Select(n => n!.ToString())
            .Concat(manifest["locales"]!.AsObject().Select(n => n.Value!.ToString())).Append("ScenarioContent.json").ToHashSet();
        foreach (var (name, data) in backup)
        {
            if (data == null ? !System.Text.RegularExpressions.Regex.IsMatch(name, @"^Dialogues/scene-[a-f0-9]{32}\.json$") : !allowed.Contains(name))
                throw new InvalidDataException("Недопустимый файл восстановления " + name);
            var path = Target(root, name);
            if (data == null) File.Delete(path);
            else Replace(path, data);
        }
        File.Delete(journal);
    }

    public static void Save(ScenarioWorkspace workspace, Action<int>? beforeWrite = null)
    {
        string root = workspace.Root;
        var files = workspace.Files.ToDictionary(x => x.Key, x => JsonSerializer.SerializeToUtf8Bytes(x.Value, Options));
        foreach (string name in files.Keys) Target(root, name);
        DialogueValidator.Check(workspace, files);
        foreach (var (name, original) in workspace.Originals)
            if (!File.ReadAllBytes(Target(root, name)).SequenceEqual(original))
                throw new IOException("Файл изменён извне. Сохранение отменено. " + name);

        var backup = files.Keys.ToDictionary(name => name, name => workspace.Originals.GetValueOrDefault(name));
        if (backup.Any(p => p.Value == null && File.Exists(Target(root, p.Key)))) throw new IOException("Конфликт нового файла.");
        string journal = Path.Combine(root, Journal);
        if (File.Exists(journal)) throw new IOException("Незавершённое сохранение.");
        Replace(journal, JsonSerializer.SerializeToUtf8Bytes(backup));
        try
        {
            int i = 0;
            foreach (var (name, data) in files.OrderBy(p => p.Key == "ScenarioContent.json"))
            {
                beforeWrite?.Invoke(++i);
                Replace(Target(root, name), data);
            }
            File.Delete(journal);
            foreach (var (name, data) in files) workspace.Originals[name] = data;
        }
        catch
        {
            Recover(root);
            throw;
        }
    }
}
