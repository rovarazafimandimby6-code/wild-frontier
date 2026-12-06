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
        private float currentStamina;
        private float lastSprintTime = -100f;
        private float verticalVelocity;
        private float nextSprintNoiseTime;
        private float injurySpeedMultiplier = 1f;

        public Vector2 MoveInput => moveInput;
        public bool IsMoving => moveInput.sqrMagnitude > 0.01f;
        public float StaminaFraction => maximumStamina > 0f ? Mathf.Clamp01(currentStamina / maximumStamina) : 0f;
        public float CurrentStamina => currentStamina;
        public float MaximumStamina => maximumStamina;
        public bool IsExhausted => exhausted;

        public void SetInjurySpeedMultiplier(float multiplier)
        {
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

        // UI joysticks and other input adapters can call this method.
        public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
        public void SetSprint(bool pressed) => sprintRequested = pressed;

        private void Update()
        {
            bool movingWithIntent = moveInput.sqrMagnitude > 0.2f;
            bool sprinting = sprintRequested && movingWithIntent && !exhausted && currentStamina > 0.01f;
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
            float speed = (sprinting ? sprintSpeed : walkSpeed) * injurySpeedMultiplier;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity -= gravity * Time.deltaTime;
            Vector3 velocity = direction * (speed * moveInput.magnitude);
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);

            if (sprinting && Time.time >= nextSprintNoiseTime)
            {
                nextSprintNoiseTime = Time.time + 2.2f;
                WildFrontier.Enemies.BasicEnemyAI.ReportNoise(transform.position, 17f, transform, 3.5f);
            }

            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation, target, rotationSpeed * Time.deltaTime);
            }

            if (animator != null)
            {
                animator.SetFloat("MoveSpeed", moveInput.magnitude * (sprinting ? 1f : 0.6f));
                animator.SetBool("IsGrounded", controller.isGrounded);
            }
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
