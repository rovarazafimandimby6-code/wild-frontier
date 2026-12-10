using UnityEngine;
using WildFrontier.Enemies;

namespace WildFrontier.Animation
{
    public sealed class ProceduralHumanoidAnimator : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float walkSwingAngle = 24f;
        [SerializeField, Min(0f)] private float runSwingAngle = 38f;
        private CharacterController controller;
        private BasicEnemyAI enemyAI;
        private float attackPoseBlend;
        private float hitPoseBlend;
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
        private Vector3 leftLegRestPosition;
        private Vector3 rightLegRestPosition;
        private float movementBlend;
        private float movementBlendVelocity;
        [SerializeField, Min(0f)] private float footProbeHeight = 0.24f;
        [SerializeField, Min(0.1f)] private float footProbeDistance = 0.72f;
        [SerializeField, Min(0f)] private float footClearance = 0.025f;
        [SerializeField, Range(0.01f, 0.3f)] private float maxFootAdjustment = 0.16f;

        private float leftFootOffset;
        private float rightFootOffset;
        private float leftFootOffsetVelocity;
        private float rightFootOffsetVelocity;
        private readonly RaycastHit[] footProbeHits = new RaycastHit[8];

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
            enemyAI = GetComponent<BasicEnemyAI>();
            lastPosition = transform.position;
        }

        private void Start()
        {
            if (controller == null) controller = GetComponent<CharacterController>();
            if (enemyAI == null) enemyAI = GetComponent<BasicEnemyAI>();
            CacheRestPose();
            lastPosition = transform.position;
        }

        private void CacheRestPose()
        {
            if (leftArm != null) leftArmRest = leftArm.localRotation;
            if (rightArm != null) rightArmRest = rightArm.localRotation;
            if (leftLeg != null) { leftLegRest = leftLeg.localRotation; leftLegRestPosition = leftLeg.localPosition; }
            if (rightLeg != null) { rightLegRest = rightLeg.localRotation; rightLegRestPosition = rightLeg.localPosition; }
        }

        private void LateUpdate()
        {
            if (leftArm == null || rightArm == null || leftLeg == null || rightLeg == null)
                return;

            Vector3 velocity = (transform.position - lastPosition) /
                Mathf.Max(Time.deltaTime, 0.0001f);
            lastPosition = transform.position;
            velocity.y = 0f;

            float speed = velocity.magnitude;
            float targetMovement = Mathf.Clamp01(speed / 4.8f);
            if (controller != null && !controller.isGrounded)
                targetMovement *= 0.35f;
            movementBlend = Mathf.SmoothDamp(movementBlend, targetMovement,
                ref movementBlendVelocity, 0.11f);

            // Keep the gait cadence tied to measured world speed. A fixed animation
            // frequency makes feet slide when the controller accelerates or slows down.
            if (speed > 0.08f && movementBlend > 0.025f)
            {
                float strideLength = Mathf.Lerp(2.35f, 3.15f,
                    Mathf.InverseLerp(2.8f, 5.2f, speed));
                float cyclesPerSecond = speed / Mathf.Max(1.4f, strideLength);
                phase += Time.deltaTime * cyclesPerSecond * Mathf.PI * 2f;
            }

            float amplitude = Mathf.Lerp(walkSwingAngle, runSwingAngle, movementBlend) * movementBlend;
            float leftSwing = Mathf.Sin(phase) * amplitude;
            float rightSwing = -leftSwing;
            // Small toe clearance: large vertical offsets make feet look weightless.
            float liftAmount = 0.025f * movementBlend;
            float leftLift = Mathf.Max(0f, Mathf.Cos(phase)) * liftAmount;
            float rightLift = Mathf.Max(0f, Mathf.Cos(phase + Mathf.PI)) * liftAmount;

            leftLeg.localRotation = leftLegRest * Quaternion.Euler(leftSwing, 0f, 0f);
            rightLeg.localRotation = rightLegRest * Quaternion.Euler(rightSwing, 0f, 0f);

            float leftGroundOffset = GetFootGroundOffset(leftLeg);
            float rightGroundOffset = GetFootGroundOffset(rightLeg);
            leftFootOffset = Mathf.SmoothDamp(leftFootOffset, leftGroundOffset,
                ref leftFootOffsetVelocity, 0.075f);
            rightFootOffset = Mathf.SmoothDamp(rightFootOffset, rightGroundOffset,
                ref rightFootOffsetVelocity, 0.075f);
            leftLeg.localPosition = leftLegRestPosition +
                Vector3.up * (leftLift + leftFootOffset);
            rightLeg.localPosition = rightLegRestPosition +
                Vector3.up * (rightLift + rightFootOffset);

            float armSwing = leftSwing * 0.68f;
            float attackTarget = enemyAI != null && enemyAI.IsAttackWindupActive ? 1f : 0f;
            float hitTarget = enemyAI != null && enemyAI.IsHitReacting ? 1f : 0f;
            attackPoseBlend = Mathf.MoveTowards(attackPoseBlend, attackTarget, Time.deltaTime * 8f);
            hitPoseBlend = Mathf.MoveTowards(hitPoseBlend, hitTarget, Time.deltaTime * 11f);

            // Telegraph the strike with a short arm draw-back, then return to gait.
            float attackDrawBack = attackPoseBlend * 48f;
            float hitFlinch = hitPoseBlend * 24f;
            leftArm.localRotation = leftArmRest *
                Quaternion.Euler(-armSwing - attackDrawBack + hitFlinch, 0f, -attackPoseBlend * 9f);
            rightArm.localRotation = rightArmRest *
                Quaternion.Euler(armSwing - attackDrawBack + hitFlinch, 0f, attackPoseBlend * 9f);

            // A subtle torso recoil communicates impact without a long lockout animation.
            if (enemyAI != null && enemyAI.IsDead)
            {
                leftArm.localRotation = leftArmRest * Quaternion.Euler(-18f, 0f, -12f);
                rightArm.localRotation = rightArmRest * Quaternion.Euler(-18f, 0f, 12f);
            }
        }

        private float GetFootGroundOffset(Transform leg)
        {
            if (leg == null || (controller != null && !controller.isGrounded))
                return 0f;

            // Probe below the boot, not from the hip: this prevents nearby walls
            // and the character's upper body from being mistaken for the ground.
            Vector3 bootBottom = leg.TransformPoint(new Vector3(0f, -0.39f, 0f));
            Vector3 origin = bootBottom + Vector3.up * footProbeHeight;
            int hitCount = Physics.RaycastNonAlloc(origin, Vector3.down, footProbeHits,
                footProbeDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

            // Ignore this actor's own CharacterController and visual colliders.
            // RaycastNonAlloc avoids per-frame garbage from RaycastAll.
            float nearestDistance = float.MaxValue;
            int nearestIndex = -1;
            for (int i = 0; i < hitCount; i++)
            {
                Collider candidate = footProbeHits[i].collider;
                if (candidate == null || candidate.transform == transform ||
                    candidate.transform.IsChildOf(transform))
                    continue;

                if (footProbeHits[i].normal.y < 0.45f)
                    continue;

                if (footProbeHits[i].distance < nearestDistance)
                {
                    nearestDistance = footProbeHits[i].distance;
                    nearestIndex = i;
                }
            }

            if (nearestIndex < 0)
                return 0f;

            float desiredBottom = footProbeHits[nearestIndex].point.y + footClearance;
            float correction = desiredBottom - bootBottom.y;
            return Mathf.Clamp(correction, -maxFootAdjustment, maxFootAdjustment);
        }

        private void OnEnable()
        {
            lastPosition = transform.position;
            leftFootOffset = 0f;
            rightFootOffset = 0f;
            leftFootOffsetVelocity = 0f;
            rightFootOffsetVelocity = 0f;
            movementBlend = 0f;
            movementBlendVelocity = 0f;
            attackPoseBlend = 0f;
            hitPoseBlend = 0f;
        }

        private void OnDisable()
        {
            leftFootOffset = 0f;
            rightFootOffset = 0f;
            leftFootOffsetVelocity = 0f;
            rightFootOffsetVelocity = 0f;
            if (leftArm != null) leftArm.localRotation = leftArmRest;
            if (rightArm != null) rightArm.localRotation = rightArmRest;
            if (leftLeg != null) { leftLeg.localRotation = leftLegRest; leftLeg.localPosition = leftLegRestPosition; }
            if (rightLeg != null) { rightLeg.localRotation = rightLegRest; rightLeg.localPosition = rightLegRestPosition; }
        }
    }
}