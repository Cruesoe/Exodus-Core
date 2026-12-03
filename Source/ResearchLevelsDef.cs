using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ResearchUnified;

public class ResearchLevelsDef : Def
{
    // Rising costs, one per level
    public List<float> costs = new List<float>();

    // A project's level is the one nearest its cost as a colony at this tech level sees it
    public TechLevel referenceTechLevel = TechLevel.Neolithic;

    public List<TechLevel> excludedTechLevels = new List<TechLevel>();
    public List<string> keptProjects = new List<string>();
    public List<string> excludedTabs = new List<string>();
}
