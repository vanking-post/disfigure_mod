using System.Collections.Generic;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Disfigure.Mods.CombatHud;

[HarmonyPatch(typeof(Enemy), nameof(Enemy.DropEXP))]
internal static class EnemyDropExpPatch
{
    [HarmonyPostfix]
    private static void Postfix(Enemy __instance) => HeartDrops.OnEnemyDropExp(__instance);
}

internal static class HeartDrops
{
    private const float SameEnemyCooldownSeconds = 0.2f;
    private const float OwnerCleanupSeconds = 30f;
    private static readonly Dictionary<int, float> LastRollTime = new();
    private static readonly List<int> ExpiredOwners = new();
    private static float nextOwnerCleanup;

    internal static void OnEnemyDropExp(Enemy enemy)
    {
        if (enemy == null)
        {
            return;
        }

        var role = CoopMode.CurrentRole();
        if (role == CoopRole.Client)
        {
            return;
        }

        var settings = CombatHudPlugin.Options;
        if (!settings.HeartDropsEnabled.Value)
        {
            return;
        }

        var level = enemy.expLevel;
        var chancePercent = settings.GetHeartDropChancePercent(level);
        if (chancePercent <= 0)
        {
            return;
        }

        var owner = enemy.GetComponentInParent<Enemy>() ?? enemy;
        var ownerId = owner.GetInstanceID();
        var now = Time.unscaledTime;
        if (LastRollTime.TryGetValue(ownerId, out var lastRoll) && now - lastRoll < SameEnemyCooldownSeconds)
        {
            return;
        }

        LastRollTime[ownerId] = now;
        CleanupOwners(now);

        var roll = UnityEngine.Random.value * 100f;
        if (roll >= chancePercent)
        {
            return;
        }

        var game = GameManager.instance;
        var prefab = game == null ? null : game.heartDrop;
        if (prefab == null)
        {
            CombatHudPlugin.SharedLog.LogWarning("Heart drop skipped: GameManager.heartDrop is unavailable.");
            return;
        }

        var position = enemy.transform.position;
        UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity);
        var synced = false;
        if (role == CoopRole.Host)
        {
            try
            {
                if (CoopEnemySync.HostActive)
                {
                    enemy.heartDrop = prefab;
                    CoopEnemySync.HostOnHeartDropped(enemy, position);
                    synced = true;
                }
                else
                {
                    CombatHudPlugin.SharedLog.LogWarning(
                        "Heart drop was created locally, but co-op sync is unavailable.");
                }
            }
            catch (Exception exception)
            {
                CombatHudPlugin.SharedLog.LogWarning(
                    $"Heart drop co-op sync failed; it remains local only: {exception.Message}");
            }
        }

        CombatHudPlugin.SharedLog.LogInfo(
            $"Heart dropped: expLevel={level}, chance={chancePercent:0.##}%, roll={roll:0.###}, "
            + $"role={role}, synced={synced}, enemy={enemy.name}.");
    }

    private static void CleanupOwners(float now)
    {
        if (now < nextOwnerCleanup)
        {
            return;
        }

        nextOwnerCleanup = now + OwnerCleanupSeconds;
        ExpiredOwners.Clear();
        foreach (var pair in LastRollTime)
        {
            if (now - pair.Value > OwnerCleanupSeconds)
            {
                ExpiredOwners.Add(pair.Key);
            }
        }

        foreach (var ownerId in ExpiredOwners)
        {
            LastRollTime.Remove(ownerId);
        }

        ExpiredOwners.Clear();
    }
}
