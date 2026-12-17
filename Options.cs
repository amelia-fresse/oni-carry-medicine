using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace PersonalMedkit
{
    [JsonObject(MemberSerialization.OptIn)]
    [ModInfo("https://github.com/amelia-fresse/oni-carry-medicine")]
    public class MedkitOptions
    {
        public const int MaxCarried = 10;

        [Option("PersonalMedkit.STRINGS.OPTIONS.BASICCURE.NAME", "PersonalMedkit.STRINGS.OPTIONS.DEFAULT_TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_DEFAULTS")]
        [Limit(0, MaxCarried)]
        [JsonProperty]
        public int BasicCure { get; set; } = 1;

        [Option("PersonalMedkit.STRINGS.OPTIONS.ANTIHISTAMINE.NAME", "PersonalMedkit.STRINGS.OPTIONS.DEFAULT_TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_DEFAULTS")]
        [Limit(0, MaxCarried)]
        [JsonProperty]
        public int Antihistamine { get; set; } = 1;

        [Option("PersonalMedkit.STRINGS.OPTIONS.BASICBOOSTER.NAME", "PersonalMedkit.STRINGS.OPTIONS.BOOSTER_TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_DEFAULTS")]
        [Limit(0, MaxCarried)]
        [JsonProperty]
        public int BasicBooster { get; set; } = 0;

        [Option("PersonalMedkit.STRINGS.OPTIONS.INTERMEDIATEBOOSTER.NAME", "PersonalMedkit.STRINGS.OPTIONS.BOOSTER_TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_DEFAULTS")]
        [Limit(0, MaxCarried)]
        [JsonProperty]
        public int IntermediateBooster { get; set; } = 0;

        [Option("PersonalMedkit.STRINGS.OPTIONS.BASICRADPILL.NAME", "PersonalMedkit.STRINGS.OPTIONS.BOOSTER_TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_DEFAULTS")]
        [Limit(0, MaxCarried)]
        [JsonProperty]
        public int BasicRadPill { get; set; } = 0;

        [Option("PersonalMedkit.STRINGS.OPTIONS.OTHER.NAME", "PersonalMedkit.STRINGS.OPTIONS.OTHER.TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_DEFAULTS")]
        [Limit(0, MaxCarried)]
        [JsonProperty]
        public int OtherMedicine { get; set; } = 0;

        [Option("PersonalMedkit.STRINGS.OPTIONS.DOWNTIMEONLY.NAME", "PersonalMedkit.STRINGS.OPTIONS.DOWNTIMEONLY.TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_BEHAVIOR")]
        [JsonProperty]
        public bool RestockOnlyInDowntime { get; set; } = true;

        [Option("PersonalMedkit.STRINGS.OPTIONS.SHOWSTATUS.NAME", "PersonalMedkit.STRINGS.OPTIONS.SHOWSTATUS.TOOLTIP", "PersonalMedkit.STRINGS.OPTIONS.CATEGORY_BEHAVIOR")]
        [JsonProperty]
        public bool ShowStatusItem { get; set; } = true;

        /// <summary>Global default target for a medicine prefab ID.</summary>
        public int DefaultFor(string id)
        {
            switch (id)
            {
                case BasicCureConfig.ID: return BasicCure;
                case AntihistamineConfig.ID: return Antihistamine;
                case BasicBoosterConfig.ID: return BasicBooster;
                case IntermediateBoosterConfig.ID: return IntermediateBooster;
                case BasicRadPillConfig.ID: return BasicRadPill;
                default: return OtherMedicine;
            }
        }
    }
}
