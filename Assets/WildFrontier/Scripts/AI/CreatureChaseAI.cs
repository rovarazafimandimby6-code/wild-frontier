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

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            agent.stoppingDistance = Mathf.Max(0.1f, attackRange * 0.8f);
        }

        private void Update()
        {
            if (target == null || (targetHealth != null && !targetHealth.IsAlive))
            {
                SetState(State.Idle);
                if (agent.isOnNavMesh) agent.ResetPath();
                return;
            }

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > detectionRange)
            {
                SetState(State.Idle);
                if (agent.isOnNavMesh) agent.ResetPath();
                return;
            }

            if (distance <= attackRange)
            {
                SetState(State.Attack);
                if (agent.isOnNavMesh) agent.ResetPath();
                FaceTarget();
                TryAttack();
            }
            else
            {
                SetState(State.Chase);
                if (agent.isOnNavMesh) agent.SetDestination(target.position);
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
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, 10f * Time.deltaTime);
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

        public void SetTarget(Transform newTarget, HealthComponent health)
        {
            target = newTarget;
            targetHealth = health;
        }
    }
}