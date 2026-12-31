using System;
using System.Collections.Generic;
using UnityEngine;

namespace Disfigure.Mods.CombatHud;

internal sealed class MiniBossHealthBars
{
    private const float ReferenceHeight = 1080f;
    private const float GroupRefreshInterval = 0.3f;
    private const float FallbackScanInterval = 1f;
    private const float AnchorHeightOffset = 0.15f;
    private const float ScreenGap = 5f;

    private static readonly Color BorderColor = new(0.56f, 0.56f, 0.56f, 1f);
    private static readonly Color BackgroundColor = new(0.03f, 0.03f, 0.03f, 0.92f);
    private static readonly Color LightGreen = new(0.73f, 0.95f, 0.70f, 1f);
    private static readonly Color MidGreen = new(0.32f, 0.82f, 0.38f, 1f);
    private static readonly Color DeepGreen = new(0.03f, 0.30f, 0.11f, 1f);

    private readonly Settings settings;
    private readonly List<Group> groups = new();
    private readonly List<Group> nextGroups = new();
    private readonly HashSet<int> rootsSeen = new();
    private float nextGroupRefresh;
    private float nextFallbackScan;

    internal MiniBossHealthBars(Settings settings)
    {
        this.settings = settings;
    }

    internal void Reset()
    {
        groups.Clear();
        nextGroups.Clear();
        rootsSeen.Clear();
        nextGroupRefresh = 0f;
        nextFallbackScan = 0f;
    }

    internal void Update(CoopRole role)
    {
        var now = Time.unscaledTime;
        if (now >= nextGroupRefresh)
        {
            nextGroupRefresh = now + GroupRefreshInterval;
            RefreshGroups();
        }

        for (var i = 0; i < groups.Count; i++)
        {
            groups[i].UpdateHealth(role);
        }
    }

    internal void Draw()
    {
        if (Event.current == null || Event.current.type != EventType.Repaint || Time.timeScale <= 0f)
        {
            return;
        }

        var camera = Camera.main;
        if (camera == null || groups.Count == 0)
        {
            return;
        }

        var scale = Screen.height / ReferenceHeight;
        var barWidth = Math.Clamp(settings.MiniBossBarWidth.Value, 40f, 400f) * scale;
        var heightReference = Math.Clamp(settings.MiniBossBarHeight.Value, 4f, 60f);
        var barHeight = heightReference * scale;
        var border = Math.Clamp(
            settings.MiniBossBarBorder.Value,
            1f,
            Math.Min(8f, heightReference * 0.45f)) * scale;
        var innerWidth = Math.Max(0f, barWidth - border * 2f);
        var innerHeight = Math.Max(0f, barHeight - border * 2f);
        var gap = ScreenGap * scale;

        var previousColor = GUI.color;
        try
        {
            for (var i = 0; i < groups.Count; i++)
            {
                var group = groups[i];
                if (group.Max <= 0f || group.Current <= 0f)
                {
                    continue;
                }

                if (!TryGetScreenAnchor(group, camera, out var anchorX, out var anchorY))
                {
                    continue;
                }

                var x = anchorX - barWidth * 0.5f;
                var y = anchorY - barHeight - gap;
                var fraction = Math.Clamp(group.Current / group.Max, 0f, 1f);

                GUI.color = BorderColor;
                GUI.DrawTexture(new Rect(x, y, barWidth, barHeight), Texture2D.whiteTexture);

                GUI.color = BackgroundColor;
                GUI.DrawTexture(new Rect(x + border, y + border, innerWidth, innerHeight), Texture2D.whiteTexture);

                if (fraction > 0f)
                {
                    GUI.color = GetFillColor(group.Max);
                    GUI.DrawTexture(
                        new Rect(x + border, y + border, innerWidth * fraction, innerHeight),
                        Texture2D.whiteTexture);
                }
            }
        }
        finally
        {
            GUI.color = previousColor;
        }
    }

    private void RefreshGroups()
    {
        var game = GameManager.instance;
        if (game == null)
        {
            groups.Clear();
            return;
        }

        var alive = game.minibossAliveList;
        var hasAliveList = alive != null && alive.Count > 0;
        var scanDue = Time.unscaledTime >= nextFallbackScan;
        if (!hasAliveList && !scanDue)
        {
            return;
        }

        nextGroups.Clear();
        rootsSeen.Clear();

        if (hasAliveList)
        {
            for (var i = 0; i < alive!.Count; i++)
            {
                AddGroup(alive[i]);
            }
        }

        if (scanDue)
        {
            nextFallbackScan = Time.unscaledTime + FallbackScanInterval;
            var enemies = UnityEngine.Object.FindObjectsOfType<Enemy>();
            for (var i = 0; i < enemies.Length; i++)
            {
                var enemy = enemies[i];
                if (enemy != null && enemy.isMiniBoss && enemy.gameObject.activeInHierarchy)
                {
                    AddGroup(enemy);
                }
            }
        }

        groups.Clear();
        groups.AddRange(nextGroups);
    }

    private void AddGroup(Enemy primary)
    {
        if (primary == null || !primary.gameObject.activeInHierarchy)
        {
            return;
        }

        var root = primary.transform.root;
        var rootId = root.GetInstanceID();
        if (!rootsSeen.Add(rootId))
        {
            return;
        }

        var candidates = root.GetComponentsInChildren<Enemy>(false);
        var parts = new List<Enemy>(candidates.Length);
        var primaryId = primary.GetInstanceID();
        for (var i = 0; i < candidates.Length; i++)
        {
            var part = candidates[i];
            if (part == null || !part.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (part.GetInstanceID() == primaryId
                || part.isMiniBoss
                || part.isEnemyLeg
                || part.isCentipedeBodyPart
                || part.parentenemy != null)
            {
                parts.Add(part);
            }
        }

        if (parts.Count == 0)
        {
            return;
        }

        var renderers = root.GetComponentsInChildren<Renderer>(false);
        var group = new Group(root, parts, renderers);
        nextGroups.Add(group);
    }

    private static bool TryGetScreenAnchor(Group group, Camera camera, out float x, out float y)
    {
        var hasBounds = false;
        var bounds = new Bounds();
        for (var i = 0; i < group.Renderers.Length; i++)
        {
            var renderer = group.Renderers[i];
            if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
            {
                continue;
            }

            if (!(renderer is MeshRenderer) && !(renderer is SkinnedMeshRenderer))
            {
                continue;
            }

            if (!hasBounds)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        var worldAnchor = hasBounds
            ? new Vector3(bounds.center.x, bounds.max.y + AnchorHeightOffset, bounds.center.z)
            : group.Root.position + Vector3.up * 2.2f;
        var screenPoint = camera.WorldToScreenPoint(worldAnchor);
        if (screenPoint.z <= 0f
            || screenPoint.x < 0f
            || screenPoint.x > Screen.width
            || screenPoint.y < 0f
            || screenPoint.y > Screen.height)
        {
            x = 0f;
            y = 0f;
            return false;
        }

        x = screenPoint.x;
        y = Screen.height - screenPoint.y;
        return true;
    }

    private Color GetFillColor(float maxHealth)
    {
        var minHealth = settings.MiniBossBarColorMinHealth.Value;
        var maxHealthReference = settings.MiniBossBarColorMaxHealth.Value;
        if (minHealth <= 0f)
        {
            minHealth = 1f;
        }

        if (maxHealthReference <= minHealth)
        {
            maxHealthReference = minHealth * 10f;
        }

        var health = Math.Max(1f, maxHealth);
        var t = (Math.Log(health) - Math.Log(minHealth))
            / (Math.Log(maxHealthReference) - Math.Log(minHealth));
        t = Math.Clamp(t, 0.0, 1.0);
        return t <= 0.5
            ? Color.Lerp(LightGreen, MidGreen, (float)(t * 2.0))
            : Color.Lerp(MidGreen, DeepGreen, (float)((t - 0.5) * 2.0));
    }

    private sealed class Group
    {
        private readonly List<Enemy> parts;

        internal Group(Transform root, List<Enemy> parts, Renderer[] renderers)
        {
            Root = root;
            this.parts = parts;
            Renderers = renderers;
        }

        internal Transform Root { get; }

        internal Renderer[] Renderers { get; }

        internal float Current { get; private set; }

        internal float Max { get; private set; }

        internal void UpdateHealth(CoopRole role)
        {
            var current = 0f;
            var max = 0f;
            for (var i = 0; i < parts.Count; i++)
            {
                var part = parts[i];
                if (part == null || !part.gameObject.activeInHierarchy)
                {
                    continue;
                }

                float partMax;
                float fraction;
                if (role == CoopRole.Client)
                {
                    partMax = part.CoopDisplayMaxHealth();
                    if (partMax <= 0f)
                    {
                        partMax = part.maxHealth;
                    }

                    fraction = part.CoopPartHealthFraction();
                }
                else
                {
                    partMax = part.maxHealth;
                    fraction = partMax > 0f ? part.currentHealth / partMax : 0f;
                }

                if (partMax <= 0f)
                {
                    continue;
                }

                max += partMax;
                current += Mathf.Clamp01(fraction) * partMax;
            }

            Current = current;
            Max = max;
        }
    }
}
