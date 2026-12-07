using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Player;

namespace WildFrontier.Survival
{
    /// <summary>Low health causes a mild movement penalty until the player is treated.</summary>
    [RequireComponent(typeof(HealthComponent), typeof(ThirdPersonPlayerMotor))]
    public sealed class PlayerInjuryController : MonoBehaviour
    {
        [SerializeField, Range(0.1f, 0.8f)] private float criticalHealthThreshold = 0.25f;
        [SerializeField, Range(0.3f, 0.95f)] private float woundedHealthThreshold = 0.55f;
        [SerializeField, Range(0.65f, 1f)] private float woundedSpeedMultiplier = 0.92f;
        [SerializeField, Range(0.5f, 0.95f)] private float criticalSpeedMultiplier = 0.82f;

        private HealthComponent health;
        private ThirdPersonPlayerMotor motor;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            motor = GetComponent<ThirdPersonPlayerMotor>();
            SanitizeSettings();
        }

        private void OnValidate() { SanitizeSettings(); }
        private void SanitizeSettings()
        {
            criticalHealthThreshold = Mathf.Clamp(criticalHealthThreshold, 0.1f, 0.8f);
            woundedHealthThreshold = Mathf.Clamp(woundedHealthThreshold, criticalHealthThreshold, 0.95f);
            woundedSpeedMultiplier = Mathf.Clamp(woundedSpeedMultiplier, 0.65f, 1f);
            criticalSpeedMultiplier = Mathf.Clamp(criticalSpeedMultiplier, 0.5f, woundedSpeedMultiplier);
        }

        private void OnEnable()
        {
            if (health == null) health = GetComponent<HealthComponent>();
            if (health != null) health.HealthChanged += OnHealthChanged;
            Refresh(health != null ? health.CurrentHealth : 0f,
                health != null ? health.MaxHealth : 1f);
        }

        private void OnDisable()
        {
            if (health != null) health.HealthChanged -= OnHealthChanged;
            if (motor != null) motor.SetInjurySpeedMultiplier(1f);
        }

        private void OnHealthChanged(float current, float maximum)
        {
            Refresh(current, maximum);
        }

        private void Refresh(float current, float maximum)
        {
            if (motor == null) return;
            if (float.IsNaN(current) || float.IsInfinity(current)) current = 0f;
            if (float.IsNaN(maximum) || float.IsInfinity(maximum) || maximum <= 0f) maximum = 1f;
            float ratio = Mathf.Clamp01(current / maximum);
            float multiplier = ratio <= criticalHealthThreshold
                ? criticalSpeedMultiplier
                : ratio <= woundedHealthThreshold
                    ? woundedSpeedMultiplier
                    : 1f;
            motor.SetInjurySpeedMultiplier(multiplier);
        }
    }
}