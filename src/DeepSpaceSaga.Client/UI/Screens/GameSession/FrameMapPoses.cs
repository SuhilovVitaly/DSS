using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.UI.Screens.GameSession;

/// <summary>Predicted map coordinates for the current draw. Reuses index storage across frames.</summary>
internal sealed class FrameMapPoses
{
    private readonly Dictionary<string, RenderMotion> _cluster = new(StringComparer.Ordinal);
    private readonly Dictionary<string, RenderMotion> _ai = new(StringComparer.OrdinalIgnoreCase);
    internal IReadOnlyDictionary<string, RenderMotion> Cluster => _cluster;
    internal IReadOnlyDictionary<string, RenderMotion> Ai => _ai;
    internal RenderMotion? Sun { get; private set; }

    internal void Update(List<ObjectRenderState> states, bool cluster, bool ai)
    {
        _cluster.Clear();
        _ai.Clear();
        Sun = null;
        if (!cluster && !ai) return;
        foreach (var state in states) Add(state.Pose, cluster, ai);
    }

    private void Add(RenderMotion pose, bool cluster, bool ai)
    {
        if (cluster) _cluster.TryAdd(pose.ObjectId, pose);
        if (!ai) return;
        _ai.Add(pose.ObjectId, pose);
        if (Sun is null && (pose.Motion.ObjectType == "Sun" || pose.RenderObjectType == "Sun"))
            Sun = pose;
    }

    internal static FrameMapPoses FromSnapshots(IEnumerable<ObjectMotionSnapshot> objects, bool cluster)
    {
        var result = new FrameMapPoses();
        foreach (var obj in objects) result.Add(new RenderMotion(obj), cluster, !cluster);
        return result;
    }
}
