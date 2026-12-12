using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Client.UI.DebugConsole;
using DeepSpaceSaga.Client.UI.Screens.TacticalBattle;
namespace DeepSpaceSaga.Client.Tests;

public sealed class Ep0051Us0007Tk0002Tests
{
    [Fact]
    public void ChooseDebugWithoutHijack()
    {

        var slot = new SaveSlotInfo("manual", "manual", DateTime.UtcNow); var debug = SlotKey.Mark("aurora", slot);
        Assert.NotEqual(slot.SlotId, debug.SlotId); Assert.Contains("Отладка • aurora", debug.DisplayName);
        Assert.Null(SlotKey.Read(slot.SlotId).Scenario);
        Assert.Throws<InvalidDataException>(() => SlotKey.Read("@debug/../aurora/test"));
        if (PublicDemoProfile.Enabled) { Assert.Throws<InvalidDataException>(() => SlotKey.Read(debug.SlotId)); return; }
        Assert.Equal("aurora", SlotKey.Read(debug.SlotId).Scenario);
        Assert.Equal("manual", SlotKey.Read(debug.SlotId).Id);
        Assert.Equal(SaveSlots.Quicksave, SlotKey.Read(new SlotKey("aurora", SaveSlots.Quicksave).Encode()).Id);
        Assert.True(DeepSpaceSaga.Engine.LocalClient.SaveSlotNaming.Service("..campaign-rescue"));
    }
}
