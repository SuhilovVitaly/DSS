using System.Collections.Immutable;
using System.Text.Json;
using System.Text.RegularExpressions;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Content;

internal sealed partial record ScenarioContent
{
    internal ImmutableDictionary<string, string> English { get; private init; } = ImmutableDictionary<string, string>.Empty;
    internal ImmutableDictionary<string, string> Russian { get; private init; } = ImmutableDictionary<string, string>.Empty;
    internal string ContentRoot => Path.GetFullPath(Path.Combine(Root, "..", ".."));

    private ImmutableDictionary<string, string> ReadDictionary(string file)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(file));
        CheckKeys(doc.RootElement);
        var items = doc.Deserialize<ImmutableDictionary<string, string>>() ?? throw new ContentException($"Missing dictionary {file}.");
        foreach (var (key, text) in items)
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(text))
                throw new ContentException($"Empty translation '{key}' in {file}.");
        return items;
    }

    internal void ValidateText(ImmutableDictionary<string, string> ru, ImmutableDictionary<string, string> en)
    {
        var keys = Dialogues.SelectMany(d => d.Nodes).SelectMany(n => n.Choices.Select(c => c.TextKey).Append(n.TextKey)).ToHashSet();
        if (Dialogues.Any(d => d.Beacon != null))
            keys.UnionWith(["Demo.Opening.LeaveToMenu", "Demo.Opening.YourOrder", "Demo.Opening.Bridge", "Demo.Opening.ScannerRoom"]);
        if (Graph?.Handler("recommendRefuel") != null)
            keys.UnionWith(["Demo.Opening.FindPilots", "Demo.Opening.RefuelAt", "Demo.Opening.Outpost"]);
        if (Manifest.ScenarioId == "aurora") keys.UnionWith(["Aurora.Target", "Aurora.Station"]);
        if (Graph?.Handler("reportDamage") != null) keys.UnionWith(["Aurora.Goal.Deferred", "Aurora.Captive.Android", "loot.aurora_capture_limit"]);
        if (Graph?.Campaign is { } campaign)
        {
            keys.UnionWith(campaign.QuestChanged.Prepend("intro").Select(id => "Demo.CampaignStory." + id));
            keys.UnionWith(["Demo.FirstJob.SaleDue", "Demo.FirstJob.Sold", "Demo.Captain.Signal",
                "Demo.Captain.SignalSent", "Demo.Captain.WrongPort", "Demo.Radio.Pickup"]);
        }
        keys.RemoveWhere(key => ru.ContainsKey(key) && en.ContainsKey(key));
        if (keys.Count == 0) return;
        var commonRu = ReadDictionary(Resolve(ContentRoot, "Data/Locale/Russian.json", "common.ru"));
        var commonEn = ReadDictionary(Resolve(ContentRoot, "Data/Locale/English.json", "common.en"));
        foreach (string key in keys)
            if (!commonRu.ContainsKey(key) || !commonEn.ContainsKey(key))
                throw new ContentException($"Unknown dialogue or UI text '{key}' for {Manifest.ScenarioId}.");
    }

    private ScenarioContent ValidateResources()
    {
        foreach (var (key, path) in Manifest.Assets ?? ImmutableDictionary<string, string>.Empty)
        {
            string field = $"assets.{key}";
            if (string.IsNullOrWhiteSpace(key) || key.IndexOfAny([':', '/', '\\']) >= 0 ||
                string.IsNullOrWhiteSpace(path) || !path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                throw new ContentException($"Invalid {field} '{path}'.");
            if (!path.StartsWith("shared:Images/", StringComparison.Ordinal))
            {
                Resolve(Root, path, field);
                continue;
            }
            var id = path[7..];
            if (!PackedPortraitCatalog.IsSafeRelative(id)) throw new ContentException($"Unsafe {field} '{path}'.");
            if (id.StartsWith("Images/Persons/W10/", StringComparison.Ordinal) && !File.Exists(Path.Combine(ContentRoot, id)))
            {
                const string folder = PackedPortraitCatalog.Folder;
                Resolve(ContentRoot, folder + "/" + PackedPortraitCatalog.ManifestFile, field);
                if (PackedPortraitCatalog.Load(ContentRoot)?.TryGetFrame(id, out var frame) != true)
                    throw new ContentException($"Missing {field} '{path}'.");
                Resolve(ContentRoot, folder + "/" + frame.Pack, field);
            }
            else Resolve(ContentRoot, id, field);
        }

        void CheckReference(string? value, string id)
        {
            if (value != null && (!value.StartsWith("asset:", StringComparison.Ordinal) || Manifest.Assets?.ContainsKey(value[6..]) != true))
                throw new ContentException($"Unknown asset '{value}' in {id}.");
        }
        foreach (var d in Dialogues)
        {
            CheckReference(d.PortraitBackground, d.DialogueId);
            foreach (var n in d.Nodes) CheckReference(n.PortraitBackground, d.DialogueId + "/" + n.NodeId);
            if (d.Beacon == null) continue;
            if (!d.Beacon.Keys.ToHashSet().SetEquals(new[] { "bridge", "scanner", "astrid", "vera" }) || d.Beacon.Values.Any(string.IsNullOrWhiteSpace))
                throw new ContentException($"Incomplete beacon frames for {d.DialogueId}.");
            foreach (string asset in d.Beacon.Values) CheckReference(asset, d.DialogueId);
        }
        if (Manifest.Locales is not { } languages) { ValidateText(Russian, English); return this; }
        if (!languages.Keys.ToHashSet().SetEquals(new[] { "ru", "en" }) || languages["ru"] == languages["en"])
            throw new ContentException("Expected separate locales.ru and locales.en.");
        var ru = ReadDictionary(Resolve(Root, languages["ru"], "locales.ru"));
        var en = ReadDictionary(Resolve(Root, languages["en"], "locales.en"));
        static IEnumerable<string> Args(string value) => Regex.Matches(value, @"\{[^{}]+\}").Select(m => m.Value).Order(StringComparer.Ordinal);
        foreach (string key in ru.Keys.Union(en.Keys))
            if (!ru.TryGetValue(key, out var a) || !en.TryGetValue(key, out var b) || !Args(a).SequenceEqual(Args(b)))
                throw new ContentException($"Missing locales.ru/en pair or inconsistent parameters for '{key}'.");
        ValidateText(ru, en);
        return this with { Russian = ru, English = en };
    }
}
