using System;
using UnityEngine;
using WildFrontier.Survival;

namespace WildFrontier.Exploration
{
    /// <summary>
    /// Searchable field cache for exploration battalions. Loot is generated once per site
    /// and any items that do not fit remain in the cache for a later visit.
    /// Local PlayerPrefs persistence is prototype-only, not multiplayer authority.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class ExpeditionSupplyCache : MonoBehaviour
    {
        public static event Action<SurvivalInventory.Item, int> ItemsRecovered;
        [Serializable]
        public sealed class LootEntry
        {
            public SurvivalInventory.Item item;
            [Tooltip("Identifiant stable de cette entrée. À conserver même si l'ordre des ressources change.")]
            public string id;
            [Min(0)] public int minimum = 1;
            [Min(0)] public int maximum = 3;
            [Range(0f, 1f)] public float chance = 1f;
        }

        [SerializeField] private string siteId = "forest_depot_01";
        [SerializeField] private LootEntry[] loot = new LootEntry[0];
        [SerializeField, Min(1f)] private float interactionDistance = 3.2f;
        [SerializeField] private string displayName = "Dépôt d'expédition";
        private int[] remaining;
        private bool generated;
        private bool playerNearby;
        private SurvivalInventory nearbyInventory;
        private readonly System.Collections.Generic.HashSet<Collider> playerColliders = new System.Collections.Generic.HashSet<Collider>();
        public static ExpeditionSupplyCache NearbyCache { get; private set; }
        public static event Action<ExpeditionSupplyCache> NearbyCacheChanged;
        public string DisplayName => displayName;
        public bool IsPlayerNearby => playerNearby;
        private const string Prefix = "WildFrontier.ExpeditionCache.";

        public void Configure(string uniqueSiteId, string label, LootEntry[] entries)
        {
            siteId = MakeSafeKey(string.IsNullOrWhiteSpace(uniqueSiteId) ? gameObject.scene.name + "_" + gameObject.name : uniqueSiteId);
            displayName = string.IsNullOrWhiteSpace(label) ? "Dépôt d'expédition" : label.Trim();
            loot = entries ?? new LootEntry[0];
            SanitizeConfiguration();
            remaining = null;
            EnsureState();
        }

        public bool IsDepleted
        {
            get
            {
                EnsureState();
                for (int i = 0; i < remaining.Length; i++)
                    if (remaining[i] > 0) return false;
                return generated;
            }
        }

        private void Awake()
        {
            SanitizeConfiguration();
            Collider trigger = GetComponent<Collider>();
            trigger.isTrigger = true;
            if (string.IsNullOrWhiteSpace(siteId))
                siteId = gameObject.scene.name + "_" + gameObject.name;
            siteId = MakeSafeKey(siteId);
            EnsureState();
        }

        private void Update()
        {
            if (!playerNearby || nearbyInventory == null) return;
            if (Input.GetKeyDown(KeyCode.E))
                SearchAndRecover(nearbyInventory);
        }

        private void OnTriggerEnter(Collider other)
        {
            SurvivalInventory inventory = other.GetComponentInParent<SurvivalInventory>();
            if (inventory == null) return;
            if (nearbyInventory != null && nearbyInventory != inventory) return;

            nearbyInventory = inventory;
            playerColliders.Add(other);
            playerNearby = playerColliders.Count > 0;
            if (playerNearby && NearbyCache != this)
            {
                NearbyCache = this;
                NearbyCacheChanged?.Invoke(this);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (nearbyInventory == null) return;
            if (other.GetComponentInParent<SurvivalInventory>() != nearbyInventory) return;
            playerColliders.Remove(other);
            if (playerColliders.Count > 0) return;

            playerNearby = false;
            nearbyInventory = null;
            if (NearbyCache == this)
            {
                NearbyCache = null;
                NearbyCacheChanged?.Invoke(null);
            }
        }

        private void OnDisable()
        {
            playerColliders.Clear();
            playerNearby = false;
            nearbyInventory = null;
            if (NearbyCache == this)
            {
                NearbyCache = null;
                NearbyCacheChanged?.Invoke(null);
            }
        }

        public bool SearchNearby()
        {
            if (!playerNearby || nearbyInventory == null) return false;
            return SearchAndRecover(nearbyInventory);
        }

        public bool SearchAndRecover(SurvivalInventory inventory)
        {
            if (inventory == null) return false;
            EnsureState();
            if (!generated) GenerateLoot();

            int recovered = 0;
            for (int i = 0; i < remaining.Length; i++)
            {
                if (remaining[i] <= 0 || loot[i] == null || !Enum.IsDefined(typeof(SurvivalInventory.Item), loot[i].item)) continue;
                string message;
                if (!inventory.TryAdd(loot[i].item, remaining[i], out message))
                    continue;

                recovered += remaining[i];
                ItemsRecovered?.Invoke(loot[i].item, remaining[i]);
                remaining[i] = 0;
                SaveEntry(i);
            }

            if (recovered > 0)
                Debug.Log(displayName + " : " + recovered + " objets récupérés.");
            else if (IsDepleted)
                Debug.Log(displayName + " : dépôt fouillé, aucune ressource restante.");
            else
                Debug.Log(displayName + " : sac trop lourd ou ressources déjà récupérées. Libérez de la place puis fouillez à nouveau.");

            return recovered > 0;
        }

        private void EnsureState()
        {
            if (remaining != null && remaining.Length == loot.Length) return;
            remaining = new int[loot.Length];
            generated = PlayerPrefs.GetInt(Prefix + siteId + ".generated", 0) == 1;
            bool migrated = false;
            for (int i = 0; i < remaining.Length; i++)
            {
                string stableKey = GetEntryStorageKey(i);
                string legacyKey = Prefix + siteId + ".loot." + i;
                if (PlayerPrefs.HasKey(stableKey))
                    remaining[i] = Mathf.Clamp(PlayerPrefs.GetInt(stableKey, 0), 0, 999);
                else if (PlayerPrefs.HasKey(legacyKey))
                {
                    remaining[i] = Mathf.Clamp(PlayerPrefs.GetInt(legacyKey, 0), 0, 999);
                    PlayerPrefs.SetInt(stableKey, remaining[i]);
                    migrated = true;
                }
                else
                    remaining[i] = generated ? 0 : -1;
            }
            if (migrated) PlayerPrefs.Save();
        }

        private void GenerateLoot()
        {
            for (int i = 0; i < loot.Length; i++)
            {
                LootEntry entry = loot[i];
                if (entry == null || !Enum.IsDefined(typeof(SurvivalInventory.Item), entry.item))
                {
                    remaining[i] = 0;
                    SaveEntry(i);
                    continue;
                }
                int min = Mathf.Max(0, entry.minimum);
                int max = Mathf.Max(min, entry.maximum);
                remaining[i] = UnityEngine.Random.value <= Mathf.Clamp01(entry.chance)
                    ? UnityEngine.Random.Range(min, max + 1) : 0;
                PlayerPrefs.SetInt(GetEntryStorageKey(i), remaining[i]);
            }
            generated = true;
            PlayerPrefs.SetInt(Prefix + siteId + ".generated", 1);
            PlayerPrefs.Save();
        }

        private void SaveEntry(int index)
        {
            if (index < 0 || index >= remaining.Length) return;
            PlayerPrefs.SetInt(GetEntryStorageKey(index), Mathf.Clamp(remaining[index], 0, 999));
            PlayerPrefs.Save();
        }

        private void OnValidate()
        {
            SanitizeConfiguration();
        }

        private void SanitizeConfiguration()
        {
            interactionDistance = float.IsNaN(interactionDistance) || float.IsInfinity(interactionDistance)
                ? 3.2f : Mathf.Clamp(interactionDistance, 1f, 8f);
            if (string.IsNullOrWhiteSpace(siteId)) siteId = "field_cache_" + gameObject.name;
            else siteId = siteId.Trim();
            if (string.IsNullOrWhiteSpace(displayName)) displayName = "Dépôt d'expédition";
            if (loot == null) loot = new LootEntry[0];
            for (int i = 0; i < loot.Length; i++)
            {
                if (loot[i] == null) loot[i] = new LootEntry();
                loot[i].minimum = Mathf.Clamp(loot[i].minimum, 0, 99);
                loot[i].maximum = Mathf.Clamp(loot[i].maximum, loot[i].minimum, 99);
                if (string.IsNullOrWhiteSpace(loot[i].id))
                    loot[i].id = "item_" + loot[i].item + "_" + i;
                else
                    loot[i].id = loot[i].id.Trim();
                for (int previous = 0; previous < i; previous++)
                {
                    if (loot[previous] != null && string.Equals(loot[previous].id, loot[i].id, StringComparison.Ordinal))
                    {
                        loot[i].id += "_" + i;
                        break;
                    }
                }
            }
        }

        private string GetEntryStorageKey(int index)
        {
            string entryId = index >= 0 && index < loot.Length && loot[index] != null
                ? loot[index].id : "entry_" + index;
            return Prefix + siteId + ".entry." + MakeSafeKey(entryId);
        }

        private static string MakeSafeKey(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "unnamed";
            System.Text.StringBuilder builder = new System.Text.StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char character = value[i];
                bool allowed = (character >= 'a' && character <= 'z') ||
                    (character >= 'A' && character <= 'Z') ||
                    (character >= '0' && character <= '9') ||
                    character == '_' || character == '-';
                if (allowed) builder.Append(character);
                else if (builder.Length == 0 || builder[builder.Length - 1] != '_') builder.Append('_');
            }
            return builder.Length == 0 ? "unnamed" : builder.ToString();
        }
    }
}