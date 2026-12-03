using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchUnified;

// A project costs its level's amount whatever the colony's tech level.
[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CostFactor), new[] { typeof(TechLevel) })]
public static class Patch_ResearchProjectDef_CostFactor
{
    public static bool Prefix(ref float __result)
    {
        __result = 1f;
        return false;
    }
}
