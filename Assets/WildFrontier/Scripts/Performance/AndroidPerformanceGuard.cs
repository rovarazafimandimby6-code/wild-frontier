using UnityEngine;

namespace WildFrontier.Performance
{
    /// <summary>Conservative quality profile for low-memory Android devices.</summary>
    public sealed class AndroidPerformanceGuard : MonoBehaviour
    {
        [SerializeField, Range(24, 60)] private int targetFrameRate = 30;
        [SerializeField, Range(15f, 80f)] private float shadowDistance = 32f;

        private void Awake()
        {
            SanitizeSettings();
            int memoryAdjustedRate = SystemInfo.systemMemorySize > 0 && SystemInfo.systemMemorySize <= 3072
                ? Mathf.Min(targetFrameRate, 30) : targetFrameRate;
            Application.targetFrameRate = Mathf.Clamp(memoryAdjustedRate, 24, 60);
            QualitySettings.vSyncCount = 0;
            QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.shadowResolution = ShadowResolution.Low;
            QualitySettings.shadows = ShadowQuality.HardOnly;
            QualitySettings.pixelLightCount = 1;
            QualitySettings.antiAliasing = 0;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
            QualitySettings.softParticles = false;
            QualitySettings.realtimeReflectionProbes = false;
            QualitySettings.billboardsFaceCameraPosition = true;
            Debug.Log("Wild Frontier Android profile: " + SystemInfo.deviceModel +
                " | RAM " + SystemInfo.systemMemorySize + " MB | target " +
                Application.targetFrameRate + " FPS");
        }

        private void OnEnable() { Application.lowMemory += HandleLowMemory; }
        private void OnDisable() { Application.lowMemory -= HandleLowMemory; }

        private void SanitizeSettings()
        {
            targetFrameRate = Mathf.Clamp(targetFrameRate, 24, 60);
            shadowDistance = float.IsNaN(shadowDistance) || float.IsInfinity(shadowDistance)
                ? 32f : Mathf.Clamp(shadowDistance, 10f, 80f);
        }

        private void HandleLowMemory()
        {
            Application.targetFrameRate = 24;
            QualitySettings.shadowDistance = Mathf.Min(QualitySettings.shadowDistance, 12f);
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.pixelLightCount = 0;
            Debug.LogWarning("Wild Frontier: mémoire Android faible, qualité réduite temporairement.");
        }

        private void OnApplicationPause(bool paused)
        {
            if (!paused) Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 24, 60);
        }
    }
}