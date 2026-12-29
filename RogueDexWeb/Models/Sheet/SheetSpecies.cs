using System.Text.Json.Serialization;

namespace RogueDexWeb.Models.Sheet
{
    public class SheetSpecies
    {
        public SheetSpecies()
        {
            if (double.TryParse(this.MaleChanceString, out var maleChance))
            {
                MaleChance = maleChance;
                Genderless = false;
                Male = MaleChance > 0;
                Female = MaleChance < 100;
            }
            else
            {
                MaleChance = 0;
                Genderless = true;
                Male = false;
                Female = false;
            }
        }

        [JsonIgnore]
        public string Version { get; set; } = "v1.0";

        [JsonPropertyName("Dex #")]
        public int DexNr { get; set; }

        [JsonPropertyName("Species")]
        public string Species { get; set; } = string.Empty;

        [JsonPropertyName("Form Name")]
        public string FormName { get; set; } = string.Empty;

        [JsonPropertyName("Full Name")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("Clean Name")]
        public string CleanName { get; set; } = string.Empty;

        [JsonPropertyName("Clean Full Name")]
        public string CleanFullName { get; set; } = string.Empty;

        [JsonPropertyName("Starter")]
        public string Starter { get; set; } = string.Empty;

        [JsonPropertyName("Starter Dex #")]
        public int StarterDexNr { get; set; }

        [JsonPropertyName("Form Index")]
        public string FormIndex { get; set; } = string.Empty;

        [JsonPropertyName("Form Key")]
        public string FormKey { get; set; } = string.Empty;

        [JsonPropertyName("Sprite Key")]
        public string SpriteKey { get; set; } = string.Empty;

        [JsonPropertyName("Gen")]
        public int Generation { get; set; }

        [JsonPropertyName("SubLegendary")]
        public string SubLegendaryString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool SubLegendary
        {
            get
            {
                return SubLegendaryString == "TRUE";
            }
        }

        [JsonPropertyName("Legendary")]
        public string LegendaryString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool Legendary
        {
            get
            {
                return LegendaryString == "TRUE";
            }
        }

        [JsonPropertyName("Mythical")]
        public string MythicalString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool Mythical
        {
            get
            {
                return MythicalString == "TRUE";
            }
        }

        [JsonPropertyName("Species Type")]
        public string SpeciesType { get; set; } = string.Empty;

        [JsonPropertyName("Type 1")]
        public string Type1 { get; set; } = string.Empty;

        [JsonPropertyName("Type 2")]
        public string Type2 { get; set; } = string.Empty;

        [JsonPropertyName("Height (m)")]
        public double Height { get; set; }

        [JsonPropertyName("Weight (kg)")]
        public double Weight { get; set; }

        [JsonPropertyName("Ability 1")]
        public string Ability1 { get; set; } = string.Empty;

        [JsonPropertyName("Ability 2")]
        public string Ability2 { get; set; } = string.Empty;

        [JsonPropertyName("Hidden Ability")]
        public string HiddenAbility { get; set; } = string.Empty;

        [JsonPropertyName("Passive")]
        public string Passive { get; set; } = string.Empty;

        [JsonPropertyName("BST")]
        public int BST { get; set; }

        [JsonPropertyName("HP")]
        public int HP { get; set; }

        [JsonPropertyName("ATK")]
        public int ATK { get; set; }

        [JsonPropertyName("DEF")]
        public int DEF { get; set; }

        [JsonPropertyName("SPATK")]
        public int SPATK { get; set; }

        [JsonPropertyName("SPDEF")]
        public int SPDEF { get; set; }

        [JsonPropertyName("SPD")]
        public int SPD { get; set; }

        [JsonPropertyName("catchRate")]
        public int CatchRate { get; set; }

        [JsonPropertyName("baseFriendship")]
        public int BaseFriendship { get; set; }

        [JsonPropertyName("baseExp")]
        public int BaseExp { get; set; }

        [JsonPropertyName("growthRate")]
        public string GrowthRate { get; set; } = string.Empty;

        [JsonPropertyName("MALE%")]
        public string MaleChanceString { get; set; } = string.Empty;

        [JsonIgnore]
        public double MaleChance { get; set; }

        [JsonIgnore]
        public bool Genderless { get; set; } = false;

        [JsonIgnore]
        public bool Male { get; set; } = false;

        [JsonIgnore]
        public bool Female { get; set; } = false;

        [JsonPropertyName("hasVariants")]
        public string HasVariantsString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool HasVariants
        {
            get
            {
                return HasVariantsString == "TRUE";
            }
        }

        [JsonPropertyName("genderDiffs")]
        public string GenderDiffsString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool GenderDiffs
        {
            get
            {
                return GenderDiffsString == "TRUE";
            }
        }

        [JsonPropertyName("isStarterSelectable")]
        public string IsStarterSelectableString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool IsStarterSelectable
        {
            get
            {
                return IsStarterSelectableString == "TRUE";
            }
        }

        [JsonPropertyName("isUnobtainable")]
        public string IsUnobtainableString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool IsUnobtainable
        {
            get
            {
                return IsUnobtainableString == "TRUE";
            }
        }

        [JsonPropertyName("StarterCost")]
        public int StarterCost { get; set; }

        [JsonPropertyName("EggMove1")]
        public string EggMove1 { get; set; } = string.Empty;

        [JsonPropertyName("EggMove2")]
        public string EggMove2 { get; set; } = string.Empty;

        [JsonPropertyName("EggMove3")]
        public string EggMove3 { get; set; } = string.Empty;

        [JsonPropertyName("EggMove4")]
        public string EggMove4 { get; set; } = string.Empty;

        [JsonPropertyName("Forms")]
        public string FormsString { get; set; } = string.Empty;

        [JsonIgnore]
        public string[] Forms
        {
            get
            {
                var split = FormsString.Split('|');
                return split;
            }
        }

        [JsonPropertyName("LevelUpMoves")]
        public string LevelUpMovesString { get; set; } = string.Empty;

        [JsonIgnore]
        public string[] LevelUpMoves
        {
            get
            {
                var split = LevelUpMovesString.Split('|');
                return split;
            }
        }

        [JsonPropertyName("Form LUM")]
        public string FormLUMString { get; set; } = string.Empty;

        [JsonIgnore]
        public string[] FormLUM
        {
            get
            {
                var split = FormLUMString.Split('|');
                return split;
            }
        }

        [JsonPropertyName("TMs")]
        public string TMsString { get; set; } = string.Empty;

        [JsonIgnore]
        public string[] TMs
        {
            get
            {
                var split = TMsString.Split('|');
                return split;
            }
        }

        [JsonPropertyName("Form TMs")]
        public string FormTMsString { get; set; } = string.Empty;

        [JsonIgnore]
        public string[] FormTMs
        {
            get
            {
                var split = FormTMsString.Split('|');
                return split;
            }
        }

        [JsonPropertyName("Evolutions")]
        public string EvolutionsString { get; set; } = string.Empty;

        [JsonIgnore]
        public string[] Evolutions
        {
            get
            {
                var split = EvolutionsString.Split('|');
                return split;
            }
        }

        [JsonPropertyName("EggTier")]
        public string EggTier { get; set; } = string.Empty;


        [JsonPropertyName("isStarter")]
        public string IsStarterString { get; set; } = string.Empty;

        [JsonIgnore]
        public bool IsStarter
        {
            get
            {
                return IsStarterString == "TRUE";
            }
        }

        [JsonIgnore]
        public string Region
        {
            get
            {
                return Helper.GetRegion(CleanName);
            }
        }

        public override string ToString()
        {
            return $"[{this.DexNr}] {this.Species} ({this.FormName})";
        }
    }
}
