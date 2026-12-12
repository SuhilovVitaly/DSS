using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Engine.LocalClient;

public sealed partial class LocalGameSessionConnection
{
    private readonly bool _scenarioDebug;
    private readonly Guid _epoch = Guid.NewGuid();
    public ValueTask<ScenarioPointList> ListScenarioPointsAsync(CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        ObjectDisposedException.ThrowIf(_disposed, this);
        return ValueTask.FromResult(_scenarioDebug ? _engine.ListScenarioPoints() with { SessionEpoch = _epoch } : ScenarioPointList.Unavailable());
    }
}
