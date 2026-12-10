using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    public enum FortressMaterial { Timber, Stone, ScrapMetal, Components, Fuel }

    /// <summary>Offline stockpile and persistent fortification progression.</summary>
    public sealed class FortressDefenseManager : MonoBehaviour
    {
        private const string Prefix = "WildFrontier.V1.FortressDefense.";
        private static readonly int[] Stock = new int[5];
        private static readonly int[] Costs = { 12, 10, 8, 4, 0 };
        private static bool loaded;

        public static void Add(FortressMaterial material, int amount)
        {
            if (IsOnlineSessionActive()) return;
            EnsureLoaded();
            int index = (int)material;
            if (index < 0 || index >= Stock.Length || amount <= 0) return;
            Stock[index] = amount > 99999 - Stock[index] ? 99999 : Stock[index] + amount;
            PlayerPrefs.SetInt(Prefix + "Stock" + index, Stock[index]);
            PlayerPrefs.Save();
        }

        public static bool TryUpgrade(string upgradeId, out string message)
        {
            if (IsOnlineSessionActive())
            {
                message = "Les améliorations du fort attendent la synchronisation serveur en ligne.";
                return false;
            }
            EnsureLoaded();
            if (string.IsNullOrEmpty(upgradeId))
            {
                message = "Identifiant de fortification invalide.";
                return false;
            }

            int level = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Upgrade." + upgradeId, 0), 0, 10);
            if (level >= 10)
            {
                message = "Cette fortification a atteint son niveau maximal.";
                return false;
            }

            int timber = Costs[0] * (level + 1);
            int stone = Costs[1] * (level + 1);
            int metal = Costs[2] * (level + 1);
            int components = Costs[3] * (level + 1);
            if (Stock[0] < timber || Stock[1] < stone || Stock[2] < metal || Stock[3] < components)
            {
                message = "Matériaux insuffisants. Besoin : " + timber + " bois, " + stone
                    + " pierres, " + metal + " ferrailles et " + components + " composants.";
                return false;
            }
            Stock[0] -= timber; Stock[1] -= stone; Stock[2] -= metal; Stock[3] -= components;
            PlayerPrefs.SetInt(Prefix + "Upgrade." + upgradeId, level + 1);
            SaveStock();
            message = "Fortification améliorée : " + upgradeId + " niveau " + (level + 1) + ".";
            return true;
        }

        public static bool TryRepair(string structureId, out string message)
        {
            if (IsOnlineSessionActive())
            {
                message = "Les réparations du fort attendent la synchronisation serveur en ligne.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(structureId))
            {
                message = "Identifiant de structure invalide.";
                return false;
            }
            EnsureLoaded();
            const int timber = 4;
            const int stone = 3;
            const int metal = 2;
            const int components = 1;
            if (Stock[0] < timber || Stock[1] < stone || Stock[2] < metal || Stock[3] < components)
            {
                message = "Réparation impossible. Besoin : 4 bois, 3 pierres, 2 ferrailles et 1 composant.";
                return false;
            }
            Stock[0] -= timber;
            Stock[1] -= stone;
            Stock[2] -= metal;
            Stock[3] -= components;
            SaveStock();
            message = "Réparation effectuée avec des matériaux. La structure reste vulnérable aux prochaines attaques.";
            return true;
        }

        public static bool TryLoadWatchtowerAmmo(out int rounds, out string message)
        {
            if (IsOnlineSessionActive())
            {
                rounds = 0;
                message = "Le ravitaillement des tours attend la synchronisation serveur en ligne.";
                return false;
            }
            EnsureLoaded();
            const int scrapCost = 1;
            const int componentCost = 1;
            rounds = 0;
            if (Stock[(int)FortressMaterial.ScrapMetal] < scrapCost ||
                Stock[(int)FortressMaterial.Components] < componentCost)
            {
                message = "Munitions indisponibles. Besoin : 1 ferraille et 1 composant.";
                return false;
            }

            Stock[(int)FortressMaterial.ScrapMetal] -= scrapCost;
            Stock[(int)FortressMaterial.Components] -= componentCost;
            rounds = 24;
            SaveStock();
            message = "24 cartouches préparées pour la tour.";
            return true;
        }

        public static int GetUpgradeLevel(string upgradeId)
        {
            EnsureLoaded();
            if (string.IsNullOrEmpty(upgradeId)) return 0;
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Upgrade." + upgradeId, 0), 0, 10);
        }

        public static string GetStockSummary()
        {
            EnsureLoaded();
            return "Bois " + Stock[0] + " | Pierre " + Stock[1] + " | Ferraille " + Stock[2]
                + " | Composants " + Stock[3] + " | Carburant " + Stock[4];
        }

        private static bool IsOnlineSessionActive()
        {
            Unity.Netcode.NetworkManager manager = Unity.Netcode.NetworkManager.Singleton;
            return manager != null && manager.IsListening;
        }

        private static void EnsureLoaded()
        {
            if (loaded) return;
            for (int i = 0; i < Stock.Length; i++)
                Stock[i] = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Stock" + i, 0), 0, 99999);
            loaded = true;
        }

        private static void SaveStock()
        {
            for (int i = 0; i < Stock.Length; i++)
                PlayerPrefs.SetInt(Prefix + "Stock" + i, Stock[i]);
            PlayerPrefs.Save();
        }
    }

    /// <summary>One-time searchable supply cache placed in the wilderness.</summary>
    public sealed class FortressSupplyCache : MonoBehaviour
    {
        public static readonly List<FortressSupplyCache> ActiveCaches = new List<FortressSupplyCache>();
        [SerializeField] private string cacheId;
        [SerializeField] private string displayName;
        [SerializeField] private FortressMaterial materialType;
        [SerializeField, Min(1)] private int amount = 5;
        private string SaveKey { get { return "WildFrontier.V1.SupplyCache." + cacheId; } }
        public string DisplayName { get { return displayName; } }

        public void Configure(string id, string title, FortressMaterial type, int quantity)
        {
            cacheId = id; displayName = title; materialType = type; amount = Mathf.Max(1, quantity);
            if (PlayerPrefs.GetInt(SaveKey, 0) == 1) gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            if (!ActiveCaches.Contains(this)) ActiveCaches.Add(this);
        }

        private void OnDisable() { ActiveCaches.Remove(this); }

        public int Collect()
        {
            Unity.Netcode.NetworkManager manager = Unity.Netcode.NetworkManager.Singleton;
            if (manager != null && manager.IsListening) return 0;
            if (string.IsNullOrEmpty(cacheId) || PlayerPrefs.GetInt(SaveKey, 0) == 1) return 0;
            PlayerPrefs.SetInt(SaveKey, 1);
            PlayerPrefs.Save();
            FortressDefenseManager.Add(materialType, amount);
            return amount;
        }
    }
}
