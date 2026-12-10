using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Player;
using WildFrontier.Survival;

namespace WildFrontier.Combat
{
    [RequireComponent(typeof(HealthComponent))]
    public sealed class PlayerRespawnController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float respawnDelay = 7f;
        [SerializeField, Min(0f)] private float protectionDuration = 5f;
        [SerializeField] private ThirdPersonPlayerMotor playerMotor;
        [SerializeField] private PlayerCombatController combatController;
        [SerializeField] private CharacterController characterController;
        [SerializeField, Range(0.1f, 1f)] private float infirmaryRecoveryFraction = 0.6f;
        [SerializeField, Range(0f, 1f)] private float deathContusionSeverity = 0.55f;
        [SerializeField, Min(1f)] private float deathContusionDuration = 150f;
        private PlayerInjuryController injuryController;
        private SurvivalInventory inventory;

        private HealthComponent health;
        [SerializeField] private Vector3 spawnPosition;
        [SerializeField] private Quaternion spawnRotation;
        [SerializeField] private bool hasConfiguredSafeRespawnPoint;
        private GameObject deathOverlay;
        private Text deathMessage;
        private bool isRespawning;

        public bool IsRespawning => isRespawning;
        public bool HasConfiguredSafeRespawnPoint => hasConfiguredSafeRespawnPoint;

        private void OnValidate()
        {
            respawnDelay = IsFinite(respawnDelay) ? Mathf.Clamp(respawnDelay, 0f, 120f) : 7f;
            protectionDuration = IsFinite(protectionDuration) ? Mathf.Clamp(protectionDuration, 0f, 30f) : 5f;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private void Awake()
        {
            OnValidate();
            health = GetComponent<HealthComponent>();
            if (playerMotor == null) playerMotor = GetComponent<ThirdPersonPlayerMotor>();
            if (combatController == null) combatController = GetComponent<PlayerCombatController>();
            if (characterController == null) characterController = GetComponent<CharacterController>();
            injuryController = GetComponent<PlayerInjuryController>();
            inventory = GetComponent<SurvivalInventory>();

            if (!hasConfiguredSafeRespawnPoint)
            {
                spawnPosition = transform.position;
                spawnRotation = transform.rotation;
            }
        }

        private void Start()
        {
            BuildDeathOverlay();
        }

        private void OnEnable()
        {
            if (health != null) health.Died += HandlePlayerDeath;
        }

        private void OnDisable()
        {
            if (health != null) health.Died -= HandlePlayerDeath;
        }

        /// <summary>Sets the safe infirmary destination used after a full death/evacuation.</summary>
        public void ConfigureSafeRespawnPoint(Vector3 position, Quaternion rotation)
        {
            if (!IsFinite(position.x) || !IsFinite(position.y) || !IsFinite(position.z)) return;
            spawnPosition = position;
            spawnRotation = rotation;
            hasConfiguredSafeRespawnPoint = true;
        }

        private void HandlePlayerDeath()
        {
            if (isRespawning) return;
            isRespawning = true;
            if (deathOverlay == null) BuildDeathOverlay();
            if (deathOverlay != null) deathOverlay.SetActive(true);

            if (playerMotor != null)
            {
                playerMotor.SetMoveInput(Vector2.zero);
                playerMotor.SetSprint(false);
                playerMotor.enabled = false;
            }

            if (combatController != null) combatController.enabled = false;
            if (characterController != null) characterController.enabled = false;

            StartCoroutine(RespawnAfterDelay());
        }

        /// <summary>Allows a nearby guardian companion to revive the player before the timed respawn.</summary>
        public bool TryCompanionRevive(float healthFraction)
        {
            if (!isRespawning || health == null) return false;
            StopAllCoroutines();
            health.ResetHealth();
            float restored = Mathf.Clamp01(healthFraction);
            if (restored < 1f)
                health.ApplyDamage(health.MaxHealth * (1f - restored));
            health.SetInvulnerable(protectionDuration > 0f);
            if (injuryController != null) injuryController.ApplyContusion(0.22f, 55f);
            if (characterController != null) characterController.enabled = true;
            if (combatController != null) combatController.enabled = true;
            if (playerMotor != null) playerMotor.enabled = true;
            isRespawning = false;
            if (deathOverlay != null) deathOverlay.SetActive(false);
            if (protectionDuration > 0f) StartCoroutine(RemoveProtectionAfterDelay());
            return true;
        }

        private void BuildDeathOverlay()
        {
            if (deathOverlay != null) return;
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null) return;

            deathOverlay = new GameObject("Player Downed Overlay",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            deathOverlay.transform.SetParent(canvas.transform, false);
            RectTransform panel = deathOverlay.GetComponent<RectTransform>();
            panel.anchorMin = Vector2.zero;
            panel.anchorMax = Vector2.one;
            panel.offsetMin = Vector2.zero;
            panel.offsetMax = Vector2.zero;

            Image shade = deathOverlay.GetComponent<Image>();
            shade.color = new Color(0.025f, 0.035f, 0.04f, 0.84f);
            shade.raycastTarget = true;

            GameObject label = new GameObject("Downed Message",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            label.transform.SetParent(deathOverlay.transform, false);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.15f, 0.3f);
            labelRect.anchorMax = new Vector2(0.85f, 0.7f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            deathMessage = label.GetComponent<Text>();
            deathMessage.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            deathMessage.fontSize = 30;
            deathMessage.fontStyle = FontStyle.Bold;
            deathMessage.alignment = TextAnchor.MiddleCenter;
            deathMessage.color = Color.white;
            deathMessage.horizontalOverflow = HorizontalWrapMode.Wrap;
            deathMessage.verticalOverflow = VerticalWrapMode.Overflow;
            deathMessage.text = "VOUS ÊTES INCONSCIENT\nVotre compagnon peut tenter de vous réanimer.\nSans secours, vous serez évacué vers l'infirmerie.";
            deathMessage.raycastTarget = false;
            deathOverlay.SetActive(false);
        }

        private IEnumerator RemoveProtectionAfterDelay()
        {
            yield return new WaitForSecondsRealtime(protectionDuration);
            if (health != null && health.IsAlive) health.SetInvulnerable(false);
        }

        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSecondsRealtime(respawnDelay);

            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            health.SetHealthFromSave(health.MaxHealth * infirmaryRecoveryFraction);
            health.SetInvulnerable(protectionDuration > 0f);
            if (injuryController != null)
                injuryController.ApplyContusion(deathContusionSeverity, deathContusionDuration);
            string loss = inventory != null ? inventory.ApplyDeathLoss() : string.Empty;
            Debug.Log("Wild Frontier | Réveil à l'infirmerie de la forteresse. " + loss);

            if (characterController != null) characterController.enabled = true;
            if (combatController != null) combatController.enabled = true;
            if (playerMotor != null) playerMotor.enabled = true;

            isRespawning = false;
            if (deathOverlay != null) deathOverlay.SetActive(false);

            if (protectionDuration > 0f)
            {
                // Protection is real-world time: it must expire even if gameplay is paused.
                yield return new WaitForSecondsRealtime(protectionDuration);
                if (health != null && health.IsAlive)
                    health.SetInvulnerable(false);
            }
        }
    }
}