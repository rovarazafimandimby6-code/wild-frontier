using UnityEngine;

namespace WildFrontier.Animation
{
    public sealed class ProceduralLocomotionMotion : MonoBehaviour
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField, Min(0f)] private float walkBobHeight = 0.012f;
        [SerializeField, Min(0f)] private float runBobHeight = 0.024f;
        [SerializeField, Min(0f)] private float leanAngle = 5f;
        [SerializeField, Range(1.8f, 3.8f)] private float strideLength = 2.75f;
        [SerializeField, Min(0.05f)] private float movementSmoothing = 0.12f;

        private Vector3 baseLocalPosition;
        private Quaternion baseLocalRotation;
        private Vector3 lastPosition;
        private float phase;
        private float bobVelocity;
        private float movementBlend;
        private float movementBlendVelocity;

        public void Initialize(Transform visual)
        {
            visualRoot = visual;
            CacheVisual();
        }

        private void Awake()
        {
            CacheVisual();
            lastPosition = transform.position;
        }

        private void Start()
        {
            lastPosition = transform.position;
        }

        private void CacheVisual()
        {
            if (visualRoot == null) return;
            baseLocalPosition = visualRoot.localPosition;
            baseLocalRotation = visualRoot.localRotation;
        }

        private void OnEnable()
        {
            lastPosition = transform.position;
            movementBlend = 0f;
            movementBlendVelocity = 0f;
            bobVelocity = 0f;
        }

        private void LateUpdate()
        {
            if (visualRoot == null) return;

            float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);
            Vector3 horizontalVelocity = (transform.position - lastPosition) / deltaTime;
            lastPosition = transform.position;
            horizontalVelocity.y = 0f;

            float speed = horizontalVelocity.magnitude;
            float normalizedSpeed = Mathf.Clamp01(speed / 5.2f);
            movementBlend = Mathf.SmoothDamp(movementBlend, normalizedSpeed,
                ref movementBlendVelocity, movementSmoothing);

            // Use the same speed-to-stride relationship as the limb animator.
            // This keeps torso bob in step with the feet instead of running on
            // an unrelated fixed-frequency oscillator.
            if (speed > 0.08f)
            {
                float effectiveStride = Mathf.Lerp(strideLength * 1.12f,
                    strideLength * 0.88f, normalizedSpeed);
                phase += Time.deltaTime * speed / Mathf.Max(1.4f, effectiveStride) * Mathf.PI * 2f;
            }

            float bobAmount = Mathf.Lerp(walkBobHeight, runBobHeight, movementBlend);
            float bob = Mathf.Abs(Mathf.Sin(phase * 2f)) * bobAmount * movementBlend;
            float smoothedBob = Mathf.SmoothDamp(visualRoot.localPosition.y - baseLocalPosition.y,
                bob, ref bobVelocity, 0.08f);
            visualRoot.localPosition = baseLocalPosition + Vector3.up * smoothedBob;

            Vector3 localVelocity = transform.InverseTransformDirection(horizontalVelocity);
            float sideLean = Mathf.Clamp(localVelocity.x * 1.35f, -leanAngle, leanAngle);
            float forwardLean = -Mathf.Clamp(localVelocity.z / 5.2f, -1f, 1f) * leanAngle;
            Quaternion desiredRotation = baseLocalRotation * Quaternion.Euler(forwardLean, 0f, -sideLean);
            visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, desiredRotation,
                1f - Mathf.Exp(-10f * Time.deltaTime));
        }

        private void OnDisable()
        {
            movementBlend = 0f;
            movementBlendVelocity = 0f;
            bobVelocity = 0f;
            phase = 0f;
            if (visualRoot != null)
            {
                visualRoot.localPosition = baseLocalPosition;
                visualRoot.localRotation = baseLocalRotation;
            }
        }
    }
}