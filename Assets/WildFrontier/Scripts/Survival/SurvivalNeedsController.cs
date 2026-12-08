using System;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Survival
{
    /// <summary>
    /// First playable survival needs loop. Local persistence is temporary until server authority is added.
    /// </summary>
    public sealed class SurvivalNeedsController : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] private float hunger = 100f;
        [SerializeField, Range(0f, 100f)] private float thirst = 100f;
        [SerializeField, Min(0f)] private float hungerLossPerMinute = 1.15f;
        [SerializeField, Min(0f)] private float thirstLossPerMinute = 1.8f;
        [SerializeField, Min(0f)] private float starvationDamagePerSecond = 1.4f;
        [SerializeField, Min(0f)] private float dehydrationDamagePerSecond = 2.2f;
        [SerializeField, Min(0f)] private float criticalGraceSeconds = 18f;

        private const string Prefix = "WildFrontier.V1.Needs.";
        private const string CriticalTimerKey = Prefix + "CriticalSeconds";
        private HealthComponent health;
        private float criticalTimer;
        private float saveTimer;
        private float notifyTimer;
        private float lastNotifiedHunger;
        private float lastNotifiedThirst;
        private bool onlineSessionActive;
        private float preOnlineHunger;
        private float preOnlineThirst;
        private float preOnlineCriticalTimer;

        public float Hunger => hunger;
        public float Thirst => thirst;
        public bool IsCritical => hunger <= 0.01f || thirst <= 0.01f;
        public event Action NeedsChanged;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            float savedHunger = PlayerPrefs.GetFloat(Prefix + "Hunger", hunger);
            float savedThirst = PlayerPrefs.GetFloat(Prefix + "Thirst", thirst);
            float savedCriticalTimer = PlayerPrefs.GetFloat(CriticalTimerKey, 0f);
            hunger = IsFinite(savedHunger) ? Mathf.Clamp(savedHunger, 0f, 100f) : 100f;
            thirst = IsFinite(savedThirst) ? Mathf.Clamp(savedThirst, 0f, 100f) : 100f;
            criticalTimer = IsFinite(savedCriticalTimer) ? Mathf.Clamp(savedCriticalTimer, 0f, 3600f) : 0f;
            Sanitize();
            lastNotifiedHunger = hunger;
            lastNotifiedThirst = thirst;
        }

        private void OnValidate() { Sanitize(); }

        private void Update()
        {
            if (onlineSessionActive || IsOnlineSessionActive()) return;
            float delta = Time.deltaTime;
            if (!IsFinite(delta) || delta <= 0f) return;
            Sanitize();

            hunger = Mathf.Max(0f, hunger - hungerLossPerMinute * delta / 60f);
            thirst = Mathf.Max(0f, thirst - thirstLossPerMinute * delta / 60f);

            if (IsCritical)
            {
                criticalTimer += delta;
                if (criticalTimer >= criticalGraceSeconds && health != null)
                {
                    float damage = 0f;
                    if (hunger <= 0.01f) damage += starvationDamagePerSecond;
                    if (thirst <= 0.01f) damage += dehydrationDamagePerSecond;
                    health.ApplyDamage(damage * delta);
                }
            }
            else
            {
                criticalTimer = 0f;
            }

            saveTimer += delta;
            notifyTimer += delta;
            if (notifyTimer >= 1f)
            {
                notifyTimer = 0f;
                if (Mathf.Abs(lastNotifiedHunger - hunger) > 0.001f ||
                    Mathf.Abs(lastNotifiedThirst - thirst) > 0.001f)
                {
                    lastNotifiedHunger = hunger;
                    lastNotifiedThirst = thirst;
                    NeedsChanged?.Invoke();
                }
            }
            if (saveTimer >= 10f)
            {
                saveTimer = 0f;
                Save();
            }
        }

        /// <summary>Freezes local needs during online play until server-authoritative needs replication is implemented.</summary>
        public void SetOnlineSessionActive(bool active)
        {
            if (active)
            {
                if (onlineSessionActive) return;
                preOnlineHunger = hunger;
                preOnlineThirst = thirst;
                preOnlineCriticalTimer = criticalTimer;
                onlineSessionActive = true;
                return;
            }
            if (!onlineSessionActive) return;
            onlineSessionActive = false;
            hunger = Mathf.Clamp(preOnlineHunger, 0f, 100f);
            thirst = Mathf.Clamp(preOnlineThirst, 0f, 100f);
            criticalTimer = Mathf.Clamp(preOnlineCriticalTimer, 0f, 3600f);
            lastNotifiedHunger = hunger;
            lastNotifiedThirst = thirst;
            NeedsChanged?.Invoke();
        }

        private static bool IsOnlineSessionActive()
        {
            Unity.Netcode.NetworkManager manager = Unity.Netcode.NetworkManager.Singleton;
            return manager != null && manager.IsListening;
        }

        public bool EatRation(out string message)
        {
            if (onlineSessionActive || IsOnlineSessionActive())
            {
                message = "Les besoins du mode en ligne seront gérés par le serveur.";
                return false;
            }
            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || hunger >= 99f)
            {
                message = hunger >= 99f ? "Vous n'avez pas faim." : "Inventaire indisponible.";
                return false;
            }
            if (!inventory.TryConsume(SurvivalInventory.Item.Ration, 1, out message))
                return false;

            hunger = Mathf.Min(100f, hunger + 38f);
            if (!IsCritical) criticalTimer = 0f;
            Save();
            NeedsChanged?.Invoke();
            message = "Vous mangez une ration. La faim diminue.";
            return true;
        }


        public bool EatFood(SurvivalInventory.Item food, out string message)
        {
            if (onlineSessionActive || IsOnlineSessionActive())
            {
                message = "Les besoins du mode en ligne seront gérés par le serveur.";
                return false;
            }
            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null)
            {
                message = "Inventaire indisponible.";
                return false;
            }

            float restoration;
            float hydration;
            switch (food)
            {
                case SurvivalInventory.Item.CannedFood: restoration = 30f; hydration = 2f; break;
                case SurvivalInventory.Item.DriedMeat: restoration = 24f; hydration = 0f; break;
                case SurvivalInventory.Item.Fruit: restoration = 16f; hydration = 12f; break;
                case SurvivalInventory.Item.CookedMeal: restoration = 48f; hydration = 3f; break;
                case SurvivalInventory.Item.Ration: restoration = 38f; hydration = 0f; break;
                default:
                    message = "Cet objet ne peut pas être mangé.";
                    return false;
            }

            if (hunger >= 99f && (hydration <= 0f || thirst >= 99f))
            {
                message = "Vous n'avez pas besoin de manger maintenant.";
                return false;
            }
            if (!inventory.TryConsume(food, 1, out message)) return false;
            hunger = Mathf.Min(100f, hunger + restoration);
            thirst = Mathf.Min(100f, thirst + hydration);
            if (!IsCritical) criticalTimer = 0f;
            Save();
            NeedsChanged?.Invoke();
            message = "Vous consommez : " + food + ".";
            return true;
        }

        public bool DrinkWater(out string message)
        {
            if (onlineSessionActive || IsOnlineSessionActive())
            {
                message = "Les besoins du mode en ligne seront gérés par le serveur.";
                return false;
            }
            SurvivalInventory inventory = GetComponent<SurvivalInventory>();
            if (inventory == null || thirst >= 99f)
            {
                message = thirst >= 99f ? "Vous n'avez pas soif." : "Inventaire indisponible.";
                return false;
            }
            if (!inventory.TryConsume(SurvivalInventory.Item.Water, 1, out message))
                return false;

            thirst = Mathf.Min(100f, thirst + 48f);
            if (!IsCritical) criticalTimer = 0f;
            Save();
            NeedsChanged?.Invoke();
            message = "Vous buvez de l'eau. La déshydratation diminue.";
            return true;
        }

        public void RestoreNeeds(float hungerAmount, float thirstAmount)
        {
            if (onlineSessionActive || IsOnlineSessionActive()) return;
            if (!IsFinite(hungerAmount) || !IsFinite(thirstAmount)) return;
            hunger = Mathf.Clamp(hunger + Mathf.Max(0f, hungerAmount), 0f, 100f);
            thirst = Mathf.Clamp(thirst + Mathf.Max(0f, thirstAmount), 0f, 100f);
            if (!IsCritical) criticalTimer = 0f;
            Save();
            NeedsChanged?.Invoke();
        }

        private void OnDisable()
        {
            Save();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) Save();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) Save();
        }

        private void OnApplicationQuit()
        {
            Save();
        }

        private void Save()
        {
            if (onlineSessionActive || IsOnlineSessionActive()) return;
            Sanitize();
            PlayerPrefs.SetFloat(Prefix + "Hunger", hunger);
            PlayerPrefs.SetFloat(Prefix + "Thirst", thirst);
            PlayerPrefs.SetFloat(CriticalTimerKey, IsCritical ? Mathf.Clamp(criticalTimer, 0f, 3600f) : 0f);
            PlayerPrefs.Save();
        }

        private void Sanitize()
        {
            hunger = IsFinite(hunger) ? Mathf.Clamp(hunger, 0f, 100f) : 100f;
            thirst = IsFinite(thirst) ? Mathf.Clamp(thirst, 0f, 100f) : 100f;
            criticalTimer = IsFinite(criticalTimer) ? Mathf.Clamp(criticalTimer, 0f, 3600f) : 0f;
            hungerLossPerMinute = IsFinite(hungerLossPerMinute) ? Mathf.Clamp(hungerLossPerMinute, 0f, 20f) : 1.15f;
            thirstLossPerMinute = IsFinite(thirstLossPerMinute) ? Mathf.Clamp(thirstLossPerMinute, 0f, 30f) : 1.8f;
            starvationDamagePerSecond = IsFinite(starvationDamagePerSecond) ? Mathf.Clamp(starvationDamagePerSecond, 0f, 20f) : 1.4f;
            dehydrationDamagePerSecond = IsFinite(dehydrationDamagePerSecond) ? Mathf.Clamp(dehydrationDamagePerSecond, 0f, 20f) : 2.2f;
            criticalGraceSeconds = IsFinite(criticalGraceSeconds) ? Mathf.Clamp(criticalGraceSeconds, 0f, 300f) : 18f;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}
