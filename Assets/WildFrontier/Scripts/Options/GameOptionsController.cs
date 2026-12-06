using UnityEngine;
using WildFrontier.CameraSystem;

namespace WildFrontier.Options
{
    /// <summary>Persistent offline difficulty and touch-sensitivity options.</summary>
    public sealed class GameOptionsController : MonoBehaviour
    {
        public enum Difficulty { Relaxed, Standard, Severe }
        private const string DifficultyKey = "WildFrontier.V1.Options.Difficulty";
        private const string SensitivityKey = "WildFrontier.V1.Options.LookSensitivity";
        private static GameOptionsController instance;
        [SerializeField] private Difficulty difficulty = Difficulty.Standard;
        [SerializeField, Range(0.06f, 0.22f)] private float lookSensitivity = 0.12f;
        private ThirdPersonCameraRig cameraRig;

        public static float EnemyDamageMultiplier
        {
            get
            {
                if (instance == null) return 1f;
                switch (instance.difficulty)
                {
                    case Difficulty.Relaxed: return 0.8f;
                    case Difficulty.Severe: return 1.2f;
                    default: return 1f;
                }
            }
        }

        private void Awake()
        {
            instance = this;
            difficulty = (Difficulty)Mathf.Clamp(PlayerPrefs.GetInt(DifficultyKey, 1), 0, 2);
            lookSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(SensitivityKey, 0.12f), 0.06f, 0.22f);
            ApplySensitivity();
        }

        private void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public void ConfigureCamera(ThirdPersonCameraRig rig)
        {
            cameraRig = rig;
            ApplySensitivity();
        }

        public void CycleDifficulty()
        {
            difficulty = (Difficulty)(((int)difficulty + 1) % 3);
            PlayerPrefs.SetInt(DifficultyKey, (int)difficulty);
            PlayerPrefs.Save();
        }

        public void CycleSensitivity()
        {
            lookSensitivity += 0.04f;
            if (lookSensitivity > 0.2201f) lookSensitivity = 0.06f;
            PlayerPrefs.SetFloat(SensitivityKey, lookSensitivity);
            PlayerPrefs.Save();
            ApplySensitivity();
        }

        public string GetSummary()
        {
            string level = difficulty == Difficulty.Relaxed ? "Détendu" :
                difficulty == Difficulty.Severe ? "Difficile" : "Normal";
            return "Difficulté : " + level + " | Caméra : " + lookSensitivity.ToString("0.00");
        }

        private void ApplySensitivity()
        {
            if (cameraRig != null) cameraRig.SetSensitivity(lookSensitivity);
        }
    }
}