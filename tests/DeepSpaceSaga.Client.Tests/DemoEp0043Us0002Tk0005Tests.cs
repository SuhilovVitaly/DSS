using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0002Tk0005Tests
{
    private static readonly CarrierOperationsSnapshot Wing = new("ship", "carrier", "Ship", 7, 10, 10, false);

    [Fact]
    public void DemoMapOpensBeforeBattleRequest()
    {
        var intro = new DemoOpeningSnapshot(DemoOpeningPhase.Intro);
        Assert.True(SkiaWindow.StartsTutorialOnMap(intro));
        Assert.Null(SkiaWindow.OpeningBattleRequest(intro, Wing));
    }

    [Fact]
    public void FinalChoiceLaunchesPreparedBattleOnce()
    {
        var ready = new DemoOpeningSnapshot(DemoOpeningPhase.ReadyForAmbush);
        var request = SkiaWindow.OpeningBattleRequest(ready, Wing)!;
        Assert.Equal(request, SkiaWindow.OpeningBattleRequest(ready, Wing));
        Assert.NotEqual(request.CommandId, SkiaWindow.OpeningBattleRequest(ready, Wing, 1)!.CommandId);
        Assert.Equal(("initial", 1L, "ship", 7, true),
            (request.ScenarioId, request.Seed, request.SourceShipId, request.ExpectedCarrierRevision, request.RequireBattleResults));
        Assert.Null(SkiaWindow.OpeningBattleRequest(new(DemoOpeningPhase.Ambush, request.CommandId), Wing));
    }

    [Fact]
    public void OrdinaryTutorialStartsAsBefore()
    {
        Assert.False(SkiaWindow.StartsTutorialOnMap(null));
        Assert.Null(SkiaWindow.OpeningBattleRequest(null, Wing));
    }
}
