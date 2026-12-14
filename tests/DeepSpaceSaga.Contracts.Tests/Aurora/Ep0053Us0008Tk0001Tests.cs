using System.Text.Json;

namespace DeepSpaceSaga.Contracts.Tests;

public sealed class Ep0053Us0008Tk0001Tests
{
    [Fact]
    public void ObjectsAcceptance()
    {
        AuroraSurvey survey = new([new("planet", AuroraBodyKind.Earthlike, 20, 30, SurveySource.ShipSurvey)],
            new("local", 10000, 20000, SurveySource.FleetBeacon), new("SPC-0002", 10000, 9360, SurveySource.StationEmission));
        var restored = JsonSerializer.Deserialize<AuroraSurvey>(JsonSerializer.Serialize(survey))!;
        Assert.Equal(survey.LocalBeacon, restored.LocalBeacon);
        Assert.NotEqual(restored.LocalBeacon.Id, restored.StationSignal.Id);
        Assert.Equal(survey.StationSignal, restored.StationSignal);
        Assert.Equal(survey.RevealedBodies.Single(), Assert.Single(restored.RevealedBodies));
    }
}
