using System.Collections.Generic;
using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Survival;

namespace WildFrontier.World
{
    /// <summary>Paid-by-supplies field treatment point for the offline fortress infirmary.</summary>
    public sealed class FortressMedicalStation : MonoBehaviour
    {
        public static readonly List<FortressMedicalStation> ActiveStations =
            new List<FortressMedicalStation>();

        [SerializeField] private string displayName = "Infirmerie du fort";
        public string DisplayName => displayName;

        public void Configure(string title)
        {
            displayName = string.IsNullOrWhiteSpace(title) ? "Infirmerie du fort" : title.Trim();
        }

        private void OnEnable()
        {
            if (!ActiveStations.Contains(this)) ActiveStations.Add(this);
        }

        private void OnDisable() { ActiveStations.Remove(this); }
        private void OnDestroy() { ActiveStations.Remove(this); }

        public bool Treat(GameObject player, out string message)
        {
            if (player == null)
            {
                message = "Aucun survivant à soigner.";
                return false;
            }

            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (network != null && network.IsListening)
            {
                message = "Les soins de l'infirmerie seront disponibles en ligne après leur synchronisation serveur.";
                return false;
            }

            SurvivalInventory inventory = player.GetComponent<SurvivalInventory>();
            if (inventory == null)
            {
                message = "Inventaire médical indisponible.";
                return false;
            }

            PlayerInjuryController injury = player.GetComponent<PlayerInjuryController>();
            if (injury != null && injury.HasContusion)
                return inventory.TryTreatContusion(injury, out message);

            HealthComponent health = player.GetComponent<HealthComponent>();
            if (health != null && health.CurrentHealth < health.MaxHealth - 0.1f)
                return inventory.TryUseBandage(health, out message);

            message = "Aucune blessure à traiter. L'infirmerie ne consomme pas de fournitures inutilement.";
            return false;
        }
    }
}
