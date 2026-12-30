using BepInEx.Configuration;

namespace Disfigure.Mods.CombatHud;

internal sealed class Settings
{
    private static readonly float[] DefaultHeartDropChances = { 0.2f, 0.4f, 0.6f, 1f, 5f, 8f, 10f };
    private readonly ConfigFile config;
    private readonly ConfigEntry<float>[] heartDropChances;

    internal Settings(ConfigFile config)
    {
        this.config = config;
        HudEnabled = config.Bind(
            "HUD",
            "Enabled",
            true,
            "Whether the DPS and enemy HUD is visible. Press T during a run to toggle it.");
        DpsWindowSeconds = config.Bind(
            "HUD",
            "DpsWindowSeconds",
            3f,
            "Rolling window in seconds used to calculate DPS. Values outside 0.25 to 30 are clamped.");

        HeartDropsEnabled = config.Bind(
            "HeartDrops",
            "Enabled",
            true,
            "Whether enemy kills can drop a heart. Press R during a run to toggle it.");
        heartDropChances = new ConfigEntry<float>[DefaultHeartDropChances.Length];
        for (var i = 0; i < heartDropChances.Length; i++)
        {
            var level = i + 1;
            heartDropChances[i] = config.Bind(
                "HeartDrops",
                $"Level{level}ChancePercent",
                DefaultHeartDropChances[i],
                $"Drop chance for enemy expLevel {level}, in percent. Values outside 0 to 100 are clamped.");
        }
    }

    internal ConfigEntry<bool> HudEnabled { get; }

    internal ConfigEntry<float> DpsWindowSeconds { get; }

    internal ConfigEntry<bool> HeartDropsEnabled { get; }

    internal void SetHudEnabled(bool enabled)
    {
        if (HudEnabled.Value == enabled)
        {
            return;
        }

        HudEnabled.Value = enabled;
        config.Save();
    }

    internal float GetHeartDropChancePercent(int expLevel)
    {
        if (expLevel < 1 || expLevel > heartDropChances.Length)
        {
            return 0;
        }

        return Math.Clamp(heartDropChances[expLevel - 1].Value, 0f, 100f);
    }

    internal void SetHeartDropsEnabled(bool enabled)
    {
        if (HeartDropsEnabled.Value == enabled)
        {
            return;
        }

        HeartDropsEnabled.Value = enabled;
        config.Save();
    }
}
