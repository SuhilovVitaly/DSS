using DeepSpaceSaga.Contracts;
using N = DeepSpaceSaga.Motion.NavigationWaypointMath;

namespace DeepSpaceSaga.Motion.Tests;

public sealed class Ep0055Us0004Tk0001Tests
{
    [Fact]
    public void StraightAndLateral()
    {
        Assert.Equal(.4, N.FirstEntry(0, 0, 10, 0, 5, 0)!.Value, 8);
        Assert.Equal(.42, N.FirstEntry(0, 0, 0, -10, .6, -5)!.Value, 8);
        Assert.Null(N.FirstEntry(0, 0, 0, 0, 3, 0));
        Assert.Equal(0, N.FirstEntry(0, 0, 0, 0, 1, 0));
    }

    [Fact]
    public void ClosePointBehind()
    {
        var step = N.StagedStep(0, 0, 0, 1, 0, 2, 1, 4, 250, "EscapeTurn", escapeCourseDegrees: 90);
        Assert.False(step.IsArrived);
        Assert.Equal(1, Math.Abs(step.TurnDeltaDegrees), 8);
        Assert.Null(N.FirstArcEntry(10, 0, 0, 0, Math.PI, 0, 0));
        Assert.NotNull(N.FirstArcEntry(10, 0, 0, 0, Math.PI, 0, 10));
    }

    [Fact]
    public void TangentAndLongStep()
    {
        Assert.Equal(.5, N.FirstEntry(0, 0, 100000, 0, 50000, 1)!.Value, 8);
        Assert.Null(N.FirstEntry(0, 0, 100000, 0, 50000, 1.01));
        Assert.Equal(0, N.FirstEntry(1, 0, 1, 0, 1, 0));
    }

    [Fact]
    public void PassEntryParityMotion()
    {
        var start = new ObjectMotionSnapshot("p", 0, 0, 1, 0, ActiveEngineCommandType: ShipEngineCommandTypes.Orbit,
            TurnStepDegrees: 1, TurnStepRemainingMs: 250, TurnStepIntervalMs: 250, NavigationTargetX: 0, NavigationTargetY: -4,
            NavigationAngularInertiaDegPerSec: 4);
        var predictor = new LinearMotionPredictor();
        var end = predictor.Predict(start, 10000);
        var before = predictor.Predict(start, 250);
        Assert.NotNull(before.ActiveEngineCommandType);
        Assert.Null(end.ActiveEngineCommandType);
        Assert.Equal(-100, end.Y, 8);
        Assert.Equal(end.Y, predictor.Predict(before, 9750).Y, 8);
    }
}
