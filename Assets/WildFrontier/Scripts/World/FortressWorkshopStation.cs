using UnityEngine;
using WildFrontier.Survival;

namespace WildFrontier.World
{
    /// <summary>Offline crafting station inside the citadel workshop.</summary>
    public sealed class FortressWorkshopStation : MonoBehaviour
    {
        public enum Recipe { Bandage, WarmJacket, RainCoat, TrailBoots, BackpackUpgrade }

        public static readonly System.Collections.Generic.List<FortressWorkshopStation> ActiveStations =
            new System.Collections.Generic.List<FortressWorkshopStation>();

        [SerializeField] private string stationId = "citadel_workshop_bandage";
        [SerializeField] private string displayName = "Établi de soins";
        [SerializeField] private Recipe recipe = Recipe.Bandage;

        public string DisplayName => displayName;

        public void Configure(string id, string title, Recipe selectedRecipe)
        {
            if (!string.IsNullOrWhiteSpace(id)) stationId = id.Trim();
            if (!string.IsNullOrWhiteSpace(title)) displayName = title.Trim();
            recipe = selectedRecipe;
        }

        private void OnEnable()
        {
            if (!ActiveStations.Contains(this)) ActiveStations.Add(this);
        }

        private void OnDisable() { ActiveStations.Remove(this); }
        private void OnDestroy() { ActiveStations.Remove(this); }

        public bool TryCraft(GameObject player, out string message)
        {
            if (player == null)
            {
                message = "Aucun survivant à équiper.";
                return false;
            }

            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (network != null && network.IsListening)
            {
                message = "Atelier verrouillé en ligne : les recettes et inventaires doivent être validés par le serveur.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(stationId))
            {
                message = "Identifiant d'établi invalide.";
                return false;
            }

            SurvivalInventory inventory = player.GetComponent<SurvivalInventory>();
            if (inventory == null)
            {
                message = "Inventaire indisponible.";
                return false;
            }

            switch (recipe)
            {
                case Recipe.Bandage:
                    return inventory.TryCraftBandage(out message);
                case Recipe.WarmJacket:
                    return inventory.TryCraftClothing(SurvivalInventory.Item.WarmJacket, out message);
                case Recipe.RainCoat:
                    return inventory.TryCraftClothing(SurvivalInventory.Item.RainCoat, out message);
                case Recipe.TrailBoots:
                    return inventory.TryCraftClothing(SurvivalInventory.Item.TrailBoots, out message);
                case Recipe.BackpackUpgrade:
                    return inventory.TryUpgradeBackpack(out message);
                default:
                    message = "Recette inconnue.";
                    return false;
            }
        }
    }
}
