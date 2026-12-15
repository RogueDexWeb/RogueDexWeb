using RogueDexWeb.Models.Sheet;

namespace RogueDexWeb.Models
{
    public class FullDexData
    {
        public FullDexData()
        {
        }

        public FullDexData(DexData dexData, StarterData starterData, SheetSpecies species)
        {
            DexNr = species.DexNr;
            Species = species;
            SeenAttr = dexData.SeenAttr;
            CaughtAttr = dexData.CaughtAttr;
            NatureAttr = dexData.NatureAttr;
            EggMoves = starterData.EggMoves;
            AbilityAttr = starterData.AbilityAttr;
            PassiveAttr = starterData.PassiveAttr;
            IVs = dexData.IVs;
            SeenCount = dexData.SeenCount;
            CaughtCount = dexData.CaughtCount;
            HatchedCount = dexData.HatchedCount;
            CandyCount = starterData.CandyCount;
            Friendship = starterData.Friendship;
            ValueReduction = starterData.ValueReduction;
            ClassicWins = starterData.ClassicWinCount;
            HexStringRibbons = dexData.HexStringRibbons;
        }

        public int DexNr { get; set; }
        public SheetSpecies Species { get; set; } = new();
        public DexAttr SeenAttr { get; set; }
        public DexAttr CaughtAttr { get; set; }
        public NatureAttr NatureAttr { get; set; }
        public EggMoveAttr EggMoves { get; set; }
        public AbilityAttr AbilityAttr { get; set; }
        public PassiveAttr PassiveAttr { get; set; }
        public int[] IVs { get; set; } = [];
        public int SeenCount { get; set; }
        public int CaughtCount { get; set; }
        public int HatchedCount { get; set; }
        public int CandyCount { get; set; }
        public int Friendship { get; set; }
        public int ValueReduction { get; set; }
        public int ClassicWins { get; set; }
        public string HexStringRibbons { get; set; } = string.Empty;
    }
}
