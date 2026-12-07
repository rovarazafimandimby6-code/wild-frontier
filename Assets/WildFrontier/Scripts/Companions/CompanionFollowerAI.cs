using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Enemies;

namespace WildFrontier.Companions
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class CompanionFollowerAI : MonoBehaviour
    {
        public enum CompanionRole { Guardian, Assault, Scout }

        [SerializeField] private Transform player;
        [SerializeField] private CompanionRole role = CompanionRole.Assault;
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
        private Vector3 horizontalVelocity;
        private float nextAttackTime;
        private float nextTargetScanTime;
        private BasicEnemyAI enemyTarget;
        private float guardianReviveProgress;
        private float nextReviveAttemptTime;
        private float nextRecallNoticeTime;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        public void Configure(Transform playerTransform, int slot, CompanionRole assignedRole)
        {
            player = playerTransform;
            formationSlot = Mathf.Clamp(slot, 0, 2);
            role = assignedRole;

            switch (role)
            {
                case CompanionRole.Guardian:
                    followSpeed = 2.9f;
                    followDistance = 1.8f;
                    assistRange = 7.5f;
                    attackRange = 1.7f;
                    attackDamage = 9f;
                    attackCooldown = 1.45f;
                    break;

                case CompanionRole.Assault:
                    followSpeed = 3.5f;
                    followDistance = 2.2f;
                    assistRange = 11f;
                    attackRange = 1.8f;
                    attackDamage = 14f;
                    attackCooldown = 1.35f;
                    break;

                case CompanionRole.Scout:
                    followSpeed = 3.8f;
                    followDistance = 2.6f;
                    assistRange = 15f;
                    attackRange = 1.5f;
                    attackDamage = 7f;
                    attackCooldown = 1.7f;
                    break;
            }
        }

        private void Update()
        {
            if (player == null)
            {
                GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
                if (foundPlayer != null) player = foundPlayer.transform;
                if (player == null) return;
            }

            HealthComponent playerHealth = player.GetComponent<HealthComponent>();
            if (role == CompanionRole.Guardian && playerHealth != null && !playerHealth.IsAlive)
            {
                RescueDownedPlayer();
                return;
            }

            float playerDistance = Vector3.Distance(transform.position, player.position);
            if (playerDistance > 20f)
            {
                enemyTarget = null;
                RecallToPlayer();
                return;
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
            SquadCommandController.SquadCommand command = SquadCommandController.CurrentCommand;
            if (command == SquadCommandController.SquadCommand.Follow)
            {
                enemyTarget = role == CompanionRole.Guardian
                    ? BasicEnemyAI.FindNearestThreat(player.position, assistRange)
                    : BasicEnemyAI.FindNearestAlive(role == CompanionRole.Assault ? transform.position : player.position, assistRange);
                return;
            }

            if (command == SquadCommandController.SquadCommand.Hold)
            {
                enemyTarget = BasicEnemyAI.FindNearestAlive(SquadCommandController.RallyPosition, 4.5f);
                return;
            }

            if (command == SquadCommandController.SquadCommand.Defend)
            {
                enemyTarget = BasicEnemyAI.FindNearestThreat(SquadCommandController.RallyPosition, 6.5f);
                return;
            }

            // Attack order focuses the nearest threat around the current rally point.
            enemyTarget = BasicEnemyAI.FindNearestAlive(SquadCommandController.RallyPosition, assistRange + 5f);
        }

        private void FollowPlayer()
        {
            Vector3 slotOffset;
            if (role == CompanionRole.Scout)
                slotOffset = new Vector3(0f, 0f, 2.2f);
            else if (role == CompanionRole.Guardian)
                slotOffset = new Vector3(-1.7f, 0f, -1.5f);
            else
                slotOffset = new Vector3(1.7f, 0f, -1.5f);

            bool anchoredOrder = SquadCommandController.CurrentCommand == SquadCommandController.SquadCommand.Hold ||
                SquadCommandController.CurrentCommand == SquadCommandController.SquadCommand.Defend;
            Vector3 anchor = anchoredOrder ? SquadCommandController.RallyPosition : player.position;
            Vector3 destination = anchor + player.right * slotOffset.x +
                                  player.forward * slotOffset.z;
            Vector3 direction = Vector3.ProjectOnPlane(destination - transform.position, Vector3.up);
            if (direction.magnitude > followDistance)
                Move(direction.normalized, followSpeed);
            else
                ApplyGravityOnly();

            Face(direction.sqrMagnitude > 0.04f ? direction : player.forward);
        }

        private void RescueDownedPlayer()
        {
            enemyTarget = null;
            PlayerRespawnController respawn = player.GetComponent<PlayerRespawnController>();
            if (respawn == null) return;
            Vector3 toPlayer = Vector3.ProjectOnPlane(player.position - transform.position, Vector3.up);
            float distance = toPlayer.magnitude;
            Face(toPlayer);
            if (distance > 2.4f)
            {
                guardianReviveProgress = 0f;
                Move(toPlayer.normalized, followSpeed * 1.35f);
                return;
            }

            ApplyGravityOnly();
            guardianReviveProgress += Time.deltaTime;
            if (guardianReviveProgress >= 2.4f && Time.time >= nextReviveAttemptTime)
            {
                if (respawn.TryCompanionRevive(0.35f))
                {
                    guardianReviveProgress = 0f;
                    nextAttackTime = Time.time + 1f;
                }
                else
                {
                    // Avoid hammering the respawn controller every frame if another
                    // state transition temporarily prevents the revive.
                    guardianReviveProgress = 1.8f;
                    nextReviveAttemptTime = Time.time + 1.2f;
                }
            }
        }

        private void RecallToPlayer()
        {
            Vector3 toPlayer = Vector3.ProjectOnPlane(player.position - transform.position, Vector3.up);
            if (toPlayer.sqrMagnitude <= 0.01f) return;
            Face(toPlayer);
            Move(toPlayer.normalized, Mathf.Max(followSpeed, 5f));
            if (Time.time >= nextRecallNoticeTime)
            {
                nextRecallNoticeTime = Time.time + 8f;
                Debug.Log(name + " rejoint le joueur après éloignement.");
            }
        }

        private void FightEnemy()
        {
            if (enemyTarget == null) return;
            Vector3 toEnemy = Vector3.ProjectOnPlane(enemyTarget.transform.position - transform.position, Vector3.up);
            float distance = toEnemy.magnitude;
            Face(toEnemy);

            if (distance > attackRange)
            {
                float combatSpeed = role == CompanionRole.Scout ? followSpeed * 1.05f : followSpeed * 1.15f;
                Move(toEnemy.normalized, combatSpeed);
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
                enemyTarget.ReactToHit(transform.position, attackDamage);
                BasicEnemyAI.ReportNoise(transform.position, 12f, transform, 4.5f);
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
            if (controller == null || !controller.enabled) return;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2.2f;
            verticalVelocity -= gravity * Time.deltaTime;

            Vector3 planarDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
            Vector3 desiredVelocity = planarDirection.sqrMagnitude > 0.0001f
                ? planarDirection.normalized * Mathf.Max(0f, speed)
                : Vector3.zero;

            // Separate acceleration and braking: companions should not snap to speed
            // or keep drifting after reaching their formation slot.
            float response = desiredVelocity.sqrMagnitude > 0.01f ? 10f : 18f;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity,
                desiredVelocity, response * Time.deltaTime);

            if (desiredVelocity.sqrMagnitude < 0.01f &&
                horizontalVelocity.sqrMagnitude < 0.0025f)
                horizontalVelocity = Vector3.zero;

            Vector3 velocity = horizontalVelocity;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2.2f;
        }

        private void ApplyGravityOnly()
        {
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2.2f;
            verticalVelocity -= gravity * Time.deltaTime;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, Vector3.zero,
                21f * Time.deltaTime);
            Vector3 velocity = horizontalVelocity;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2.2f;
        }

        private void OnDisable()
        {
            horizontalVelocity = Vector3.zero;
            verticalVelocity = -2.2f;
        }

        private void Face(Vector3 direction)
        {
            direction = Vector3.ProjectOnPlane(direction, Vector3.up);
            if (direction.sqrMagnitude < 0.01f) return;
            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
            float turnBlend = 1f - Mathf.Exp(-turnSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnBlend);
        }
    }
}