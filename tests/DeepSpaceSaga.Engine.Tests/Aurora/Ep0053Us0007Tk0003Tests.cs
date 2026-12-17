using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Engine.Tests;

public sealed class Ep0053Us0007Tk0003Tests
{
    [Fact]
    public void ConfirmAcceptance()
    {
        foreach (var role in Enum.GetValues<FleetSpecialty>())
        {
            using var game = ChapterFlow.Start();
            var form = ChapterFlow.Form(game);
            var profile = form.Profile with { Specialty = role, FirstName = "Marek", LastName = "Havel", Age = role == FleetSpecialty.Engineer ? 18 : 60 };
            foreach (var invalid in new[] { profile with { FirstName = " " }, profile with { Age = 17 }, profile with { Age = 61 },
                profile with { PortraitId = "outside" }, profile with { LastName = "Hi\n" }, profile with { LastName = new string('x', 33) } })
                Assert.False(game.ExecuteDemoCampaign(form with { CommandId = Guid.NewGuid().ToString(), Profile = invalid }).Applied);
            var accept = form with { Profile = profile };
            var receipts = new DemoCampaignResponse[2];
            Parallel.For(0, 2, i => receipts[i] = game.ExecuteDemoCampaign(accept with { CommandId = "same" + i }));
            Assert.Single(receipts, r => r.Applied);
            AuroraFlow.Reload(game);
            var snapshot = game.CaptureSnapshot();
            Assert.Equal(profile, snapshot.DemoCampaign!.Lieutenant);
            Assert.Equal("course", snapshot.ActiveDialogue!.CurrentNodeId);
            Assert.Equal(SimulationEngine.LieutenantId, snapshot.ActiveDialogue.Frame!.ParticipantId);
            Assert.Equal(profile.PortraitId, snapshot.ActiveDialogue.Frame.Portrait);
            Assert.Equal(125, snapshot.RescueShuttle!.FuelKg);
            Assert.False(game.ExecuteDemoCampaign(accept with { ExpectedRevision = snapshot.DemoCampaign.Revision }).Applied);
        }
    }
}
