using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

internal static class RuntimeMotion
{
    internal static (ObjectMotionSnapshot Ship, double PathKm) AtSpeed(FlightFrame frame, SpeedPlan plan) =>
        plan.Sample(frame.Ship, frame.DeltaMs);

    private static readonly LinearMotionPredictor Predictor = new();

    internal static ObjectMotionSnapshot At(SpaceObjectRuntime obj, long gameTimeMs)
    {
        if (obj.InitialMotion.SpeedHoldAccelerationKmS2 is not null || obj.InitialMotion.TurnHoldRateDegPerSec is not null)
            return CurrentManeuverForecast.Sample(obj.InitialMotion, Math.Max(0, gameTimeMs - obj.StartGameTimeMs));
        if (obj.InitialMotion.Orbit is { } orbit)
            return OrbitalMotionMath.At(obj.InitialMotion, orbit, gameTimeMs);
        foreach (var module in obj.Modules)
        {
            var cycle = module.ActiveCycle;
            if (cycle?.CommandType == NavigationComputerCommandTypes.Approach && cycle.ApproachRoute is { } route)
            {
                var predicted = ApproachLineCaptureMath.Predict(obj.InitialMotion with { ApproachRoute = route },
                    Math.Max(0, gameTimeMs - cycle.StartedGameTimeMs));
                return predicted with { ApproachRoute = null, ActiveEngineCommandType = null, NavigationPhase = null };
            }
        }
        return Predictor.Predict(obj.InitialMotion, gameTimeMs - obj.StartGameTimeMs);
    }
}
