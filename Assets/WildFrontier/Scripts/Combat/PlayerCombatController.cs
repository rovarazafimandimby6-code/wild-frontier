using UnityEngine;
using Unity.Netcode;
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
            Collider[] hits = Physics.OverlapSphere(center, radius, ~0, QueryTriggerInteraction.Collide);

            BasicEnemyAI selectedEnemy = null;
            WildFrontier.Creatures.ColossalWeakPointHitbox selectedWeakPoint = null;
            float closestDistance = float.MaxValue;

            foreach (Collider hit in hits)
            {
                BasicEnemyAI enemy = hit.GetComponentInParent<BasicEnemyAI>();
                if (enemy != null && enemy != this)
                {
                    HealthComponent enemyHealth = enemy.GetComponent<HealthComponent>();
                    if (enemyHealth != null && enemyHealth.IsAlive)
                    {
                        Vector3 toEnemy = Vector3.ProjectOnPlane(
                            enemy.transform.position - transform.position, Vector3.up);
                        float distance = toEnemy.magnitude;
                        if (distance <= range + radius && distance >= 0.01f &&
                            Vector3.Dot(transform.forward, toEnemy / distance) >= minimumForwardDot &&
                            distance < closestDistance && HasLineOfSightToEnemy(origin, enemy))
                        {
                            closestDistance = distance;
                            selectedEnemy = enemy;
                            selectedWeakPoint = null;
                        }
                    }
                }

                // Colossal weak-point colliders are triggers; include them in the same melee sweep.
                WildFrontier.Creatures.ColossalWeakPointHitbox weakPoint =
                    hit.GetComponentInParent<WildFrontier.Creatures.ColossalWeakPointHitbox>();
                if (weakPoint != null)
                {
                    Vector3 toPoint = Vector3.ProjectOnPlane(
                        weakPoint.transform.position - transform.position, Vector3.up);
                    float distance = toPoint.magnitude;
                    if (distance <= range + radius && distance >= 0.01f &&
                        Vector3.Dot(transform.forward, toPoint / distance) >= minimumForwardDot &&
                        distance < closestDistance && HasLineOfSightToPoint(origin, hit))
                    {
                        closestDistance = distance;
                        selectedEnemy = null;
                        selectedWeakPoint = weakPoint;
                    }
                }
            }

            float finalDamage = damage;
            WildFrontier.Progression.SurvivorProgression survivorProgression =
                GetComponent<WildFrontier.Progression.SurvivorProgression>();
            if (survivorProgression != null)
                finalDamage *= survivorProgression.DamageMultiplier;

            WildFrontier.World.FrontierCharacterProgression progression =
                GetComponent<WildFrontier.World.FrontierCharacterProgression>();
            if (progression != null)
                finalDamage *= progression.MeleeDamageMultiplier;

            if (selectedWeakPoint != null)
            {
                if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
                {
                    NetworkColossalCreatureCombat networkCreature =
                        selectedWeakPoint.GetComponentInParent<NetworkColossalCreatureCombat>();
                    if (networkCreature != null && networkCreature.IsSpawned)
                        networkCreature.RequestWeakPointHit(selectedWeakPoint.WeakPoint, finalDamage, false);
                    // Never let a client mutate a network creature's local health directly.
                    return true;
                }
                selectedWeakPoint.ApplyHit(finalDamage, false);
                return true;
            }

            if (selectedEnemy == null) return true;
            HealthComponent targetHealth = selectedEnemy.GetComponent<HealthComponent>();
            if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
            {
                NetworkBasicEnemyCombat networkEnemy =
                    selectedEnemy.GetComponent<NetworkBasicEnemyCombat>();
                if (networkEnemy != null && networkEnemy.IsSpawned)
                    networkEnemy.RequestMeleeDamage(finalDamage);

                // Local-only scene enemies must not be mutated by a multiplayer client.
                return true;
            }

            if (targetHealth != null && targetHealth.IsAlive)
            {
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

        private bool HasLineOfSightToPoint(Vector3 origin, Collider target)
        {
            if (target == null) return false;
            Vector3 destination = target.bounds.center;
            Vector3 ray = destination - origin;
            float distance = ray.magnitude;
            if (distance <= 0.01f) return true;
            if (!Physics.Raycast(origin, ray / distance, out RaycastHit hit,
                distance, ~0, QueryTriggerInteraction.Collide))
                return true;
            return hit == target || hit.transform == target.transform ||
                hit.transform.IsChildOf(target.transform);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}