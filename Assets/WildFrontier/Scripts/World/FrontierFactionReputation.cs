using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>Persistent reputation with the refuge, survivor settlements and field explorers.</summary>
    public sealed class FrontierFactionReputation : MonoBehaviour
    {
        public static FrontierFactionReputation Instance { get; private set; }

        private const string Prefix = "WildFrontier.V1.Reputation.";
        public int Refuge { get; private set; }
        public int Survivors { get; private set; }
        public int Explorers { get; private set; }
        public string LastDecision { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            Refuge = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Refuge", 0), -100, 100);
            Survivors = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Survivors", 0), -100, 100);
            Explorers = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Explorers", 0), -100, 100);
            LastDecision = PlayerPrefs.GetString(Prefix + "Decision", string.Empty);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public bool HasChosenChapterOne => !string.IsNullOrEmpty(LastDecision);

        public bool ApplyChapterOneDecision(bool protectRefuge)
        {
            if (HasChosenChapterOne)
                return false;

            if (protectRefuge)
            {
                Refuge = Mathf.Clamp(Refuge + 15, -100, 100);
                Survivors = Mathf.Clamp(Survivors - 5, -100, 100);
                LastDecision = "secret";
            }
            else
            {
                Survivors = Mathf.Clamp(Survivors + 15, -100, 100);
                Refuge = Mathf.Clamp(Refuge - 5, -100, 100);
                Explorers = Mathf.Clamp(Explorers + 5, -100, 100);
                LastDecision = "truth";
            }

            Save();
            return true;
        }

        public string GetSummary()
        {
            return "REFUGE : " + Format(Refuge)
                + "    SURVIVANTS : " + Format(Survivors)
                + "    EXPLORATEURS : " + Format(Explorers);
        }

        private string Format(int value)
        {
            if (value > 0) return "+" + value;
            return value.ToString();
        }

        private void Save()
        {
            PlayerPrefs.SetInt(Prefix + "Refuge", Refuge);
            PlayerPrefs.SetInt(Prefix + "Survivors", Survivors);
            PlayerPrefs.SetInt(Prefix + "Explorers", Explorers);
            PlayerPrefs.SetString(Prefix + "Decision", LastDecision);
            PlayerPrefs.Save();
        }
    }
}
