using System;
using UnityEngine;\nusing WildFrontier.Networking;

namespace WildFrontier.Combat
{
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnDeath;
        private float baseMaxHealth = 100f;
        private float progressionHealthBonus;
        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0f;
        public bool IsInvulnerable { get; private set; }
        public event Action<float, float> HealthChanged;
        public event Action Died;

        private void Awake()
        {
            maxHealth = IsFinite(maxHealth) ? Mathf.Max(1f, maxHealth) : 100f;
            baseMaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            // The visible RPG progression is the single source of truth for Endurance.
            WildFrontier.World.FrontierCharacterProgression progression =
                GetComponent<WildFrontier.World.FrontierCharacterProgression>();
            if (progression != null)
                SetProgressionHealthBonus(progression.MaxHealthBonus);
        }

        public void SetMaxHealth(float value)
        {
            if (!IsFinite(value)) return;
            baseMaxHealth = Mathf.Max(1f, value);
            maxHealth = baseMaxHealth + progressionHealthBonus;
            CurrentHealth = maxHealth;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        /// <summary>Updates the RPG Endurance health bonus while preserving the current health ratio.</summary>
        public void SetProgressionHealthBonus(float bonus)
        {
            if (!IsFinite(bonus)) return;
            float ratio = maxHealth > 0f ? Mathf.Clamp01(CurrentHealth / maxHealth) : 1f;
            progressionHealthBonus = Mathf.Clamp(bonus, 0f, 500f);
            maxHealth = Mathf.Max(1f, baseMaxHealth + progressionHealthBonus);
            CurrentHealth = Mathf.Clamp(maxHealth * ratio, 0f, maxHealth);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        /// <summary>Restores a previously saved, living player's health without applying damage modifiers.</summary>
        public void SetHealthFromSave(float value)
        {
            if (!IsFinite(value)) return;
            CurrentHealth = Mathf.Clamp(value, 1f, maxHealth);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        /// <summary>Applies a replicated value without invoking local damage or healing rules.</summary>
        public void SetHealthFromNetwork(float value)
        {
            if (!IsFinite(value)) return;
            CurrentHealth = Mathf.Clamp(value, 0f, maxHealth);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            if (CurrentHealth <= 0f) Died?.Invoke();
        }

        public void SetInvulnerable(bool value) => IsInvulnerable = value;

        public void ApplyDamage(float amount)
        {
            if (!IsAlive || IsInvulnerable || !IsFinite(amount) || amount <= 0f) return;
            WildFrontier.World.FrontierCharacterProgression progression =
                GetComponent<WildFrontier.World.FrontierCharacterProgression>();
            if (progression != null)
                amount *= progression.DamageTakenMultiplier;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
            if (CurrentHealth <= 0f)
            {
                Died?.Invoke();
                if (destroyOnDeath) Destroy(gameObject);
            }
        }

        public void Restore(float amount)
        {
            if (!IsAlive || !IsFinite(amount) || amount <= 0f) return;
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        public void ResetHealth()
        {
            CurrentHealth = maxHealth;
            HealthChanged?.Invoke(CurrentHealth, maxHealth);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}