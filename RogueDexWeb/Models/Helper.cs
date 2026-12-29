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

        public static async Task<List<FullDexData>> GetFullDexData(ILocalStorageHelper localStorage)
        {
            var fullDexDataList = await localStorage.GetItem<List<FullDexData>>("fulldexdata");
            if (fullDexDataList is not null)
            {
                return fullDexDataList;
            }

            return new();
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

                return new();
            }
        }

        public static async Task<List<SheetHistoryDates>> GetDailyKeys(ILocalStorageHelper localStorage)
        {
            var allSheets = await Helper.FetchFromSpreadsheet<SheetHistoryDates>(Constants.HistorySpreadSheetID, Constants.HistoryListSheetGID, Constants.HistoryListSheetRange);
            var dailyKeys = allSheets.Where(s => !s.SheetName.EndsWith("_trainers")).ToList();
            return dailyKeys;
        }

        public static async Task<SheetHistoryDates?> SelectDailyKey(ILocalStorageHelper localStorage, List<SheetHistoryDates> dailyKeys)
        {
            var date = await localStorage.GetItem<SheetHistoryDates>("dailykey");
            if (date is not null)
            {
                return date;
            }

            var dateToShow = dailyKeys.MaxBy(k => k.SheetName);
            if (dateToShow is not null)
            {
                await localStorage.SetItem<SheetHistoryDates>("dailykey", dateToShow);
                return dateToShow;
            }

            return null;
        }

        public static async Task<SheetDailyInfo?> GetDailyInfo()
        {
            var data = await Helper.FetchFromSpreadsheet<SheetDailyInfo>(Constants.EncountersSpreadSheetID, Constants.EncountersDailyInfoSheetGID, Constants.EncountersDailyInfoSheetRange);
            var dailyInfo = data.FirstOrDefault();
            return dailyInfo;
        }

        public static async Task<SaveFile?> GetSaveData(ILocalStorageHelper localStorage)
        {
            var saveData = await localStorage.GetItem<SaveFile>("savedata");
            return saveData;
        }

        public static async Task<List<SheetEncounters>> GetData(SaveFile saveData, SheetDailyInfo dailyInfo, SheetHistoryDates dateToShow)
        {
            var gid = dateToShow.SheetId;
            if (gid is null)
            {
                throw new ArgumentNullException("dateToShow.SheetId", "Current date to show has no sheet id.");
            }

            var range = "A1:AB";
            var dailyDataList = await Helper.FetchFromSpreadsheet<SheetEncounters>(Constants.HistorySpreadSheetID, gid, range);
            foreach (var enc in dailyDataList)
            {

                if (!string.IsNullOrEmpty(enc.HAAtCharm) && int.TryParse(enc.HAAtCharm, out var haAtCharm))
                {
                    enc.HAAtCharmValue = haAtCharm > dailyInfo.AbilityCharms ? $"+{haAtCharm - dailyInfo.AbilityCharms} charms ({haAtCharm})" : $"+0 charms ({dailyInfo.AbilityCharms})";
                }

                var shinyAtCharm = Helper.ShinyAtCharm(enc.PokemonID, enc.EncounterType, saveData, dailyInfo);
                if (shinyAtCharm.HasValue)
                {
                    enc.ShinyAtCharmValue = shinyAtCharm.Value > dailyInfo.ShinyCharms ? $"+{shinyAtCharm.Value - dailyInfo.ShinyCharms} charms ({shinyAtCharm.Value})" : $"+0 charms ({dailyInfo.ShinyCharms})";
                }
            }

            return dailyDataList;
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
                    // Trainers only have their special april fools chance or otherwise ignore wild shiny event or charms
                    if (shinyValue < baseShinyThreshold)
                    {
                        return dailyInfo.ShinyCharms;
                    }

                    return null;
                case EncounterType.Wild:
                    // Check for active event and calculate charms
                    baseShinyThreshold *= dailyInfo.IsEvent ? 2 : 1;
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
                    // Check for active event, but no charms found as they are added after the starters are determined
                    baseShinyThreshold *= dailyInfo.IsEvent ? 2 : 1;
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
