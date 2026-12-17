using System.Collections.Immutable;
using System.Text.Json;

namespace DeepSpaceSaga.Engine.Content;

internal sealed record StoryOperation(string Type, ImmutableDictionary<string, string> Args)
{
    internal string? Get(string key) => Args.GetValueOrDefault(key);
}

internal sealed record StoryNode(string Id, string When, ImmutableArray<StoryOperation> Actions,
    StoryOperation? Guard = null, string? Next = null, string? OnFailure = null, bool Optional = false);

internal sealed record StoryGraph(string Entry, ImmutableArray<StoryNode> Nodes, CampaignHooks? Campaign = null)
{
    internal StoryNode? Handler(string type) => Nodes.SingleOrDefault(n => n.Actions.Any(a => a.Type == type));
    internal string? Scene(string type) => Handler(type)?.Actions.Single(a => a.Type == type).Get("dialogueId");

    internal StoryNode Node(string id) => Nodes.Single(n => n.Id == id);

    internal static StoryGraph Load(string path, ScenarioContent scope)
    {
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            ScenarioContent.CheckKeys(doc.RootElement);
            var graph = doc.Deserialize<StoryGraph>(ScenarioContent.Options)
                ?? throw new ContentException("Missing graph.");
            graph.Validate(scope);
            return graph;
        }
        catch (Exception ex) when (ex is JsonException or IOException or ContentException)
        {
            throw new ContentException($"{path}: {ex.Message}", ex);
        }
    }

    private void Validate(ScenarioContent scope)
    {
        Campaign?.Validate(scope);
        if (Nodes.IsDefaultOrEmpty || Nodes.Length > 4096) throw new ContentException("Invalid nodes count.");
        var byId = new Dictionary<string, StoryNode>(StringComparer.Ordinal);
        foreach (var node in Nodes)
        {
            if (node == null || string.IsNullOrWhiteSpace(node.Id) || !byId.TryAdd(node.Id, node))
                throw new ContentException($"Missing or duplicate node '{node?.Id}'.");
            if (!(scope.HasFrames && node.When is "docked" or "identityConfirmed" or "debrisScanned") &&
                node.When is not ("start" or "choice" or "battleResolved" or "resultsClosed" or "tick" or "immediate" or "outpostRevealed" or "reportClosed" or "motionReached" or "evacuationConfirmed" or "ambushLost") ||
                node.Actions.IsDefault || node.OnFailure != null && node.Guard == null)
                throw new ContentException($"{node.Id}: invalid when, actions or onFailure.");
            if (node.Guard != null) ValidateOperation(node, node.Guard, true, scope);
            foreach (var action in node.Actions) ValidateOperation(node, action, false, scope);
            if (node.Actions.Any(a => a.Type == "finish") && (node.Next != null || node.Actions[^1].Type != "finish"))
                throw new ContentException($"{node.Id}: finish must terminate the path.");
        }
        foreach (string type in new[] { "crossPassage", "beginOpening", "enterAmbush", "interrogate", "revealOutpost", "recommendRefuel", "guide", "reportDamage", "setRescueCourse", "showSabotage", "handOverShuttle", "endAmbush" })
            if (Nodes.SelectMany(n => n.Actions).Count(a => a.Type == type) > 1)
                throw new ContentException($"Duplicate opening action {type}.");
        if (scope.HasFrames && Handler("beginOpening") is { } start &&
            (start.Id != Entry || Scene("beginOpening") != "passage" || Handler("crossPassage") is not { } cross || start.Next != cross.Id))
            throw new ContentException("Aurora v2 requires passage followed by crossPassage.");
        if (string.IsNullOrWhiteSpace(Entry) || !byId.ContainsKey(Entry))
            throw new ContentException($"Missing entry '{Entry}'.");
        foreach (var node in Nodes)
            foreach (var target in new[] { node.Next, node.OnFailure })
                if (target != null && !byId.ContainsKey(target))
                    throw new ContentException($"{node.Id}: unknown target '{target}'.");

        var reached = new HashSet<string>(StringComparer.Ordinal);
        var pending = new Stack<string>();
        pending.Push(Entry);
        while (pending.TryPop(out var id))
        {
            if (!reached.Add(id)) continue;
            if (byId[id].Next is { } next) pending.Push(next);
            if (byId[id].OnFailure is { } other) pending.Push(other);
        }
        foreach (var node in Nodes)
            if (!node.Optional && !reached.Contains(node.Id)) throw new ContentException($"{node.Id}: unreachable node.");

        // Topological elimination operates only on automatic edges. A choice breaks a cycle.
        var incoming = Nodes.Where(n => n.When == "immediate").ToDictionary(n => n.Id, _ => 0);
        IEnumerable<string> AutomaticEdges(string id) =>
            new[] { byId[id].Next, byId[id].OnFailure }.OfType<string>().Where(incoming.ContainsKey);
        foreach (string id in incoming.Keys.ToArray())
            foreach (string target in AutomaticEdges(id)) incoming[target]++;
        var ready = new Queue<string>(incoming.Keys.Where(id => incoming[id] == 0));
        while (ready.TryDequeue(out var id))
            foreach (string target in AutomaticEdges(id))
                if (--incoming[target] == 0) ready.Enqueue(target);
        if (incoming.FirstOrDefault(kv => kv.Value > 0).Key is { } cycle)
            throw new ContentException($"{cycle}: immediate cycle.");
    }

    private static void ValidateOperation(StoryNode node, StoryOperation op, bool guard, ScenarioContent scope)
    {
        if (op?.Args == null || op.Args.Values.Any(string.IsNullOrWhiteSpace))
            throw new ContentException($"{node.Id}: invalid args.");
        if (!guard && op.Get("dialogueId") is { } id &&
            (id == scope.Manifest.SensorContact || id == scope.Manifest.DockRequested))
            throw new ContentException($"{node.Id}: dialogue '{id}' requires an authoritative world event.");
        bool valid = (guard, op.Type) switch
        {
            (true, "openingPhase") => op.Args.Count == 1 && op.Get("phase") is "Intro" or "Interrogation" or "FuelBriefingPending" or "Guidance",
            (true, "hasCaptive") => op.Args.Count == 0,
            (false, "chooseService") => scope.HasFrames && node.When == "choice" && op.Args.Count == 2 &&
                op.Get("orders") == "orders" && op.Get("shop") == "shop" &&
                scope.Dialogues.Any(d => d.DialogueId == "security" && d.Nodes.Any(n =>
                    n.Choices.Any(c => c.ChoiceId == "orders") && n.Choices.Any(c => c.ChoiceId == "shop"))),
            (false, "flyShuttle") => scope.HasFrames && node.When == "choice" && node.Guard?.Type == "choice" &&
                node.Guard.Get("dialogueId") == "shuttle" && node.Guard.Get("choiceId") == "fly" && op.Args.Count == 0,
            (false, "confine") => scope.HasFrames && scope.Dialogues.Any(d => d.DialogueId == "shuttle" && !d.CanAbort) && node.When == "choice" && node.Guard?.Type == "choice" &&
                node.Guard.Get("dialogueId") == "interrogation" && node.Guard.Get("choiceId") == "cell" && op.Args.Count == 0,
            (false, "crossPassage") => scope.HasFrames && node.When == "choice" && node.Guard?.Type == "choice" &&
                node.Guard.Get("dialogueId") == "passage" && node.Guard.Get("choiceId") == "enter" && op.Args.Count == 0,
            (false, "endAmbush") => scope.Manifest.ScenarioId == "aurora" && node.When == "ambushLost" && node.Actions.Length == 1 &&
 node.Guard == null && node.Next == null && op.Args.Count == 0,
            (false, "handOverShuttle") => scope.Manifest.ScenarioId == "aurora" && node.When == "evacuationConfirmed" &&
             node.Actions.Length == 1 && node.Next == null && node.Guard == null && op.Args.Count == 1 && op.Get("stationId") == "SPC-0002",
            (false, "showSabotage") => scope.Manifest.ScenarioId == "aurora" && node.When == "motionReached" &&
                            op.Args.Count == 3 && op.Get("movingMs") == "2500" && op.Get("participant") == "openingPrisoner" &&
                            scope.Dialogues.Any(d => d.DialogueId == op.Get("dialogueId") && !d.CanAbort && !d.AllowManualStart &&
                                d.Nodes.Select(n => n.NodeId).SequenceEqual(new[] { "captive", "explosion", "escape" })),
            (false, "reportDamage") => scope.Manifest.ScenarioId == "aurora" && node.When == "outpostRevealed" &&
                op.Args.Count == 3 && op.Get("speakerId") == "CHR-PLAYER-ENGINEER" && op.Get("stationId") == "SPC-0002" &&
                scope.Dialogues.Any(d => d.DialogueId == op.Get("dialogueId") && d.Nodes.Length == 1 && d.Nodes[0].SpeakerRole == "Navigator"),
            (false, "setRescueCourse") => scope.Manifest.ScenarioId == "aurora" && node.When == "reportClosed" &&
                op.Args.Count == 1 && op.Get("stationId") == "SPC-0002" && node.Guard?.Type == "choice",
            (false, "beginOpening" or "interrogate" or "recommendRefuel") => op.Args.Count == 1 &&
                scope.Dialogues.Any(d => d.DialogueId == op.Get("dialogueId")) &&
                node.When == (op.Type switch { "beginOpening" => "start", "interrogate" => "resultsClosed", _ => "tick" }),
            (false, "enterAmbush" or "revealOutpost" or "guide") => node.When == "choice" && node.Guard?.Type == "choice" && op.Args.Count == 0,
            (true, "flag") => op.Args.Count == 1 && op.Get("key") != null,
            (true, "choice") => op.Args.Count == 2 && scope.Dialogues.Any(d => d.DialogueId == op.Get("dialogueId") &&
                d.Nodes.Any(n => n.Choices.Any(c => c.ChoiceId == op.Get("choiceId") &&
                    (scope.Manifest.StoryVersion != 2 || scope.Manifest.ScenarioId != "aurora" || c.EndsScene)) ||
                    n.Choices.IsEmpty && op.Get("choiceId") == "continue")),
            (true, "questActive") or (false, "objective") => op.Args.Count == 1 &&
                scope.Quests.Any(q => q.QuestId == op.Get("questId")),
            (false, "dialogue") => op.Args.Keys.All(k => k is "dialogueId" or "participantId") &&
                scope.Dialogues.Any(d => d.DialogueId == op.Get("dialogueId")),
            (false, "pause" or "finish") => op.Args.Count == 0,
            _ => false
        };
        if (!valid) throw new ContentException($"{node.Id}: invalid {op.Type} operation or reference.");
    }
}
