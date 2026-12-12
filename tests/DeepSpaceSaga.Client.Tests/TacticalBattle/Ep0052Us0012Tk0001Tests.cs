using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
namespace DeepSpaceSaga.Client.Tests.TacticalBattle;

[Collection("InterfaceLog")]
public class Ep0052Us0012Tk0001Tests
{
    [Theory]
    [InlineData("Russian", "Носитель")]
    [InlineData("English", "Carrier")]
    public void ApproachLocales(string locale, string risk)
    {
        using var scope = Localization.UseLocaleForTests(locale);
        Assert.Contains(risk, BattleFormat.Localize("Approach.CarrierRisk"));
        foreach (var key in new[] { "Start", "Stop", "Waiting", "Ready", "ManualPlan", "ReturnActive", "TrackingActive", "Stopped" })
        {
            var label = BattleFormat.Localize("Approach." + key);
            Assert.NotEmpty(label);
            Assert.DoesNotContain("Approach.", label);
        }
    }
    [Fact]
    public void NoSkip()
    {
        using var locale = Localization.UseLocaleForTests("Russian");
        Assert.Equal("Сближение", BattleFormat.Localize("Approach.Start"));
        Assert.Equal("Ход отправлен", BattleFormat.Localize("Approach.Waiting"));
    }
}
