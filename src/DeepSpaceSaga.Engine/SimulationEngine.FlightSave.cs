using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using DeepSpaceSaga.Motion;

namespace DeepSpaceSaga.Engine;

public sealed partial class SimulationEngine
{
    private void RestoreLegacyPort(long time)
    {
        if (_scenarioContext is not { AutoDock: true, FirstDocked: true } || _flight is { Request.Mode: FlightModes.AutoDock }) return;
        int index = _objects.FindIndex(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (index < 0) return;
        var ship = _objects[index];
        int slot = FindModuleIndex(ship.Modules, "rescue-engine");
        if (slot < 0) return;
        var motor = ship.Modules[slot];
        string id = motor.ActiveCycle?.CommandId ?? $"restored-port/{time}";
        var pose = ClearSteeringControls(RuntimeMotion.At(ship, time));
        _objects[index] = ship with { InitialMotion = pose, StartGameTimeMs = time, Modules = ship.Modules.SetItem(slot, motor with { ActiveCycle = null }) };
        _flight = new(id, ship.InitialMotion.ObjectId, motor.ModuleId, new(FlightModes.AutoDock), AuroraRoute.StationId,
            DockRangeKm: StationDockingRangeKm(_objects.Single(o => o.InitialMotion.ObjectId == AuroraRoute.StationId)) ?? DefaultDockRangeKm);
    }

    private FlightState? RestorePass()
    {
        var player = _objects.FirstOrDefault(o => o.InitialMotion.ObjectId == PlayerShipObjectId);
        if (player == null) return null;
        foreach (var module in player.Modules)
        {
            if (module.ActiveCycle is not { CommandType: ShipEngineCommandTypes.Orbit, TargetWorldX: double x, TargetWorldY: double y } cycle)
                continue;
            return new(cycle.CommandId ?? cycle.CycleId, player.InitialMotion.ObjectId, module.ModuleId,
                new(FlightModes.Route, Points: [new(x, y)], FinalMode: FlightFinal.Pass),
                X: x, Y: y, Axes: FlightAxes.Heading, Phase: "Cycle");
        }
        return null;
    }

    internal static void ValidateSavedFlight(GameStateData world)
    {
        if (world.Flight is not { } flight) return;
        Validate(flight);
        if (flight.SuspendedRoute is { } paused)
        {
            if (paused.Status != FlightStatus.Paused || paused.Request?.Mode != FlightModes.Route ||
                paused.SuspendedRoute != null || flight.Id == paused.Id)
                throw new ScenarioException("Invalid suspended route.");
            Validate(paused);
        }

        void Validate(FlightState order)
        {
            var ship = world.SpaceObjects.FirstOrDefault(o => o.ObjectId == order.ObjectId);
            if (ship == null || order.ObjectId != world.PlayerShipObjectId ||
                ship.Modules?.Any(m => m.ModuleId == order.ModuleId) != true ||
                string.IsNullOrWhiteSpace(order.Id) || string.IsNullOrWhiteSpace(order.Phase) ||
                !Enum.IsDefined(order.Status) || order.Status is FlightStatus.Pending or FlightStatus.Rejected ||
                (order.Axes & ~FlightAxes.Both) != 0 || order.Index < 0 || order.RemainingMs < 0 ||
                order.PilotTargetMps is double throttle && (order.Request?.PilotSpeed != true || !double.IsFinite(throttle) || throttle < 0) ||
                order.NoProgressMs < 0 || order.HorizonMs is < 0 or > 600000 ||
                order.EscapeRemainingMs is < 0 or > 60000 || order.Request is not { } request)
                throw new ScenarioException("Invalid saved flight state.");

            bool InvalidTurn(MeetingTurnLock? turnLock) => turnLock != null &&
                (!PilotNavigation.IsDynamicMeeting(request) || turnLock.Direction is not (-1 or 1) ||
                 turnLock.RemainingMs is <= 0 or > MeetingTurnLock.DurationMs ||
                 turnLock.CurveType is not (null or "LSL" or "LSR" or "LRL" or "RSR" or "RSL" or "RLR") ||
                 turnLock.CurveType is { } type && type[0] != (turnLock.Direction < 0 ? 'L' : 'R'));
            if (InvalidTurn(order.TurnLock))
                throw new ScenarioException("Invalid meeting turn lock.");

            if (order.BrakeArc is { } arc &&
                (request is not { Mode: FlightModes.Route, PilotSpeed: true } ||
                 request.Points.IsDefaultOrEmpty || order.Index >= request.Points.Length || !request.Points[order.Index].IsCoordinate ||
                 PilotNavigation.IsApproachTo(request) ||
                 !double.IsFinite(arc.DegreesPerKm) || !double.IsFinite(arc.TurnKm) || arc.TurnKm < 0 ||
                 !double.IsFinite(arc.DistanceKm) || arc.DistanceKm < arc.TurnKm ||
                 Math.Abs(arc.DegreesPerKm * arc.TurnKm) > 360.000001 ||
                 arc.Reverse && (order.Index == request.Points.Length - 1 && request.FinalMode != FlightFinal.Pass ||
                    Math.Abs(arc.DegreesPerKm * (arc.DistanceKm - arc.TurnKm)) > 360.000001)))
                throw new ScenarioException("Invalid waypoint braking arc.");

            if (order.Slice is { } slice)
            {
                static bool ValidPose(GuidancePose p) => double.IsFinite(p.X) && double.IsFinite(p.Y) &&
                    double.IsFinite(p.Heading) && p.Speed is >= 0 and < double.PositiveInfinity;
                bool continuous = request.Mode is FlightModes.Follow or FlightModes.KeepDistance or FlightModes.OrbitObject;
                bool matching = slice.PresetMps == null && slice.Target != null && order.TargetId != null &&
                    order.Phase is "Matching" or "Closing" &&
                    (request is { Mode: FlightModes.Intercept, InterceptKind: "Match" } ||
                        request is { Mode: FlightModes.Route, FinalMode: FlightFinal.Near } &&
                        !request.Points.IsDefaultOrEmpty && order.Index == request.Points.Length - 1 && request.Points[^1].IsObject);
                int interval = slice.PresetMps != null || request.Mode == FlightModes.OrbitObject ? 50 : 100;
                if (!(continuous || matching || PilotNavigation.PreservesThrottle(request)) || slice.StartMs < 0 || slice.ElapsedMs <= 0 ||
                    slice.ElapsedMs >= interval - slice.StartMs % interval || slice.RemainingMs is < 0 or > 1000 ||
                    slice.PresetMps == null && !continuous && !matching && !PilotNavigation.IsDynamicMeeting(request) &&
                        !(request.Mode == FlightModes.AutoDock && order.Phase == "Matching") ||
                    (continuous || request.Mode == FlightModes.AutoDock) && slice.Target == null ||
                    slice.PresetMps is double preset && (!double.IsFinite(preset) || preset < 0) ||
                    slice.Bearing is double bearing && !double.IsFinite(bearing) ||
                    InvalidTurn(slice.TurnLock) || InvalidTurn(slice.PreviousTurn) ||
                    !ValidPose(slice.Ship) || !ValidPose(slice.End) || slice.Target is { } targetPose && !ValidPose(targetPose) ||
                    !double.IsFinite(slice.DistanceKm) || slice.DistanceKm < 0 ||
                    slice.DistanceKm > Math.Max(slice.Ship.Speed, slice.MaxSpeed) * slice.ElapsedMs / 1000 + 1e-6 ||
                    double.Hypot(slice.End.X - slice.Ship.X, slice.End.Y - slice.Ship.Y) > 10 * slice.DistanceKm + 1e-5)
                    throw new ScenarioException("Invalid steering sample.");
            }

            if (order.CoastCourse is { } course &&
                (!PilotNavigation.UsesInterceptCourse(request) || order.RemainingMs > 1000 ||
                 course.ContactMs is <= 0 or > 600000 || !double.IsFinite(course.TurnMs) || course.TurnMs < 0 ||
                 !double.IsFinite(course.Rate) || !double.IsFinite(course.TurnDegS) || course.TurnDegS <= 0 ||
                 Math.Abs(course.Rate) > course.TurnDegS || !double.IsFinite(course.SpeedKmS) || course.SpeedKmS <= 0 ||
                 !double.IsFinite(course.TargetDirection) || !double.IsFinite(course.TargetSpeedKmS) || course.TargetSpeedKmS < 0 ||
                 order.Status == FlightStatus.Running && (order.MeetingMs is not > 0 || order.MeetingMs > course.ContactMs)))
                throw new ScenarioException("Invalid intercept course.");

            if (order.CoastCourse is { Curve: { } curve } compound &&
                (!compound.LinearTarget || curve.TurnRate != compound.TurnDegS || curve.SpeedKmS != compound.SpeedKmS ||
                 curve.Type is not ("LSL" or "RSR" or "LSR" or "RSL" or "LRL" or "RLR") ||
                 curve.ElapsedMs != 0 || curve.Track != null || curve.Profile != null || !double.IsFinite(curve.Direction) ||
                 !double.IsFinite(curve.X) || !double.IsFinite(curve.Y) || !double.IsFinite(curve.TargetDirection) ||
                 !double.IsFinite(curve.TargetX) || !double.IsFinite(curve.TargetY) ||
                 curve.First < 0 || curve.Second < 0 || curve.Third < 0 || !double.IsFinite(curve.DurationMs) ||
                 curve.DurationMs > 600000 || compound.ContactMs > Math.Ceiling(curve.DurationMs) ||
                 PilotNavigation.IsDynamicMeeting(request) && compound.ContactMs != Math.Ceiling(curve.DurationMs)))
                throw new ScenarioException("Invalid compound intercept curve.");

            if (order.PassRoute is { } pass)
            {
                bool meeting = PilotNavigation.IsDynamicMeeting(request);
                if (meeting && (order.RemainingMs + pass.ElapsedMs >= pass.DurationMs ||
                    order.Slice != null || order.CoastCourse != null || order.TurnLock != null))
                    throw new ScenarioException("Invalid meeting entry progress.");
                if ((!meeting && !PilotNavigation.IsApproachTo(request)) || !double.IsFinite(pass.X) || !double.IsFinite(pass.Y) ||
                    !double.IsFinite(pass.Direction) || !double.IsFinite(pass.SpeedKmS) || pass.SpeedKmS < 0 || pass.SpeedKmS == 0 && pass.Profile == null ||
                    pass.TurnRate <= 0 || !double.IsFinite(pass.DurationMs) || !double.IsFinite(pass.ElapsedMs) ||
                    pass.ElapsedMs < 0 || pass.ElapsedMs >= pass.DurationMs ||
                    pass.AlignmentMs is double aligned && !(aligned >= 0 && aligned <= pass.DurationMs))
                    throw new ScenarioException("Invalid ApproachTo progress.");
                var origin = new ObjectMotionSnapshot(order.ObjectId, pass.X, pass.Y, pass.SpeedKmS, pass.Direction);
                ObjectMotionSnapshot? target = null;
                if (pass.Track is { } track)
                {
                    if (order.TargetId == null || !double.IsFinite(track.X) || !double.IsFinite(track.Y) ||
                        !double.IsFinite(track.SpeedKmS) || track.SpeedKmS < 0 || !double.IsFinite(pass.TargetDirection))
                        throw new ScenarioException("Invalid ApproachTo track.");
                    target = new(order.TargetId, track.X, track.Y, track.SpeedKmS, pass.TargetDirection);
                }
                if (pass.Track?.Orbit is { } orbit)
                {
                    if (pass.Profile == null || orbit.Elements == null || orbit.SampleMs < 0 ||
                        pass.DurationMs > (long.MaxValue - orbit.SampleMs) - 1000)
                        throw new ScenarioException("Invalid ApproachTo orbit.");
                    try
                    {
                        target = OrbitalMotionMath.At(target! with
                        {
                            WorldOffsetX = orbit.OffsetX, WorldOffsetY = orbit.OffsetY
                        }, orbit.Elements, orbit.SampleMs);
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        throw new ScenarioException("Invalid ApproachTo orbital elements.");
                    }
                }
                var profile = pass.Profile;
                if (profile != null && (!double.IsFinite(profile.AccelerationKmS2) || !double.IsFinite(profile.CruiseKmS) ||
                    profile.CruiseKmS < 0 || profile.EndMs > 1e13 ||
                    Math.Sign(profile.AccelerationKmS2) != Math.Sign(profile.CruiseKmS - pass.SpeedKmS) ||
                    !(0 <= profile.FirstEndMs && profile.FirstEndMs <= profile.SecondEndMs &&
                      profile.SecondEndMs <= profile.EndMs)))
                    throw new ScenarioException("Invalid ApproachTo throttle profile.");
                double thrust = Math.Abs(profile?.AccelerationKmS2 ?? 0);
                var initialFrame = new FlightFrame(order with
                {
                    // This frame caps the drive at the saved cruise speed. Round
                    // the synthetic preset up so unit conversion cannot lower it by one ULP.
                    PassRoute = null, PilotTargetMps = profile == null ? null : Math.Ceiling(profile.CruiseKmS * 1000)
                }, origin, target, thrust, thrust, profile?.CruiseKmS ?? pass.SpeedKmS, pass.TurnRate, 0, 0);
                if (meeting ? !PilotNavigation.MatchesSavedMeeting(initialFrame, pass)
                            : !PilotNavigation.MatchesSavedApproach(initialFrame, pass))
                    throw new ScenarioException("Invalid ApproachTo curve.");
            }

            var expectedAxes = order.Status != FlightStatus.Running || order.Phase == "Permit" ? FlightAxes.None :
                request.Mode == FlightModes.SetSpeed ? FlightAxes.Speed :
                request.Mode == FlightModes.AlignTo || order.Phase == "Cycle" ? FlightAxes.Heading : FlightAxes.Both;
            bool last = !request.Points.IsDefaultOrEmpty && order.Index == request.Points.Length - 1;
            bool phase = order.Status switch
            {
                FlightStatus.Paused => request.Mode == FlightModes.Route && order.Phase is "Paused" or "Manual",
                FlightStatus.Failed => order.Phase == "Failed",
                FlightStatus.Cancelled => order.Phase is "Cancelled" or "Manual" or "Failed",
                FlightStatus.Completed => order.Phase == "Completed" || request.Mode == FlightModes.Escape && order.Phase == "EscapeEnd",
                _ => request.Mode switch
                {
                    FlightModes.SetSpeed => order.Phase is "Accelerate" or "Brake",
                    FlightModes.Route => order.Phase switch
                    {
                        "Cycle" => DeepSpaceSaga.Motion.CruiseLimit.FixedPass(request),
                        "Leg" => !request.Points.IsDefaultOrEmpty && (request.PilotSpeed || request.Points.Length > 1) && (!last || request.FinalMode == FlightFinal.Pass),
                        "Closing" or "Matching" => last && request.FinalMode == FlightFinal.Near,
                        "Turn" or "GoAround" or "Cruise" or "Accelerate" or "Brake" =>
                            last && request.FinalMode is null or FlightFinal.Stop,
                        _ => false
                    },
                    FlightModes.AlignTo => order.Phase == "Turn",
                    FlightModes.Follow => order.Phase is "Holding" or "Joining",
                    FlightModes.KeepDistance => order.Phase is "Holding" or "Correcting",
                    FlightModes.MatchVelocity => order.Phase == "Matching",
                    FlightModes.Intercept => order.Phase == "Start" || (request.InterceptKind == "Match"
                        ? order.Phase is "Closing" or "Matching" : order.Phase == "Intercept"),
                    FlightModes.AutoDock => order.Phase is "Start" or "PortReady" or "PortApproach" or "Matching" or "Permit",
                    FlightModes.Escape => order.Phase is "Start" or "Escaping" or "EscapeRisk",
                    FlightModes.OrbitObject => order.Phase is "OrbitBrake" or "OrbitEntry" or "Circling",
                    _ => false
                }
            };
            if (!CompatibleFields(request) || !phase || order.Axes != expectedAxes ||
                (order.InterceptHeading == null) != (order.InterceptSpeedKmS == null) ||
                order.InterceptHeading != null && (request.Mode != FlightModes.Intercept || request.InterceptKind is "Match" or FlightRequest.CoastIntercept ||
                    order.InterceptHeading is < 0 or >= 360 || order.InterceptSpeedKmS < 0 ||
                    order.SpeedLimitKmS == null || order.InterceptSpeedKmS > order.SpeedLimitKmS) ||
                order.Status == FlightStatus.Running && order.Phase != "Cycle" &&
                    ship.Modules!.Any(m => m.ModuleId == order.ModuleId && m.ActiveCycle != null) ||
                order.TargetId == order.ObjectId || order.TargetId != null && string.IsNullOrWhiteSpace(order.TargetId) ||
                request.Mode == FlightModes.MatchVelocity && order.TargetId == null ||
                request.Mode == FlightModes.AlignTo && ((order.X == null) != (order.Y == null) ||
                    (order.X != null ? 1 : 0) + (order.TargetId != null ? 1 : 0) + (request.HeadingDeg != null ? 1 : 0) != 1) ||
                order.Phase == "Permit" && (order.DockRequestId != "port/" + order.Id || world.DialogueState?.ActiveDialogue == null) ||
                order.Phase == "Cycle" && (!DeepSpaceSaga.Motion.CruiseLimit.FixedPass(request) ||
                    ship.Modules?.SingleOrDefault(m => m.ModuleId == order.ModuleId)?.ActiveCycle is not { CommandType: ShipEngineCommandTypes.Orbit } cycle ||
                    (cycle.CommandId ?? cycle.CycleId) != order.Id || cycle.TargetWorldX != order.X || cycle.TargetWorldY != order.Y))
                throw new ScenarioException("Invalid flight continuation.");
            // During orbit entry Slowed describes physical braking, not a clock transition.
            if (order.Slowed && request.Mode != FlightModes.OrbitObject && !request.SlowOnArrival || order.ZoneHandled && !request.PauseInZone ||
                order.TimeReason is not (null or "TimeSlow" or "TimeZone" or "TimeFailure") ||
                order.TimeReason == "TimeSlow" && !order.Slowed || order.TimeReason == "TimeZone" && !order.ZoneHandled)
                throw new ScenarioException("Invalid arrival assistance state.");
            double?[] values = [order.X, order.Y, order.InterceptHeading, order.InterceptSpeedKmS, order.LeaderHeading, order.ErrorKm, order.RelativeKmS,
                order.MeetingX, order.MeetingY, order.SpeedLimitKmS, order.TravelledKm, order.DockRangeKm,
                request.SpeedMps, request.HeadingDeg, request.LimitMps, request.LimitPercent, request.DistanceKm];
            if (values.Any(x => x.HasValue && !double.IsFinite(x.Value)) ||
                order.TravelledKm < 0 || request.SpeedMps < 0 || request.HeadingDeg is < 0 or > 360 ||
                request.LimitMps is <= 0 || request.LimitPercent is <= 0 or > 100 ||
                request.LimitMps != null && request.LimitPercent != null)
                throw new ScenarioException("Invalid flight parameter.");

            if (order.SpeedLimitKmS <= 0 || DeepSpaceSaga.Motion.CruiseLimit.Resolve(request, 1) == null)
                throw new ScenarioException("Invalid cruise ceiling.");
            if (request.Mode == FlightModes.Follow && order.Status == FlightStatus.Running && order.LeaderHeading is null or < 0 or >= 360)
                throw new ScenarioException("Missing leader heading.");
            if (request.Mode == FlightModes.Escape && (string.IsNullOrWhiteSpace(order.TargetId) || order.TargetId == order.ObjectId ||
                order.RemainingMs > order.EscapeRemainingMs || order.RemainingMs > 5000 || order.LeaderHeading is < 0 or >= 360))
                throw new ScenarioException("Invalid escape interval.");
            string? portId = request.Mode == FlightModes.AutoDock ? order.TargetId :
                request.FinalMode == FlightFinal.Dock && !request.Points.IsDefaultOrEmpty ? request.Points[^1].ObjectId : null;
            if (portId != null && world.SpaceObjects.Any(o => o.ObjectId == portId && o.ObjectType != "Station"))
                throw new ScenarioException("Invalid docking target.");
            if (request.Mode == FlightModes.AutoDock && (string.IsNullOrWhiteSpace(order.TargetId) || order.DockRangeKm <= 0 ||
                order.Status == FlightStatus.Running && (order.Phase == "Permit") != (order.DockRequestId != null)))
                throw new ScenarioException("Invalid docking request.");
            if (request.Mode == FlightModes.OrbitObject && request.Clockwise == null) throw new ScenarioException("Missing orbit direction.");
            if (request.Mode is FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject && (request.DistanceKm is not > 0 || order.RelativeKmS < 0 ||
                string.IsNullOrWhiteSpace(order.TargetId) || order.TargetId == order.ObjectId)) throw new ScenarioException("Invalid escort.");
            if (request.Mode == FlightModes.Intercept && (string.IsNullOrWhiteSpace(order.TargetId) ||
                order.MeetingMs < 0 || order.MeetingMs > 600000 || (order.MeetingX == null) != (order.MeetingY == null) ||
                (order.MeetingMs == null) != (order.MeetingX == null))) throw new ScenarioException("Invalid intercept marker.");
            if (request.Mode == FlightModes.Intercept && (request.InterceptKind is not (null or "Fast" or "Match" or FlightRequest.CoastIntercept) ||
                request.DistanceKm <= 0 || request.InterceptKind != "Match" && request.DistanceKm != null))
                throw new ScenarioException("Invalid meeting distance.");
            if (request.Mode == FlightModes.SetSpeed && request.SpeedMps == null) throw new ScenarioException("Missing speed.");
            if (request.Mode == FlightModes.Route)
            {
                if (!request.HasValidRoute() || order.Index >= request.Points.Length)
                    throw new ScenarioException("Invalid route progress.");
                var point = request.Points[order.Index];
                if (point.IsObject && (order.TargetId != point.ObjectId || order.X != null || order.Y != null) ||
                    order.Status == FlightStatus.Paused && order.Axes != FlightAxes.None)
                    throw new ScenarioException("Invalid active waypoint.");
                if (point.IsCoordinate && (order.X != point.X || order.Y != point.Y || order.TargetId != null))
                    throw new ScenarioException("Route position does not match the active coordinate.");
            }
            else if (order.Index != 0 || !request.Points.IsDefaultOrEmpty ||
                request.Mode is not (FlightModes.SetSpeed or FlightModes.AlignTo or FlightModes.MatchVelocity or
                    FlightModes.Intercept or FlightModes.KeepDistance or FlightModes.Follow or FlightModes.OrbitObject or
                    FlightModes.AutoDock or FlightModes.Escape))
                throw new ScenarioException("Invalid flight mode.");
        }
    }
}
