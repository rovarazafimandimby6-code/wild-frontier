using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>
    /// Applies a regional weather profile while the player is inside a world trigger.
    /// Uses a small collider set so multi-collider player rigs do not reset the climate early.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class FrontierClimateZone : MonoBehaviour
    {
        [SerializeField] private FrontierAtmosphereController.ClimateRegion region =
            FrontierAtmosphereController.ClimateRegion.Highlands;

        private readonly HashSet<Collider> playerColliders = new HashSet<Collider>();
        private FrontierAtmosphereController atmosphere;

        public void Configure(FrontierAtmosphereController.ClimateRegion climateRegion)
        {
            region = climateRegion;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerColliders.Add(other);
            if (atmosphere == null)
                atmosphere = FindObjectOfType<FrontierAtmosphereController>();
            if (atmosphere != null)
                atmosphere.SetRegion(region);
        }

        private void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
                return;

            playerColliders.Remove(other);
            if (playerColliders.Count > 0)
                return;

            if (atmosphere == null)
                atmosphere = FindObjectOfType<FrontierAtmosphereController>();
            if (atmosphere != null && atmosphere.CurrentRegion == region)
                atmosphere.SetRegion(FrontierAtmosphereController.ClimateRegion.Highlands);
        }

        private void OnDisable()
        {
            playerColliders.Clear();
        }
    }
}
