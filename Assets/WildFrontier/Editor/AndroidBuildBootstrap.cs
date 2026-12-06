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

            Debug.Log("Wild Frontier: generating the first playable scene before Android build.");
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