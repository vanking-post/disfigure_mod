using System.Globalization;
using UnityEngine;

namespace Disfigure.Mods.CombatHud;

internal sealed class HudRenderer
{
    private const float ReferenceHeight = 1080f;
    private const float Left = 24f;
    private const float TopFraction = 0.30f;
    private const float ToastTopFraction = 0.24f;
    private const float FontSize = 24f;
    private const float ToastFontSize = 22f;
    private const float ShadowOffset = 2f;

    internal void Draw(double dps, int enemies, double windowSeconds)
    {
        var scale = Screen.height / ReferenceHeight;
        var fontSize = Math.Max(1, (int)Math.Round(FontSize * scale));

        var x = Left * scale;
        var y = Screen.height * TopFraction;
        var lineHeight = fontSize * 1.45f;
        var width = Math.Min(Screen.width - x - 8f * scale, 520f * scale);
        var window = windowSeconds.ToString("0.##", CultureInfo.InvariantCulture);
        var dpsText = $"DPS ({window}s): {Math.Round(Math.Max(0, dps)).ToString("N0", CultureInfo.InvariantCulture)}";
        var enemiesText = $"Enemies: {enemies.ToString(CultureInfo.InvariantCulture)}";

        DrawLine(dpsText, x, y, width, lineHeight, fontSize, scale);
        DrawLine(enemiesText, x, y + lineHeight, width, lineHeight, fontSize, scale);
    }

    internal void DrawHeartDropToast(bool enabled)
    {
        var scale = Screen.height / ReferenceHeight;
        var fontSize = Math.Max(1, (int)Math.Round(ToastFontSize * scale));
        var x = Left * scale;
        var y = Screen.height * ToastTopFraction;
        var width = Math.Min(Screen.width - x - 8f * scale, 520f * scale);
        var lineHeight = fontSize * 1.45f;
        var text = enabled ? "Heart drops: ON" : "Heart drops: OFF";
        DrawLine(text, x, y, width, lineHeight, fontSize, scale, enabled ? "#7CFC00" : "#FF7F7F");
    }

    private static void DrawLine(
        string text,
        float x,
        float y,
        float width,
        float height,
        int fontSize,
        float scale,
        string color = "#FFFFFF")
    {
        var offset = ShadowOffset * scale;
        var size = fontSize.ToString(CultureInfo.InvariantCulture);
        GUI.Label(
            new Rect(x + offset, y + offset, width, height),
            $"<size={size}><b><color=#000000>{text}</color></b></size>");
        GUI.Label(
            new Rect(x, y, width, height),
            $"<size={size}><b><color={color}>{text}</color></b></size>");
    }
}
