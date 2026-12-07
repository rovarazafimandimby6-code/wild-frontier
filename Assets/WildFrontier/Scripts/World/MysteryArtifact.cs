using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>Persistent, offline discovery record for a hidden world relic.</summary>
    public sealed class MysteryArtifact : MonoBehaviour
    {
        public static readonly List<MysteryArtifact> ActiveArtifacts = new List<MysteryArtifact>();

        [SerializeField] private string artifactId;
        [SerializeField] private string displayName;
        [SerializeField, TextArea(2, 5)] private string description;
        [SerializeField, Min(0)] private int experienceReward = 25;

        private string SaveKey { get { return "WildFrontier.V1.Artifact." + artifactId; } }
        private const string TotalArtifactXPKey = "WildFrontier.V1.Artifact.TotalXP";
        public string DisplayName { get { return displayName; } }
        public string Description { get { return description; } }

        public void Configure(string id, string title, string details, int reward)
        {
            artifactId = id;
            displayName = title;
            description = details;
            experienceReward = Mathf.Clamp(reward, 0, 10000);
        }

        private void OnEnable()
        {
            if (!ActiveArtifacts.Contains(this)) ActiveArtifacts.Add(this);
        }

        private void OnDisable()
        {
            ActiveArtifacts.Remove(this);
        }

        public bool TryDiscover(out int reward)
        {
            reward = 0;
            if (string.IsNullOrEmpty(artifactId)) return false;
            if (PlayerPrefs.GetInt(SaveKey, 0) == 1) return false;

            PlayerPrefs.SetInt(SaveKey, 1);
            int discoveries = Mathf.Clamp(
                PlayerPrefs.GetInt("WildFrontier.V1.Artifact.DiscoveryCount", 0), 0, 99999);
            PlayerPrefs.SetInt("WildFrontier.V1.Artifact.DiscoveryCount",
                Mathf.Min(99999, discoveries + 1));
            int totalXP = Mathf.Clamp(PlayerPrefs.GetInt(TotalArtifactXPKey, 0), 0, 1000000000);
            PlayerPrefs.SetInt(TotalArtifactXPKey,
                totalXP > 1000000000 - experienceReward ? 1000000000 : totalXP + experienceReward);
            PlayerPrefs.Save();
            reward = experienceReward;
            if (FrontierCharacterProgression.Instance != null)
                FrontierCharacterProgression.Instance.AddExperience(experienceReward);
            return true;
        }
    }
}