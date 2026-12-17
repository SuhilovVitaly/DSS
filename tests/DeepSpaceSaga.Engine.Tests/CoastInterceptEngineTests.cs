using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Motion;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class CoastInterceptEngineTests
{
    [Fact]
    public void NewOrderFollowsPreviewThroughTurnSaveAndContact()
    {
        using var engine = Contact(-242, 176, 600, 225, 1500);
        var request = new FlightRequest(FlightModes.Intercept, InterceptKind: FlightRequest.CoastIntercept);
        var before = engine.CaptureSnapshot();
        var target = before.Objects.Single(o => o.ObjectId == "OTHER");
        var frame = new FlightFrame(new("fast", before.Objects[0].ObjectId, "engine", request, "OTHER"),
            before.Objects[0], target, 1, 1, 4, 4, 0, 0);
        var hit = MeetingPlan.Forecast(frame).Hit!.Value;
        var issued = Send(engine, Order("fast", request) with { TargetObjectId = "OTHER" });
        Assert.Equal(hit.Ms, issued.Flight!.MeetingMs);
        Assert.Equal(FlightRequest.CoastIntercept, issued.Flight.Request.InterceptKind);
        foreach (long time in new long[] { 1000, 11000, hit.Ms })
        {
            var world = At(engine, time);
            var ship = world.Objects[0];
            var expected = MeetingPlan.Step(frame with { DeltaMs = time }).Ship;
            Assert.Equal(1.5, ship.SpeedKmS, 8);
            Assert.Equal(expected.X, ship.X, 5);
            Assert.Equal(expected.Y, ship.Y, 5);
            if (time == 11000) engine.LoadScenario(engine.CaptureSaveStateForTests(time * 300, SimulationSpeed.Speed1, time), isSave: true);
            if (time == hit.Ms) Assert.Equal(FlightStatus.Completed, world.Flight!.Status);
        }
    }
}
