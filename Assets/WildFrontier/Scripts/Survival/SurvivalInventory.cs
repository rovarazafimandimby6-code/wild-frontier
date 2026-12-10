using System;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Survival
{
    /// <summary>Small offline survival inventory with a strict carried-weight limit.</summary>
    public sealed class SurvivalInventory : MonoBehaviour
    {
        public enum Item { Ration, Water, Cloth, MedicalHerb, Bandage, CannedFood, DriedMeat, Fruit, CookedMeal, Leather, Tent, Firewood, RawMeat, RawFish, DirtyWater, WarmJacket, RainCoat, TrailBoots, AncientRelic, ResearchData, MechanicalParts, Seeds, Medicine }

        [SerializeField, Min(4f)] private float maximumWeight = 24f;
        private const string Prefix = "WildFrontier.V1.Survival.";
        private bool onlineSessionActive;

        /// <summary>Prevents local PlayerPrefs inventory transactions while online inventory is not server-authoritative.</summary>
        public void SetOnlineSessionActive(bool active)
        {
            onlineSessionActive = active;
        }

        private bool RejectOnlineMutation(out string message)
        {
            if (!onlineSessionActive)
            {
                message = string.Empty;
                return false;
            }

            message = "Inventaire temporairement verrouillé en ligne : les échanges sécurisés côté serveur ne sont pas encore activés.";
            return true;
        }
        private const string BackpackKey = "WildFrontier.V1.Survival.BackpackTier";
        public int BackpackTier => Mathf.Clamp(PlayerPrefs.GetInt(BackpackKey, 0), 0, 3);
        public string BackpackName => BackpackTier == 0 ? "Sacoche" : BackpackTier == 1 ? "Petit sac" : BackpackTier == 2 ? "Sac de randonnée" : "Grand sac d'expédition";
        public float MaximumWeight => maximumWeight + BackpackTier * 8f;
        public float CurrentWeight { get; private set; }
        public bool CanCraftBandage => Count(Item.Cloth) >= 1 && Count(Item.MedicalHerb) >= 2;
        public bool CanUseBandage => Count(Item.Bandage) > 0;
        public event Action InventoryChanged;

        private void Awake()
        {
            SanitizeSettings();
            SanitizeSavedInventory();
            RecalculateWeight();
        }

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            maximumWeight = !float.IsNaN(maximumWeight) && !float.IsInfinity(maximumWeight)
                ? Mathf.Clamp(maximumWeight, 4f, 250f) : 24f;
        }

        public int Count(Item item)
        {
            if (!IsValidItem(item)) return 0;
            return Mathf.Clamp(PlayerPrefs.GetInt(Prefix + item, 0), 0, 999);
        }

        private void SanitizeSavedInventory()
        {
            bool changed = false;
            for (int i = 0; i <= (int)Item.Medicine; i++)
            {
                Item item = (Item)i;
                string key = Prefix + item;
                if (!PlayerPrefs.HasKey(key)) continue;

                int saved = PlayerPrefs.GetInt(key, 0);
                int safe = Mathf.Clamp(saved, 0, 999);
                if (saved == safe) continue;

                PlayerPrefs.SetInt(key, safe);
                changed = true;
            }

            int savedTier = PlayerPrefs.GetInt(BackpackKey, 0);
            int safeTier = Mathf.Clamp(savedTier, 0, 3);
            if (savedTier != safeTier)
            {
                PlayerPrefs.SetInt(BackpackKey, safeTier);
                changed = true;
            }

            if (changed) PlayerPrefs.Save();
        }

        public float WeightOf(Item item)
        {
            switch (item)
            {
                case Item.Water: return 1.5f;
                case Item.Cloth: return 0.5f;
                case Item.MedicalHerb: return 0.25f;
                case Item.Bandage: return 0.35f;
                case Item.CannedFood: return 0.45f;
                case Item.DriedMeat: return 0.25f;
                case Item.Fruit: return 0.3f;
                case Item.CookedMeal: return 0.55f;
                case Item.Leather: return 0.8f;
                case Item.Tent: return 4.5f;
                case Item.Firewood: return 1.2f;
                case Item.RawMeat: return 0.55f;
                case Item.RawFish: return 0.45f;
                case Item.DirtyWater: return 1.5f;
                case Item.WarmJacket: return 1.4f;
                case Item.RainCoat: return 1.1f;
                case Item.TrailBoots: return 1.6f;
                case Item.AncientRelic: return 0.8f;
                case Item.ResearchData: return 0.1f;
                case Item.MechanicalParts: return 1.3f;
                case Item.Seeds: return 0.2f;
                case Item.Medicine: return 0.3f;
                default: return 1f;
            }
        }

        public bool TryAdd(Item item, int amount, out string message)
        {
            if (RejectOnlineMutation(out message)) return false;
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
            if (CurrentWeight + required > MaximumWeight)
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

        /// <summary>
        /// Offline death penalty: a small portion of carried expedition valuables is lost.
        /// Food, medicine, clothing, tools, equipment and backpack upgrades are preserved.
        /// </summary>
        public string ApplyDeathLoss()
        {
            if (RejectOnlineMutation(out string blocked)) return blocked;

            Item[] valuables = { Item.AncientRelic, Item.ResearchData, Item.MechanicalParts };
            string summary = string.Empty;
            for (int i = 0; i < valuables.Length; i++)
            {
                int carried = Count(valuables[i]);
                int lost = Mathf.FloorToInt(carried * 0.2f);
                if (lost <= 0) continue;

                PlayerPrefs.SetInt(Prefix + valuables[i], carried - lost);
                summary += (summary.Length == 0 ? string.Empty : ", ") +
                    lost + " " + ItemLabel(valuables[i]);
            }

            if (summary.Length == 0)
                return "Aucun objet précieux perdu : vos réserves et votre équipement sont conservés.";

            PlayerPrefs.Save();
            RecalculateWeight();
            InventoryChanged?.Invoke();
            return "Butin perdu pendant l'évacuation : " + summary + ".";
        }

        public bool TryConsume(Item item, int amount, out string message)
        {
            if (RejectOnlineMutation(out message)) return false;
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


        public bool TryUpgradeBackpack(out string message)
        {
            if (RejectOnlineMutation(out message)) return false;
            int tier = BackpackTier;
            if (tier >= 3)
            {
                message = "Votre sac est déjà au niveau maximal.";
                return false;
            }
            int clothCost = tier == 0 ? 2 : tier == 1 ? 3 : 4;
            int leatherCost = tier == 0 ? 1 : tier == 1 ? 2 : 3;
            if (Count(Item.Cloth) < clothCost || Count(Item.Leather) < leatherCost)
            {
                message = "Matériaux requis : " + clothCost + " tissus et " + leatherCost + " cuirs.";
                return false;
            }
            PlayerPrefs.SetInt(Prefix + Item.Cloth, Count(Item.Cloth) - clothCost);
            PlayerPrefs.SetInt(Prefix + Item.Leather, Count(Item.Leather) - leatherCost);
            PlayerPrefs.SetInt(BackpackKey, tier + 1);
            PlayerPrefs.Save();
            RecalculateWeight();
            InventoryChanged?.Invoke();
            message = "Sac amélioré : " + BackpackName + " (" + MaximumWeight.ToString("0") + " kg).";
            return true;
        }


        public bool TryCraftClothing(Item clothing, out string message)
        {
            if (RejectOnlineMutation(out message)) return false;
            int clothCost;
            int leatherCost;
            switch (clothing)
            {
                case Item.WarmJacket: clothCost = 3; leatherCost = 2; break;
                case Item.RainCoat: clothCost = 4; leatherCost = 1; break;
                case Item.TrailBoots: clothCost = 2; leatherCost = 3; break;
                default:
                    message = "Cette recette ne permet pas de fabriquer cet objet.";
                    return false;
            }

            if (Count(clothing) >= 99)
            {
                message = "Vous possédez déjà suffisamment de cet équipement.";
                return false;
            }
            if (Count(Item.Cloth) < clothCost || Count(Item.Leather) < leatherCost)
            {
                message = "Matériaux requis : " + clothCost + " tissus et " + leatherCost + " cuirs.";
                return false;
            }

            RecalculateWeight();
            float resultingWeight = CurrentWeight - clothCost * WeightOf(Item.Cloth) -
                leatherCost * WeightOf(Item.Leather) + WeightOf(clothing);
            if (resultingWeight > MaximumWeight)
            {
                message = "Pas assez de place dans le sac pour le nouvel équipement.";
                return false;
            }

            PlayerPrefs.SetInt(Prefix + Item.Cloth, Count(Item.Cloth) - clothCost);
            PlayerPrefs.SetInt(Prefix + Item.Leather, Count(Item.Leather) - leatherCost);
            PlayerPrefs.SetInt(Prefix + clothing, Count(clothing) + 1);
            PlayerPrefs.Save();
            RecalculateWeight();
            InventoryChanged?.Invoke();
            message = "Équipement fabriqué : " + ItemLabel(clothing) + ".";
            return true;
        }

        public bool TryCraftBandage(out string message)
        {
            if (RejectOnlineMutation(out message)) return false;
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
            RecalculateWeight();
            float resultingWeight = CurrentWeight - WeightOf(Item.Cloth) -
                2f * WeightOf(Item.MedicalHerb) + WeightOf(Item.Bandage);
            if (resultingWeight > MaximumWeight)
            {
                message = "Pas assez de place dans le sac pour fabriquer ce bandage.";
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

        /// <summary>Consumes medical supplies to reduce blunt-trauma contusions.</summary>
        public bool TryTreatContusion(PlayerInjuryController injury, out string message)
        {
            if (RejectOnlineMutation(out message)) return false;
            if (injury == null || !injury.HasContusion)
            {
                message = "Aucune contusion à traiter.";
                return false;
            }

            Item treatmentItem;
            float treatmentStrength;
            if (Count(Item.Medicine) > 0)
            {
                treatmentItem = Item.Medicine;
                treatmentStrength = 0.65f;
            }
            else if (Count(Item.Bandage) > 0)
            {
                treatmentItem = Item.Bandage;
                treatmentStrength = 0.30f;
            }
            else
            {
                message = "Ressources insuffisantes : médicament ou bandage requis.";
                return false;
            }

            if (!TryConsume(treatmentItem, 1, out message)) return false;
            injury.TreatContusion(treatmentStrength);
            message = (treatmentItem == Item.Medicine ? "Médicament" : "Bandage") +
                " utilisé : contusion réduite.";
            return true;
        }

        public bool TryUseBandage(HealthComponent health, out string message)
        {
            if (RejectOnlineMutation(out message)) return false;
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
            return BackpackName + " " + CurrentWeight.ToString("0.0") + "/" + MaximumWeight.ToString("0")
                + " kg | Rations " + Count(Item.Ration)
                + " | Eau " + Count(Item.Water)
                + " | Tissu " + Count(Item.Cloth)
                + " | Herbes " + Count(Item.MedicalHerb)
                + " | Bandages " + Count(Item.Bandage)
                + " | Conserves " + Count(Item.CannedFood)
                + " | Viande séchée " + Count(Item.DriedMeat)
                + " | Fruits " + Count(Item.Fruit)
                + " | Repas " + Count(Item.CookedMeal)
                + " | Tentes " + Count(Item.Tent)
                + " | Bois " + Count(Item.Firewood)
                + " | Viande crue " + Count(Item.RawMeat)
                + " | Poisson cru " + Count(Item.RawFish)
                + " | Eau non potable " + Count(Item.DirtyWater)
                + " | Vestes " + Count(Item.WarmJacket)
                + " | Imperméables " + Count(Item.RainCoat)
                + " | Bottes " + Count(Item.TrailBoots)
                + " | Artefacts " + Count(Item.AncientRelic)
                + " | Données " + Count(Item.ResearchData)
                + " | Pièces mécaniques " + Count(Item.MechanicalParts)
                + " | Semences " + Count(Item.Seeds)
                + " | Médicaments " + Count(Item.Medicine);
        }

        private void RecalculateWeight()
        {
            CurrentWeight = 0f;
            for (int i = 0; i <= (int)Item.Medicine; i++)
            {
                Item item = (Item)i;
                CurrentWeight += Count(item) * WeightOf(item);
            }
        }

        private static bool IsValidItem(Item item)
        {
            return item == Item.Ration || item == Item.Water || item == Item.Cloth ||
                item == Item.MedicalHerb || item == Item.Bandage || item == Item.CannedFood ||
                item == Item.DriedMeat || item == Item.Fruit || item == Item.CookedMeal ||
                item == Item.Leather || item == Item.Tent || item == Item.Firewood ||
                item == Item.RawMeat || item == Item.RawFish || item == Item.DirtyWater ||
                item == Item.WarmJacket || item == Item.RainCoat || item == Item.TrailBoots ||
                item == Item.AncientRelic || item == Item.ResearchData || item == Item.MechanicalParts ||
                item == Item.Seeds || item == Item.Medicine;
        }

        private static string ItemLabel(Item item)
        {
            switch (item)
            {
                case Item.Ration: return "ration";
                case Item.Water: return "eau";
                case Item.Cloth: return "tissu";
                case Item.MedicalHerb: return "herbe médicinale";
                case Item.Bandage: return "bandage";
                case Item.CannedFood: return "conserve";
                case Item.DriedMeat: return "viande séchée";
                case Item.Fruit: return "fruit";
                case Item.CookedMeal: return "repas cuisiné";
                case Item.Leather: return "cuir";
                case Item.Tent: return "tente";
                case Item.Firewood: return "bois de chauffage";
                case Item.RawMeat: return "viande crue";
                case Item.RawFish: return "poisson cru";
                case Item.DirtyWater: return "eau non potable";
                case Item.WarmJacket: return "veste chaude";
                case Item.RainCoat: return "imperméable";
                case Item.TrailBoots: return "bottes de randonnée";
                case Item.AncientRelic: return "artefact ancien";
                case Item.ResearchData: return "données de recherche";
                case Item.MechanicalParts: return "pièces mécaniques";
                case Item.Seeds: return "semences";
                case Item.Medicine: return "médicament";
                default: return "objet inconnu";
            }
        }
    }
}