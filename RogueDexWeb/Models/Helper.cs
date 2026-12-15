using CsvHelper;
using RogueDexWeb.Models.Sheet;
using System.Globalization;

namespace RogueDexWeb.Models
{
    public static class Helper
    {
        public static string GetRegion(string cleanName)
        {
            if (cleanName.StartsWith("Alola "))
            {
                return "Alola";
            }
            else if (cleanName.StartsWith("Galar "))
            {
                return "Galar";
            }
            else if (cleanName.StartsWith("Hisui "))
            {
                return "Hisui";
            }
            else if (cleanName.StartsWith("Paldea "))
            {
                return "Paldea";
            }

            return string.Empty;
        }

        public static string FormatText(this string text)
        {
            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.Replace('_', ' ').ToLower());
        }

        public static async Task<List<T>> FetchFromSpreadsheet<T>(string sheetid, string gid, string range)
        {
            using (HttpClient client = new HttpClient())
            {
                var raw = await client.GetAsync($"https://docs.google.com/spreadsheets/d/{sheetid}/export?format=csv&gid={gid}&range={range}");
                var stream = await raw.Content.ReadAsStreamAsync();
                using (var reader = new StreamReader(stream))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    var data = csv.GetRecords<T>().ToList();
                    if (data is not null)
                    {
                        return data;
                    }
                }

                return new List<T>();
            }
        }

        public static async Task<(List<SheetHistoryDates>, SheetHistoryDates, string)> GetDailyKeys(ILocalStorageHelper localStorage)
        {
            try
            {
                var allSheets = await Helper.FetchFromSpreadsheet<SheetHistoryDates>(Constants.HistorySpreadSheetID, Constants.HistoryListSheetGID, Constants.HistoryListSheetRange);
                var dailyKeys = allSheets.Where(s => !s.SheetName.EndsWith("_trainers")).ToList();

                if (dailyKeys is null || dailyKeys.Count == 0)
                {
                    return (new(), new(), "Failed to fetch data.");
                }

                var date = await localStorage.GetItem<SheetHistoryDates>("dailykey");
                if (date is not null)
                {
                    return (dailyKeys, date, string.Empty);
                }

                var dateToShow = dailyKeys.MaxBy(k => k.SheetName);
                await localStorage.SetItem<SheetHistoryDates>("dailykey", dateToShow);
                return (dailyKeys, dateToShow, string.Empty);
            }
            catch (Exception ex)
            {
                return (new(), new(), ex.Message);
            }
        }

        public static async Task<(SheetDailyInfo, string)> GetDailyInfo()
        {
            try
            {
                var data = await Helper.FetchFromSpreadsheet<SheetDailyInfo>(Constants.EncountersSpreadSheetID, Constants.EncountersDailyInfoSheetGID, Constants.EncountersDailyInfoSheetRange);
                var dailyInfo = data.First();
                return (dailyInfo, string.Empty);
            }
            catch (Exception ex)
            {
                return (new(), ex.Message);
            }
        }

        public static async Task<SaveFile> GetSaveData(ILocalStorageHelper localStorage)
        {
            return await localStorage.GetItem<SaveFile>("savedata");
        }

        public static async Task<(List<SheetEncounters>, string)> GetData(SaveFile saveData, SheetDailyInfo dailyInfo, SheetHistoryDates dateToShow)
        {
            try
            {
                var gid = dateToShow.SheetId;
                if (gid is null)
                {
                    return (new(), "This date is not available");
                }

                var range = "A1:AB";
                var dailyDataList = await Helper.FetchFromSpreadsheet<SheetEncounters>(Constants.HistorySpreadSheetID, gid, range);
                foreach (var enc in dailyDataList)
                {
                    var shinyAtCharm = Helper.ShinyAtCharm(enc.PokemonID, enc.EncounterType, saveData, dailyInfo);
                    enc.ShinyAtCharmValue = shinyAtCharm.HasValue ? shinyAtCharm.Value.ToString() : "";
                }

                if (dailyDataList is null || dailyDataList.Count == 0)
                {
                    return (new(), "Could not find any encounter data");
                }
                
                return (dailyDataList, string.Empty);
            }
            catch (Exception ex)
            {
                return (new(), ex.Message);
            }
        }

        public static int? ShinyAtCharm(long pokemonId, EncounterType encounterType, SaveFile saveData, SheetDailyInfo dailyInfo)
        {
            var rand1 = (pokemonId & 0xffff0000) >>> 16;
            var rand2 = pokemonId & 0x0000ffff;

            var E = saveData.TrainerId ^ saveData.SecretId;
            var F = rand1 ^ rand2;

            var shinyValue = E ^ F;

            var baseShinyThreshold = Constants.BaseShinyChance;
            switch (encounterType)
            {
                case EncounterType.Foe:
                    baseShinyThreshold *= dailyInfo.IsEvent ? 2 : 1;
                    if (shinyValue < baseShinyThreshold)
                    {
                        return dailyInfo.ShinyCharms;
                    }

                    return null;
                case EncounterType.Wild:
                    for (int i = dailyInfo.ShinyCharms; i < 5; i++)
                    {
                        var threshold = baseShinyThreshold * Math.Pow(2, (1 + i));
                        if (shinyValue < threshold)
                        {
                            return i;
                        }
                    }

                    return null;
                case EncounterType.Starter:
                    if (shinyValue < baseShinyThreshold)
                    {
                        return 0;
                    }

                    return null;
                default:
                    return null;
            }
        }
    }
}
