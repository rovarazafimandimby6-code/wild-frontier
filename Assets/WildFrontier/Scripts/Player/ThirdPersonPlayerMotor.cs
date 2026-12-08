using UnityEngine;

namespace WildFrontier.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonPlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float walkSpeed = 3.2f;
        [SerializeField, Min(0f)] private float sprintSpeed = 5.2f;
        [SerializeField, Min(0f)] private float rotationSpeed = 12f;
        [SerializeField, Min(0f)] private float acceleration = 18f;
        [SerializeField, Min(0f)] private float deceleration = 26f;
        [SerializeField, Min(0f)] private float gravity = 22f;

        [Header("Stamina")]
        [SerializeField, Min(10f)] private float maximumStamina = 100f;
        [SerializeField, Min(1f)] private float sprintStaminaDrain = 24f;
        [SerializeField, Min(1f)] private float staminaRecovery = 18f;
        [SerializeField, Min(0f)] private float recoveryDelay = 1.1f;
        [SerializeField, Range(0.05f, 0.8f)] private float exhaustionRecoveryThreshold = 0.28f;

        [Header("Fall injuries")]
        [SerializeField] private bool enableFallInjuries = true;
        [SerializeField, Min(0.5f)] private float minimumFallDistance = 3f;
        [SerializeField, Min(1f)] private float severeFallDistance = 9f;
        [SerializeField, Min(0f)] private float fallDamagePerMeter = 8f;
        [SerializeField, Min(0f)] private float maximumFallDamage = 70f;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Animator animator;

        private CharacterController controller;
        private bool trackingFall;
        private float fallStartHeight;
        private float peakFallSpeed;
        private Vector2 moveInput;
        private bool sprintRequested;
        private bool exhausted;
        private bool isSprinting;
        private float currentStamina;
        private float lastSprintTime = -100f;
        private float verticalVelocity;
        private Vector3 horizontalVelocity;
        private float nextSprintNoiseTime;
        private float injurySpeedMultiplier = 1f;
        private float survivalSpeedMultiplier = 1f;

        public Vector2 MoveInput => moveInput;
        public bool IsMoving => moveInput.sqrMagnitude > 0.01f;
        public float StaminaFraction => maximumStamina > 0f ? Mathf.Clamp01(currentStamina / maximumStamina) : 0f;
        public float CurrentStamina => currentStamina;
        public float MaximumStamina => maximumStamina;
        public bool IsExhausted => exhausted;
        public bool IsSprinting => isSprinting;

        public void SetSurvivalSpeedMultiplier(float multiplier)
        {
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier)) multiplier = 1f;
            survivalSpeedMultiplier = Mathf.Clamp(multiplier, 0.65f, 1f);
        }

        public void SetInjurySpeedMultiplier(float multiplier)
        {
            if (float.IsNaN(multiplier) || float.IsInfinity(multiplier))
                multiplier = 1f;
            injurySpeedMultiplier = Mathf.Clamp(multiplier, 0.65f, 1f);
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            SanitizeSettings();
            maximumStamina = Mathf.Max(10f, maximumStamina);
            currentStamina = maximumStamina;
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            walkSpeed = IsFinite(walkSpeed) ? Mathf.Clamp(walkSpeed, 0f, 8f) : 3.2f;
            sprintSpeed = IsFinite(sprintSpeed) ? Mathf.Clamp(sprintSpeed, walkSpeed, 12f) : Mathf.Max(5.2f, walkSpeed);
            rotationSpeed = IsFinite(rotationSpeed) ? Mathf.Clamp(rotationSpeed, 1f, 30f) : 12f;
            acceleration = IsFinite(acceleration) ? Mathf.Clamp(acceleration, 1f, 60f) : 18f;
            deceleration = IsFinite(deceleration) ? Mathf.Clamp(deceleration, 1f, 80f) : 26f;
            gravity = IsFinite(gravity) ? Mathf.Clamp(gravity, 1f, 50f) : 22f;
            maximumStamina = IsFinite(maximumStamina) ? Mathf.Clamp(maximumStamina, 10f, 500f) : 100f;
            sprintStaminaDrain = IsFinite(sprintStaminaDrain) ? Mathf.Clamp(sprintStaminaDrain, 1f, 100f) : 24f;
            staminaRecovery = IsFinite(staminaRecovery) ? Mathf.Clamp(staminaRecovery, 1f, 100f) : 18f;
            recoveryDelay = IsFinite(recoveryDelay) ? Mathf.Clamp(recoveryDelay, 0f, 10f) : 1.1f;
            minimumFallDistance = IsFinite(minimumFallDistance) ? Mathf.Clamp(minimumFallDistance, 0.5f, 20f) : 3f;
            severeFallDistance = IsFinite(severeFallDistance)
                ? Mathf.Clamp(severeFallDistance, minimumFallDistance + 0.5f, 40f)
                : Mathf.Max(9f, minimumFallDistance + 0.5f);
            fallDamagePerMeter = IsFinite(fallDamagePerMeter) ? Mathf.Clamp(fallDamagePerMeter, 0f, 30f) : 8f;
            maximumFallDamage = IsFinite(maximumFallDamage) ? Mathf.Clamp(maximumFallDamage, 0f, 200f) : 70f;
        }

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);

        private void Start()
        {
            // Survivor progression is the offline-first RPG progression track.
            // Endurance improves sprint efficiency without changing the authored base values.
            WildFrontier.Progression.SurvivorProgression survivorProgression =
                GetComponent<WildFrontier.Progression.SurvivorProgression>();
            if (survivorProgression != null)
            {
                float efficiency = Mathf.Clamp(survivorProgression.StaminaEfficiency, 0.65f, 1f);
                sprintStaminaDrain *= efficiency;
                staminaRecovery /= efficiency;
            }

            // Keep compatibility with the earlier character progression component.
            WildFrontier.World.FrontierCharacterProgression progression =
                GetComponent<WildFrontier.World.FrontierCharacterProgression>();
            if (progression != null)
            {
                maximumStamina *= Mathf.Clamp(progression.StaminaCapacityMultiplier, 0.5f, 3f);
                sprintStaminaDrain *= Mathf.Clamp(progression.StaminaDrainMultiplier, 0.25f, 2f);
                staminaRecovery *= Mathf.Clamp(progression.StaminaRecoveryMultiplier, 0.25f, 3f);
            }

            currentStamina = maximumStamina;
        }

        // UI joysticks and other input adapters can call this method.
        public void SetMoveInput(Vector2 value)
        {
            if (float.IsNaN(value.x) || float.IsInfinity(value.x) ||
                float.IsNaN(value.y) || float.IsInfinity(value.y))
                value = Vector2.zero;
            moveInput = Vector2.ClampMagnitude(value, 1f);
            if (moveInput.sqrMagnitude < 0.0064f) moveInput = Vector2.zero;
        }
        public void SetSprint(bool pressed) => sprintRequested = pressed;

        /// <summary>Spends stamina for actions such as dodging.</summary>
        public bool TryConsumeStamina(float amount)
        {
            if (!IsFinite(amount) || amount <= 0f || currentStamina < amount) return false;
            currentStamina = Mathf.Max(0f, currentStamina - amount);
            lastSprintTime = Time.time;
            if (currentStamina <= 0.01f) exhausted = true;
            return true;
        }

        private void Update()
        {
            bool movingWithIntent = moveInput.sqrMagnitude > 0.04f;
            bool sprinting = sprintRequested && movingWithIntent && !exhausted && currentStamina > 0.01f;
            isSprinting = sprinting;
            if (sprinting)
            {
                currentStamina = Mathf.Max(0f, currentStamina - sprintStaminaDrain * Time.deltaTime);
                lastSprintTime = Time.time;
                if (currentStamina <= 0.01f) exhausted = true;
            }
            else if (Time.time >= lastSprintTime + recoveryDelay)
            {
                currentStamina = Mathf.Min(maximumStamina, currentStamina + staminaRecovery * Time.deltaTime);
                if (exhausted && currentStamina >= maximumStamina * exhaustionRecoveryThreshold)
                    exhausted = false;
            }

            Vector3 direction = GetCameraRelativeDirection();
            float speed = (sprinting ? sprintSpeed : walkSpeed) * injurySpeedMultiplier * survivalSpeedMultiplier;
            Vector3 desiredHorizontalVelocity = direction * (speed * moveInput.magnitude);
            float response = desiredHorizontalVelocity.sqrMagnitude > 0.0025f
                ? acceleration : deceleration;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity,
                desiredHorizontalVelocity, response * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2.2f;

            verticalVelocity -= gravity * Time.deltaTime;
            Vector3 velocity = horizontalVelocity;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
            UpdateFallTracking();

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2.2f;

            if (sprinting && Time.time >= nextSprintNoiseTime)
            {
                nextSprintNoiseTime = Time.time + 2.2f;
                WildFrontier.Enemies.BasicEnemyAI.ReportNoise(transform.position, 17f, transform, 3.5f);
            }

            Vector3 facingDirection = horizontalVelocity.sqrMagnitude > 0.025f
                ? horizontalVelocity.normalized : direction;
            if (facingDirection.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(facingDirection, Vector3.up);
                float turnBlend = 1f - Mathf.Exp(-rotationSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, turnBlend);
            }

            if (animator != null)
            {
                float actualSpeed = new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude;
                animator.SetFloat("MoveSpeed", Mathf.Clamp01(actualSpeed / Mathf.Max(0.1f, sprintSpeed)));
                animator.SetBool("IsGrounded", controller.isGrounded);
            }
        }

        private void UpdateFallTracking()
        {
            if (!enableFallInjuries) return;

            if (!controller.isGrounded)
            {
                if (!trackingFall)
                {
                    trackingFall = true;
                    fallStartHeight = transform.position.y;
                    peakFallSpeed = 0f;
                }
                peakFallSpeed = Mathf.Max(peakFallSpeed, -verticalVelocity);
                return;
            }

            if (trackingFall)
                ResolveFallImpact(Mathf.Max(0f, fallStartHeight - transform.position.y));

            trackingFall = false;
            peakFallSpeed = 0f;
        }

        private void ResolveFallImpact(float dropDistance)
        {
            if (dropDistance < minimumFallDistance) return;

            float severity = Mathf.InverseLerp(minimumFallDistance, severeFallDistance, dropDistance);
            float speedSeverity = Mathf.InverseLerp(7f, 18f, peakFallSpeed);
            severity = Mathf.Clamp01(Mathf.Max(severity, speedSeverity * 0.35f));
            float damage = Mathf.Clamp((dropDistance - minimumFallDistance) * fallDamagePerMeter,
                0f, maximumFallDamage);

            WildFrontier.Combat.HealthComponent health =
                GetComponent<WildFrontier.Combat.HealthComponent>();
            if (health != null && health.IsAlive && damage > 0f)
                health.ApplyDamage(damage);

            WildFrontier.Survival.PlayerInjuryController injuries =
                GetComponent<WildFrontier.Survival.PlayerInjuryController>();
            if (injuries != null)
            {
                float contusionSeverity = Mathf.Lerp(0.12f, 0.9f, severity);
                float recoverySeconds = Mathf.Lerp(15f, 120f, severity);
                injuries.ApplyContusion(contusionSeverity, recoverySeconds);
            }
        }

        private void OnDisable()
        {
            trackingFall = false;
            peakFallSpeed = 0f;
            moveInput = Vector2.zero;
            sprintRequested = false;
            isSprinting = false;
            horizontalVelocity = Vector3.zero;
            verticalVelocity = -2.2f;
        }

        private Vector3 GetCameraRelativeDirection()
        {
            Vector3 forward = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
                : transform.forward;
            if (forward.sqrMagnitude < 0.001f) forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
                : transform.right;
            if (right.sqrMagnitude < 0.001f) right = Vector3.Cross(Vector3.up, forward).normalized;

            return Vector3.ClampMagnitude(forward * moveInput.y + right * moveInput.x, 1f);
        }
    }
}
