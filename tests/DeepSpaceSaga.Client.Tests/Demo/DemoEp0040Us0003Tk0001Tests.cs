using DeepSpaceSaga.Client.UI.Demo;
using DeepSpaceSaga.Client.UI.Screens.Contracts;
using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;
using SkiaSharp;
using static DeepSpaceSaga.Client.Tests.Demo.DemoEp0037Us0001Tk0001Tests;

namespace DeepSpaceSaga.Client.Tests.Demo;

public sealed class DemoEp0040Us0003Tk0001Tests
{
    [Theory]
    [InlineData("English")]
    [InlineData("Russian")]
    public void HintsOff_JournalRemainsAvailable_AndLoad_ResumesWithoutTutorialReset(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        using var engine = StartDemo();
        AtDock(engine, Start);
        var camp = engine.CaptureSnapshot().DemoCampaign!;
        var jobs = camp.Transport!.StationJobs!;
        var offer = jobs.Offers.First(o => o.OriginStationId == Start && StationJobTypes.CarriesPassengers(o.Type)
            && StationJobReasons.AcceptBlocker(jobs, o.Id) is null);
        Assert.True(engine.ExecuteDemoCampaign(new AcceptJobOfferCommand("board", camp.Revision, offer.Id)).Applied);
        engine.ReceiveCommand(new("leave", 1, Ship, "MOD-PLAYER-BRIDGE-01", NavigationComputerCommandTypes.Undock,
            TargetObjectId: offer.DestinationStationId));
        var flying = engine.CaptureSnapshot();
        Assert.Equal(CommandResultStatus.Executed, flying.CommandResults.Single(r => r.CommandId == "leave").Status);
        Assert.False(flying.Objects.Single(o => o.ObjectId == Ship).IsDocked);
        var step = Assert.IsType<VoyageGuidanceStep>(FirstVoyageGuidance.Select(flying.DemoCampaign, true));
        Assert.Equal("approach", step.Trigger);
        var journal = new ContractsScreen(campaign: () => engine.CaptureSnapshot().DemoCampaign, hintsEnabled: false);
        string duty = Assert.Single(journal.JobsView.Journal);
        var saved = ScenarioLoader.LoadFromJson(ScenarioLoader.Serialize(engine.CaptureSaveState()), true, true);
        using var restored = StartDemo();
        restored.LoadScenario(saved, true);
        var loaded = restored.CaptureSnapshot();
        Assert.False(loaded.Objects.Single(o => o.ObjectId == Ship).IsDocked);
        Assert.Empty(FirstVoyageGuidance.Lines(loaded.DemoCampaign, false, id => id));
        var reopened = new ContractsScreen(campaign: () => loaded.DemoCampaign, hintsEnabled: false);
        Assert.Equal(duty, Assert.Single(reopened.JobsView.Journal));
        Assert.Equal(step, FirstVoyageGuidance.Select(loaded.DemoCampaign, true));
    }

    [Theory]
    [InlineData("English")]
    [InlineData("Russian")]
    public void FinalGoal_IsReachableFromJournal(string language)
    {
        using var locale = Localization.UseLocaleForTests(language);
        using var engine = StartDemo();
        var campaign = engine.CaptureSnapshot().DemoCampaign! with
        {
            Story = new() { Captain = new("rook", Mining, "tancred", 10, "Demo.Captain.Brief", false, null) }
        };
        var journal = new ContractsScreen(campaign: () => campaign, hintsEnabled: false);
        using var image = new SKBitmap(1280, 720);
        using var canvas = new SKCanvas(image);
        journal.Render(canvas, image.Width, image.Height);
        Assert.False(journal.CaptainSignalBounds.IsEmpty);
        Assert.Null(FirstVoyageGuidance.Select(campaign, true));
    }
}
