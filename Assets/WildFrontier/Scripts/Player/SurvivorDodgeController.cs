using System.Collections;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Player
{
    /// <summary>Short directional evasive burst using the player's existing stamina pool.</summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(ThirdPersonPlayerMotor))]
    public sealed class SurvivorDodgeController : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float dodgeDistance = 3.2f;
        [SerializeField, Min(0.05f)] private float dodgeDuration = 0.22f;
        [SerializeField, Min(0f)] private float staminaCost = 22f;
        [SerializeField, Min(0f)] private float cooldown = 1.15f;
        [SerializeField, Range(0f, 0.5f)] private float invulnerabilitySeconds = 0.18f;
        [SerializeField] private Transform cameraTransform;
        private CharacterController characterController;
        private ThirdPersonPlayerMotor motor;
        private HealthComponent health;
        private float nextDodgeTime;
        private Coroutine dodgeRoutine;
        private Coroutine invulnerabilityRoutine;
        public bool IsDodging => dodgeRoutine != null;
        public float CooldownRemaining => Mathf.Max(0f, nextDodgeTime - Time.time);

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            motor = GetComponent<ThirdPersonPlayerMotor>();
            health = GetComponent<HealthComponent>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            dodgeDistance = Mathf.Clamp(dodgeDistance, 0.5f, 6f);
            dodgeDuration = Mathf.Clamp(dodgeDuration, 0.08f, 0.5f);
            staminaCost = Mathf.Clamp(staminaCost, 0f, 80f);
            cooldown = Mathf.Clamp(cooldown, 0.2f, 5f);
        }

        /// <summary>Call this from the mobile dodge button or input action.</summary>
        public bool TryDodge()
        {
            if (!isActiveAndEnabled || IsDodging || Time.time < nextDodgeTime ||
                motor == null || !motor.TryConsumeStamina(staminaCost)) return false;
            Vector2 input = motor.MoveInput;
            Vector3 forward = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized : transform.forward;
            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized : transform.right;
            Vector3 direction = forward * input.y + right * input.x;
            if (direction.sqrMagnitude < 0.01f) direction = -transform.forward;
            direction.Normalize();
            nextDodgeTime = Time.time + cooldown;
            dodgeRoutine = StartCoroutine(DodgeRoutine(direction));
            if (health != null && invulnerabilitySeconds > 0f)
            {
                if (invulnerabilityRoutine != null) StopCoroutine(invulnerabilityRoutine);
                invulnerabilityRoutine = StartCoroutine(InvulnerabilityRoutine());
            }
            return true;
        }

        private IEnumerator DodgeRoutine(Vector3 direction)
        {
            float elapsed = 0f;
            while (elapsed < dodgeDuration && characterController != null && characterController.enabled)
            {
                float step = Mathf.Min(Time.deltaTime, dodgeDuration - elapsed);
                characterController.Move(direction * (dodgeDistance / dodgeDuration) * step);
                elapsed += step;
                yield return null;
            }
            dodgeRoutine = null;
        }

        private IEnumerator InvulnerabilityRoutine()
        {
            health.SetInvulnerable(true);
            yield return new WaitForSeconds(invulnerabilitySeconds);
            if (health != null) health.SetInvulnerable(false);
            invulnerabilityRoutine = null;
        }

        private void OnDisable()
        {
            if (dodgeRoutine != null) StopCoroutine(dodgeRoutine);
            if (invulnerabilityRoutine != null) StopCoroutine(invulnerabilityRoutine);
            dodgeRoutine = null;
            invulnerabilityRoutine = null;
            if (health != null) health.SetInvulnerable(false);
        }
    }
}
