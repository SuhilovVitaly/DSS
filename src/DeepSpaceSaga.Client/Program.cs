using DeepSpaceSaga.Contracts;
using DeepSpaceSaga.Engine.LocalClient;
using DeepSpaceSaga.Client.UI;
using DeepSpaceSaga.Client.UI.Screens.MainMenu;
using DeepSpaceSaga.Client.UI.Screens.ScenarioSelect;

namespace DeepSpaceSaga.Client;

public static class Program
{
    public static void Main(string[] args)
    {
        if (args is ["--verify-demo-profile", var output])
        {
            PublicDemoProfile.VerifyInstallation(output).GetAwaiter().GetResult();
            return;
        }
        if (PublicDemoProfile.Enabled)
        {
            PublicDemoProfile.Prepare(AppContext.BaseDirectory, PublicDemoProfile.Root);
            Localization.ApplyLanguage(Localization.ReadLanguageSetting(PublicDemoProfile.Settings));
        }
        // TEMP DIAG — startup timing investigation, remove once resolved.
        var startupStopwatch = System.Diagnostics.Stopwatch.StartNew();
        using (var proc = System.Diagnostics.Process.GetCurrentProcess())
        {
            var beforeMain = DateTime.Now - proc.StartTime;
            InterfaceLog.Write(
                $"STARTUP DIAG: OS process start to Main() entry — {beforeMain.TotalMilliseconds:F0} ms (.NET host/runtime init)");
        }

        var factory = new LocalGameSessionFactory();
        bool offersChoice = factory.OffersScenarioChoice;
        if (offersChoice) _ = ScenarioSelectScreen.LoadAsync(factory);

        try
        {
            if (!PublicDemoProfile.Enabled) WriteDebugTuningDefaults(Path.Combine(AppContext.BaseDirectory, "Settings.json"),
                Path.Combine(AppContext.BaseDirectory, "DebugTuning"));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            InterfaceLog.Write("Debug tuning catalog reference export failed: " + error.Message);
        }

        var mainMenu = new MainMenuScreen(factory.IsDemoProfile, offersChoice);

        using var window = new SkiaWindow(mainMenu, factory, startupStopwatch);
        window.Run();
    }

    internal static void WriteDebugTuningDefaults(string settingsPath, string directory) =>
        DebugTuningFileWriter.WriteDefaults(directory, LocalGameSessionConnection.LoadDebugTuningDefaults(settingsPath));

    internal sealed class LocalGameSessionFactory : IGameSessionFactory
    {
        public DemoDebugSettings ConfigurePirateSquadChance(int? percent = null) =>
            LocalGameSessionConnection.ConfigurePirateSquadChance(percent);
        public DemoDebugSettings ConfigureFogOfWar(bool? enabled = null) =>
            LocalGameSessionConnection.ConfigureFogOfWar(enabled);
        public bool OffersScenarioChoice => !PublicDemoProfile.Enabled && IsDemoProfile;
        public bool IsDemoProfile => PublicDemoProfile.Enabled || UI.Demo.DemoStartPresentation.IsDemoProfile(SettingsPath);
        public SaveSlotInfo? GetLatestValidSave() => SaveSlotRepository.GetLatestValidSlot(SaveDirectory, SettingsPath, ValidateResources);
        internal static void ValidateResources(ScenarioResourcesView view)
        {
            using var candidate = new ScenarioResources(view);
        }
        // The only place that knows about Saves/ on disk (mirrors Settings.json).
        private static string SettingsPath => PublicDemoProfile.ContentSettings(AppContext.BaseDirectory);
        private static string SaveDirectory => Path.Combine(PublicDemoProfile.Root, "Saves");
        private static string ScenariosDirectory => Path.Combine(AppContext.BaseDirectory, "Scenarios");
        private static string DebugTuningPath => PublicDemoProfile.Enabled ? "" : Path.Combine(AppContext.BaseDirectory, "DebugTuning", "debug-tuning.json");
        private static string QuickSavePath =>
            Path.Combine(SaveDirectory, SaveSlotNaming.ToFileName(SaveSlots.Quicksave));

        public IGameSessionConnection CreateSession()
        {
            if (IsDemoProfile) return CreateSessionFromScenario(PublicDemoProfile.StartPath(AppContext.BaseDirectory, PublicDemoProfile.Enabled));
            return LocalGameSessionConnection.CreateFromSettingsFile(SettingsPath, SaveDirectory, DebugTuningPath, InterfaceLog.Write, enableScenarioDebug: !PublicDemoProfile.Enabled);
        }

        public IGameSessionConnection CreateSessionFromScenario(string scenarioPath)
        {
            if (PublicDemoProfile.Enabled && !string.Equals(Path.GetFullPath(scenarioPath),
                Path.GetFullPath(Path.Combine(ScenariosDirectory, "Demo", "scenario.json")), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("This scenario is unavailable in the public demo.");
            if (IsDemoProfile)
            {
                string requested = Path.GetFullPath(scenarioPath);
                string id = PublicDemoProfile.IsManeuverScenario(requested) ? ScenarioRepository.ManeuverScenarioId :
                    string.Equals(requested, PublicDemoProfile.StartPath(AppContext.BaseDirectory, true), StringComparison.OrdinalIgnoreCase)
                        ? "demo" : "aurora";
                if (id == "aurora" && !string.Equals(requested, PublicDemoProfile.StartPath(AppContext.BaseDirectory, false), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("This scenario is not available in the working profile.");
                var owner = ScenarioRepository.ResolvePlayableScenario(ScenariosDirectory, id);
                if (!string.Equals(owner, Path.GetFullPath(scenarioPath), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Scenario owner mismatch.");
            }
            return LocalGameSessionConnection.CreateFromScenarioFile(SettingsPath, scenarioPath, SaveDirectory, DebugTuningPath, InterfaceLog.Write, enableScenarioDebug: !PublicDemoProfile.Enabled);
        }

        private readonly WorkingScenarioCatalog _catalog = new(ScenariosDirectory);

        public ScenarioInfo[] ListScenarios()
        {
            if (PublicDemoProfile.Enabled) return [];
            return OffersScenarioChoice ? _catalog.List() : ScenarioRepository.ListScenarios(ScenariosDirectory);
        }

        public string? GetTutorialScenarioPath()
        {
            if (IsDemoProfile) return PublicDemoProfile.StartPath(AppContext.BaseDirectory, PublicDemoProfile.Enabled);
            return ScenarioRepository.FindTutorialScenarioPath(ScenariosDirectory);
        }

        public IGameSessionConnection CreateSessionFromSave(string slotId)
        {
            if (SlotKey.Read(slotId) is { Scenario: { } id, Id: var slot }) return LocalGameSessionConnection.OpenDebug(SettingsPath, SaveDirectory, id, slot);
            string savePath = Path.Combine(SaveDirectory, SaveSlotNaming.ToFileName(slotId));
            var connection = LocalGameSessionConnection.CreateFromSaveFile(SettingsPath, savePath, SaveDirectory, DebugTuningPath, InterfaceLog.Write, enableScenarioDebug: !PublicDemoProfile.Enabled);

            // A missing masterSeed here means a legacy save predating it — the engine
            // already generated and is using a fresh one; this is only about surfacing the
            // warning requirements §15 calls for (New Game's own missing-masterSeed case is
            // expected and never reaches this method).
            if (connection.MasterSeedWasMissingOnLoad)
            {
                InterfaceLog.Write(
                    $"Load: save file '{slotId}' had no masterSeed (legacy save) — generated and will save a new one.");
            }

            return connection;
        }

        public bool HasQuickSave()
        {
            return File.Exists(QuickSavePath);
        }

        public SaveSlotInfo[] ListSaveSlots()
        {
            var normal = SaveSlotRepository.ListSlots(SaveDirectory);
            return PublicDemoProfile.Enabled ? normal : normal.Concat(SaveSlotRepository.DebugSlots(SaveDirectory).Select(s => SlotKey.Mark(s.Scenario, s.Slot))).OrderByDescending(s => s.SavedAtUtc).ToArray();
        }

        public bool HasAnySaveSlot()
        {
            return SaveSlotRepository.HasAnySlot(SaveDirectory);
        }

        public void DeleteSaveSlot(string slotId)
        {
            if (SlotKey.Read(slotId) is { Scenario: { } id, Id: var slot })
            {
                if (slot != SaveSlots.Quicksave) File.Delete(SaveSlotRepository.DebugPath(SaveDirectory, id, slot));
                return;
            }
            SaveSlotRepository.DeleteSlot(SaveDirectory, slotId);
        }
    }
}
