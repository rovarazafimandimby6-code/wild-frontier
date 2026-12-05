using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Enemies;

namespace WildFrontier.World
{
    /// <summary>Low-cost automated watchtower weapon for the first fortress defence loop.</summary>
    public sealed class FortressWatchtowerTurret : MonoBehaviour
    {
        [SerializeField, Min(2f)] private float range = 23f;
        [SerializeField, Min(0f)] private float damage = 7f;
        [SerializeField, Min(0.1f)] private float shotInterval = 1.25f;
        [SerializeField, Min(0f)] private float turnSpeed = 95f;
        [SerializeField] private Transform rotatingHead;
        [SerializeField] private Transform muzzle;

        private float nextShotTime;
        private float nextScanTime;
        private BasicEnemyAI target;
        private Light muzzleFlash;
        private FortressDefenseStructure defenseStructure;

        private void Awake()
        {
            defenseStructure = GetComponent<FortressDefenseStructure>();
        }

        public void Configure(Transform head, Transform barrel, float attackRange, float attackDamage,
            float interval)
        {
            rotatingHead = head;
            muzzle = barrel;
            range = Mathf.Max(2f, attackRange);
            damage = Mathf.Max(0f, attackDamage);
            shotInterval = Mathf.Max(0.1f, interval);
        }

        private void Update()
        {
            // A destroyed tower is silent until the player repairs or rebuilds it.
            if (defenseStructure != null && !defenseStructure.IsIntact)
            {
                target = null;
                return;
            }

            if (Time.time >= nextScanTime || target == null || !target.isActiveAndEnabled)
            {
                nextScanTime = Time.time + 0.35f;
                target = BasicEnemyAI.FindNearestVisibleThreat(transform.position, Vector3.up * 2f, range);
            }

            if (target == null) return;
            Vector3 aimPoint = target.transform.position + Vector3.up * 1.15f;
            Vector3 direction = aimPoint - (rotatingHead != null ? rotatingHead.position : transform.position);
            Vector3 flatDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
            if (flatDirection.sqrMagnitude > 0.01f && rotatingHead != null)
            {
                Quaternion desired = Quaternion.LookRotation(flatDirection.normalized, Vector3.up);
                rotatingHead.rotation = Quaternion.RotateTowards(
                    rotatingHead.rotation, desired, turnSpeed * Time.deltaTime);
            }

            if (Time.time < nextShotTime || flatDirection.sqrMagnitude < 0.01f) return;
            if (Vector3.Angle(rotatingHead != null ? rotatingHead.forward : transform.forward,
                flatDirection) > 12f) return;

            Vector3 origin = muzzle != null ? muzzle.position : transform.position + Vector3.up * 2f;
            Vector3 shotDirection = aimPoint - origin;
            float shotDistance = shotDirection.magnitude;
            if (shotDistance <= 0.01f) return;

            if (Physics.Raycast(origin, shotDirection.normalized, out RaycastHit hit, shotDistance + 0.5f))
            {
                BasicEnemyAI hitEnemy = hit.transform.GetComponentInParent<BasicEnemyAI>();
                if (hitEnemy == null || hitEnemy != target) return;
                HealthComponent health = hitEnemy.GetComponent<HealthComponent>();
                if (health == null || !health.IsAlive) return;
                health.ApplyDamage(damage);
                target.PlayHitFeedback();
                nextShotTime = Time.time + shotInterval;
                return;
            }

            // No hit means the target is not actually visible; do not shoot through walls.
        }
    }
}
