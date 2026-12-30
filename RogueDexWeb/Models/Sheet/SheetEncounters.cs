using CsvHelper.Configuration.Attributes;

namespace RogueDexWeb.Models.Sheet
{
    public class SheetEncounters
    {
        [Ignore]
        public string Version { get; set; } = "v1.0";

        [Name("Wave")]
        public int Wave { get; set; }

        [Name("Biome")]
        public string Biome { get; set; } = string.Empty;

        [Name("Type")]
        public string EncounterTypeString { get; set; } = string.Empty;

        [Ignore]
        public EncounterType EncounterType {
            get
            {
                switch (EncounterTypeString)
                {
                    case "Wild":
                        return EncounterType.Wild;
                    case "Foe":
                        return EncounterType.Foe;
                    case "Starter":
                        return EncounterType.Starter;
                    default:
                        throw new NotImplementedException("Invalid EncounterType");
                }
            }
        }

        [Index(0)]
        public string Lures { get; set; } = string.Empty;

        [Name("Field Position")]
        public string FieldPosition { get; set; } = string.Empty;

        [Name("Pokemon")]
        public string PokemonName { get; set; } = string.Empty;

        [Name("Sheet Name")]
        public string SheetName { get; set; } = string.Empty;

        [Name("Form ID")]
        public string FormID { get; set; } = string.Empty;

        [Name("Form Name")]
        public string FormName { get; set; } = string.Empty;

        [Name("Form Index")]
        public int FormIndex { get; set; }

        [Name("Species ID")]
        public int SpeciesID { get; set; }

        [Name("ID")]
        public long PokemonID { get; set; }

        [Name("Stats")]
        public string StatsString { get; set; } = string.Empty;

        [Ignore]
        public int[] Stats
        {
            get
            {
                var split = StatsString.Split(',');
                var numbers = split.Select(s => int.Parse(s));
                return numbers.ToArray();
            }
        }

        [Name("IVs")]
        public string IVsString { get; set; } = string.Empty;

        [Ignore]
        public int[] IVs
        {
            get
            {
                var split = IVsString.Split(',');
                var numbers = split.Select(iv => int.Parse(iv));
                return numbers.ToArray();
            }
        }

        [Name("Ability")]
        public string Ability { get; set; } = string.Empty;

        [Name("Forced Ability")]
        public string ForcedAbility { get; set; } = string.Empty;

        [Name("AbilityIndex")]
        public string AbilityIndex { get; set; } = string.Empty;

        [Name("Passive")]
        public string Passive { get; set; } = string.Empty;

        [Name("Nature")]
        public string NatureString { get; set; } = string.Empty;

        [Ignore]
        public Nature Nature
        {
            get
            {
                var properCase = string.Concat(this.NatureString[0].ToString().ToUpper(), this.NatureString.ToLower().AsSpan(1));
                var nature = Enum.Parse<Nature>(properCase);
                return nature;
            }
        }

        [Name("Gender")]
        public string GenderString { get; set; } = string.Empty;

        [Ignore]
        public Gender Gender
        {
            get
            {
                var properCase = string.Concat(this.GenderString[0].ToString().ToUpper(), this.GenderString.ToLower().AsSpan(1));
                var gender = Enum.Parse<Gender>(properCase);
                return gender;
            }
        }

        [Name("Rarity")]
        public string Rarity { get; set; } = string.Empty;

        [Name("Types")]
        public string Types { get; set; } = string.Empty;

        [Name("Moves")]
        public string Moves { get; set; } = string.Empty;

        [Name("HA at Charm")]
        public string HAAtCharm { get; set; } = string.Empty;

        [Ignore]
        public string HAAtCharmValue { get; set; } = string.Empty;

        [Name("isHA")]
        public string IsHA { get; set; } = string.Empty;

        [Name("Hidden Ability")]
        public string HiddenAbility { get; set; } = string.Empty;

        [Name("Shiny Variant")]
        public string ShinyVariant { get; set; } = string.Empty;

        [Name("ForcedVariant")]
        public string ForcedVariant { get; set; } = string.Empty;

        [Ignore]
        public string ShinyAtCharmValue { get; set; } = string.Empty;

        [Ignore]
        public VariantTier VariantTier
        {
            get
            {
                var variant = string.IsNullOrEmpty(this.ForcedVariant) ? this.ShinyVariant : this.ForcedVariant;
                return (VariantTier)int.Parse(variant);
            }
        }

        public override string ToString()
        {
            var form = string.IsNullOrEmpty(this.FormName) ? "" : $" ({this.FormName})";
            return $"[{this.SpeciesID}] {this.PokemonName}{form} W{this.Wave} {this.Biome.FormatText()} {this.Lures}";
        }
    }

    public enum EncounterType
    {
        Wild = 0,
        Foe = 1,
        Starter = 2,
    }
}
