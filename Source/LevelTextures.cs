using System;
using UnityEngine;
using Verse;

namespace ResearchUnified;

// Symbols are drawn in code, white, and tinted when drawn.
[StaticConstructorOnStartup]
public static class LevelTextures
{
    private const int Size = 64;
    private const int Samples = 4;

    public static readonly Color EmptyColor = new Color(1f, 1f, 1f, 0.18f);
    private static readonly Color Bronze = new Color(0.804f, 0.498f, 0.196f);
    private static readonly Color Silver = new Color(0.788f, 0.808f, 0.839f);
    private static readonly Color Gold = new Color(0.949f, 0.761f, 0.188f);
    private static readonly Color Grey = new Color(0.553f, 0.573f, 0.6f);
    private static readonly Color Blue = new Color(0.353f, 0.663f, 0.941f);
    private static readonly Color PaleEdge = new Color(1f, 0.953f, 0.769f);

    public static readonly Texture2D Star;
    public static readonly Texture2D StarOutline;
    public static readonly Texture2D StarEdge;
    public static readonly Texture2D Dot;
    public static readonly Texture2D Diamond;

    // By style, then tier (low, middle, top)
    private static readonly TierLook[][] Looks;

    private static readonly Vector2[] StarPoints = BuildStar();

    static LevelTextures()
    {
        Star = Build((x, y) => Inside(StarPoints, x, y));
        StarOutline = Build((x, y) => Inside(StarPoints, x, y) && EdgeDistance(StarPoints, x, y) < 0.11f);
        StarEdge = Build((x, y) => Inside(StarPoints, x, y) && EdgeDistance(StarPoints, x, y) < 0.075f);
        Dot = Build((x, y) => x * x + y * y <= 0.3f * 0.3f);
        Diamond = Build((x, y) => Mathf.Abs(x) / 0.38f + Mathf.Abs(y) / 0.48f <= 1f);

        Looks = new TierLook[4][];
        Looks[(int)LevelStyle.Colors] = new[] { Plain(Star, Grey), Plain(Star, Blue), Plain(Star, Gold) };
        Looks[(int)LevelStyle.Medals] = new[] { Plain(Star, Bronze), Plain(Star, Silver), Plain(Star, Gold) };
        Looks[(int)LevelStyle.Outlines] = new[]
        {
            Plain(StarOutline, Silver),
            Plain(Star, Silver),
            new TierLook { shape = Star, color = Gold, overlay = StarEdge, overlayColor = PaleEdge, empty = Star }
        };
        Looks[(int)LevelStyle.Shapes] = new[] { Plain(Dot, Silver), Plain(Star, Silver), Plain(Diamond, Gold) };
    }

    public static TierLook Look(LevelStyle style, int tier)
    {
        TierLook[] looks = Looks[Mathf.Clamp((int)style, 0, Looks.Length - 1)];
        return looks[Mathf.Clamp(tier, 0, looks.Length - 1)];
    }

    private static TierLook Plain(Texture2D shape, Color color) => new TierLook { shape = shape, color = color, empty = shape };

    // Five points, the top one up, centered vertically; coordinates run from -0.5 to 0.5 with y up
    private static Vector2[] BuildStar()
    {
        const float outer = 0.5f;
        const float inner = outer * 0.45f;
        float shift = (outer - outer * Mathf.Cos(36f * Mathf.Deg2Rad)) / 2f;
        Vector2[] points = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float angle = (90f + i * 36f) * Mathf.Deg2Rad;
            float radius = i % 2 == 0 ? outer : inner;
            points[i] = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius - shift);
        }
        return points;
    }

    private static Texture2D Build(Func<float, float, bool> inside)
    {
        Texture2D texture = new Texture2D(Size, Size, TextureFormat.RGBA32, true) { filterMode = FilterMode.Trilinear, wrapMode = TextureWrapMode.Clamp };
        float step = 1f / (Size * Samples);
        for (int row = 0; row < Size; row++)
        {
            for (int column = 0; column < Size; column++)
            {
                int hits = 0;
                for (int sy = 0; sy < Samples; sy++)
                {
                    for (int sx = 0; sx < Samples; sx++)
                    {
                        float x = (column * Samples + sx + 0.5f) * step - 0.5f;
                        float y = (row * Samples + sy + 0.5f) * step - 0.5f;
                        if (inside(x, y))
                            hits++;
                    }
                }
                texture.SetPixel(column, row, new Color(1f, 1f, 1f, hits / (float)(Samples * Samples)));
            }
        }
        texture.Apply(true, true);
        return texture;
    }

    private static bool Inside(Vector2[] polygon, float x, float y)
    {
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            Vector2 a = polygon[i], b = polygon[j];
            if ((a.y > y) != (b.y > y) && x < (b.x - a.x) * (y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        return inside;
    }

    private static float EdgeDistance(Vector2[] polygon, float x, float y)
    {
        Vector2 p = new Vector2(x, y);
        float best = float.MaxValue;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            Vector2 a = polygon[j], ab = polygon[i] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
        }
        return best;
    }
}
