using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchUnified;

// Drops the "costs X instead of Y" note for research above the colony's tech level.
[HarmonyPatch(typeof(MainTabWindow_Research), "DrawProjectScrollView")]
public static class Patch_MainTabWindow_Research_DrawProjectScrollView
{
    private const string ComparisonKey = "ResearchCostComparison";

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        List<CodeInstruction> list = new List<CodeInstruction>(instructions);
        MethodInfo hide = AccessTools.Method(typeof(CostDisplay), nameof(CostDisplay.HideCostComparison));
        bool seenKey = false;
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].operand is string text && text == ComparisonKey)
                seenKey = true;
            else if (seenKey && list[i].operand is MethodInfo method && method.Name == "Translate" && method.ReturnType == typeof(TaggedString))
            {
                list.Insert(i + 1, new CodeInstruction(System.Reflection.Emit.OpCodes.Call, hide));
                return list;
            }
        }
        Log.Warning("[Research: Unified] Couldn't find the research cost comparison; it shows the costs.");
        return list;
    }
}
