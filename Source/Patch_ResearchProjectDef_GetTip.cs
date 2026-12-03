using HarmonyLib;
using Verse;

namespace ResearchUnified;

// A project's tooltip shows its progress as a percentage instead of points.
[HarmonyPatch(typeof(ResearchProjectDef), nameof(ResearchProjectDef.GetTip))]
public static class Patch_ResearchProjectDef_GetTip
{
    public static void Postfix(ResearchProjectDef __instance, ref string __result)
    {
        if (__result == null || __instance.ProgressReal <= 0f || __instance.IsFinished || !LevelStars.HidesCost(__instance))
            return;
        string points = " (" + __instance.ProgressApparentString + " / " + __instance.CostApparent.ToString("F0") + ")";
        int index = __result.IndexOf(points, System.StringComparison.Ordinal);
        if (index >= 0)
            __result = __result.Substring(0, index) + " (" + CostDisplay.Percent(__instance) + ")" + __result.Substring(index + points.Length);
    }
}
