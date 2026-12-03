using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchUnified;

// Removes the extra cost for research above the colony's tech level when the setting is on.
[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CostFactor), new[] { typeof(TechLevel) })]
public static class Patch_ResearchProjectDef_CostFactor
{
    public static bool Prefix(ref float __result)
    {
        if (ResearchUnifiedMod.Settings == null || !ResearchUnifiedMod.Settings.disableTechLevelCostFactor)
            return true;
        __result = 1f;
        return false;
    }
}
