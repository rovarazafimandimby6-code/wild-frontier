using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>
    /// Prototype faction reputation values. Online persistence and validation must be owned by the game server.
    /// </summary>
    public sealed class FrontierFactionReputation : MonoBehaviour
    {
        public static FrontierFactionReputation Instance { get; private set; }

        private const string Prefix = "WildFrontier.V1.Reputation.";
        public int Refuge { get; private set; }
        public int Survivors { get; private set; }
        public int Explorers { get; private set; }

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
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public void AddReputation(string factionId, int amount)
        {
            switch (factionId)
            {
                case "refuge":
                    Refuge = Mathf.Clamp(Refuge + amount, -100, 100);
                    break;
                case "survivors":
                    Survivors = Mathf.Clamp(Survivors + amount, -100, 100);
                    break;
                case "explorers":
                    Explorers = Mathf.Clamp(Explorers + amount, -100, 100);
                    break;
                default:
                    return;
            }

            Save();
        }

        public string GetSummary()
        {
            return "REFUGE : " + Format(Refuge)
                + "    SURVIVANTS : " + Format(Survivors)
                + "    EXPLORATEURS : " + Format(Explorers);
        }

        private static string Format(int value)
        {
            return value > 0 ? "+" + value : value.ToString();
        }

        private void Save()
        {
            PlayerPrefs.SetInt(Prefix + "Refuge", Refuge);
            PlayerPrefs.SetInt(Prefix + "Survivors", Survivors);
            PlayerPrefs.SetInt(Prefix + "Explorers", Explorers);
            PlayerPrefs.Save();
        }
    }
}
