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
            Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 24, 60);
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

        private void OnApplicationPause(bool paused)
        {
            if (!paused) Application.targetFrameRate = Mathf.Clamp(targetFrameRate, 24, 60);
        }
    }
}