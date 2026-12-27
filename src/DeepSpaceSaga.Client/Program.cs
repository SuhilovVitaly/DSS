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
        if (args.Any(arg => arg.StartsWith("--verify", StringComparison.OrdinalIgnoreCase)))
        {
            if (!TryVerify(args)) Environment.ExitCode = 1;
            return;
        }
        if (PublicDemoProfile.Enabled)
        {
            try
            {
                if (PublicDemoProfile.IsAlpha) PublicDemoProfile.PrepareAlpha(AppContext.BaseDirectory, PublicDemoProfile.Root);
                else PublicDemoProfile.Prepare(AppContext.BaseDirectory, PublicDemoProfile.Root);
                Localization.ApplyLanguage(Localization.ReadLanguageSetting(PublicDemoProfile.Settings));
            }
            catch (Exception ex) when (PublicDemoProfile.IsAlpha && ex is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException or NotSupportedException)
            {
                Console.Error.WriteLine($"Aurora α — невозможно записать профиль / cannot write profile: {ex.Message}");
                Environment.ExitCode = 1;
                return;
            }
        }
        var startupStopwatch = Environment.GetEnvironmentVariable("DSS_STARTUP_DIAG") == "1"
            ? System.Diagnostics.Stopwatch.StartNew() : null;
        if (startupStopwatch != null)
        {
            using var proc = System.Diagnostics.Process.GetCurrentProcess();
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

    internal static bool TryVerify(string[] args)
    {
        try
        {
            if (!PublicDemoProfile.Enabled) return false;
            if (PublicDemoProfile.IsAlpha)
            {
                if (args is not ["--verify-aurora-alpha", var profile]) return false;
                PublicDemoProfile.VerifyAlpha(AppContext.BaseDirectory, profile, isolatedProcess: true).GetAwaiter().GetResult();
            }
            else
            {
                if (args is not ["--verify-demo-profile", var output]) return false;
                PublicDemoProfile.VerifyInstallation(output).GetAwaiter().GetResult();
            }
            return true;
        }
        catch (Exception error) when (error is not OutOfMemoryException)
        {
            Console.Error.WriteLine(error.Message);
            return false;
        }
    }

    internal static void WriteDebugTuningDefaults(string settingsPath, string directory) =>
        DebugTuningFileWriter.WriteDefaults(directory, LocalGameSessionConnection.LoadDebugTuningDefaults(settingsPath));

    internal sealed class LocalGameSessionFactory : IGameSessionFactory
    {
        private readonly string Install;
        private readonly string Profile;
        private readonly bool Alpha;
        private bool Restricted => PublicDemoProfile.Enabled || Alpha;
        private string StartPath => Alpha ? PublicDemoProfile.AlphaStart(Install) : PublicDemoProfile.StartPath(Install, Restricted);

        internal LocalGameSessionFactory() : this(AppContext.BaseDirectory, PublicDemoProfile.Root, PublicDemoProfile.IsAlpha) { }

        internal LocalGameSessionFactory(string install, string profile, bool alpha)
        {
            Install = install;
            Profile = profile;
            Alpha = PublicDemoProfile.IsAlpha || alpha;
            _catalog = new(ScenariosDirectory);
        }

        public DemoDebugSettings ConfigurePirateSquadChance(int? percent = null) =>
            LocalGameSessionConnection.ConfigurePirateSquadChance(percent);
        public DemoDebugSettings ConfigureFogOfWar(bool? enabled = null) =>
            LocalGameSessionConnection.ConfigureFogOfWar(enabled);
        public bool OffersScenarioChoice => !Restricted && IsDemoProfile;
        public bool IsDemoProfile => Restricted || UI.Demo.DemoStartPresentation.IsDemoProfile(SettingsPath);
        public SaveSlotInfo? GetLatestValidSave() => Alpha
            ? SelectAlphaSave().Slot
            : SaveSlotRepository.GetLatestValidSlot(SaveDirectory, SettingsPath, ValidateResources);

        internal AlphaContinueNotice SelectAlphaSave()
        {
            ScenarioView? owner = null;
            var slot = SaveSlotRepository.GetLatestOwnedSlot(SaveDirectory, SettingsPath, view =>
            {
                RequireAlpha(view.Owner);
                ValidateResources(view);
                owner = view.Owner;
            }, out bool skipped, out string? version);
            return new(slot, skipped, slot == null ? null : owner, version);
        }

        internal IGameSessionConnection OpenAlphaSave(AlphaContinueNotice choice)
        {
            if (!Alpha || choice.Slot is not { } slot) throw new InvalidDataException();
            string path = Path.Combine(SaveDirectory, SaveSlotNaming.ToFileName(slot.SlotId));
            using var stable = File.OpenRead(path);
            if (File.GetLastWriteTimeUtc(path) != slot.SavedAtUtc ||
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(stable)) != choice.Version)
                throw new InvalidDataException("Save changed after selection.");
            return CreateSessionFromSave(slot.SlotId);
        }

        internal static void ValidateResources(ScenarioResourcesView view)
        {
            using var candidate = new ScenarioResources(view);
        }
        // The only place that knows about Saves/ on disk (mirrors Settings.json).
        private string SettingsPath => PublicDemoProfile.ContentSettings(Install);
        private string SaveDirectory => Path.Combine(Profile, "Saves");
        private string ScenariosDirectory => Path.Combine(Install, "Scenarios");
        private string DebugTuningPath => Restricted ? "" : Path.Combine(Install, "DebugTuning", "debug-tuning.json");
        private string QuickSavePath =>
            Path.Combine(SaveDirectory, SaveSlotNaming.ToFileName(SaveSlots.Quicksave));

        public IGameSessionConnection CreateSession()
        {
            if (IsDemoProfile) return CreateSessionFromScenario(StartPath);
            return LocalGameSessionConnection.CreateFromSettingsFile(SettingsPath, SaveDirectory, DebugTuningPath, InterfaceLog.Write, enableScenarioDebug: PublicDemoProfile.DebugCommandsEnabled);
        }

        public IGameSessionConnection CreateSessionFromScenario(string scenarioPath)
        {
            if (Restricted && !string.Equals(Path.GetFullPath(scenarioPath),
                StartPath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("This scenario is unavailable in this build.");
            if (IsDemoProfile)
            {
                string requested = Path.GetFullPath(scenarioPath);
                string id = Alpha ? "aurora" : PublicDemoProfile.IsManeuverScenario(requested) ? ScenarioRepository.ManeuverScenarioId :
                    string.Equals(requested, PublicDemoProfile.StartPath(Install, true), StringComparison.OrdinalIgnoreCase)
                        ? "demo" : "aurora";
                if (!Alpha && id == "aurora" && !string.Equals(requested, PublicDemoProfile.StartPath(Install, false), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("This scenario is not available in the working profile.");
                var owner = ScenarioRepository.ResolvePlayableScenario(ScenariosDirectory, id);
                if (!string.Equals(owner, Path.GetFullPath(scenarioPath), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Scenario owner mismatch.");
            }
            var connection = LocalGameSessionConnection.CreateFromScenarioFile(SettingsPath, scenarioPath, SaveDirectory, DebugTuningPath, InterfaceLog.Write, enableScenarioDebug: PublicDemoProfile.DebugCommandsEnabled);
            return CheckOwner(connection);
        }

        private LocalGameSessionConnection CheckOwner(LocalGameSessionConnection connection)
        {
            try
            {
                if (Alpha) RequireAlpha(connection.ScenarioResources?.Owner);
                return connection;
            }
            catch
            {
                connection.DisposeAsync().AsTask().GetAwaiter().GetResult();
                throw;
            }
        }

        internal static void RequireAlpha(ScenarioView? owner)
        {
            if (owner is not { ScenarioId: "aurora", StoryVersion: 2 })
                throw new InvalidDataException("incompatible_save_version: expected Aurora chapter 2.");
        }

        private readonly WorkingScenarioCatalog _catalog;

        public ScenarioInfo[] ListScenarios()
        {
            if (Restricted) return [];
            return OffersScenarioChoice ? _catalog.List() : ScenarioRepository.ListScenarios(ScenariosDirectory);
        }

        public string? GetTutorialScenarioPath()
        {
            if (IsDemoProfile) return StartPath;
            return ScenarioRepository.FindTutorialScenarioPath(ScenariosDirectory);
        }

        private void GuardSlot(string slotId)
        {
            if (Restricted && slotId.StartsWith("@debug/", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Debug slots are unavailable in this build.");
        }

        public IGameSessionConnection CreateSessionFromSave(string slotId)
        {
            GuardSlot(slotId);
            if (SlotKey.Read(slotId) is { Scenario: { } id, Id: var slot }) return LocalGameSessionConnection.OpenDebug(SettingsPath, SaveDirectory, id, slot);
            string savePath = Path.Combine(SaveDirectory, SaveSlotNaming.ToFileName(slotId));
            var connection = LocalGameSessionConnection.CreateFromSaveFile(SettingsPath, savePath, SaveDirectory, DebugTuningPath, InterfaceLog.Write, enableScenarioDebug: PublicDemoProfile.DebugCommandsEnabled);

            CheckOwner(connection);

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
            return Restricted ? normal : normal.Concat(SaveSlotRepository.DebugSlots(SaveDirectory).Select(s => SlotKey.Mark(s.Scenario, s.Slot))).OrderByDescending(s => s.SavedAtUtc).ToArray();
        }

        public bool HasAnySaveSlot()
        {
            return SaveSlotRepository.HasAnySlot(SaveDirectory);
        }

        public void DeleteSaveSlot(string slotId)
        {
            GuardSlot(slotId);
            if (SlotKey.Read(slotId) is { Scenario: { } id, Id: var slot })
            {
                if (slot != SaveSlots.Quicksave) File.Delete(SaveSlotRepository.DebugPath(SaveDirectory, id, slot));
                return;
            }
            SaveSlotRepository.DeleteSlot(SaveDirectory, slotId);
        }
    }
}
