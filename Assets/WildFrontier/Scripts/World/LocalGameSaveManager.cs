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
        private const string SaveVersionKey = Prefix + "SaveVersion";
        private const int CurrentSaveVersion = 2;
        // The generated offline terrain is 600m x 600m with boundary walls at +/-301m.
        private const float PlayableWorldHalfExtent = 298f;

        [SerializeField, Min(2f)] private float saveInterval = 8f;
        [SerializeField, Min(0.1f)] private float minimumMovement = 0.5f;

        private CharacterController characterController;
        private PlayerRespawnController respawnController;
        private Vector3 lastSavedPosition;
        private float lastSavedYaw;
        private float saveTimer;
        private bool hasSavedPosition;

        private void Awake()
        {
            SanitizeSettings();
            characterController = GetComponent<CharacterController>();
            respawnController = GetComponent<PlayerRespawnController>();
            RestorePosition();
        }

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            saveInterval = Mathf.Clamp(saveInterval, 2f, 120f);
            minimumMovement = Mathf.Clamp(minimumMovement, 0.1f, 10f);
        }

        private void Update()
        {
            saveTimer += Time.unscaledDeltaTime;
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
            if (paused) SavePosition();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused) SavePosition();
        }

        private void OnApplicationQuit()
        {
            SavePosition();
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

            if (characterController != null) characterController.enabled = false;
            transform.SetPositionAndRotation(savedPosition, Quaternion.Euler(0f, savedYaw, 0f));
            if (characterController != null) characterController.enabled = true;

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
            if (respawnController != null && respawnController.IsRespawning) return;
            if (characterController != null && characterController.enabled && !characterController.isGrounded) return;
            Vector3 position = transform.position;
            if (!IsSafePosition(position)) return;

            PlayerPrefs.SetInt(SaveVersionKey, CurrentSaveVersion);
            PlayerPrefs.SetFloat(XKey, position.x);
            PlayerPrefs.SetFloat(YKey, position.y);
            PlayerPrefs.SetFloat(ZKey, position.z);
            PlayerPrefs.SetFloat(YawKey, transform.eulerAngles.y);
            PlayerPrefs.SetInt(HasPositionKey, 1);
            PlayerPrefs.Save();

            lastSavedPosition = position;
            lastSavedYaw = transform.eulerAngles.y;
            hasSavedPosition = true;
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