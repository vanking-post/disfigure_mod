using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace Disfigure.Mods.CombatHud;

[BepInPlugin(Id, Name, Version)]
public sealed class CombatHudPlugin : BasePlugin
{
    public const string Id = "local.disfigure.combathud";

    public const string Name = "Disfigure Combat HUD";

    public const string Version = "0.5.0";

    internal static ManualLogSource SharedLog { get; private set; } = null!;

    internal static Settings Options { get; private set; } = null!;

    public override void Load()
    {
        SharedLog = Log;
        Options = new Settings(Config);
        try
        {
            new Harmony(Id).PatchAll(typeof(CombatHudPlugin).Assembly);
            Log.LogInfo("Heart-drop patch applied.");
        }
        catch (Exception exception)
        {
            Log.LogError($"Heart-drop patch failed; enemy heart drops are unavailable: {exception}");
        }

        AddComponent<CombatHudBehaviour>();
        Log.LogInfo(
            $"{Name} {Version} loaded. T: HUD and mini-boss bars, R: heart drops, F6: +1 heart, Shift+F6: +5 hearts.");
    }
}
