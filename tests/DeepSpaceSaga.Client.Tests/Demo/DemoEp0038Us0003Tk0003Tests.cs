using DeepSpaceSaga.Client.UI.Screens.Ship;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;
using DeepSpaceSaga.Engine.TacticalBattle;
using SkiaSharp;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0038Us0003Tk0003Tests
{
    [Fact]
    public void EmptyAndConfirmedMemorial_RenderWithoutSubmittingOnReopen()
    {
        using var locale = Localization.UseLocaleForTests("English");
        using var engine = DemoEp0038Us0002Tk0003Tests.WithPilot(out var id);
        var snapshot = engine.CaptureSnapshot();
        var person = snapshot.CarrierOperations!.Crew.Single(c => c.Id == id);
        using var bitmap = new SKBitmap(1920, 1080);
        using var canvas = new SKCanvas(bitmap);
        ShipScreen Open() => new(ShipViewModel.From(engine.CaptureSnapshot().CarrierOperations), 0, null,
            campaign: () => engine.CaptureSnapshot().DemoCampaign, service: (_, _) => throw new InvalidOperationException("Read-only history"));
        void Click(ShipScreen screen, int x, int y)
        {
            screen.Render(canvas, 1920, 1080);
            screen.OnMouseDown(ShipLayout.PanelLeft(1920) + x, ShipLayout.PanelTop(1080) + y);
            screen.Render(canvas, 1920, 1080);
        }
        var view = Open();
        Click(view, 640, 105);
        Click(view, 1268, 175);
        Assert.Contains("No crew losses recorded.", view.PilotLines);
        Assert.True(engine.ExecuteDemoCampaign(new ChooseSpecializationCommand("choice", snapshot.DemoCampaign!.Revision, id, "navigator")).Applied);
        engine.SetSpeed(SimulationSpeed.Speed0);
        var result = engine.StartTacticalBattle(new("fight", 1, "initial")
        { SourceShipId = snapshot.CarrierOperations.ShipId, ExpectedCarrierRevision = engine.CaptureSnapshot().CarrierOperations!.Revision });
        Assert.True(result.Accepted, result.Code.ToString());
        engine.TacticalBattleSessionForTests!.Battle.Drones.Single(d => d.PilotId == id).Status = TacticalDroneStatus.Destroyed;
        engine.ExitTacticalBattle(new("leave", result.State!.BattleId));
        var revision = engine.CaptureSnapshot().DemoCampaign!.Revision;
        var reopened = Open();
        Click(reopened, 640, 105);
        Assert.NotEqual(id, reopened.SelectedPilotId);
        Click(reopened, 1268, 175);
        Assert.Equal(person.DisplayName, Assert.Single(reopened.PilotLines));
        Assert.Contains("Killed when the drone was destroyed", reopened.CrewHistoryLines);
        Assert.Contains("XP 50 · rank 2", reopened.CrewHistoryLines);
        Assert.Contains("Specialization · Navigator", reopened.CrewHistoryLines);
        Click(reopened, 1100, 175);
        Assert.NotEqual(id, reopened.SelectedPilotId);
        Assert.Equal(revision, engine.CaptureSnapshot().DemoCampaign!.Revision);
    }
}
