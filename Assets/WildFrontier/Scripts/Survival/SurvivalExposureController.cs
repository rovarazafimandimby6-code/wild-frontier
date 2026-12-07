using System;
using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.World;

namespace WildFrontier.Survival
{
    /// <summary>Tracks rain exposure and gradual recovery under a roof or after rain stops.</summary>
    public sealed class SurvivalExposureController : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] private float wetness;
        [SerializeField, Min(0f)] private float wetnessGainPerMinute = 18f;
        [SerializeField, Min(0f)] private float dryingPerMinute = 8f;
        [SerializeField, Range(0f, 100f)] private float dangerThreshold = 82f;
        [SerializeField, Min(0f)] private float exposureDamagePerSecond = 0.12f;
        [SerializeField, Range(0f, 0.9f)] private float rainProtection = 0f;

        private const string SaveKey = "WildFrontier.V1.Exposure.Wetness";
        private FrontierAtmosphereController atmosphere;
        private HealthComponent health;
        private bool sheltered;
        private float saveTimer;

        public float Wetness => wetness;
        public bool IsAtRisk => wetness >= dangerThreshold;
        public event Action ExposureChanged;

        private void Awake()
        {
            atmosphere = GetComponent<FrontierAtmosphereController>();
            health = GetComponent<HealthComponent>();
            wetness = Mathf.Clamp(PlayerPrefs.GetFloat(SaveKey, wetness), 0f, 100f);
        }

        private void Update()
        {
            float delta = Time.deltaTime;
            if (delta <= 0f) return;

            if (atmosphere == null) atmosphere = GetComponent<FrontierAtmosphereController>();
            if (health == null) health = GetComponent<HealthComponent>();

            float previous = wetness;
            bool raining = atmosphere != null && atmosphere.IsRaining;
            if (raining && !sheltered)
                wetness = Mathf.Min(100f, wetness + wetnessGainPerMinute * (1f - rainProtection) * delta / 60f);
            else
            {
                float drying = sheltered ? dryingPerMinute * 2.2f : dryingPerMinute;
                wetness = Mathf.Max(0f, wetness - drying * delta / 60f);
            }

            if (wetness >= dangerThreshold && !sheltered && atmosphere != null &&
                atmosphere.CurrentWindStrength >= 0.5f && health != null)
            {
                health.ApplyDamage(exposureDamagePerSecond * delta);
            }

            if (Mathf.Abs(previous - wetness) >= 0.15f)
                ExposureChanged?.Invoke();

            saveTimer += delta;
            if (saveTimer >= 8f)
            {
                saveTimer = 0f;
                PlayerPrefs.SetFloat(SaveKey, wetness);
                PlayerPrefs.Save();
            }
        }

        public void SetRainProtection(float value)
        {
            rainProtection = Mathf.Clamp(value, 0f, 0.9f);
        }

        public void SetSheltered(bool value)
        {
            sheltered = value;
        }

        private void OnDisable()
        {
            PlayerPrefs.SetFloat(SaveKey, wetness);
            PlayerPrefs.Save();
        }
    }
}