using UnityEngine;
using WildFrontier.Enemies;

namespace WildFrontier.Combat
{
    [RequireComponent(typeof(HealthComponent))]
    public sealed class PlayerCombatController : MonoBehaviour
    {
        [Header("Melee attack")]
        [SerializeField, Min(0f)] private float damage = 35f;
        [SerializeField, Min(0.1f)] private float cooldown = 0.55f;
        [SerializeField, Min(0.1f)] private float range = 1.65f;
        [SerializeField, Min(0.1f)] private float radius = 0.85f;
        [SerializeField] private float attackHeight = 1f;
        [SerializeField, Range(-1f, 1f)] private float minimumForwardDot = 0.15f;

        private HealthComponent health;
        private float nextAttackTime;

        public bool CanAttack => health != null && health.IsAlive && Time.time >= nextAttackTime;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
        }

        public bool TryAttack()
        {
            if (!CanAttack) return false;

            nextAttackTime = Time.time + cooldown;
            BasicEnemyAI.ReportNoise(transform.position, 24f, transform, 6f);
            Vector3 origin = transform.position + Vector3.up * attackHeight;
            Vector3 center = origin + transform.forward * range;
            Collider[] hits = Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Ignore);

            BasicEnemyAI selectedEnemy = null;
            float closestDistance = float.MaxValue;

            foreach (Collider hit in hits)
            {
                BasicEnemyAI enemy = hit.GetComponentInParent<BasicEnemyAI>();
                if (enemy == null) continue;

                Vector3 toEnemy = Vector3.ProjectOnPlane(enemy.transform.position - transform.position, Vector3.up);
                float distance = toEnemy.magnitude;
                if (distance > range + radius || distance < 0.01f) continue;
                if (Vector3.Dot(transform.forward, toEnemy.normalized) < minimumForwardDot) continue;

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    selectedEnemy = enemy;
                }
            }

            if (selectedEnemy == null || !HasLineOfSightToEnemy(selectedEnemy))
                return true;

            HealthComponent enemyHealth = selectedEnemy.GetComponent<HealthComponent>();
            if (enemyHealth != null && enemyHealth.IsAlive)
            {
                enemyHealth.ApplyDamage(damage);
                selectedEnemy.ReactToHit(transform.position, damage);
            }

            return true;
        }

        private bool HasLineOfSightToEnemy(BasicEnemyAI enemy)
        {
            if (enemy == null) return false;

            Vector3 origin = transform.position + Vector3.up * attackHeight;
            Vector3 destination = enemy.transform.position + Vector3.up;
            Vector3 ray = destination - origin;
            float distance = ray.magnitude;
            if (distance <= 0.01f) return true;

            if (!Physics.Raycast(origin, ray / distance, out RaycastHit hit,
                distance, ~0, QueryTriggerInteraction.Ignore))
                return true;

            return hit.collider.GetComponentInParent<BasicEnemyAI>() == enemy;
        }
    }
}
