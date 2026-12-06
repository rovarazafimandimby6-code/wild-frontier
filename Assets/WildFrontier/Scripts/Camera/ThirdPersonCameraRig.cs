using UnityEngine;

namespace WildFrontier.CameraSystem
{
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.1f)] private float distance = 4.2f;
        [SerializeField, Min(0f)] private float height = 1.6f;
        [SerializeField, Min(0f)] private float sensitivity = 0.12f;
        [SerializeField] private float minPitch = -25f;
        [SerializeField] private float maxPitch = 65f;
        [SerializeField, Min(0.01f)] private float followSharpness = 14f;
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField, Min(0.01f)] private float collisionRadius = 0.2f;

        private float yaw;
        private float pitch = 12f;
        private Vector2 lookInput;

        public void SetSensitivity(float value) => sensitivity = Mathf.Clamp(value, 0.06f, 0.22f);

        // Receives the pointer displacement accumulated during the current frame.
        public void SetLookInput(Vector2 value) => lookInput = value;

        private void LateUpdate()
        {
            if (target == null) return;

            yaw += lookInput.x * sensitivity;
            pitch = Mathf.Clamp(pitch - lookInput.y * sensitivity, minPitch, maxPitch);
            lookInput = Vector2.zero;

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 pivot = target.position + Vector3.up * height;
            Vector3 desiredPosition = pivot - rotation * Vector3.forward * distance;
            Vector3 toCamera = desiredPosition - pivot;

            if (Physics.SphereCast(pivot, collisionRadius, toCamera.normalized,
                out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
            {
                float allowedDistance = Mathf.Max(0.35f, hit.distance - collisionRadius);
                desiredPosition = pivot + toCamera.normalized * allowedDistance;
            }

            transform.position = Vector3.Lerp(transform.position, desiredPosition,
                1f - Mathf.Exp(-followSharpness * Time.deltaTime));
            transform.rotation = rotation;
        }
    }
}