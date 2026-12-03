using HarmonyLib;
using RimWorld;

namespace ResearchUnified;

// Assigns levels once every def is resolved, before static constructors run.
[HarmonyPatch(typeof(DefGenerator), nameof(DefGenerator.GenerateImpliedDefs_PostResolve))]
public static class Patch_DefGenerator_GenerateImpliedDefs_PostResolve
{
    public static void Postfix(bool hotReload)
    {
        ResearchLevelAssigner.AssignAll(hotReload);
    }
}
