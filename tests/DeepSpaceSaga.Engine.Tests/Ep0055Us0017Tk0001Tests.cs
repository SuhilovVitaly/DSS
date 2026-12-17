using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.SaveLoadContinuityTests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0017Tk0001Tests
{
    private static void Compare(PlayerCommand command)
    {
        foreach (var cut in new long[] { 100, 237 })
            CompareFlight(() => Contact(0, -300, 500, playerSpeed: 1000, turn: 30), e => Send(e, command), cut, 5000);
    }
    [Fact]
    public void AxesAndPointOrders()
    {
        foreach (var command in new[]{Order("v",new(FlightModes.SetSpeed,SpeedMps:3000)), Order("h",new(FlightModes.AlignTo,HeadingDeg:110)),Go(0,-800),
    Order("pass",new(FlightModes.Route,Points:[new(0,-800)],FinalMode:FlightFinal.Pass)),
    Order("near",new(FlightModes.Route,Points:[new(0,-800)],DistanceKm:5,RadiusSource:"Manual",FinalMode:FlightFinal.Near,PauseInZone:true))})
            Compare(command);
    }

    [Fact]
    public void TrackingAndOrbit()
    {
        foreach (var request in new[]{new FlightRequest(FlightModes.MatchVelocity),new(FlightModes.KeepDistance,DistanceKm:5),
new(FlightModes.Follow,DistanceKm:5),new(FlightModes.Intercept,InterceptKind:"Fast"),new(FlightModes.Intercept,InterceptKind:"Match",DistanceKm:2)})
            Compare(Order("track", request) with { TargetObjectId = "OTHER" });
        CompareFlight(() => Contact(0, -80, playerSpeed: 4000, turn: 30), e => Send(e, Order("circle", new(FlightModes.OrbitObject, DistanceKm: 5, Clockwise: true)) with { TargetObjectId = "OTHER" }), 100, 5000);
    }

    [Fact]
    public void PendingDockAndRoute()
    {
        CompareFlight(() => Ep0055Us0014Tk0002Tests.Port(), e => Send(e, Ep0055Us0014Tk0002Tests.Auto), 0, 0);
        Compare(Order("route", new(FlightModes.Route, Points: [new(0, -10), new(0, -800)], LimitPercent: 60, PauseInZone: true, SlowOnArrival: true)));
        CompareFlight(() => Contact(), e => { Send(e, Go(0, -900)); Send(e, Order("pause", new(FlightModes.Pause, ExpectedId: "go"))); }, 100, 5000);
    }

    [Fact]
    public void RestoreOrderEngine()
    {
        CompareFlight(() => Contact(0, 300, 500, turn: 45), e => { Send(e, Go(0, -9000)); Send(e, Order("away", new(FlightModes.Escape)) with { TargetObjectId = "OTHER" }); }, 5017, 11000);
        CompareFlight(() => Contact(0, -300, 500, turn: 45), e => Send(e, Order("follow", new(FlightModes.Route, Points: [new(0, -50), new(null, null, "OTHER")], FinalMode: FlightFinal.Follow, DistanceKm: 4))), 237, 10000);
    }
}
