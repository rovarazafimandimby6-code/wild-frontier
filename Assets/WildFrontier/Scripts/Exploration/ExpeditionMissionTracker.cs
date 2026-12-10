using System;
using UnityEngine;
using WildFrontier.Survival;
using WildFrontier.World;

namespace WildFrontier.Exploration
{
    /// <summary>
    /// Tracks persistent local recovery objectives for exploration battalions.
    /// Multiplayer/server-authoritative progression is a later integration step.
    /// </summary>
    public sealed class ExpeditionMissionTracker : MonoBehaviour
    {
        [Serializable]
        public sealed class Mission
        {
            public string id;
            public string title;
            public SurvivalInventory.Item requiredItem;
            [Min(1)] public int target = 1;
            [NonSerialized] public int progress;
            public bool IsComplete => progress >= target;
        }

        [SerializeField] private Mission[] missions =
        {
            new Mission { id = "food_supply", title = "Ravitaillement", requiredItem = SurvivalInventory.Item.CannedFood, target = 6 },
            new Mission { id = "field_medicine", title = "Réserve médicale", requiredItem = SurvivalInventory.Item.Medicine, target = 4 },
            new Mission { id = "vehicle_repair", title = "Pièces de réparation", requiredItem = SurvivalInventory.Item.MechanicalParts, target = 5 },
            new Mission { id = "ancient_relics", title = "Récupération d'artefacts", requiredItem = SurvivalInventory.Item.AncientRelic, target = 2 },
            new Mission { id = "research_records", title = "Données d'exploration", requiredItem = SurvivalInventory.Item.ResearchData, target = 4 },
            new Mission { id = "seed_bank", title = "Banque de semences", requiredItem = SurvivalInventory.Item.Seeds, target = 8 }
        };

        private const string Prefix = "WildFrontier.ExpeditionMission.";
        public event Action MissionsChanged;

        public int CompletedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < missions.Length; i++)
                    if (missions[i] != null && missions[i].IsComplete) count++;
                return count;
            }
        }

        private void Awake()
        {
            if (missions == null) missions = new Mission[0];
            for (int i = 0; i < missions.Length; i++)
            {
                if (missions[i] == null) missions[i] = new Mission();
                if (string.IsNullOrWhiteSpace(missions[i].id)) missions[i].id = "mission_" + i;
                if (string.IsNullOrWhiteSpace(missions[i].title)) missions[i].title = "Objectif d'expédition";
                missions[i].target = Mathf.Clamp(missions[i].target, 1, 999);
                missions[i].progress = Mathf.Clamp(
                    PlayerPrefs.GetInt(Prefix + missions[i].id, 0), 0, missions[i].target);
            }
        }

        private void OnEnable()
        {
            ExpeditionSupplyCache.ItemsRecovered += OnItemsRecovered;
        }

        private void OnDisable()
        {
            ExpeditionSupplyCache.ItemsRecovered -= OnItemsRecovered;
        }

        public string GetMissionSummary()
        {
            string summary = "EXPÉDITIONS " + CompletedCount + "/" + missions.Length + " objectifs";
            for (int i = 0; i < missions.Length; i++)
            {
                Mission mission = missions[i];
                if (mission == null) continue;
                summary += "\n" + (mission.IsComplete ? "[TERMINÉ] " : "[EN COURS] ")
                    + mission.title + " : " + mission.progress + "/" + mission.target;
            }
            return summary;
        }

        public bool IsMissionComplete(string missionId)
        {
            Mission mission = FindMission(missionId);
            return mission != null && mission.IsComplete;
        }

        private void OnItemsRecovered(SurvivalInventory.Item item, int amount)
        {
            if (amount <= 0) return;
            bool changed = false;
            for (int i = 0; i < missions.Length; i++)
            {
                Mission mission = missions[i];
                if (mission == null || mission.requiredItem != item || mission.IsComplete) continue;
                bool wasComplete = mission.IsComplete;
                mission.progress = Mathf.Min(mission.target, mission.progress + amount);
                PlayerPrefs.SetInt(Prefix + mission.id, mission.progress);
                if (!wasComplete && mission.IsComplete)
                {
                    FrontierCharacterProgression progression = GetComponent<FrontierCharacterProgression>();
                    if (progression != null)
                        progression.AddExperience(140 + mission.target * 30);
                    Debug.Log("Expédition terminée : " + mission.title + " | récompense XP.");
                }
                changed = true;
            }
            if (!changed) return;
            PlayerPrefs.Save();
            MissionsChanged?.Invoke();
            Debug.Log(GetMissionSummary());
        }

        private Mission FindMission(string id)
        {
            for (int i = 0; i < missions.Length; i++)
                if (missions[i] != null && missions[i].id == id) return missions[i];
            return null;
        }
    }
}