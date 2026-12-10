using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WildFrontier.EditorTools
{
    /// <summary>Creates and registers the playable scene automatically before cloud Android builds.</summary>
    public sealed class AndroidBuildBootstrap : IPreprocessBuildWithReport
    {
        private const string ScenePath = "Assets/WildFrontier/Scenes/Prototype_Area.unity";
        public int callbackOrder => -1000;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report == null || report.summary.platform != BuildTarget.Android)
                return;

            Debug.Log("Wild Frontier: applying Android player settings and generating the playable scene.");
            PlayerSettings.productName = "WILD FRONTIER";
            PlayerSettings.companyName = "Wild Frontier";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.wildfrontier.survival");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
            // Use one predictable Android runtime for release builds instead of inheriting
            // editor defaults that can differ between cloud build machines.
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.SetApiCompatibilityLevel(BuildTargetGroup.Android, ApiCompatibilityLevel.NET_Standard_2_1);
            PlayerSettings.SetManagedStrippingLevel(BuildTargetGroup.Android, ManagedStrippingLevel.Low);
            PlayerSettings.runInBackground = false;

            PrototypeSceneBuilder.Build();
            if (!PrototypeSceneValidator.ValidateScene())
                throw new BuildFailedException("Wild Frontier: scene validation reported structural errors.");

            SceneAsset scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
            if (scene == null)
                throw new BuildFailedException("Wild Frontier: prototype scene generation failed.");

            bool registered = false;
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
                if (scenes[i].path == ScenePath && scenes[i].enabled) registered = true;

            if (!registered)
                throw new BuildFailedException("Wild Frontier: generated scene is not enabled in Build Settings.");

            AssetDatabase.SaveAssets();
            Debug.Log("Wild Frontier: playable scene generated and registered for Android.");
        }
    }
}