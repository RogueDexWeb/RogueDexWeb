using CsvHelper.Configuration.Attributes;

namespace RogueDexWeb.Models.Sheet
{
    public class SheetHistoryDates
    {
        [Name("Sheet Name")]
        public string SheetName { get; set; } = string.Empty;

        [Name("Sheet Id")]
        public string SheetId { get; set; } = string.Empty;

        public override string ToString()
        {
            return this.SheetName;
        }
    }
}
