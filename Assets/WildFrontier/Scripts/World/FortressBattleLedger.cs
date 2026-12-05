using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>Persistent, lightweight record of fortress siege losses.</summary>
    public static class FortressBattleLedger
    {
        private const string GuardLossKey = "WildFrontier.V1.Ledger.GuardsLost";
        private const string StructureLossKey = "WildFrontier.V1.Ledger.StructuresDestroyed";
        private const string WaveClearKey = "WildFrontier.V1.Ledger.WavesCleared";

        public static int GuardsLost { get { return PlayerPrefs.GetInt(GuardLossKey, 0); } }
        public static int StructuresDestroyed { get { return PlayerPrefs.GetInt(StructureLossKey, 0); } }
        public static int WavesCleared { get { return PlayerPrefs.GetInt(WaveClearKey, 0); } }

        public static string GetSummary()
        {
            return "Vagues repoussées : " + WavesCleared +
                " | Gardes perdus : " + GuardsLost +
                " | Structures détruites : " + StructuresDestroyed;
        }

        public static void RecordGuardLost()
        {
            PlayerPrefs.SetInt(GuardLossKey, GuardsLost + 1);
            PlayerPrefs.Save();
        }

        public static void RecordStructureDestroyed()
        {
            PlayerPrefs.SetInt(StructureLossKey, StructuresDestroyed + 1);
            PlayerPrefs.Save();
        }

        public static void RecordWaveCleared()
        {
            PlayerPrefs.SetInt(WaveClearKey, WavesCleared + 1);
            PlayerPrefs.Save();
        }
    }
}