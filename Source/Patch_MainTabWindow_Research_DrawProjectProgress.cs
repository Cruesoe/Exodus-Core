using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace ResearchUnified;

// The active project's bar shows its progress as a percentage instead of points.
[HarmonyPatch(typeof(MainTabWindow_Research), "DrawProjectProgress")]
public static class Patch_MainTabWindow_Research_DrawProjectProgress
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        List<CodeInstruction> list = new List<CodeInstruction>(instructions);
        MethodInfo cost = AccessTools.PropertyGetter(typeof(ResearchProjectDef), nameof(ResearchProjectDef.CostApparent));
        MethodInfo filter = AccessTools.Method(typeof(CostDisplay), nameof(CostDisplay.ProgressLabel));
        int projectArgument = -1;
        ParameterInfo[] parameters = original.GetParameters();
        for (int p = 0; p < parameters.Length; p++)
        {
            if (parameters[p].Name == "project")
                projectArgument = p + (original.IsStatic ? 0 : 1);
        }
        bool seenCost = false;
        for (int i = 0; i < list.Count && projectArgument >= 0; i++)
        {
            if (list[i].Calls(cost))
                seenCost = true;
            else if (seenCost && list[i].operand is MethodInfo method && method.DeclaringType == typeof(string) && method.Name == nameof(string.Concat))
            {
                list.Insert(i + 1, CodeInstruction.LoadArgument(projectArgument));
                list.Insert(i + 2, new CodeInstruction(System.Reflection.Emit.OpCodes.Call, filter));
                return list;
            }
        }
        Log.Warning("[Research: Unified] Couldn't find the points on the active project's bar; it shows them.");
        return list;
    }
}
