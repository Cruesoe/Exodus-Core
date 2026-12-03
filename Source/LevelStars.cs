using RimWorld;
using UnityEngine;
using Verse;

namespace ResearchUnified;

// Draws a project's level as symbols. Research: Organized and Semi Random Research call TryGetLevel, WidthFor and Draw by name.
public static class LevelStars
{
    public const int PerTier = 4;
    private const float GapFactor = 0.2f;

    public static bool TryGetLevel(ResearchProjectDef project, out int level)
    {
        ResearchLevelExtension extension = project?.GetModExtension<ResearchLevelExtension>();
        level = extension != null && extension.levels > 0 && extension.level >= 1 && extension.level <= extension.levels ? extension.level : 0;
        return level > 0;
    }

    // In dev mode costs show as numbers, for testing
    public static bool HidesCost(ResearchProjectDef project) => !Prefs.DevMode && TryGetLevel(project, out _);

    public static float Gap(float size) => Mathf.Max(1f, Mathf.Round(size * GapFactor));

    public static float WidthFor(float size) => PerTier * size + (PerTier - 1) * Gap(size);

    // False, drawing nothing, for a project without a level and in dev mode
    public static bool Draw(Rect rect, ResearchProjectDef project, float maxSize)
    {
        if (Prefs.DevMode || !TryGetLevel(project, out int level))
            return false;
        DrawLevel(rect, level, maxSize, ResearchUnifiedMod.Settings.style);
        return true;
    }

    // Centered in rect, as large as fits up to maxSize
    public static void DrawLevel(Rect rect, int level, float maxSize, LevelStyle style)
    {
        if (Event.current.type != EventType.Repaint || level < 1)
            return;
        float size = Mathf.Floor(Mathf.Min(maxSize, rect.height, rect.width / (PerTier + (PerTier - 1) * GapFactor)));
        if (size < 4f)
            return;
        float gap = Gap(size);
        float x = Mathf.Round(rect.center.x - WidthFor(size) / 2f);
        float y = Mathf.Round(rect.center.y - size / 2f);
        int tier = (level - 1) / PerTier;
        int filled = (level - 1) % PerTier + 1;
        TierLook look = LevelTextures.Look(style, tier);
        Color old = GUI.color;
        for (int i = 0; i < PerTier; i++)
        {
            Rect symbol = new Rect(x + i * (size + gap), y, size, size);
            if (i < filled)
            {
                GUI.color = look.color;
                GUI.DrawTexture(symbol, look.shape);
                if (look.overlay != null)
                {
                    GUI.color = look.overlayColor;
                    GUI.DrawTexture(symbol, look.overlay);
                }
            }
            else
            {
                GUI.color = LevelTextures.EmptyColor;
                GUI.DrawTexture(symbol, look.empty);
            }
        }
        GUI.color = old;
    }
}
