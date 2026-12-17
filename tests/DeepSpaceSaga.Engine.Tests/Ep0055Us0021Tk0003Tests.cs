using DeepSpaceSaga.Contracts;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0001Tk0003Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0005Tk0002Tests;
using static DeepSpaceSaga.Engine.Tests.Ep0055Us0006Tk0002Tests;
using static DeepSpaceSaga.Motion.FlightEstimatePlan;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0055Us0021Tk0003Tests
{
    [Fact]
    public void RescueBalance()
    {
        using var game = ChapterFlow.Start(); ChapterFlow.Fly(game);
        var initial = game.CaptureSnapshot().FlightFuel!;
        Assert.Equal(125, initial.FreeKg); Assert.Equal(200, initial.BoundaryKm);
        var q = Quote(initial, new Leg(864, 864000));
        var arrival = game.CaptureSaveStateForTests(259200000, SimulationSpeed.Speed0, 864000).GameState.ScenarioContext!;
        Assert.Equal(q.FreeAfterKg, arrival.ArrivalFuelKg);
        Assert.Equal(q.MotionMs, arrival.ArrivalMotionMs);
        Assert.Equal(q.CalendarMs, arrival.ArrivalCalendarMs);
    }

    [Fact]
    public void QuoteIsReadOnly()
    {
        using var game = new SimulationEngine(VoyageFuelLifecycleTests.NumericRegistry());
        game.LoadScenario(VoyageLifecycleTests.DockedScenario());
        AuthoritativeSnapshot View() => game.CaptureSnapshotForTests(0, SimulationSpeed.Speed0, 0);
        var destination = View().Voyage!.RouteOptions.First(o => o.IsAvailable).DestinationStationObjectId;
        game.ReceiveCommand(VoyageLifecycleTests.Undock("reserved", destination));
        var view = View(); var basis = view.FlightFuel!;
        Assert.NotNull(basis.VoyageId);
        Assert.Equal(view.ActiveVoyage!.ReservedFuelKg, basis.ReservedKg);
        var leg = new Leg((double)basis.CoveredKm!.Value, 5000, basis.VoyageId);
        var quote = Quote(basis, leg);
        Assert.Equal(basis.FreeKg, quote.FreeAfterKg);
        Assert.Equal(quote, Quote(View().FlightFuel, leg));
        var saved = game.CaptureSaveStateForTests(0, SimulationSpeed.Speed0, 0);
        game.LoadScenario(saved, true);
        Assert.Equal(basis, View().FlightFuel);
    }

    [Fact]
    public void UnsupportedCost()
    {
        using var game = Contact();
        var fuel = game.CaptureSnapshot().FlightFuel!;
        Assert.Equal("unknown_fuel", fuel.Reason);
        Assert.Null(Quote(fuel, new Leg(12, 1000)).CostKg);
    }
}
