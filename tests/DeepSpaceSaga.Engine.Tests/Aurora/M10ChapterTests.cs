using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.Scenario;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class M10ChapterTests
{
    private const string Captain = "Images/Persons/M11/Whole/Marek_Havel/IVORYFLIGHT/portrait/indifference.png";

    [Fact]
    public void CaptainAppearsInAmbushAndInterrogation()
    {
        using var game = ChapterFlow.Start();
        foreach (var choice in new[] { "enter", "scan", "hail", "report" }) ChapterFlow.Choose(game, choice);
        Assert.Equal(Captain, game.CaptureSnapshot().ActiveDialogue!.Frame!.Portrait);
        using var battle = ChapterFlow.Start();
        ChapterFlow.Interrogate(battle);
        Assert.Equal(Captain, battle.CaptureSnapshot().ActiveDialogue!.Frame!.Portrait);
        AuroraFlow.Reload(battle);
        Assert.Equal(Captain, battle.CaptureSnapshot().ActiveDialogue!.Frame!.Portrait);
    }

    [Fact]
    public void OriginalCaptainIsAcceptedOnlyWhenRestoringAnOldProfile()
    {
        using var game = ChapterFlow.Start();
        var command = ChapterFlow.Form(game);
        Assert.False(game.ExecuteDemoCampaign(command with
        {
            CommandId = "legacy",
            Profile = command.Profile with { PortraitId = CharacterPortraits.LegacyCaptain }
        }).Applied);
        Assert.True(game.ExecuteDemoCampaign(command with { Profile = command.Profile with { PortraitId = Captain } }).Applied);
        var previous = ScenarioLoader.Serialize(game.CaptureSaveState()).Replace(Captain, CharacterPortraits.LegacyCaptain);
        game.LoadScenario(ScenarioLoader.LoadFromJson(previous, true, true), true);
        Assert.Equal(CharacterPortraits.LegacyCaptain, game.CaptureSnapshot().DemoCampaign!.Lieutenant!.PortraitId);
    }

    [Theory]
    [InlineData("M10", "M11", "Luca_Bellini")]
    [InlineData("W10", "W11", "Vera_Lisova")]
    public void RestoringPreviousEditionKeepsExactPortrait(string old, string current, string person)
    {
        using var game = ChapterFlow.Start();
        var command = ChapterFlow.Form(game);
        string id = $"Images/Persons/{current}/Whole/{person}/IVORYFLIGHT/portrait/indifference.png";
        string prior = id.Replace(current, old);
        Assert.False(game.ExecuteDemoCampaign(command with
        {
            CommandId = "old-edition",
            Profile = command.Profile with { PortraitId = prior }
        }).Applied);
        Assert.True(game.ExecuteDemoCampaign(command with { Profile = command.Profile with { PortraitId = id } }).Applied);
        var previous = ScenarioLoader.Serialize(game.CaptureSaveState()).Replace(id, prior);
        game.LoadScenario(ScenarioLoader.LoadFromJson(previous, true, true), true);
        Assert.Equal(prior, game.CaptureSnapshot().DemoCampaign!.Lieutenant!.PortraitId);
    }

    [Theory]
    [InlineData("Marek_Havel")]
    [InlineData("Luca_Bellini")]
    [InlineData("Owen_Bennett")]
    [InlineData("Etienne_Morel")]
    [InlineData("Erik_Solberg")]
    [InlineData("Vera_Lisova", "W11", "Female")]
    [InlineData("Ada_Ferrer", "W11", "Female")]
    [InlineData("Astrid_Lind", "W11", "Female")]
    public void ChoiceSurvivesHandoverAndReload(string person, string edition = "M11", string gender = "Male")
    {
        using var game = ChapterFlow.Start();
        var command = ChapterFlow.Form(game);
        string id = Captain.Replace("Marek_Havel", person).Replace("/M11/", $"/{edition}/");
        var response = game.ExecuteDemoCampaign(command with { Profile = command.Profile with { PortraitId = id } });
        Assert.True(response.Applied, response.Reason);
        Assert.Equal(id, game.CaptureSnapshot().ActiveDialogue!.Frame!.Portrait);
        AuroraFlow.Reload(game);
        var snapshot = game.CaptureSnapshot();
        Assert.Equal(id, snapshot.DemoCampaign!.Lieutenant!.PortraitId);
        Assert.Equal(id, snapshot.ActiveDialogue!.Frame!.Portrait);
        var ship = game.CaptureSaveState().GameState.SpaceObjects.Single(o => o.ObjectId == snapshot.PlayerShipObjectId);
        Assert.Equal(id, ship.CaptainPortraitImage);
        var leader = Assert.Single(ship.Crew!);
        Assert.Equal("CHR-AURORA-LIEUTENANT", leader.CrewId);
        Assert.Equal(gender, leader.Gender);
        Assert.Equal(id, leader.PortraitAssetId);
    }
}
