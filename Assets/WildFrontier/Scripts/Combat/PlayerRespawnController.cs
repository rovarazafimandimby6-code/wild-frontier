using System.Collections;
using UnityEngine;
using WildFrontier.Player;

namespace WildFrontier.Combat
{
    [RequireComponent(typeof(HealthComponent))]
    public sealed class PlayerRespawnController : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float respawnDelay = 3f;
        [SerializeField, Min(0f)] private float protectionDuration = 2f;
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
            respawnDelay = IsFinite(respawnDelay) ? Mathf.Clamp(respawnDelay, 0f, 120f) : 3f;
            protectionDuration = IsFinite(protectionDuration) ? Mathf.Clamp(protectionDuration, 0f, 30f) : 2f;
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
            health.ResetHealth();
            health.SetInvulnerable(protectionDuration > 0f);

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