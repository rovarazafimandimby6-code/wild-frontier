using System;
using UnityEngine;
using WildFrontier.Survival;

namespace WildFrontier.World
{
    /// <summary>Limited offline draw point for raw fortress well water.</summary>
    public sealed class FortressWellController : MonoBehaviour
    {
        private const int DailyDrawLimit = 3;
        private const string SavePrefix = "WildFrontier.V1.FortressWell.";
        public static readonly System.Collections.Generic.List<FortressWellController> ActiveWells =
            new System.Collections.Generic.List<FortressWellController>();

        [SerializeField] private string wellId = "citadel_main";
        [SerializeField] private string displayName = "Puits de la citadelle";
        public string DisplayName => displayName;

        public void Configure(string id, string title)
        {
            if (!string.IsNullOrWhiteSpace(id)) wellId = id.Trim();
            if (!string.IsNullOrWhiteSpace(title)) displayName = title.Trim();
        }

        private void OnEnable()
        {
            if (!ActiveWells.Contains(this)) ActiveWells.Add(this);
        }

        private void OnDisable() { ActiveWells.Remove(this); }
        private void OnDestroy() { ActiveWells.Remove(this); }

        public bool TryDrawWater(GameObject player, out string message)
        {
            if (player == null)
            {
                message = "Aucun survivant à ravitailler.";
                return false;
            }

            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (network != null && network.IsListening)
            {
                message = "Le puits sera accessible en ligne après synchronisation serveur des réserves.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(wellId))
            {
                message = "Identifiant du puits invalide.";
                return false;
            }

            string day = DateTime.UtcNow.ToString("yyyyMMdd");
            string dayKey = SavePrefix + wellId + ".Day";
            string countKey = SavePrefix + wellId + ".Count";
            if (!string.Equals(PlayerPrefs.GetString(dayKey, string.Empty), day, StringComparison.Ordinal))
            {
                PlayerPrefs.SetString(dayKey, day);
                PlayerPrefs.SetInt(countKey, 0);
                PlayerPrefs.Save();
            }

            int used = Mathf.Clamp(PlayerPrefs.GetInt(countKey, 0), 0, DailyDrawLimit);
            if (used >= DailyDrawLimit)
            {
                message = "La réserve du puits est limitée : revenez après son renouvellement quotidien.";
                return false;
            }

            SurvivalInventory inventory = player.GetComponent<SurvivalInventory>();
            if (inventory == null)
            {
                message = "Inventaire indisponible : impossible de transporter l'eau.";
                return false;
            }

            if (!inventory.TryAdd(SurvivalInventory.Item.DirtyWater, 1, out message))
                return false;

            PlayerPrefs.SetInt(countKey, used + 1);
            PlayerPrefs.Save();
            message = "Une gourde d'eau brute récupérée. Faites-la bouillir sur un feu avant de la boire. "
                + "Réserve du jour : " + (DailyDrawLimit - used - 1) + "/" + DailyDrawLimit + ".";
            return true;
        }
    }
}
