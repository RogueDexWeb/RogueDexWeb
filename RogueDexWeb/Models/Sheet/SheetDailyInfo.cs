using CsvHelper.Configuration.Attributes;

namespace RogueDexWeb.Models.Sheet
{
    public class SheetDailyInfo
    {

        [Name("Ability")]
        public int AbilityCharms { get; set; }

        [Name("Shiny")]
        public int ShinyCharms { get; set; }

        [Name("Event")]
        public bool IsEvent { get; set; } = false;
    }
}
