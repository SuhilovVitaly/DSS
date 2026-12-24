namespace DeepSpaceSaga.Client.UI.DebugConsole;

/// <summary>The single registration point of console commands; every EP-0030 story adds one Register line here.</summary>
internal static class DebugCommandCatalog
{
    public static DebugCommandRegistry CreateDefault()
    {
        var registry = new DebugCommandRegistry();
        registry.Register(new HelpDebugCommand());
        registry.Register(new PirateSquadChanceDebugCommand());
        registry.Register(new FogOfWarDebugCommand());
        registry.Register(new EngineerBonusDebugCommand());
        registry.Register(new LootForceDebugCommand());
        registry.Register(new LootStateDebugCommand());
        registry.Register(new ExitBattleDebugCommand());
        registry.Register(new KillDroneDebugCommand());
        registry.Register(new KillAllDebugCommand());
        registry.Register(new ListUnitsDebugCommand());
        if (PublicDemoProfile.DebugCommandsEnabled) registry.Register(new NextDebugCommand());
        return registry;
    }
}
