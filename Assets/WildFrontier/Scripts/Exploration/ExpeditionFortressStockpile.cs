using System;
using System.Collections.Generic;
using UnityEngine;
using WildFrontier.Survival;

namespace WildFrontier.Exploration
{
    /// <summary>Local prototype depot where returning explorers unload recovered supplies.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class ExpeditionFortressStockpile : MonoBehaviour
    {
        private static readonly SurvivalInventory.Item[] DepositItems =
        {
            SurvivalInventory.Item.CannedFood,
            SurvivalInventory.Item.Medicine,
            SurvivalInventory.Item.MechanicalParts,
            SurvivalInventory.Item.AncientRelic,
            SurvivalInventory.Item.ResearchData,
            SurvivalInventory.Item.Seeds,
            SurvivalInventory.Item.Cloth,
            SurvivalInventory.Item.MedicalHerb,
            SurvivalInventory.Item.Fruit,
            SurvivalInventory.Item.Water
        };

        private static readonly int[] RewardValues = { 3, 5, 4, 15, 8, 2, 1, 2, 1, 1 };
        private const string Prefix = "WildFrontier.ExpeditionStockpile.";
        private readonly HashSet<Collider> playerColliders = new HashSet<Collider>();
        private SurvivalInventory nearbyInventory;
        public static ExpeditionFortressStockpile NearbyStockpile { get; private set; }
        public static event Action<ExpeditionFortressStockpile> NearbyStockpileChanged;
        public static event Action<int, int> SuppliesDeposited;
        public int ContributionPoints => Mathf.Max(0, PlayerPrefs.GetInt(Prefix + "contribution", 0));
        public string StockpileSummary
        {
            get
            {
                int total = 0;
                for (int i = 0; i < DepositItems.Length; i++)
                    total = Mathf.Min(999999, total + Mathf.Clamp(PlayerPrefs.GetInt(Prefix + DepositItems[i], 0), 0, 999999));
                return "RÉSERVE DE LA FORTERESSE\n" + total + " objets stockés\n"
                    + "Contribution : " + ContributionPoints + " points";
            }
        }

        private void Awake()
        {
            BoxCollider trigger = GetComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(Mathf.Max(1f, trigger.size.x), Mathf.Max(1f, trigger.size.y), Mathf.Max(1f, trigger.size.z));
        }

        private void OnTriggerEnter(Collider other)
        {
            SurvivalInventory inventory = other.GetComponentInParent<SurvivalInventory>();
            if (inventory == null) return;
            if (nearbyInventory != null && nearbyInventory != inventory) return;
            nearbyInventory = inventory;
            playerColliders.Add(other);
            if (NearbyStockpile == this) return;
            NearbyStockpile = this;
            NearbyStockpileChanged?.Invoke(this);
        }

        private void OnTriggerExit(Collider other)
        {
            if (nearbyInventory == null ||
                other.GetComponentInParent<SurvivalInventory>() != nearbyInventory) return;
            playerColliders.Remove(other);
            if (playerColliders.Count > 0) return;
            nearbyInventory = null;
            if (NearbyStockpile != this) return;
            NearbyStockpile = null;
            NearbyStockpileChanged?.Invoke(null);
        }

        private void OnDisable()
        {
            playerColliders.Clear();
            nearbyInventory = null;
            if (NearbyStockpile != this) return;
            NearbyStockpile = null;
            NearbyStockpileChanged?.Invoke(null);
        }

        public bool DepositNearby(out string message)
        {
            if (nearbyInventory == null || NearbyStockpile != this)
            {
                message = "Approchez-vous du dépôt de la forteresse.";
                return false;
            }

            int deposited = 0;
            int points = 0;
            for (int i = 0; i < DepositItems.Length; i++)
            {
                SurvivalInventory.Item item = DepositItems[i];
                int amount = nearbyInventory.Count(item);
                if (amount <= 0) continue;
                string consumeMessage;
                if (!nearbyInventory.TryConsume(item, amount, out consumeMessage)) continue;
                int stored = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + item, 0), 0, 999999);
                PlayerPrefs.SetInt(Prefix + item, Mathf.Min(999999, stored + amount));
                deposited += amount;
                points += amount * RewardValues[i];
            }

            if (deposited <= 0)
            {
                message = "Aucune ressource d'expédition à déposer.";
                return false;
            }

            long newContribution = (long)ContributionPoints + points;
            PlayerPrefs.SetInt(Prefix + "contribution", (int)Math.Min(int.MaxValue, newContribution));
            PlayerPrefs.Save();
            SuppliesDeposited?.Invoke(deposited, points);
            message = deposited + " objets déposés. +" + points + " points de contribution.";
            Debug.Log(message);
            return true;
        }
    }
}