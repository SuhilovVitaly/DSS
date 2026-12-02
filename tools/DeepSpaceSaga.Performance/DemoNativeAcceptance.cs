using System.Text.Json;

internal static class DemoNativeAcceptance
{
    internal static readonly string[] Scenes = ["map", "route", "ship", "journal", "encounter", "battle-clouds"];
    internal static bool Smaller(int index, IReadOnlyList<(int Width, int Height)> monitors) =>
        index >= 0 && index < monitors.Count && monitors[index].Width > 0 && monitors[index].Height > 0 &&
        (long)monitors[index].Width * monitors[index].Height < monitors.Max(m => (long)m.Width * m.Height);

    internal static async Task Summarize(string frames, string commit, string output)
    {
        if (!Path.IsPathFullyQualified(frames) || !Path.IsPathFullyQualified(output) || commit.Length != 40 || !commit.All(Uri.IsHexDigit))
            throw new ArgumentException("Absolute paths and full source SHA required.");
        var rows = new List<object>();
        foreach (string scene in Scenes)
        {
            string path = Path.Combine(frames, scene + ".json");
            if (!File.Exists(path)) { rows.Add(new { scene, status = "NOT RUN" }); continue; }
            using var doc = JsonDocument.Parse(await File.ReadAllTextAsync(path));
            var root = doc.RootElement;
            if (root.GetProperty("commit").GetString()?.EndsWith(commit, StringComparison.OrdinalIgnoreCase) != true ||
                root.GetProperty("startedFrom").GetString() != scene || root.GetProperty("measuredFrames").GetInt32() != 600 ||
                !root.GetProperty("backend").GetString()!.Contains("native window") || root.GetProperty("context").GetProperty("Gpu").ValueKind != JsonValueKind.String)
                throw new InvalidDataException("Invalid native evidence for " + scene);
            rows.Add(new { scene, status = root.GetProperty("targetVerdict").GetString(), hardware = root.GetProperty("context").Clone(),
                frame = root.GetProperty("frameIntervals").Clone(), machine = root.GetProperty("machine").Clone(), evidence = path });
        }
        Directory.CreateDirectory(output);
        await File.WriteAllTextAsync(Path.Combine(output, "native-performance.json"), JsonSerializer.Serialize(new { commit, targetFps = 80, rows },
            new JsonSerializerOptions { WriteIndented = true }));
    }
}
