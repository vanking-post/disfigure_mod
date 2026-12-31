using BepInEx.Configuration;

namespace Disfigure.Mods.CombatHud;

internal sealed class Settings
{
    private const float MigratedBarWidth = 110f;
    private const float MigratedBarHeight = 10f;
    private const float MigratedBarBorder = 2f;
    private const float MigratedLayoutVersion = 2f;
    private const float DefaultColorMinHealth = 2500f;
    private const float DefaultColorMaxHealth = 900000f;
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
            "Whether the DPS, enemy count, and mini-boss health bars are visible. Press T during a run to toggle it.");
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

        var existingConfig = File.Exists(config.ConfigFilePath) ? File.ReadAllText(config.ConfigFilePath) : string.Empty;
        var hadMiniBossLayout = existingConfig.IndexOf("[MiniBossHealthBars]", StringComparison.Ordinal) >= 0;
        var hadLayoutVersion = existingConfig.IndexOf("LayoutVersion", StringComparison.Ordinal) >= 0;

        MiniBossBarWidth = config.Bind(
            "MiniBossHealthBars",
            "Width",
            330f,
            "Mini-boss health bar width in pixels at 1080p. Values outside 40 to 400 are clamped.");
        MiniBossBarHeight = config.Bind(
            "MiniBossHealthBars",
            "Height",
            30f,
            "Mini-boss health bar height in pixels at 1080p, including its grey border. Values outside 4 to 60 are clamped.");
        MiniBossBarBorder = config.Bind(
            "MiniBossHealthBars",
            "Border",
            6f,
            "Grey outer border thickness in pixels at 1080p. Values outside 1 to 8 are clamped.");
        MiniBossBarColorMinHealth = config.Bind(
            "MiniBossHealthBars",
            "ColorMinHealth",
            DefaultColorMinHealth,
            "Total maximum health mapped to the lightest green. The gradient uses the logarithm of max health; lower values clamp to this color.");
        MiniBossBarColorMaxHealth = config.Bind(
            "MiniBossHealthBars",
            "ColorMaxHealth",
            DefaultColorMaxHealth,
            "Total maximum health mapped to the deepest green. The gradient uses the logarithm of max health; higher values clamp to this color.");
        var layoutVersion = config.Bind(
            "MiniBossHealthBars",
            "LayoutVersion",
            (int)MigratedLayoutVersion,
            "Internal layout version used for one-time config migration. Do not edit.");

        if (hadMiniBossLayout && !hadLayoutVersion)
        {
            var changed = false;
            if (Math.Abs(MiniBossBarWidth.Value - MigratedBarWidth) < 0.01f)
            {
                MiniBossBarWidth.Value = 330f;
                changed = true;
            }

            if (Math.Abs(MiniBossBarHeight.Value - MigratedBarHeight) < 0.01f)
            {
                MiniBossBarHeight.Value = 30f;
                changed = true;
            }

            if (Math.Abs(MiniBossBarBorder.Value - MigratedBarBorder) < 0.01f)
            {
                MiniBossBarBorder.Value = 6f;
                changed = true;
            }

            layoutVersion.Value = (int)MigratedLayoutVersion;
            config.Save();
            if (changed)
            {
                CombatHudPlugin.SharedLog.LogInfo("Migrated mini-boss bar layout to the 0.5.0 defaults.");
            }
        }
    }

    internal ConfigEntry<bool> HudEnabled { get; }

    internal ConfigEntry<float> DpsWindowSeconds { get; }

    internal ConfigEntry<bool> HeartDropsEnabled { get; }

    internal ConfigEntry<float> MiniBossBarWidth { get; }

    internal ConfigEntry<float> MiniBossBarHeight { get; }

    internal ConfigEntry<float> MiniBossBarBorder { get; }

    internal ConfigEntry<float> MiniBossBarColorMinHealth { get; }

    internal ConfigEntry<float> MiniBossBarColorMaxHealth { get; }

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
