using System;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Survival
{
    /// <summary>Small offline survival inventory with a strict carried-weight limit.</summary>
    public sealed class SurvivalInventory : MonoBehaviour
    {
        public enum Item { Ration, Water, Cloth, MedicalHerb, Bandage }

        [SerializeField, Min(4f)] private float maximumWeight = 24f;
        private const string Prefix = "WildFrontier.V1.Survival.";
        public float MaximumWeight => maximumWeight;
        public float CurrentWeight { get; private set; }
        public bool CanCraftBandage => Count(Item.Cloth) >= 1 && Count(Item.MedicalHerb) >= 2;
        public bool CanUseBandage => Count(Item.Bandage) > 0;
        public event Action InventoryChanged;

        private void Awake() { SanitizeSettings(); RecalculateWeight(); }

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            maximumWeight = !float.IsNaN(maximumWeight) && !float.IsInfinity(maximumWeight)
                ? Mathf.Clamp(maximumWeight, 4f, 250f) : 24f;
        }

        public int Count(Item item) => Mathf.Clamp(PlayerPrefs.GetInt(Prefix + item, 0), 0, 999);

        public float WeightOf(Item item)
        {
            switch (item)
            {
                case Item.Water: return 1.5f;
                case Item.Cloth: return 0.5f;
                case Item.MedicalHerb: return 0.25f;
                case Item.Bandage: return 0.35f;
                default: return 1f;
            }
        }

        public bool TryAdd(Item item, int amount, out string message)
        {
            if (!IsValidItem(item))
            {
                message = "Objet inconnu : récupération impossible.";
                return false;
            }

            if (amount <= 0)
            {
                message = "Quantité invalide.";
                return false;
            }
            amount = Mathf.Min(amount, 99);
            int availableCapacity = 999 - Count(item);
            amount = Mathf.Min(amount, availableCapacity);
            if (amount <= 0)
            {
                message = "Vous transportez déjà le maximum de cet objet.";
                return false;
            }

            float required = WeightOf(item) * amount;
            RecalculateWeight();
            if (CurrentWeight + required > maximumWeight)
            {
                message = "Sac trop lourd. Libérez de la place avant de récupérer ces objets.";
                return false;
            }

            PlayerPrefs.SetInt(Prefix + item, Count(item) + amount);
            PlayerPrefs.Save();
            RecalculateWeight();
            InventoryChanged?.Invoke();
            message = "+" + amount + " " + ItemLabel(item) + " récupéré(s).";
            return true;
        }

        public bool TryConsume(Item item, int amount, out string message)
        {
            if (!IsValidItem(item))
            {
                message = "Objet inconnu : utilisation impossible.";
                return false;
            }

            if (amount <= 0)
            {
                message = "Quantité invalide.";
                return false;
            }
            amount = Mathf.Min(amount, 99);
            int available = Count(item);
            if (available < amount)
            {
                message = "Ressources insuffisantes : " + ItemLabel(item) + ".";
                return false;
            }
            PlayerPrefs.SetInt(Prefix + item, available - amount);
            PlayerPrefs.Save();
            RecalculateWeight();
            InventoryChanged?.Invoke();
            message = ItemLabel(item) + " utilisé(s).";
            return true;
        }

        public bool TryCraftBandage(out string message)
        {
            if (Count(Item.Bandage) >= 999)
            {
                message = "Vous transportez déjà le maximum de bandages.";
                return false;
            }
            if (!CanCraftBandage)
            {
                message = "Recette : 1 tissu + 2 herbes médicinales.";
                return false;
            }
            PlayerPrefs.SetInt(Prefix + Item.Cloth, Count(Item.Cloth) - 1);
            PlayerPrefs.SetInt(Prefix + Item.MedicalHerb, Count(Item.MedicalHerb) - 2);
            PlayerPrefs.SetInt(Prefix + Item.Bandage, Count(Item.Bandage) + 1);
            PlayerPrefs.Save();
            RecalculateWeight();
            InventoryChanged?.Invoke();
            message = "Bandage fabriqué : 1 tissu et 2 herbes consommés.";
            return true;
        }

        public bool TryUseBandage(HealthComponent health, out string message)
        {
            if (health == null || !health.IsAlive)
            {
                message = "Impossible de se soigner maintenant.";
                return false;
            }
            if (health.CurrentHealth >= health.MaxHealth - 0.1f)
            {
                message = "Votre santé est déjà au maximum.";
                return false;
            }
            if (!TryConsume(Item.Bandage, 1, out message)) return false;
            health.Restore(35f);
            message = "Bandage utilisé : jusqu'à 35 points de santé récupérés.";
            return true;
        }

        public string GetSummary()
        {
            RecalculateWeight();
            return "Sac " + CurrentWeight.ToString("0.0") + "/" + maximumWeight.ToString("0")
                + " kg | Rations " + Count(Item.Ration)
                + " | Eau " + Count(Item.Water)
                + " | Tissu " + Count(Item.Cloth)
                + " | Herbes " + Count(Item.MedicalHerb)
                + " | Bandages " + Count(Item.Bandage);
        }

        private void RecalculateWeight()
        {
            CurrentWeight = 0f;
            for (int i = 0; i <= (int)Item.Bandage; i++)
            {
                Item item = (Item)i;
                CurrentWeight += Count(item) * WeightOf(item);
            }
        }

        private static bool IsValidItem(Item item)
        {
            return item == Item.Ration || item == Item.Water || item == Item.Cloth ||
                item == Item.MedicalHerb || item == Item.Bandage;
        }

        private static string ItemLabel(Item item)
        {
            switch (item)
            {
                case Item.Ration: return "ration";
                case Item.Water: return "eau";
                case Item.Cloth: return "tissu";
                case Item.MedicalHerb: return "herbe médicinale";
                default: return "bandage";
            }
        }
    }
}