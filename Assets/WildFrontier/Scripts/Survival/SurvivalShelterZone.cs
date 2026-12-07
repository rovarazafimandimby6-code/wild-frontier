using UnityEngine;

namespace WildFrontier.Survival
{
    /// <summary>Marks a physical shelter interior as a place where deliberate rest can recover fatigue.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SurvivalShelterZone : MonoBehaviour
    {
        private void Reset()
        {
            GetComponent<BoxCollider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            SurvivalConditionController condition = other.GetComponent<SurvivalConditionController>();
            if (condition == null) condition = other.GetComponentInParent<SurvivalConditionController>();
            if (condition != null) condition.SetResting(true);
            SurvivalExposureController exposure = other.GetComponent<SurvivalExposureController>();
            if (exposure == null) exposure = other.GetComponentInParent<SurvivalExposureController>();
            if (exposure != null) exposure.SetSheltered(true);
        }

        private void OnTriggerExit(Collider other)
        {
            SurvivalConditionController condition = other.GetComponent<SurvivalConditionController>();
            if (condition == null) condition = other.GetComponentInParent<SurvivalConditionController>();
            if (condition != null) condition.SetResting(false);
            SurvivalExposureController exposure = other.GetComponent<SurvivalExposureController>();
            if (exposure == null) exposure = other.GetComponentInParent<SurvivalExposureController>();
            if (exposure != null) exposure.SetSheltered(false);
        }
    }
}