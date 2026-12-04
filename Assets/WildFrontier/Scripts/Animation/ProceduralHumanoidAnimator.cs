using UnityEngine;

namespace WildFrontier.Animation
{
    public sealed class ProceduralHumanoidAnimator : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float walkSwingAngle = 24f;
        [SerializeField, Min(0f)] private float runSwingAngle = 38f;
        [SerializeField, Min(0.1f)] private float walkFrequency = 7f;
        [SerializeField, Min(0.1f)] private float runFrequency = 10f;

        private CharacterController controller;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftLeg;
        private Transform rightLeg;
        private Quaternion leftArmRest;
        private Quaternion rightArmRest;
        private Quaternion leftLegRest;
        private Quaternion rightLegRest;
        private Vector3 lastPosition;
        private float phase;

        public void Initialize(Transform leftArmPivot, Transform rightArmPivot,
            Transform leftLegPivot, Transform rightLegPivot)
        {
            leftArm = leftArmPivot;
            rightArm = rightArmPivot;
            leftLeg = leftLegPivot;
            rightLeg = rightLegPivot;
            CacheRestPose();
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            lastPosition = transform.position;
        }

        private void Start()
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            CacheRestPose();
            lastPosition = transform.position;
        }

        private void CacheRestPose()
        {
            if (leftArm != null) leftArmRest = leftArm.localRotation;
            if (rightArm != null) rightArmRest = rightArm.localRotation;
            if (leftLeg != null) leftLegRest = leftLeg.localRotation;
            if (rightLeg != null) rightLegRest = rightLeg.localRotation;
        }

        private void LateUpdate()
        {
            if (leftArm == null || rightArm == null || leftLeg == null || rightLeg == null)
                return;

            Vector3 velocity;
            if (controller != null)
            {
                velocity = controller.velocity;
            }
            else
            {
                float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);
                velocity = (transform.position - lastPosition) / deltaTime;
            }
            lastPosition = transform.position;

            velocity.y = 0f;
            float speed = velocity.magnitude;
            float movement = Mathf.Clamp01(speed / 4.8f);

            if (movement > 0.025f)
            {
                float frequency = Mathf.Lerp(walkFrequency, runFrequency, movement);
                phase += Time.deltaTime * frequency;
            }

            float amplitude = Mathf.Lerp(walkSwingAngle, runSwingAngle, movement) * movement;
            float legSwing = Mathf.Sin(phase) * amplitude;
            float oppositeLegSwing = Mathf.Sin(phase + Mathf.PI) * amplitude;
            float armSwing = legSwing * 0.72f;

            leftLeg.localRotation = leftLegRest * Quaternion.Euler(legSwing, 0f, 0f);
            rightLeg.localRotation = rightLegRest * Quaternion.Euler(oppositeLegSwing, 0f, 0f);
            leftArm.localRotation = leftArmRest * Quaternion.Euler(-armSwing, 0f, 0f);
            rightArm.localRotation = rightArmRest * Quaternion.Euler(armSwing, 0f, 0f);
        }

        private void OnDisable()
        {
            if (leftArm != null) leftArm.localRotation = leftArmRest;
            if (rightArm != null) rightArm.localRotation = rightArmRest;
            if (leftLeg != null) leftLeg.localRotation = leftLegRest;
            if (rightLeg != null) rightLeg.localRotation = rightLegRest;
        }
    }
}