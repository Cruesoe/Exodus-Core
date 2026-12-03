using Verse;

namespace ResearchUnified;

public class ResearchUnifiedSettings : ModSettings
{
    public LevelStyle style = LevelStyle.Medals;

    // The player's level costs as "300,400,...", or empty for the usual ones
    public string levelCosts = "";

    public override void ExposeData()
    {
        Scribe_Values.Look(ref style, "style", LevelStyle.Medals);
        Scribe_Values.Look(ref levelCosts, "levelCosts", "");
        if (Scribe.mode == LoadSaveMode.PostLoadInit && levelCosts == null)
            levelCosts = "";
    }
}
