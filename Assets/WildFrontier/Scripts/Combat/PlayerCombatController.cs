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
            SanitizeSettings();
        }

        private void OnValidate()
        {
            SanitizeSettings();
        }

        private void SanitizeSettings()
        {
            damage = IsFinite(damage) ? Mathf.Clamp(damage, 0f, 500f) : 35f;
            cooldown = IsFinite(cooldown) ? Mathf.Clamp(cooldown, 0.1f, 10f) : 0.55f;
            range = IsFinite(range) ? Mathf.Clamp(range, 0.1f, 5f) : 1.65f;
            radius = IsFinite(radius) ? Mathf.Clamp(radius, 0.1f, 3f) : 0.85f;
            attackHeight = IsFinite(attackHeight) ? Mathf.Clamp(attackHeight, 0.1f, 3f) : 1f;
            minimumForwardDot = IsFinite(minimumForwardDot)
                ? Mathf.Clamp(minimumForwardDot, -1f, 1f) : 0.15f;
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
                if (enemy == null || enemy == this) continue;

                HealthComponent enemyHealth = enemy.GetComponent<HealthComponent>();
                if (enemyHealth == null || !enemyHealth.IsAlive) continue;

                Vector3 toEnemy = Vector3.ProjectOnPlane(
                    enemy.transform.position - transform.position, Vector3.up);
                float distance = toEnemy.magnitude;
                if (distance > range + radius || distance < 0.01f) continue;
                if (Vector3.Dot(transform.forward, toEnemy / distance) < minimumForwardDot) continue;
                if (distance >= closestDistance || !HasLineOfSightToEnemy(origin, enemy)) continue;

                closestDistance = distance;
                selectedEnemy = enemy;
            }

            if (selectedEnemy == null) return true;

            HealthComponent targetHealth = selectedEnemy.GetComponent<HealthComponent>();
            if (targetHealth != null && targetHealth.IsAlive)
            {
                WildFrontier.World.FrontierCharacterProgression progression =
                    GetComponent<WildFrontier.World.FrontierCharacterProgression>();
                float finalDamage = damage * (progression != null
                    ? progression.MeleeDamageMultiplier : 1f);
                targetHealth.ApplyDamage(finalDamage);
                selectedEnemy.ReactToHit(transform.position, finalDamage);
            }

            return true;
        }

        private bool HasLineOfSightToEnemy(Vector3 origin, BasicEnemyAI enemy)
        {
            if (enemy == null) return false;

            Vector3 destination = enemy.transform.position + Vector3.up;
            Vector3 ray = destination - origin;
            float distance = ray.magnitude;
            if (distance <= 0.01f) return true;

            if (!Physics.Raycast(origin, ray / distance, out RaycastHit hit,
                distance, ~0, QueryTriggerInteraction.Ignore))
                return true;

            return hit.collider.GetComponentInParent<BasicEnemyAI>() == enemy;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}