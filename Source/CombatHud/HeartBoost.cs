using BepInEx.Logging;
using UnityEngine.UI;

namespace Disfigure.Mods.CombatHud;

internal static class HeartBoost
{
    internal const int SafetyMaxHealth = 999;

    internal static int Add(PlayerStats stats, WeaponManager weapons, int requested, ManualLogSource log)
    {
        var currentHealth = weapons.getCurrentHealth();
        if (currentHealth <= 0)
        {
            log.LogInfo("Heart add ignored: current health is zero.");
            return 0;
        }

        var oldMaxHealth = stats.maxHealth;
        var actual = Math.Min(requested, SafetyMaxHealth - oldMaxHealth);
        if (actual <= 0)
        {
            log.LogInfo($"Heart add ignored: max health is already at the safety limit ({SafetyMaxHealth}).");
            return 0;
        }

        var icons = stats.healthicons;
        var oldIconMax = icons == null ? oldMaxHealth : icons.maxHealth;

        stats.maxHealth = oldMaxHealth + actual;
        weapons.setCurrentHealth(currentHealth + actual);
        var newHealth = weapons.getCurrentHealth();

        if (icons != null)
        {
            icons.maxHealth = oldIconMax + actual;
            icons.currentHealth = Math.Clamp(newHealth, 0, icons.maxHealth);
            icons.updateMaxHealthImages();
            SetHeartVisibility(icons.hearts, icons.currentHealth);
            SetHeartVisibility(icons.bgHearts, icons.maxHealth);
        }

        log.LogInfo(
            $"Added {actual} heart(s): maxHealth {oldMaxHealth}->{stats.maxHealth}, "
            + $"currentHealth {currentHealth}->{newHealth}, iconsMax {oldIconMax}->{icons?.maxHealth}, "
            + $"iconsCurrent {icons?.currentHealth}.");
        return actual;
    }

    private static void SetHeartVisibility(Il2CppSystem.Collections.Generic.List<Image>? images, int visibleCount)
    {
        if (images == null)
        {
            return;
        }

        for (var i = 0; i < images.Count; i++)
        {
            var image = images[i];
            if (image != null)
            {
                image.gameObject.SetActive(i < visibleCount);
            }
        }
    }
}
