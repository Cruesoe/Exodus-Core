using Verse;

namespace ResearchUnified;

public class SettingsText
{
    public readonly string research = "ResearchUnified_SectionResearch".Translate();
    public readonly string disableFactor = "ResearchUnified_DisableTechLevelCostFactor".Translate();
    public readonly string disableFactorTip = "ResearchUnified_DisableTechLevelCostFactorTip".Translate();
    public readonly string levelsHeading = "ResearchUnified_SectionLevels".Translate();
    public readonly string style = "ResearchUnified_Style".Translate();
    public readonly string styleTip = "ResearchUnified_StyleTip".Translate();
    public readonly string costsHint = "ResearchUnified_CostsHint".Translate();
    public readonly string invalidCosts = "ResearchUnified_CostsInvalid".Translate();
    public readonly string resetCosts = "ResearchUnified_ResetCosts".Translate();
    public readonly string resetCostsTip = "ResearchUnified_ResetCostsTip".Translate();
    public readonly string nothingToReset = "ResearchUnified_NothingToReset".Translate();
    public readonly string restartNeeded = "ResearchUnified_RestartNeeded".Translate();
    private readonly string[] styleNames = new string[4];

    public string StyleName(LevelStyle value)
    {
        int index = (int)value;
        if (index < 0 || index >= styleNames.Length)
            return "";
        return styleNames[index] ??= ("ResearchUnified_Style" + value).Translate();
    }
}
