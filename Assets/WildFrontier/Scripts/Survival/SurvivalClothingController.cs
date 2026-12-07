using UnityEngine;

namespace WildFrontier.Survival
{
    /// <summary>Equips practical clothing from inventory and applies rain protection.</summary>
    public sealed class SurvivalClothingController : MonoBehaviour
    {
        private const string OuterwearKey = "WildFrontier.V1.Clothing.Outerwear";
        private const string BootsKey = "WildFrontier.V1.Clothing.Boots";

        private SurvivalInventory inventory;
        private SurvivalExposureController exposure;

        public SurvivalInventory.Item EquippedOuterwear =>
            (SurvivalInventory.Item)PlayerPrefs.GetInt(OuterwearKey, -1);
        public bool HasOuterwear => PlayerPrefs.GetInt(OuterwearKey, -1) >= 0;
        public bool HasTrailBoots => PlayerPrefs.GetInt(BootsKey, 0) == 1;

        private void Awake()
        {
            inventory = GetComponent<SurvivalInventory>();
            exposure = GetComponent<SurvivalExposureController>();
            SanitizeSavedEquipment();
            ApplyProtection();
        }

        private void SanitizeSavedEquipment()
        {
            int outerwear = PlayerPrefs.GetInt(OuterwearKey, -1);
            if (outerwear != -1 &&
                outerwear != (int)SurvivalInventory.Item.WarmJacket &&
                outerwear != (int)SurvivalInventory.Item.RainCoat)
            {
                PlayerPrefs.SetInt(OuterwearKey, -1);
            }

            int boots = PlayerPrefs.GetInt(BootsKey, 0);
            if (boots != 0 && boots != 1)
                PlayerPrefs.SetInt(BootsKey, 0);

            PlayerPrefs.Save();
        }

        public bool TryEquip(SurvivalInventory.Item item, out string message)
        {
            if (inventory == null) inventory = GetComponent<SurvivalInventory>();
            if (inventory == null)
            {
                message = "Inventaire indisponible.";
                return false;
            }

            bool isOuterwear = item == SurvivalInventory.Item.WarmJacket ||
                               item == SurvivalInventory.Item.RainCoat;
            bool isBoots = item == SurvivalInventory.Item.TrailBoots;
            if (!isOuterwear && !isBoots)
            {
                message = "Cet objet n'est pas un vêtement équipable.";
                return false;
            }

            int previous = PlayerPrefs.GetInt(isOuterwear ? OuterwearKey : BootsKey, -1);
            if (isOuterwear && previous != -1 && previous != (int)SurvivalInventory.Item.WarmJacket &&
                previous != (int)SurvivalInventory.Item.RainCoat)
            {
                previous = -1;
                PlayerPrefs.SetInt(OuterwearKey, -1);
            }
            if (isBoots && previous != 0 && previous != 1)
            {
                previous = 0;
                PlayerPrefs.SetInt(BootsKey, 0);
            }
            if (isBoots && previous == 1 || isOuterwear && previous == (int)item)
            {
                message = "Cet équipement est déjà porté.";
                return false;
            }

            if (!inventory.TryConsume(item, 1, out message))
                return false;

            if (isOuterwear && previous >= 0)
            {
                if (!inventory.TryAdd((SurvivalInventory.Item)previous, 1, out message))
                {
                    inventory.TryAdd(item, 1, out string ignored);
                    return false;
                }
            }
            PlayerPrefs.SetInt(isOuterwear ? OuterwearKey : BootsKey,
                isBoots ? 1 : (int)item);
            PlayerPrefs.Save();
            ApplyProtection();
            message = "Équipement mis : " + item + ".";
            return true;
        }

        public bool TryUnequipOuterwear(out string message)
        {
            int previous = PlayerPrefs.GetInt(OuterwearKey, -1);
            if (previous < 0)
            {
                message = "Aucun vêtement supérieur équipé.";
                return false;
            }
            if (inventory == null) inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || !inventory.TryAdd((SurvivalInventory.Item)previous, 1, out message))
                return false;
            PlayerPrefs.SetInt(OuterwearKey, -1);
            PlayerPrefs.Save();
            ApplyProtection();
            message = "Vêtement rangé dans le sac.";
            return true;
        }

        public bool TryUnequipBoots(out string message)
        {
            if (!HasTrailBoots)
            {
                message = "Aucune botte équipée.";
                return false;
            }
            if (inventory == null) inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || !inventory.TryAdd(SurvivalInventory.Item.TrailBoots, 1, out message))
                return false;
            PlayerPrefs.SetInt(BootsKey, 0);
            PlayerPrefs.Save();
            ApplyProtection();
            message = "Bottes rangées dans le sac.";
            return true;
        }

        private void ApplyProtection()
        {
            if (exposure == null) exposure = GetComponent<SurvivalExposureController>();
            float protection = 0f;
            int outerwear = PlayerPrefs.GetInt(OuterwearKey, -1);
            if (outerwear == (int)SurvivalInventory.Item.WarmJacket) protection = 0.25f;
            if (outerwear == (int)SurvivalInventory.Item.RainCoat) protection = 0.78f;
            if (exposure != null) exposure.SetRainProtection(protection);
            SurvivalConditionController condition = GetComponent<SurvivalConditionController>();
            if (condition != null) condition.SetTrailBootsEquipped(HasTrailBoots);
        }
    }
}