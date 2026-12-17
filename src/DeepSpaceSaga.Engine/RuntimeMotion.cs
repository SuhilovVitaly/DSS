using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

internal static class RuntimeMotion
{
    private static readonly LinearMotionPredictor Predictor = new();

    internal static ObjectMotionSnapshot At(SpaceObjectRuntime obj, long gameTimeMs)
    {
        if (obj.InitialMotion.SpeedHoldAccelerationKmS2 is not null || obj.InitialMotion.TurnHoldRateDegPerSec is not null)
            return CurrentManeuverForecast.Sample(obj.InitialMotion, Math.Max(0, gameTimeMs - obj.StartGameTimeMs));
        if (obj.InitialMotion.Orbit is { } orbit)
            return OrbitalMotionMath.At(obj.InitialMotion, orbit, gameTimeMs);
        return Predictor.Predict(obj.InitialMotion, gameTimeMs - obj.StartGameTimeMs);
    }
}
