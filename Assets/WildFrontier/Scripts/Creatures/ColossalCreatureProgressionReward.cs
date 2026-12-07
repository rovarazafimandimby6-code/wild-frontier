using UnityEngine;
using WildFrontier.Progression;

namespace WildFrontier.Creatures
{
    /// <summary>Awards nearby survivors once when this colossal creature is defeated.</summary>
    [DisallowMultipleComponent]
    public sealed class ColossalCreatureProgressionReward : MonoBehaviour
    {
        [SerializeField] private ColossalCreatureCombat creature;
        [SerializeField, Min(0)] private int experienceReward = 500;
        [SerializeField, Min(1f)] private float participationRadius = 120f;
        [SerializeField] private bool rewardAllNearbySurvivors = true;

        private bool paidOut;

        private void Awake()
        {
            if (creature == null) creature = GetComponent<ColossalCreatureCombat>();
        }

        private void OnEnable()
        {
            if (creature != null) creature.CreatureDefeated += OnDefeated;
        }

        private void OnDisable()
        {
            if (creature != null) creature.CreatureDefeated -= OnDefeated;
        }

        private void OnDefeated()
        {
            if (paidOut || experienceReward <= 0) return;
            paidOut = true;

            SurvivorProgression[] survivors = FindObjectsOfType<SurvivorProgression>();
            SurvivorProgression nearest = null;
            float nearestDistance = float.MaxValue;
            foreach (SurvivorProgression survivor in survivors)
            {
                if (survivor == null) continue;
                float distance = Vector3.Distance(transform.position, survivor.transform.position);
                if (distance > participationRadius) continue;
                if (rewardAllNearbySurvivors)
                {
                    survivor.AddExperience(experienceReward, "Colossal creature defeated");
                }
                else if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = survivor;
                }
            }
            if (!rewardAllNearbySurvivors && nearest != null)
                nearest.AddExperience(experienceReward, "Colossal creature defeated");
        }
    }
}