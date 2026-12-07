using System;
using UnityEngine;\nusing WildFrontier.Networking;

namespace WildFrontier.Combat
{
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnDeath;
        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsAlive => CurrentHealth > 0f;
        public bool IsInvulnerable { get; private set; }
        public event Action<float, float> HealthChanged;
        public event Action Died;

        private void Awake()
        {
            maxHealth = IsFinite(maxHealth) ? Mathf.Max(1f, maxHealth) : 100f;
            CurrentHealth = maxHealth;
        }

        private void Start()
        {
            // Apply the survivor's Endurance bonus after every component has completed Awake.
            WildFrontier.Progression.SurvivorProgression progression =
                GetComponent<WildFrontier.Progression.SurvivorProgression>();
            if (progression != null && progression.MaxHealthBonus > 0f)
                SetMaxHealth(maxHealth + progression.MaxHealthBonus);
        }

        public void SetMaxHealth(float value)
        {
            if (!IsFinite(value)) return;
            maxHealth = Mathf.Max(1f, value);
            CurrentHealth = maxHealth;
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