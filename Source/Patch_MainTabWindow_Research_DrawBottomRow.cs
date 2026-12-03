using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ResearchUnified;

// The cost on each project's node becomes its level's symbols.
[HarmonyPatch(typeof(MainTabWindow_Research), "DrawBottomRow")]
public static class Patch_MainTabWindow_Research_DrawBottomRow
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        List<CodeInstruction> list = new List<CodeInstruction>(instructions);
        MethodInfo cost = AccessTools.PropertyGetter(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CostApparent));
        MethodInfo label = AccessTools.Method(typeof(Widgets), nameof(Widgets.Label), new[] { typeof(Rect), typeof(string) });
        MethodInfo replacement = AccessTools.Method(typeof(CostDisplay), nameof(CostDisplay.CostLabel));
        bool seenCost = false;
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].Calls(cost))
                seenCost = true;
            else if (seenCost && list[i].Calls(label))
            {
                if (CostDisplay.RedirectCall(list, i, original, "project", replacement))
                    return list;
                break;
            }
        }
        Log.Warning("[Research: Unified] Couldn't find the cost on research nodes; they show the cost.");
        return list;
    }
}
