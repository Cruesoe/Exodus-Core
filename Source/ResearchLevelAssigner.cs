using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ResearchUnified;

// Sets each project's cost to its level's cost: the level a patch gave it, or the nearest one.
public static class ResearchLevelAssigner
{
    public const string LevelsDefName = "Cruesoe_ResearchLevels";
    private const string GravtechExtensionName = "GravtechResearchExtension";

    // Each project's cost before this mod changed it. Lifetime: session; cleared on hot reload.
    public static readonly Dictionary<ResearchProjectDef, float> OriginalCosts = new Dictionary<ResearchProjectDef, float>();

    public static void AssignAll(bool hotReload)
    {
        if (hotReload)
            OriginalCosts.Clear();
        ResearchLevelsDef table = DefDatabase<ResearchLevelsDef>.GetNamedSilentFail(LevelsDefName);
        if (table == null || table.costs.Count == 0)
        {
            Log.Error($"[Research: Unified] {LevelsDefName} is missing; research costs weren't changed.");
            return;
        }
        List<float> costs = LevelCosts.Current(true);
        LevelCosts.Applied.Clear();
        LevelCosts.Applied.AddRange(costs);
        HashSet<string> kept = new HashSet<string>(table.keptProjects);
        HashSet<string> excludedTabs = new HashSet<string>(table.excludedTabs);
        foreach (ResearchProjectDef project in DefDatabase<ResearchProjectDef>.AllDefsListForReading)
        {
            if (OriginalCosts.ContainsKey(project) || project.baseCost <= 0f || kept.Contains(project.defName)
                || table.excludedTechLevels.Contains(project.techLevel) || IsExcludedTab(project.tab, excludedTabs))
                continue;
            ResearchLevelExtension extension = project.GetModExtension<ResearchLevelExtension>();
            int level = extension != null && extension.level > 0
                ? Mathf.Min(extension.level, costs.Count)
                : NearestLevel(project.baseCost * ReferenceCostFactor(project, table.referenceTechLevel), costs);
            if (extension == null)
            {
                extension = new ResearchLevelExtension();
                (project.modExtensions ??= new List<DefModExtension>()).Add(extension);
            }
            extension.level = level;
            extension.levels = costs.Count;
            OriginalCosts[project] = project.baseCost;
            project.baseCost = costs[level - 1];
        }
    }

    // Vanilla's ResearchProjectDef.CostFactor, which this mod may turn off: +50% per tech level above the colony's, counted up to Industrial
    public static float ReferenceCostFactor(ResearchProjectDef project, TechLevel colony)
    {
        if (project.techLevel == TechLevel.Undefined)
            return 1f;
        int projectLevel = Mathf.Min((int)project.techLevel, (int)TechLevel.Industrial);
        if ((int)colony >= projectLevel)
            return 1f;
        return 1f + (projectLevel - (int)colony) * 0.5f;
    }

    // 1-based; a cost exactly between two levels goes to the higher one
    public static int NearestLevel(float cost, List<float> costs)
    {
        int i = 0;
        while (i < costs.Count - 1 && cost >= (costs[i] + costs[i + 1]) / 2f)
            i++;
        return i + 1;
    }

    // Also excludes Vanilla Gravship Expanded's gravtech tabs, found by their extension's type name
    private static bool IsExcludedTab(ResearchTabDef tab, HashSet<string> excludedTabs)
    {
        if (tab == null)
            return false;
        if (excludedTabs.Contains(tab.defName))
            return true;
        if (tab.modExtensions == null)
            return false;
        foreach (DefModExtension extension in tab.modExtensions)
        {
            if (extension != null && extension.GetType().Name == GravtechExtensionName)
                return true;
        }
        return false;
    }
}
