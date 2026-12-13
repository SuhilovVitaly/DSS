using DeepSpaceSaga.Contracts;
namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0051Us0002Tk0001Tests
{
    [Fact]
    public async Task TransitionContract()
    {

        await using IGameSessionConnection old = new Ep0051Us0001Tk0001Tests.Legacy();
        var req = new ScenarioPointRequest(Guid.NewGuid(), Guid.NewGuid(), 2);
        var denied = await old.PrepareScenarioPointAsync(req);
        Assert.Null(denied.Prepared); Assert.Equal(PointFailure.Unsupported, denied.Failure);
        var repeat = ScenarioPointResult.Committed(3);
        Assert.Null(repeat.Failure); Assert.Null(repeat.Prepared); Assert.Equal(3, repeat.Number);
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => old.PrepareScenarioPointAsync(req, new CancellationToken(true)).AsTask());
    }
}
