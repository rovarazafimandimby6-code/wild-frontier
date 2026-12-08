using System;
using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Player;

namespace WildFrontier.Survival
{
    /// <summary>
    /// Combines health-related wounds with temporary blunt-trauma contusions.
    /// Damage sources can call ApplyContusion when a fall, collision or creature
    /// impact produces a non-penetrating injury.
    /// </summary>
    [RequireComponent(typeof(HealthComponent), typeof(ThirdPersonPlayerMotor))]
    public sealed class PlayerInjuryController : MonoBehaviour
    {
        [Header("Health-related movement")]
        [SerializeField, Range(0.1f, 0.8f)] private float criticalHealthThreshold = 0.25f;
        [SerializeField, Range(0.3f, 0.95f)] private float woundedHealthThreshold = 0.55f;
        [SerializeField, Range(0.65f, 1f)] private float woundedSpeedMultiplier = 0.92f;
        [SerializeField, Range(0.5f, 0.95f)] private float criticalSpeedMultiplier = 0.82f;

        [Header("Contusions")]
        [SerializeField, Range(0.5f, 0.95f)] private float minimumContusionSpeedMultiplier = 0.72f;
        [SerializeField, Min(1f)] private float maximumContusionDuration = 180f;

        private HealthComponent health;
        private ThirdPersonPlayerMotor motor;
        private float contusionSeverity;
        private float contusionTimeRemaining;
        private float contusionRecoveryRate;
        private float saveTimer;

        private const string SavePrefix = "WildFrontier.V1.Injury.";
        private const string SeverityKey = SavePrefix + "ContusionSeverity";
        private const string RemainingKey = SavePrefix + "ContusionTimeRemaining";

        public bool HasContusion => contusionTimeRemaining > 0f && contusionSeverity > 0f;
        public float ContusionSeverity => contusionSeverity;
        public float ContusionTimeRemaining => contusionTimeRemaining;
        public event Action InjuryChanged;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            motor = GetComponent<ThirdPersonPlayerMotor>();
            SanitizeSettings();
            LoadPersistentContusion();
        }

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            criticalHealthThreshold = Mathf.Clamp(criticalHealthThreshold, 0.1f, 0.8f);
            woundedHealthThreshold = Mathf.Clamp(woundedHealthThreshold, criticalHealthThreshold, 0.95f);
            woundedSpeedMultiplier = Mathf.Clamp(woundedSpeedMultiplier, 0.65f, 1f);
            criticalSpeedMultiplier = Mathf.Clamp(criticalSpeedMultiplier, 0.5f, woundedSpeedMultiplier);
            minimumContusionSpeedMultiplier = Mathf.Clamp(minimumContusionSpeedMultiplier, 0.5f, 0.95f);
            maximumContusionDuration = Mathf.Clamp(maximumContusionDuration, 1f, 1800f);
        }

        private void OnEnable()
        {
            if (health == null) health = GetComponent<HealthComponent>();
            if (motor == null) motor = GetComponent<ThirdPersonPlayerMotor>();
            if (health != null) health.HealthChanged += OnHealthChanged;
            Refresh(health != null ? health.CurrentHealth : 0f,
                health != null ? health.MaxHealth : 1f);
        }

        private void OnDisable()
        {
            SavePersistentContusion();
            if (health != null) health.HealthChanged -= OnHealthChanged;
            if (motor != null) motor.SetInjurySpeedMultiplier(1f);
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SavePersistentContusion();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) SavePersistentContusion();
        }

        private void OnApplicationQuit()
        {
            SavePersistentContusion();
        }

        private void LoadPersistentContusion()
        {
            float savedSeverity = PlayerPrefs.GetFloat(SeverityKey, 0f);
            float savedRemaining = PlayerPrefs.GetFloat(RemainingKey, 0f);
            if (float.IsNaN(savedSeverity) || float.IsInfinity(savedSeverity) ||
                float.IsNaN(savedRemaining) || float.IsInfinity(savedRemaining))
            {
                ClearPersistentContusion();
                return;
            }

            contusionSeverity = Mathf.Clamp01(savedSeverity);
            contusionTimeRemaining = Mathf.Clamp(savedRemaining, 0f, maximumContusionDuration);
            if (contusionSeverity <= 0.01f || contusionTimeRemaining <= 0f)
            {
                contusionSeverity = 0f;
                contusionTimeRemaining = 0f;
                contusionRecoveryRate = 0f;
                ClearPersistentContusion();
                return;
            }

            contusionRecoveryRate = contusionSeverity / Mathf.Max(1f, contusionTimeRemaining);
        }

        private void SavePersistentContusion()
        {
            if (!HasContusion)
            {
                ClearPersistentContusion();
                return;
            }

            PlayerPrefs.SetFloat(SeverityKey, Mathf.Clamp01(contusionSeverity));
            PlayerPrefs.SetFloat(RemainingKey,
                Mathf.Clamp(contusionTimeRemaining, 0f, maximumContusionDuration));
            PlayerPrefs.Save();
        }

        private static void ClearPersistentContusion()
        {
            PlayerPrefs.DeleteKey(SeverityKey);
            PlayerPrefs.DeleteKey(RemainingKey);
            PlayerPrefs.Save();
        }

        private void Update()
        {
            if (!HasContusion) return;
            bool wasContused = HasContusion;
            float elapsed = Time.deltaTime;
            contusionTimeRemaining = Mathf.Max(0f, contusionTimeRemaining - elapsed);
            contusionSeverity = Mathf.Max(0f, contusionSeverity - contusionRecoveryRate * elapsed);
            if (contusionTimeRemaining <= 0f || contusionSeverity <= 0.01f)
            {
                contusionSeverity = 0f;
                contusionTimeRemaining = 0f;
                contusionRecoveryRate = 0f;
            }
            RefreshHealthPenalty();
            saveTimer += elapsed;
            if (saveTimer >= 5f)
            {
                saveTimer = 0f;
                SavePersistentContusion();
            }
            if (wasContused && !HasContusion)
            {
                SavePersistentContusion();
                InjuryChanged?.Invoke();
            }
        }

        /// <summary>
        /// Applies blunt trauma from a fall, collision or creature impact.
        /// Severity is normalized from 0 (none) to 1 (severe). Repeated impacts
        /// extend the recovery window and retain the strongest current severity.
        /// </summary>
        public void ApplyContusion(float severity, float durationSeconds)
        {
            if (float.IsNaN(severity) || float.IsInfinity(severity) ||
                float.IsNaN(durationSeconds) || float.IsInfinity(durationSeconds))
                return;

            severity = Mathf.Clamp01(severity);
            durationSeconds = Mathf.Clamp(durationSeconds, 1f, maximumContusionDuration);
            if (severity <= 0f) return;

            contusionSeverity = Mathf.Max(contusionSeverity, severity);
            contusionTimeRemaining = Mathf.Min(maximumContusionDuration,
                Mathf.Max(contusionTimeRemaining, durationSeconds));
            contusionRecoveryRate = contusionSeverity / Mathf.Max(1f, contusionTimeRemaining);
            RefreshHealthPenalty();
            SavePersistentContusion();
            InjuryChanged?.Invoke();
        }

        /// <summary>
        /// Treatment reduces contusion severity. A complete treatment clears it;
        /// partial treatment eases the movement penalty but does not heal HP.
        /// </summary>
        public void TreatContusion(float treatmentStrength)
        {
            if (float.IsNaN(treatmentStrength) || float.IsInfinity(treatmentStrength)) return;
            contusionSeverity = Mathf.Clamp01(contusionSeverity - Mathf.Clamp01(treatmentStrength));
            if (contusionSeverity <= 0.01f)
            {
                contusionSeverity = 0f;
                contusionTimeRemaining = 0f;
                contusionRecoveryRate = 0f;
            }
            else
            {
                contusionRecoveryRate = contusionSeverity / Mathf.Max(1f, contusionTimeRemaining);
            }
            RefreshHealthPenalty();
            SavePersistentContusion();
            InjuryChanged?.Invoke();
        }

        private void OnHealthChanged(float current, float maximum)
        {
            Refresh(current, maximum);
        }

        private void Refresh(float current, float maximum)
        {
            if (float.IsNaN(current) || float.IsInfinity(current)) current = 0f;
            if (float.IsNaN(maximum) || float.IsInfinity(maximum) || maximum <= 0f) maximum = 1f;
            float ratio = Mathf.Clamp01(current / maximum);
            float healthMultiplier = ratio <= criticalHealthThreshold
                ? criticalSpeedMultiplier
                : ratio <= woundedHealthThreshold
                    ? woundedSpeedMultiplier
                    : 1f;
            ApplyCombinedPenalty(healthMultiplier);
        }

        private void RefreshHealthPenalty()
        {
            if (health == null) return;
            Refresh(health.CurrentHealth, health.MaxHealth);
        }

        private void ApplyCombinedPenalty(float healthMultiplier)
        {
            if (motor == null) return;
            float contusionMultiplier = HasContusion
                ? Mathf.Lerp(1f, minimumContusionSpeedMultiplier, contusionSeverity)
                : 1f;
            motor.SetInjurySpeedMultiplier(Mathf.Min(healthMultiplier, contusionMultiplier));
        }
    }
}
