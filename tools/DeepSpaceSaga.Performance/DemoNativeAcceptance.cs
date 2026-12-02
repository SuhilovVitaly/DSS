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
            var context = root.GetProperty("context");
            var intervals = root.GetProperty("intervalsMs").EnumerateArray().Select(v => v.GetDouble()).ToArray();
            if (intervals.Length != 600 || intervals.Any(v => !double.IsFinite(v) || v <= 0) || string.IsNullOrWhiteSpace(context.GetProperty("Gpu").GetString()))
                throw new InvalidDataException("Missing GPU or valid 600 frame intervals for " + scene);
            var frame = DeepSpaceSaga.Client.UI.MapFrameEvidence.Statistics(intervals);
            var hz = context.GetProperty("MonitorRefreshHz");
            string verdict = DeepSpaceSaga.Client.UI.MapFrameEvidence.Verdict(frame.P99Ms, context.GetProperty("VSync").GetBoolean(), hz.ValueKind == JsonValueKind.Number ? hz.GetDouble() : null);
            if (verdict != root.GetProperty("targetVerdict").GetString()) throw new InvalidDataException("Native verdict disagrees with frame timings for " + scene);
            rows.Add(new { scene, status = verdict, hardware = context.Clone(),
                frame, machine = root.GetProperty("machine").Clone(), evidence = path });
        }
        Directory.CreateDirectory(output);
        await File.WriteAllTextAsync(Path.Combine(output, "native-performance.json"), JsonSerializer.Serialize(new { commit, targetFps = 80, rows },
            new JsonSerializerOptions { WriteIndented = true }));
    }
}
