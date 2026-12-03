using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchUnified;

// The tech level penalty is built into baseCost at startup, so it isn't applied again.
[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CostFactor), new[] { typeof(TechLevel) })]
public static class Patch_ResearchProjectDef_CostFactor
{
    public static bool Prefix(ref float __result)
    {
        __result = 1f;
        return false;
    }
}
