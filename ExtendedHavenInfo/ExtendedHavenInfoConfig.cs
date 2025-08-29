using PhoenixPoint.Modding;

namespace ExtendedHavenInfo
{
    public sealed class ExtendedHavenInfoConfig : ModConfig
    {
        [ConfigField(text: "Show Recruit Information",
        description: "Display detailed recruit information including class, level, and personal abilities")]
        public bool ShowRecruitInfo = true;

        [ConfigField(text: "Show Trading Information", 
        description: "Display information about available trading opportunities")]
        public bool ShowTradeInfo = true;

        [ConfigField(text: "Show Defense Information",
        description: "Display haven defense status and strength")]
        public bool ShowDefenseInfo = true;

        [ConfigField(text: "Show Alertness Information",
        description: "Display haven alertness level and status")]
        public bool ShowAlertnessInfo = true;

        [ConfigField(text: "Show Population Information",
        description: "Display haven population count and status")]
        public bool ShowPopulationInfo = true;

        [ConfigField(text: "Show Faction Relations",
        description: "Display faction relationship status with this haven")]
        public bool ShowFactionRelations = true;

        [ConfigField(text: "Use Compact Format",
        description: "Use a more compact information display format")]
        public bool UseCompactFormat = false;

        [ConfigField(text: "Recruit Text Color",
        description: "HTML color code for recruit information text (e.g., #00FF00)")]
        public string RecruitTextColor = "#00FF00";

        [ConfigField(text: "Trade Text Color", 
        description: "HTML color code for trade information text (e.g., #FFFF00)")]
        public string TradeTextColor = "#FFFF00";

        [ConfigField(text: "Defense Text Color",
        description: "HTML color code for defense information text (e.g., #00AAFF)")]
        public string DefenseTextColor = "#00AAFF";

        [ConfigField(text: "Alertness Text Color",
        description: "HTML color code for alertness information text (e.g., #FF6600)")]
        public string AlertnessTextColor = "#FF6600";

        [ConfigField(text: "Population Text Color",
        description: "HTML color code for population information text (e.g., #AA00FF)")]
        public string PopulationTextColor = "#AA00FF";

        [ConfigField(text: "Faction Text Color",
        description: "HTML color code for faction information text (e.g., #AAAAAA)")]
        public string FactionTextColor = "#AAAAAA";
    }
}
