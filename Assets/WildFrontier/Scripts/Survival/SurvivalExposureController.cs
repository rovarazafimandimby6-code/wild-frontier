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
        private bool onlineSessionActive;
        private float preOnlineWetness;

        public float Wetness => wetness;
        public bool IsAtRisk => wetness >= dangerThreshold;
        public event Action ExposureChanged;

        private void Awake()
        {
            SanitizeSettings();
            atmosphere = GetComponent<FrontierAtmosphereController>();
            health = GetComponent<HealthComponent>();
            float savedWetness = PlayerPrefs.GetFloat(SaveKey, wetness);
            wetness = IsFinite(savedWetness) ? Mathf.Clamp(savedWetness, 0f, 100f) : 0f;
        }

        private void OnValidate()
        {
            SanitizeSettings();
        }

        private void SanitizeSettings()
        {
            wetness = IsFinite(wetness) ? Mathf.Clamp(wetness, 0f, 100f) : 0f;
            wetnessGainPerMinute = IsFinite(wetnessGainPerMinute) ? Mathf.Clamp(wetnessGainPerMinute, 0f, 100f) : 18f;
            dryingPerMinute = IsFinite(dryingPerMinute) ? Mathf.Clamp(dryingPerMinute, 0f, 100f) : 8f;
            dangerThreshold = IsFinite(dangerThreshold) ? Mathf.Clamp(dangerThreshold, 0f, 100f) : 82f;
            exposureDamagePerSecond = IsFinite(exposureDamagePerSecond) ? Mathf.Clamp(exposureDamagePerSecond, 0f, 20f) : 0.12f;
            rainProtection = IsFinite(rainProtection) ? Mathf.Clamp(rainProtection, 0f, 0.9f) : 0f;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private void Update()
        {
            if (onlineSessionActive || IsOnlineSessionActive()) return;
            float delta = Time.deltaTime;
            if (!IsFinite(delta) || delta <= 0f) return;
            wetness = IsFinite(wetness) ? Mathf.Clamp(wetness, 0f, 100f) : 0f;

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

        /// <summary>Freezes local wetness and exposure damage while online survival authority is pending.</summary>
        public void SetOnlineSessionActive(bool active)
        {
            if (active)
            {
                if (onlineSessionActive) return;
                preOnlineWetness = wetness;
                onlineSessionActive = true;
                return;
            }
            if (!onlineSessionActive) return;
            onlineSessionActive = false;
            wetness = Mathf.Clamp(preOnlineWetness, 0f, 100f);
            ExposureChanged?.Invoke();
        }

        private static bool IsOnlineSessionActive()
        {
            Unity.Netcode.NetworkManager manager = Unity.Netcode.NetworkManager.Singleton;
            return manager != null && manager.IsListening;
        }

        public void SetRainProtection(float value)
        {
            rainProtection = IsFinite(value) ? Mathf.Clamp(value, 0f, 0.9f) : 0f;
        }

        public void SetSheltered(bool value)
        {
            sheltered = value;
            ExposureChanged?.Invoke();
        }

        private void OnDisable()
        {
            SaveWetness();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) SaveWetness();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) SaveWetness();
        }

        private void OnApplicationQuit()
        {
            SaveWetness();
        }

        private void SaveWetness()
        {
            if (onlineSessionActive || IsOnlineSessionActive()) return;
            if (!IsFinite(wetness)) wetness = 0f;
            wetness = Mathf.Clamp(wetness, 0f, 100f);
            PlayerPrefs.SetFloat(SaveKey, wetness);
            PlayerPrefs.Save();
        }
    }
}