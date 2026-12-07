using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.World
{
    /// <summary>
    /// Lightweight offline save for the prototype. Stores the player's last safe
    /// world position locally and never sends data over the network.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class LocalGameSaveManager : MonoBehaviour
    {
        private const string Prefix = "WildFrontier.V1.";
        private const string HasPositionKey = Prefix + "HasPosition";
        private const string XKey = Prefix + "PositionX";
        private const string YKey = Prefix + "PositionY";
        private const string ZKey = Prefix + "PositionZ";
        private const string YawKey = Prefix + "RotationY";
        private const string HealthKey = Prefix + "PlayerHealth";
        private const string SaveVersionKey = Prefix + "SaveVersion";
        private const int CurrentSaveVersion = 3;
        // The generated offline terrain is 600m x 600m with boundary walls at +/-301m.
        private const float PlayableWorldHalfExtent = 298f;

        [SerializeField, Min(2f)] private float saveInterval = 8f;
        [SerializeField, Min(0.1f)] private float minimumMovement = 0.5f;

        private CharacterController characterController;
        private PlayerRespawnController respawnController;
        private HealthComponent health;
        private float healthSaveTimer;
        private bool healthDirty;
        private Vector3 lastSavedPosition;
        private float lastSavedYaw;
        private float saveTimer;
        private bool hasSavedPosition;
        private bool onlineSessionActive;
        private Vector3 preOnlinePosition;
        private Quaternion preOnlineRotation;
        private float preOnlineHealth;
        private bool hadPreOnlineHealth;

        private void Awake()
        {
            SanitizeSettings();
            characterController = GetComponent<CharacterController>();
            respawnController = GetComponent<PlayerRespawnController>();
            health = GetComponent<HealthComponent>();
            RestorePosition();
        }

        private void OnEnable()
        {
            if (health != null) health.HealthChanged += OnHealthChanged;
        }

        private void Start()
        {
            RestoreHealth();
        }

        private void OnDisable()
        {
            if (health != null) health.HealthChanged -= OnHealthChanged;
            SavePosition();
            SaveHealth();
        }

        /// <summary>
        /// Keeps the solo save isolated while online. On leaving the session, restore
        /// the exact in-memory solo state that existed before connecting.
        /// </summary>
        public void SetOnlineSessionActive(bool active)
        {
            if (active)
            {
                if (onlineSessionActive) return;
                preOnlinePosition = transform.position;
                preOnlineRotation = transform.rotation;
                hadPreOnlineHealth = health != null && health.IsAlive;
                preOnlineHealth = hadPreOnlineHealth ? health.CurrentHealth : 0f;
                onlineSessionActive = true;
                return;
            }

            if (!onlineSessionActive) return;
            onlineSessionActive = false;

            if (IsSafePosition(preOnlinePosition))
            {
                bool wasEnabled = characterController != null && characterController.enabled;
                if (characterController != null) characterController.enabled = false;
                transform.SetPositionAndRotation(preOnlinePosition, preOnlineRotation);
                if (characterController != null) characterController.enabled = wasEnabled;
            }

            if (hadPreOnlineHealth && health != null)
                health.SetHealthFromSave(preOnlineHealth);

            hadPreOnlineHealth = false;
        }

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            saveInterval = IsFinite(saveInterval) ? Mathf.Clamp(saveInterval, 2f, 120f) : 8f;
            minimumMovement = IsFinite(minimumMovement) ? Mathf.Clamp(minimumMovement, 0.1f, 10f) : 0.5f;
        }

        private void Update()
        {
            saveTimer += Time.unscaledDeltaTime;
            healthSaveTimer += Time.unscaledDeltaTime;
            if (healthDirty && healthSaveTimer >= 5f)
            {
                healthSaveTimer = 0f;
                SaveHealth();
            }

            if (saveTimer < saveInterval) return;
            saveTimer = 0f;
            float yawDelta = Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, lastSavedYaw));
            if (!hasSavedPosition ||
                (transform.position - lastSavedPosition).sqrMagnitude >= minimumMovement * minimumMovement ||
                yawDelta >= 5f)
                SavePosition();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                SavePosition();
                SaveHealth();
            }
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
            {
                SavePosition();
                SaveHealth();
            }
        }

        private void OnApplicationQuit()
        {
            SavePosition();
            SaveHealth();
        }

        private void OnHealthChanged(float current, float maximum)
        {
            // Keep the last living value. A death event must not overwrite the recoverable save.
            healthDirty = current > 0f;
        }

        private void RestoreHealth()
        {
            if (health == null || !PlayerPrefs.HasKey(HealthKey)) return;
            if (!IsFinite(health.MaxHealth) || health.MaxHealth <= 0f) return;
            float savedHealth = PlayerPrefs.GetFloat(HealthKey, health.MaxHealth);
            if (float.IsNaN(savedHealth) || float.IsInfinity(savedHealth) ||
                savedHealth <= 0f || savedHealth > health.MaxHealth)
            {
                PlayerPrefs.DeleteKey(HealthKey);
                PlayerPrefs.Save();
                return;
            }

            health.SetHealthFromSave(savedHealth);
            healthDirty = false;
        }

        private void SaveHealth()
        {
            if (onlineSessionActive || IsOnlineSessionActive() || health == null || !health.IsAlive) return;
            PlayerPrefs.SetInt(SaveVersionKey, CurrentSaveVersion);
            PlayerPrefs.SetFloat(HealthKey, Mathf.Clamp(health.CurrentHealth, 1f, health.MaxHealth));
            PlayerPrefs.Save();
            healthDirty = false;
        }

        private void RestorePosition()
        {
            if (PlayerPrefs.GetInt(HasPositionKey, 0) != 1) return;
            int savedVersion = PlayerPrefs.GetInt(SaveVersionKey, 0);
            if (savedVersion > CurrentSaveVersion)
            {
                PlayerPrefs.DeleteKey(HasPositionKey);
                PlayerPrefs.Save();
                return;
            }

            Vector3 savedPosition = new Vector3(
                PlayerPrefs.GetFloat(XKey, 0f),
                PlayerPrefs.GetFloat(YKey, 0f),
                PlayerPrefs.GetFloat(ZKey, 0f));
            float savedYaw = PlayerPrefs.GetFloat(YawKey, 0f);

            if (!IsSafePosition(savedPosition) || float.IsNaN(savedYaw) || float.IsInfinity(savedYaw))
            {
                PlayerPrefs.DeleteKey(HasPositionKey);
                PlayerPrefs.Save();
                return;
            }

            bool controllerWasEnabled = characterController != null && characterController.enabled;
            if (characterController != null) characterController.enabled = false;
            transform.SetPositionAndRotation(savedPosition, Quaternion.Euler(0f, savedYaw, 0f));
            if (characterController != null) characterController.enabled = controllerWasEnabled;

            lastSavedPosition = savedPosition;
            lastSavedYaw = savedYaw;
            hasSavedPosition = true;
            if (savedVersion < CurrentSaveVersion)
            {
                PlayerPrefs.SetInt(SaveVersionKey, CurrentSaveVersion);
                PlayerPrefs.Save();
            }
        }

        private void SavePosition()
        {
            if (onlineSessionActive || IsOnlineSessionActive()) return;
            if (respawnController != null && respawnController.IsRespawning) return;
            if (characterController != null && characterController.enabled && !characterController.isGrounded) return;
            Vector3 position = transform.position;
            if (!IsSafePosition(position)) return;

            float yaw = transform.eulerAngles.y;
            if (!IsFinite(yaw)) return;

            // Validate the complete snapshot before touching the last known-good save.
            PlayerPrefs.SetFloat(XKey, position.x);
            PlayerPrefs.SetFloat(YKey, position.y);
            PlayerPrefs.SetFloat(ZKey, position.z);
            PlayerPrefs.SetFloat(YawKey, yaw);
            PlayerPrefs.SetInt(SaveVersionKey, CurrentSaveVersion);
            PlayerPrefs.SetInt(HasPositionKey, 1);
            PlayerPrefs.Save();

            lastSavedPosition = position;
            lastSavedYaw = yaw;
            hasSavedPosition = true;
        }

        private static bool IsOnlineSessionActive()
        {
            Unity.Netcode.NetworkManager manager = Unity.Netcode.NetworkManager.Singleton;
            return manager != null && manager.IsListening;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private static bool IsSafePosition(Vector3 position)
        {
            return !float.IsNaN(position.x) && !float.IsInfinity(position.x)
                && !float.IsNaN(position.y) && !float.IsInfinity(position.y)
                && !float.IsNaN(position.z) && !float.IsInfinity(position.z)
                && Mathf.Abs(position.x) <= PlayableWorldHalfExtent
                && position.y >= -5f && position.y <= 100f
                && Mathf.Abs(position.z) <= PlayableWorldHalfExtent;
        }
    }
}