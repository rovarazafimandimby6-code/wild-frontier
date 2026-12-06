using UnityEngine;

namespace WildFrontier.Rendering
{
    [DisallowMultipleComponent]
    public sealed class MobileVisualQualityController : MonoBehaviour
    {
        [SerializeField, Range(0, 8)] private int antiAliasingSamples = 4;
        [SerializeField, Range(25f, 120f)] private float shadowDistance = 72f;
        [SerializeField, Range(0.75f, 1.5f)] private float lodBias = 1.1f;
        [SerializeField, Range(20, 60)] private int targetFrameRate = 30;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            QualitySettings.antiAliasing = antiAliasingSamples;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            QualitySettings.masterTextureLimit = 0;
            QualitySettings.lodBias = lodBias;
            QualitySettings.maximumLODLevel = 0;
            QualitySettings.shadowDistance = shadowDistance;
            QualitySettings.shadowResolution = ShadowResolution.Medium;
            QualitySettings.shadowProjection = ShadowProjection.StableFit;
            QualitySettings.shadowCascades = 2;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.softParticles = false;

            Application.targetFrameRate = targetFrameRate;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            Camera camera = GetComponent<Camera>();
            if (camera != null)
            {
                camera.allowMSAA = antiAliasingSamples > 0;
                camera.allowHDR = false;
                camera.useOcclusionCulling = true;
            }
        }
    }
}