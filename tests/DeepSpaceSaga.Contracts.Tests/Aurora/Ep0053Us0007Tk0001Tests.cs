using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0053Us0007Tk0001Tests
{
    [Fact]
    public void IdentityAcceptance()
    {
        DemoCampaignSnapshot empty = new(0, 0) { LieutenantOptions = new(18, 60, ["a"]) };
        Assert.Null(empty.Lieutenant);
        foreach (var job in Enum.GetValues<FleetSpecialty>())
        {
            LieutenantProfile profile = new("Ева", "Ли", 18, "a", job);
            ConfirmLieutenantCommand command = new("create", 2, "scene", 1, profile);
            Assert.Equal(command, JsonSerializer.Deserialize<ConfirmLieutenantCommand>(JsonSerializer.Serialize(command)));
            var data = JsonSerializer.Serialize(empty with { Lieutenant = profile });
            var copy = JsonSerializer.Deserialize<DemoCampaignSnapshot>(data)!;
            Assert.Equal(profile, copy.Lieutenant);
            Assert.Equal("a", Assert.Single(copy.LieutenantOptions!.Portraits));
        }
    }
}
