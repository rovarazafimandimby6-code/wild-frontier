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

        [Header("References")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Animator animator;

        private CharacterController controller;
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
            maximumStamina = Mathf.Max(10f, maximumStamina);
            currentStamina = maximumStamina;
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Start()
        {
            WildFrontier.World.FrontierCharacterProgression progression =
                GetComponent<WildFrontier.World.FrontierCharacterProgression>();
            if (progression == null)
                return;

            maximumStamina *= progression.StaminaCapacityMultiplier;
            sprintStaminaDrain *= progression.StaminaDrainMultiplier;
            staminaRecovery *= progression.StaminaRecoveryMultiplier;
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

        private void OnDisable()
        {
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
            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
                : transform.right;

            return Vector3.ClampMagnitude(forward * moveInput.y + right * moveInput.x, 1f);
        }
    }
}
