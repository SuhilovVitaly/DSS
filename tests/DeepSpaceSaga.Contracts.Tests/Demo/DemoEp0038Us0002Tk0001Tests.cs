using System.Text.Json;
using DeepSpaceSaga.Contracts;

namespace DeepSpaceSaga.Contracts.Tests.Demo;

public sealed class DemoEp0038Us0002Tk0001Tests
{
    [Fact]
    public void Payload_RoundTrips()
    {
        var command = new ChooseSpecializationCommand("identity", 6, "p", "navigator");
        Assert.Equal(command, JsonSerializer.Deserialize<ChooseSpecializationCommand>(JsonSerializer.Serialize(command)));
        var data = new PilotPromotionSnapshot("p", 1, new(50, 52), new(55, 52), [new("navigator", new(55, 57))], null, null);
        var copy = JsonSerializer.Deserialize<PilotPromotionSnapshot>(JsonSerializer.Serialize(data))!;
        Assert.Equal(data.AfterSkills, copy.AfterSkills);
        Assert.Equal(data.Choices[0], Assert.Single(copy.Choices));
    }

    [Fact]
    public void LegacyPayload_UsesSafeDefaults() => Assert.Empty(JsonSerializer.Deserialize<DemoProgressionSnapshot>("{}")!.Promotions);

    [Fact]
    public void ReasonCodes_AreStable() => Assert.Equal("promotion_already_chosen", PilotPromotionReasons.AlreadyChosen);
}
