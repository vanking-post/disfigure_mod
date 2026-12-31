using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Disfigure.Mods.CombatHud;

public sealed class CombatHudBehaviour : MonoBehaviour
{
    private readonly Settings settings = CombatHudPlugin.Options;
    private readonly DpsMeter dps = new();
    private readonly HudRenderer hud = new();
    private readonly MiniBossHealthBars miniBossBars;
    private bool inRun;
    private int enemiesOnScreen;
    private double dpsValue;
    private double dpsWindow = 3;
    private float heartDropToastUntil;
    private bool heartDropToastEnabled;

    public CombatHudBehaviour(IntPtr handle)
        : base(handle)
    {
        miniBossBars = new MiniBossHealthBars(settings);
    }

    public void Update()
    {
        var refs = GameRefs.Instance;
        var stats = refs == null ? null : refs.playerStats;
        var weapons = refs == null ? null : refs.weaponManager;
        var game = GameManager.instance;
        var activeRun = stats != null && weapons != null && game != null && weapons.getCurrentHealth() > 0;

        if (!activeRun)
        {
            if (inRun)
            {
                inRun = false;
                dps.Reset();
                miniBossBars.Reset();
                CombatHudPlugin.SharedLog.LogInfo("Run ended.");
            }

            return;
        }

        if (!inRun)
        {
            inRun = true;
            dps.Reset();
            CombatHudPlugin.SharedLog.LogInfo($"Run detected ({CoopMode.CurrentRole()}).");
        }

        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.tKey.wasPressedThisFrame)
            {
                var enabled = !settings.HudEnabled.Value;
                settings.SetHudEnabled(enabled);
                CombatHudPlugin.SharedLog.LogInfo(enabled ? "HUD shown." : "HUD hidden.");
            }

            if (keyboard.f6Key.wasPressedThisFrame)
            {
                if (CoopMode.CurrentRole() == CoopRole.Client)
                {
                    CombatHudPlugin.SharedLog.LogInfo("F6 is host-only in co-op.");
                }
                else
                {
                    var hearts = keyboard.shiftKey.isPressed ? 5 : 1;
                    HeartBoost.Add(stats!, weapons!, hearts, CombatHudPlugin.SharedLog);
                }
            }

            if (keyboard.rKey.wasPressedThisFrame)
            {
                if (CoopMode.CurrentRole() == CoopRole.Client)
                {
                    CombatHudPlugin.SharedLog.LogInfo("Only the host can toggle heart drops in co-op.");
                }
                else
                {
                    var enabled = !settings.HeartDropsEnabled.Value;
                    settings.SetHeartDropsEnabled(enabled);
                    heartDropToastEnabled = enabled;
                    heartDropToastUntil = Time.unscaledTime + 2.5f;
                    CombatHudPlugin.SharedLog.LogInfo(enabled ? "Heart drops enabled." : "Heart drops disabled.");
                }
            }
        }

        dpsWindow = Math.Clamp(settings.DpsWindowSeconds.Value, 0.25f, 30f);
        dpsValue = dps.Update(Time.time, RunSessionStats.TotalDamageDealt, dpsWindow);
        enemiesOnScreen = game!.enemiesOnScreen;
        miniBossBars.Update(CoopMode.CurrentRole());
    }

    public void OnGUI()
    {
        if (!inRun)
        {
            return;
        }

        if (settings.HudEnabled.Value)
        {
            hud.Draw(dpsValue, enemiesOnScreen, dpsWindow);
            miniBossBars.Draw();
        }

        if (Time.unscaledTime < heartDropToastUntil)
        {
            hud.DrawHeartDropToast(heartDropToastEnabled);
        }
    }
}
