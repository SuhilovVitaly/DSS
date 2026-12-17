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

    internal bool HasFrames => Manifest is { ScenarioId: "aurora", StoryVersion: 2 };

    internal SceneSpeaker Speaker(string scene, DialogueNode node)
    {
        if (node is { Comic: "log", SpeakerRole: "ShipLog", SpeakerId: null })
            return new("ship-log", "ShipLog", "ShipLog", node.PortraitBackground!, "cast");
        var matches = Manifest.Speakers.IsDefault ? [] : Manifest.Speakers.Where(s => s != null &&
            (node.SpeakerId != null ? s.Id == node.SpeakerId : s.Role == node.SpeakerRole)).ToArray();
        if (matches.Length != 1 || matches[0].Source is not ("cast" or "crew" or "station" or "prisoner" or "player" or "neutral") ||
            string.IsNullOrWhiteSpace(matches[0].Id) || string.IsNullOrWhiteSpace(matches[0].Role) ||
            string.IsNullOrWhiteSpace(matches[0].Name) || string.IsNullOrWhiteSpace(matches[0].Portrait) ||
            matches[0].Source == "neutral" && (scene != "shuttle" || node.NodeId is not ("wake" or "identity")))
            throw new ContentException($"{scene}/{node.NodeId}: missing or ambiguous speaker {node.SpeakerId ?? node.SpeakerRole}.");
        return matches[0];
    }

    internal ImmutableDictionary<(string, string), ComicShot> Comics { get; private init; }
        = ImmutableDictionary<(string, string), ComicShot>.Empty;

    internal ComicShot ReadShot(DialogueDefinition scene, DialogueNode node)
    {
        string path = $"{scene.DialogueId}/{node.NodeId}";
        if (node.Comic is not (null or "solo" or "duo" or "illustration" or "log") ||
            (node.Comic == "log") != (node.SpeakerRole == "ShipLog") ||
            node.ListenerTextKey != null && (node.Comic != "duo" || string.IsNullOrWhiteSpace(node.ListenerTextKey)) ||
            (node.Comic == "duo") != (node.ListenerId != null))
            throw new ContentException($"{path}: invalid comic layout or listener.");
        if (node.ListenerId == null) return new(node.Comic ?? "solo");
        if (!HasFrames || string.IsNullOrWhiteSpace(node.ListenerId))
            throw new ContentException($"{path}: missing listener binding.");

        var speaker = Speaker(scene.DialogueId, node);
        var listener = Speaker(scene.DialogueId, node with { SpeakerId = node.ListenerId, SpeakerRole = null! });
        if (listener.Id == speaker.Id || speaker.Source == "neutral" ||
            listener.Source is "neutral" or "station" ||
            listener.Source == "prisoner" && scene.DialogueId != "interrogation" ||
            listener.Source == "crew" && scene.DialogueId is "shuttle" or "security" ||
            !listener.Portrait.StartsWith("asset:", StringComparison.Ordinal) ||
            Manifest.Assets?.ContainsKey(listener.Portrait[6..]) != true)
            throw new ContentException($"{path}: unavailable listener {node.ListenerId}.");
        return new("duo", new(listener.Id, listener.Name, listener.Role, listener.Portrait, listener.Source), node.ListenerTextKey);
    }

    internal void ValidateBindings(ImmutableDictionary<string, string> ru, ImmutableDictionary<string, string> en)
    {
        if (!HasFrames) return;
        if (Dialogues.Any(d => d.DialogueId == "shuttle") &&
            (Manifest.Lieutenant is not { MinAge: 18, MaxAge: 60 } options || options.Portraits.IsDefaultOrEmpty ||
             options.Portraits.Distinct().Count() != options.Portraits.Length ||
             options.Portraits.Any(p => string.IsNullOrWhiteSpace(p) || Manifest.Assets?.Values.Contains("shared:" + p) != true)))
            throw new ContentException("shuttle/identity: invalid profile options.");
        foreach (var scene in Dialogues)
        {
            if (scene.DialogueId == "shuttle" &&
                (scene.EntryNodeId != "wake" ||
                 scene.Nodes.SingleOrDefault(n => n.NodeId == "wake")?.Choices is not [{ ChoiceId: "wake", NextNodeId: "identity" }] ||
                 scene.Nodes.SingleOrDefault(n => n.NodeId == "identity")?.Choices is not [{ ChoiceId: "confirm", NextNodeId: not null }] ||
                 scene.Nodes.Where(n => n.NodeId != "wake").SelectMany(n => n.Choices).Any(c => c.NextNodeId is "wake" or "identity")))
                throw new ContentException("shuttle/identity: the profile must be confirmed exactly once.");
            foreach (var node in scene.Nodes)
            {
                var speaker = Speaker(scene.DialogueId, node);
                string path = $"{scene.DialogueId}/{node.NodeId}";
                if (speaker.Source == "prisoner" && (scene.DialogueId != "interrogation" || node.SpeakerRole != "Prisoner") ||
                    speaker.Source == "station" && scene.DialogueId != Manifest.DockRequested && scene.DialogueId != "arrival" ||
                    speaker.Source == "crew" && scene.DialogueId is "shuttle" or "security" ||
                    scene.DialogueId == "shuttle" && node.NodeId is "wake" or "identity" && speaker.Source != "neutral")
                    throw new ContentException($"{path}: unavailable participant {speaker.Role}.");
                string[] exits = scene.DialogueId switch
                {
                    "passage" => ["enter"],
                    "ambush" => ["launch"],
                    "interrogation" => ["cell"],
                    "shuttle" => ["fly"],
                    "security" => ["orders", "shop"],
                    _ => []
                };
                if (exits.Length > 0 && node.Choices.Any(c => c.EndsScene != exits.Contains(c.ChoiceId)))
                    throw new ContentException($"{path}: unexpected chapter exit.");
                if (node.ListenerTextKey is { } reply && (!ru.ContainsKey(reply) || !en.ContainsKey(reply)))
                    throw new ContentException($"{path}: missing RU/EN {reply}.");
                foreach (var key in node.Choices.Select(c => c.TextKey).Append(node.TextKey))
                    if (!ru.ContainsKey(key) || !en.ContainsKey(key)) throw new ContentException($"{path}: missing RU/EN {key}.");
                foreach (var asset in new[] { node.PortraitBackground!, speaker.Portrait })
                    if (!asset.StartsWith("asset:", StringComparison.Ordinal) || Manifest.Assets?.ContainsKey(asset[6..]) != true)
                        throw new ContentException($"{path}: unknown asset {asset}.");
            }
        }
    }

    private void CheckImage(string path, string field)
    {
        if (!HasFrames) return;
        using var stream = File.OpenRead(path);
        Span<byte> header = stackalloc byte[24];
        if (stream.Length < 45 || stream.Read(header) != header.Length ||
            !header[..8].SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) ||
            !header[12..16].SequenceEqual("IHDR"u8) ||
            System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(header[16..]) <= 0 ||
            System.Buffers.Binary.BinaryPrimitives.ReadInt32BigEndian(header[20..]) <= 0)
            throw new ContentException($"Invalid PNG {field}.");
    }

    private ScenarioContent ValidateResources()
    {
        foreach (var (key, path) in Manifest.Assets ?? ImmutableDictionary<string, string>.Empty)
        {
            string field = $"assets.{key}";
            if (HasFrames)
                field += " " + string.Join(", ", Dialogues.SelectMany(d => d.Nodes
                    .Where(n => n.PortraitBackground == "asset:" + key || Speaker(d.DialogueId, n).Portrait == "asset:" + key)
                    .Select(n => $"{d.DialogueId}/{n.NodeId}")));
            if (string.IsNullOrWhiteSpace(key) || key.IndexOfAny([':', '/', '\\']) >= 0 ||
                string.IsNullOrWhiteSpace(path) || !path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                throw new ContentException($"Invalid {field} '{path}'.");
            if (!path.StartsWith("shared:Images/", StringComparison.Ordinal))
            {
                CheckImage(Resolve(Root, path, field), field);
                continue;
            }
            var id = path[7..];
            if (!PackedPortraitCatalog.IsSafeRelative(id)) throw new ContentException($"Unsafe {field} '{path}'.");
            if (PackedPortraitCatalog.EditionFor(id) is { } edition && !File.Exists(Path.Combine(ContentRoot, id)))
            {
                string folder = PackedPortraitCatalog.FolderFor(edition);
                Resolve(ContentRoot, folder + "/" + PackedPortraitCatalog.ManifestFile, field);
                if (PackedPortraitCatalog.Load(ContentRoot, edition)?.TryGetFrame(id, out var frame) != true)
                    throw new ContentException($"Missing {field} '{path}'.");
                Resolve(ContentRoot, folder + "/" + frame.Pack, field);
            }
            else CheckImage(Resolve(ContentRoot, id, field), field);
        }

        void CheckReference(string? value, string id)
        {
            if (value != null && (!value.StartsWith("asset:", StringComparison.Ordinal) || Manifest.Assets?.ContainsKey(value[6..]) != true))
                throw new ContentException($"Unknown asset '{value}' in {id}.");
        }
        var shots = ImmutableDictionary.CreateBuilder<(string, string), ComicShot>();
        foreach (var d in Dialogues)
        {
            CheckReference(d.PortraitBackground, d.DialogueId);
            foreach (var n in d.Nodes)
            {
                CheckReference(n.PortraitBackground, d.DialogueId + "/" + n.NodeId);
                if (HasFrames || d.DialogueId != Manifest.DockRequested && d.DialogueId != Manifest.SensorContact)
                    shots.Add((d.DialogueId, n.NodeId), ReadShot(d, n));
            }
            if (d.Beacon == null) continue;
            if (!d.Beacon.Keys.ToHashSet().SetEquals(new[] { "bridge", "scanner", "astrid", "vera" }) || d.Beacon.Values.Any(string.IsNullOrWhiteSpace))
                throw new ContentException($"Incomplete beacon frames for {d.DialogueId}.");
            foreach (string asset in d.Beacon.Values) CheckReference(asset, d.DialogueId);
        }
        if (Manifest.Locales is not { } languages) { ValidateBindings(Russian, English); ValidateText(Russian, English); return this with { Comics = shots.ToImmutable() }; }
        if (!languages.Keys.ToHashSet().SetEquals(new[] { "ru", "en" }) || languages["ru"] == languages["en"])
            throw new ContentException("Expected separate locales.ru and locales.en.");
        var ru = ReadDictionary(Resolve(Root, languages["ru"], "locales.ru"));
        var en = ReadDictionary(Resolve(Root, languages["en"], "locales.en"));
        ValidateBindings(ru, en);
        static IEnumerable<string> Args(string value) => Regex.Matches(value, @"\{[^{}]+\}").Select(m => m.Value).Order(StringComparer.Ordinal);
        foreach (string key in ru.Keys.Union(en.Keys))
            if (!ru.TryGetValue(key, out var a) || !en.TryGetValue(key, out var b) || !Args(a).SequenceEqual(Args(b)))
                throw new ContentException($"Missing locales.ru/en pair or inconsistent parameters for '{key}'.");
        ValidateText(ru, en);
        return this with { Russian = ru, English = en, Comics = shots.ToImmutable() };
    }
}
