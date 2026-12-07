using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.Survival
{
    /// <summary>Tracks each player collider so multi-collider characters do not lose shelter state early.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SurvivalShelterZone : MonoBehaviour
    {
        private readonly Dictionary<SurvivalConditionController, HashSet<Collider>> restingOccupants =
            new Dictionary<SurvivalConditionController, HashSet<Collider>>();
        private readonly Dictionary<SurvivalExposureController, HashSet<Collider>> shelteredOccupants =
            new Dictionary<SurvivalExposureController, HashSet<Collider>>();

        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            SurvivalConditionController condition = other.GetComponentInParent<SurvivalConditionController>();
            if (condition != null) AddOccupant(restingOccupants, condition, other);
            SurvivalExposureController exposure = other.GetComponentInParent<SurvivalExposureController>();
            if (exposure != null) AddOccupant(shelteredOccupants, exposure, other);
        }

        private void OnTriggerExit(Collider other)
        {
            SurvivalConditionController condition = other.GetComponentInParent<SurvivalConditionController>();
            if (condition != null) RemoveOccupant(restingOccupants, condition, other);
            SurvivalExposureController exposure = other.GetComponentInParent<SurvivalExposureController>();
            if (exposure != null) RemoveOccupant(shelteredOccupants, exposure, other);
        }

        private static void AddOccupant<T>(Dictionary<T, HashSet<Collider>> occupants, T controller, Collider collider)
            where T : Component
        {
            if (!occupants.TryGetValue(controller, out HashSet<Collider> colliders))
            {
                colliders = new HashSet<Collider>();
                occupants.Add(controller, colliders);
            }
            if (colliders.Add(collider) && colliders.Count == 1)
            {
                if (controller is SurvivalConditionController condition) condition.SetResting(true);
                if (controller is SurvivalExposureController exposure) exposure.SetSheltered(true);
            }
        }

        private static void RemoveOccupant<T>(Dictionary<T, HashSet<Collider>> occupants, T controller, Collider collider)
            where T : Component
        {
            if (!occupants.TryGetValue(controller, out HashSet<Collider> colliders)) return;
            colliders.Remove(collider);
            if (colliders.Count > 0) return;
            occupants.Remove(controller);
            if (controller is SurvivalConditionController condition) condition.SetResting(false);
            if (controller is SurvivalExposureController exposure) exposure.SetSheltered(false);
        }

        private void OnDisable()
        {
            foreach (SurvivalConditionController condition in restingOccupants.Keys)
                if (condition != null) condition.SetResting(false);
            foreach (SurvivalExposureController exposure in shelteredOccupants.Keys)
                if (exposure != null) exposure.SetSheltered(false);
            restingOccupants.Clear();
            shelteredOccupants.Clear();
        }
    }
}