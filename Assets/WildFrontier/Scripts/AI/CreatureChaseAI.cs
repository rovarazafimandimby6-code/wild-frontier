using UnityEngine;
using UnityEngine.AI;
using WildFrontier.Combat;

namespace WildFrontier.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class CreatureChaseAI : MonoBehaviour
    {
        private enum State { Idle, Chase, Attack }
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private HealthComponent targetHealth;
        [SerializeField, Min(0f)] private float detectionRange = 13f;
        [Header("Combat")]
        [SerializeField, Min(0.1f)] private float attackRange = 1.7f;
        [SerializeField, Min(0f)] private float damage = 12f;
        [SerializeField, Min(0.1f)] private float attackCooldown = 1.4f;
        [Header("Animation")]
        [SerializeField] private Animator animator;

        private NavMeshAgent agent;
        private State state;
        private float nextAttackTime;
        private float nextDestinationUpdate;
        private Vector3 lastDestination;
        private bool hasDestination;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            SanitizeSettings();
            if (agent != null)
            {
                agent.stoppingDistance = Mathf.Max(0.1f, attackRange * 0.8f);
                agent.speed = IsFinite(agent.speed) ? Mathf.Clamp(agent.speed, 0.5f, 8f) : 3f;
                agent.acceleration = IsFinite(agent.acceleration) ? Mathf.Clamp(agent.acceleration, 1f, 40f) : 12f;
                agent.angularSpeed = IsFinite(agent.angularSpeed) ? Mathf.Clamp(agent.angularSpeed, 30f, 720f) : 360f;
            }
        }

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            detectionRange = IsFinite(detectionRange) ? Mathf.Clamp(detectionRange, 1f, 80f) : 13f;
            attackRange = IsFinite(attackRange) ? Mathf.Clamp(attackRange, 0.2f, 5f) : 1.7f;
            damage = IsFinite(damage) ? Mathf.Clamp(damage, 0f, 200f) : 12f;
            attackCooldown = IsFinite(attackCooldown) ? Mathf.Clamp(attackCooldown, 0.2f, 10f) : 1.4f;
        }

        private void Update()
        {
            if (agent == null || !agent.enabled)
                return;
            if (target == null || (targetHealth != null && !targetHealth.IsAlive))
            {
                SetState(State.Idle);
                if (agent != null && agent.isOnNavMesh && agent.hasPath) agent.ResetPath();
                return;
            }

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > detectionRange)
            {
                SetState(State.Idle);
                if (agent != null && agent.isOnNavMesh) agent.ResetPath();
                hasDestination = false;
                return;
            }

            if (distance <= attackRange)
            {
                SetState(State.Attack);
                if (agent != null && agent.isOnNavMesh) agent.ResetPath();
                hasDestination = false;
                FaceTarget();
                TryAttack();
            }
            else
            {
                SetState(State.Chase);
                if (agent != null && agent.isOnNavMesh &&
                    (Time.time >= nextDestinationUpdate || !hasDestination ||
                     (target.position - lastDestination).sqrMagnitude >= 0.16f))
                {
                    hasDestination = agent.SetDestination(target.position);
                    if (hasDestination) lastDestination = target.position;
                    nextDestinationUpdate = Time.time + 0.2f;
                }
            }
        }

        private void TryAttack()
        {
            if (targetHealth == null || Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + attackCooldown;
            targetHealth.ApplyDamage(damage);
        }

        private void FaceTarget()
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.001f) return;
            Quaternion desired = Quaternion.LookRotation(direction);
            float turnBlend = 1f - Mathf.Exp(-10f * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, turnBlend);
        }

        private void SetState(State next)
        {
            if (state == next) return;
            state = next;
            if (animator != null)
            {
                animator.SetBool("IsMoving", state == State.Chase);
                animator.SetBool("IsAttacking", state == State.Attack);
            }
        }

        private void OnDisable()
        {
            if (agent != null && agent.enabled && agent.isOnNavMesh)
                agent.ResetPath();
            hasDestination = false;
        }

        public void SetTarget(Transform newTarget, HealthComponent health)
        {
            target = newTarget;
            targetHealth = health;
            hasDestination = false;
            nextDestinationUpdate = 0f;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}