using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Enemies;

namespace WildFrontier.Companions
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class CompanionFollowerAI : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField, Range(0, 2)] private int formationSlot;
        [SerializeField, Min(0f)] private float followSpeed = 3.1f;
        [SerializeField, Min(0f)] private float followDistance = 2.2f;
        [SerializeField, Min(0.1f)] private float attackRange = 1.65f;
        [SerializeField, Min(0f)] private float attackDamage = 10f;
        [SerializeField, Min(0.1f)] private float attackCooldown = 1.6f;
        [SerializeField, Min(1f)] private float assistRange = 11f;
        [SerializeField, Min(0f)] private float gravity = 20f;
        [SerializeField, Min(0f)] private float turnSpeed = 9f;

        private CharacterController controller;
        private float verticalVelocity;
        private float nextAttackTime;
        private float nextTargetScanTime;
        private BasicEnemyAI enemyTarget;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public void Configure(Transform playerTransform, int slot)
        {
            player = playerTransform;
            formationSlot = Mathf.Clamp(slot, 0, 2);
        }

        private void Update()
        {
            if (player == null)
            {
                GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
                if (foundPlayer != null) player = foundPlayer.transform;
                if (player == null) return;
            }

            if (Time.time >= nextTargetScanTime)
            {
                FindEnemyTarget();
                nextTargetScanTime = Time.time + 0.45f;
            }

            if (enemyTarget != null)
            {
                HealthComponent enemyHealth = enemyTarget.GetComponent<HealthComponent>();
                if (enemyHealth == null || !enemyHealth.IsAlive ||
                    Vector3.Distance(enemyTarget.transform.position, player.position) > assistRange * 1.6f)
                    enemyTarget = null;
            }

            if (enemyTarget != null)
                FightEnemy();
            else
                FollowPlayer();
        }

        private void FindEnemyTarget()
        {
            enemyTarget = BasicEnemyAI.FindNearestAlive(player.position, assistRange);
        }

        private void FollowPlayer()
        {
            Vector3 slotOffset = formationSlot switch
            {
                0 => new Vector3(-1.5f, 0f, -1.8f),
                1 => new Vector3(1.5f, 0f, -1.8f),
                _ => new Vector3(0f, 0f, -3.1f)
            };

            Vector3 destination = player.position + player.right * slotOffset.x +
                                  player.forward * slotOffset.z;
            Vector3 direction = Vector3.ProjectOnPlane(destination - transform.position, Vector3.up);
            if (direction.magnitude > followDistance)
                Move(direction.normalized, followSpeed);
            else
                ApplyGravityOnly();

            Face(direction.sqrMagnitude > 0.04f ? direction : player.forward);
        }

        private void FightEnemy()
        {
            if (enemyTarget == null) return;
            Vector3 toEnemy = Vector3.ProjectOnPlane(enemyTarget.transform.position - transform.position, Vector3.up);
            float distance = toEnemy.magnitude;
            Face(toEnemy);

            if (distance > attackRange)
            {
                Move(toEnemy.normalized, followSpeed * 1.15f);
                return;
            }

            ApplyGravityOnly();
            if (Time.time < nextAttackTime) return;
            nextAttackTime = Time.time + attackCooldown;

            if (!HasLineOfSightToEnemy()) return;

            HealthComponent targetHealth = enemyTarget.GetComponent<HealthComponent>();
            if (targetHealth != null && targetHealth.IsAlive)
            {
                targetHealth.ApplyDamage(attackDamage);
                enemyTarget.PlayHitFeedback();
            }
        }

        private bool HasLineOfSightToEnemy()
        {
            Vector3 origin = transform.position + Vector3.up * 1.1f;
            Vector3 destination = enemyTarget.transform.position + Vector3.up * 1f;
            Vector3 ray = destination - origin;
            float distance = ray.magnitude;
            if (distance <= 0.01f) return true;

            if (!Physics.Raycast(origin, ray / distance, out RaycastHit hit,
                distance, ~0, QueryTriggerInteraction.Ignore))
                return true;

            BasicEnemyAI hitEnemy = hit.collider.GetComponentInParent<BasicEnemyAI>();
            return hitEnemy == enemyTarget;
        }

        private void Move(Vector3 direction, float speed)
        {
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= gravity * Time.deltaTime;
            Vector3 velocity = direction * speed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        private void ApplyGravityOnly()
        {
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= gravity * Time.deltaTime;
            controller.Move(Vector3.up * (verticalVelocity * Time.deltaTime));
        }

        private void Face(Vector3 direction)
        {
            direction = Vector3.ProjectOnPlane(direction, Vector3.up);
            if (direction.sqrMagnitude < 0.01f) return;
            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }
}