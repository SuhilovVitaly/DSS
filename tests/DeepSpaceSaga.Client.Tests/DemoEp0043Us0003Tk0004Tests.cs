using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine;

namespace DeepSpaceSaga.Client.Tests;

public class DemoEp0043Us0003Tk0004Tests
{
    [Fact]
    public void FreshDemoOpeningHasAtLeastOneFreeCabin()
    {
        string client = Path.Combine(TestPaths.Repository, "src", "DeepSpaceSaga.Client");
        using var engine = SimulationEngine.CreateFromScenarioFile(Path.Combine(client, "Settings.json"),
            Path.Combine(client, "Scenarios/Demo/scenario.json"));
        foreach (string choice in new[] { "continue", "sound-alarm", "enter-battle" })
        {
            var previous = engine.CaptureSnapshot().ActiveDialogue!;
            engine.ReceiveDialogueCommand(new(choice, DialogueAction.Choose, previous.InstanceId, previous.Revision, choice));
        }
        var snapshot = engine.CaptureSnapshot();
        Assert.Equal(DemoOpeningPhase.ReadyForAmbush, snapshot.DemoCampaign!.Opening!.Phase);
        Assert.True(snapshot.CarrierOperations!.CabinReservation!.FreeCabins >= 1);
    }
}
