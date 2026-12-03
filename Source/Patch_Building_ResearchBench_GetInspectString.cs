using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchUnified;

// A research bench's inspect panel shows the current project's progress as a percentage only.
[HarmonyPatch(typeof(Building_ResearchBench), nameof(Building_ResearchBench.GetInspectString))]
public static class Patch_Building_ResearchBench_GetInspectString
{
    public static void Postfix(ref string __result)
    {
        ResearchProjectDef project = Find.ResearchManager?.GetProject();
        if (__result == null || project == null || !LevelStars.HidesCost(project))
            return;
        string percent = project.ProgressPercent.ToStringPercent("0.#");
        string points = $"{project.ProgressApparent:F0} / {project.CostApparent:F0} ({percent})";
        int index = __result.IndexOf(points, System.StringComparison.Ordinal);
        if (index >= 0)
            __result = __result.Substring(0, index) + percent + __result.Substring(index + points.Length);
    }
}
