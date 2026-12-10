using System.Collections;
using UnityEngine;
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

        private HealthComponent health;
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;
        private bool isRespawning;

        public bool IsRespawning => isRespawning;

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

            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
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
        }

        private void HandlePlayerDeath()
        {
            if (isRespawning) return;
            isRespawning = true;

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
            if (protectionDuration > 0f) StartCoroutine(RemoveProtectionAfterDelay());
            return true;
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

            if (protectionDuration > 0f)
            {
                yield return new WaitForSeconds(protectionDuration);
                health.SetInvulnerable(false);
            }
        }
    }
}