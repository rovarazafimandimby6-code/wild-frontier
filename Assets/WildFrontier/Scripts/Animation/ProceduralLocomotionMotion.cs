using UnityEngine;

namespace WildFrontier.Animation
{
    public sealed class ProceduralLocomotionMotion : MonoBehaviour
    {
        [SerializeField] private Transform visualRoot;
        [SerializeField, Min(0f)] private float walkBobHeight = 0.035f;
        [SerializeField, Min(0f)] private float runBobHeight = 0.065f;
        [SerializeField, Min(0f)] private float leanAngle = 5f;
        [SerializeField, Min(0.1f)] private float animationSpeed = 8f;

        private CharacterController controller;
        private Vector3 baseLocalPosition;
        private Quaternion baseLocalRotation;
        private Vector3 lastPosition;
        private float phase;

        public void Initialize(Transform visual)
        {
            visualRoot = visual;
            CacheVisual();
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            CacheVisual();
            lastPosition = transform.position;
        }

        private void Start()
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            lastPosition = transform.position;
        }

        private void CacheVisual()
        {
            if (visualRoot == null) return;
            baseLocalPosition = visualRoot.localPosition;
            baseLocalRotation = visualRoot.localRotation;
        }

        private void LateUpdate()
        {
            if (visualRoot == null) return;

            Vector3 horizontalVelocity;
            if (controller != null)
            {
                horizontalVelocity = controller.velocity;
            }
            else
            {
                float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);
                horizontalVelocity = (transform.position - lastPosition) / deltaTime;
            }
            lastPosition = transform.position;
            horizontalVelocity.y = 0f;

            float speed = horizontalVelocity.magnitude;
            float normalizedSpeed = Mathf.Clamp01(speed / 5.2f);

            if (speed > 0.12f)
                phase += Time.deltaTime * animationSpeed * Mathf.Lerp(0.65f, 1.45f, normalizedSpeed);
            else
                phase = Mathf.Lerp(phase, 0f, Time.deltaTime * 5f);

            float bobAmount = Mathf.Lerp(walkBobHeight, runBobHeight, normalizedSpeed);
            float bob = speed > 0.12f ? Mathf.Abs(Mathf.Sin(phase * 2f)) * bobAmount : 0f;
            visualRoot.localPosition = baseLocalPosition + Vector3.up * bob;

            float sideLean = Mathf.Clamp(Vector3.Dot(transform.InverseTransformDirection(horizontalVelocity) * 1.5f, Vector3.right), -leanAngle, leanAngle);
            float forwardLean = -normalizedSpeed * leanAngle;
            visualRoot.localRotation = baseLocalRotation * Quaternion.Euler(forwardLean, 0f, -sideLean);
        }
    }
}