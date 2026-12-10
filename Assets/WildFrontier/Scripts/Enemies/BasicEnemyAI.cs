using System.Collections.Generic;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Enemies
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(HealthComponent))]
    public sealed class BasicEnemyAI : MonoBehaviour
    {
        private static readonly List<BasicEnemyAI> ActiveEnemies = new List<BasicEnemyAI>(16);
        public enum CombatStyle { Agile, Balanced, Heavy }
        public enum SiegeRole { Scout, Raider, Brute, Breacher, Ranged, Leader }
        private enum EnemyState { Patrol, Chase, Return, Dead }

        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField, Min(1f)] private float detectionRange = 14f;
        [SerializeField, Range(30f, 180f)] private float fieldOfView = 120f;
        [SerializeField, Min(1f)] private float loseTargetAfter = 4f;

        [Header("Movement")]
        [SerializeField, Min(0f)] private float patrolSpeed = 1.5f;
        [SerializeField, Min(0f)] private float chaseSpeed = 3f;
        [SerializeField, Min(0f)] private float rotationSpeed = 8f;
        [SerializeField, Min(0f)] private float gravity = 20f;
        [SerializeField, Min(1f)] private float patrolRadius = 5f;
        [SerializeField, Min(0.1f)] private float stoppingDistance = 1.4f;

        [Header("Combat")]
        [SerializeField, Min(0f)] private float attackRange = 1.8f;
        [SerializeField, Min(0f)] private float attackDamage = 12f;
        [SerializeField, Min(0.1f)] private float attackCooldown = 1.4f;
        [SerializeField] private CombatStyle combatStyle = CombatStyle.Balanced;
        [SerializeField, Min(0f)] private float attackWindup = 0.18f;
        [SerializeField, Min(0f)] private float agileStrafeSpeed = 2.4f;
        [SerializeField, Min(0f)] private float agileStrafeDistance = 4.8f;

        private CharacterController controller;
        private HealthComponent health;
        private EnemyState state;
        private Vector3 homePosition;
        private Vector3 patrolPoint;
        private Vector3 lastKnownTargetPosition;
        private float verticalVelocity;
        private Vector3 horizontalVelocity;
        private float lostTargetTimer;
        private float nextAttackTime;
        private bool attackWindupActive;
        private float attackWindupRemaining;
        private int strafeDirection = 1;
        private float nextStrafeSwitchTime;
        private Material visualMaterial;
        private Color originalVisualColor;
        private float hitFlashRemaining;
        private float nextTargetSelectionTime;
        private bool targetIsStructure;
        private bool hasBreachedFortification;
        private SiegeRole siegeRole = SiegeRole.Raider;
        private float baseChaseSpeed;
        private float baseAttackDamage;
        private float leaderBoostRemaining;
        private float nextLeaderAuraTime;
        private int preferredSiegeSide;
        private float nextRangedRepositionTime;
        private Vector3 rangedRepositionPoint;
        private bool hasRangedRepositionPoint;
        private float nextCrowdCheckTime;
        private Vector3 cachedCrowdSeparation;
        private Vector3 lastStuckCheckPosition;
        private float nextStuckCheckTime;
        private float stuckTimer;
        private Transform ignoredTarget;
        private float ignoreTargetUntil;
        private bool hasRetreatedAtLowHealth;
        private Transform playerForDistanceCheck;
        private float nextDistanceCheckTime;
        private bool outsideSimulationRange;
        private bool investigatingNoise;
        private float investigateNoiseUntil;
        private float nextDodgeTime;

        public bool IsAttackWindupActive => attackWindupActive;
        public bool IsDead => state == EnemyState.Dead;
        public bool IsHitReacting => hitFlashRemaining > 0f;
        public CombatStyle CurrentCombatStyle => combatStyle;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = GetComponent<HealthComponent>();
            Renderer visualRenderer = GetComponentInChildren<Renderer>();
            if (visualRenderer != null)
            {
                visualMaterial = visualRenderer.material;
                originalVisualColor = visualMaterial.color;
            }
            homePosition = transform.position;
            ChoosePatrolPoint();
            health.Died += HandleDeath;
        }

        private void OnEnable()
        {
            if (!ActiveEnemies.Contains(this))
                ActiveEnemies.Add(this);
        }

        private void OnDisable()
        {
            ActiveEnemies.Remove(this);
        }

        private void OnDestroy()
        {
            ActiveEnemies.Remove(this);
            if (health != null) health.Died -= HandleDeath;
        }

        public static int GetActiveAliveCount()
        {
            int count = 0;
            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = ActiveEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled ||
                    enemy.health == null || !enemy.health.IsAlive)
                {
                    ActiveEnemies.RemoveAt(i);
                    continue;
                }
                count++;
            }
            return count;
        }

        public static void AlertNearbyEnemies(Vector3 alarmPosition, float alertRadius)
        {
            float radiusSquared = alertRadius * alertRadius;
            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = ActiveEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled || enemy.health == null || !enemy.health.IsAlive)
                {
                    ActiveEnemies.RemoveAt(i);
                    continue;
                }
                if ((enemy.transform.position - alarmPosition).sqrMagnitude > radiusSquared) continue;
                enemy.state = EnemyState.Chase;
                enemy.lastKnownTargetPosition = alarmPosition;
                enemy.lostTargetTimer = 0f;
                enemy.nextTargetSelectionTime = 0f;
            }
        }

        public static void ReportNoise(Vector3 position, float radius, Transform source, float investigationDuration = 5f)
        {
            float radiusSquared = radius * radius;
            float expiry = Time.time + Mathf.Max(1f, investigationDuration);
            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = ActiveEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled ||
                    enemy.health == null || !enemy.health.IsAlive)
                {
                    ActiveEnemies.RemoveAt(i);
                    continue;
                }

                if ((enemy.transform.position - position).sqrMagnitude > radiusSquared)
                    continue;

                enemy.target = null;
                enemy.targetIsStructure = false;
                enemy.investigatingNoise = true;
                enemy.investigateNoiseUntil = expiry;
                enemy.lastKnownTargetPosition = position;
                enemy.lostTargetTimer = 0f;
                enemy.attackWindupActive = false;
                enemy.state = EnemyState.Chase;
            }
        }

        public static BasicEnemyAI FindNearestAlive(Vector3 position, float maxDistance)
        {
            float bestDistanceSquared = maxDistance * maxDistance;
            BasicEnemyAI nearest = null;

            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = ActiveEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled ||
                    enemy.health == null || !enemy.health.IsAlive)
                {
                    ActiveEnemies.RemoveAt(i);
                    continue;
                }

                float distanceSquared = (enemy.transform.position - position).sqrMagnitude;
                if (distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearest = enemy;
                }
            }

            return nearest;
        }

        public SiegeRole CurrentSiegeRole { get { return siegeRole; } }

        public static BasicEnemyAI FindVisibleThreatWithPriority(
            Vector3 observerPosition, Vector3 aimOffset, float threatRadius, SiegeRole preferredRole)
        {
            float radiusSquared = threatRadius * threatRadius;
            float nearestAnyDistance = float.MaxValue;
            float nearestPreferredDistance = float.MaxValue;
            BasicEnemyAI nearestAny = null;
            BasicEnemyAI nearestPreferred = null;
            Vector3 origin = observerPosition + aimOffset;

            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = ActiveEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled ||
                    enemy.health == null || !enemy.health.IsAlive)
                {
                    ActiveEnemies.RemoveAt(i);
                    continue;
                }

                Vector3 destination = enemy.transform.position + Vector3.up * 1.15f;
                Vector3 ray = destination - origin;
                float distanceSquared = ray.sqrMagnitude;
                if (distanceSquared > radiusSquared || distanceSquared < 0.01f) continue;

                float distance = Mathf.Sqrt(distanceSquared);
                if (Physics.Raycast(origin, ray / distance, out RaycastHit hit, distance + 0.35f))
                {
                    BasicEnemyAI visibleEnemy = hit.transform.GetComponentInParent<BasicEnemyAI>();
                    if (visibleEnemy != enemy) continue;
                }

                if (distanceSquared < nearestAnyDistance)
                {
                    nearestAnyDistance = distanceSquared;
                    nearestAny = enemy;
                }
                if (enemy.siegeRole == preferredRole && distanceSquared < nearestPreferredDistance)
                {
                    nearestPreferredDistance = distanceSquared;
                    nearestPreferred = enemy;
                }
            }

            return nearestPreferred != null ? nearestPreferred : nearestAny;
        }

        public static BasicEnemyAI FindNearestVisibleThreat(
            Vector3 observerPosition, Vector3 aimOffset, float threatRadius)
        {
            float radiusSquared = threatRadius * threatRadius;
            float bestDistanceSquared = float.MaxValue;
            BasicEnemyAI nearestThreat = null;
            Vector3 origin = observerPosition + aimOffset;

            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = ActiveEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled ||
                    enemy.health == null || !enemy.health.IsAlive)
                {
                    ActiveEnemies.RemoveAt(i);
                    continue;
                }

                Vector3 destination = enemy.transform.position + Vector3.up * 1.15f;
                Vector3 ray = destination - origin;
                float distanceSquared = ray.sqrMagnitude;
                if (distanceSquared > radiusSquared || distanceSquared >= bestDistanceSquared ||
                    distanceSquared < 0.01f)
                    continue;

                float distance = Mathf.Sqrt(distanceSquared);
                if (Physics.Raycast(origin, ray / distance, out RaycastHit hit, distance + 0.35f))
                {
                    BasicEnemyAI visibleEnemy = hit.transform.GetComponentInParent<BasicEnemyAI>();
                    if (visibleEnemy != enemy) continue;
                }

                bestDistanceSquared = distanceSquared;
                nearestThreat = enemy;
            }

            return nearestThreat;
        }

        public static BasicEnemyAI FindNearestThreat(Vector3 protectedPosition, float threatRadius)
        {
            float radiusSquared = threatRadius * threatRadius;
            float bestDistanceSquared = float.MaxValue;
            BasicEnemyAI nearestThreat = null;

            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = ActiveEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled ||
                    enemy.health == null || !enemy.health.IsAlive)
                {
                    ActiveEnemies.RemoveAt(i);
                    continue;
                }

                float distanceSquared = (enemy.transform.position - protectedPosition).sqrMagnitude;
                if (distanceSquared <= radiusSquared && distanceSquared < bestDistanceSquared)
                {
                    bestDistanceSquared = distanceSquared;
                    nearestThreat = enemy;
                }
            }

            return nearestThreat;
        }

        public void Configure(float newDetectionRange, float newPatrolSpeed, float newChaseSpeed,
            float newAttackDamage, float newAttackCooldown, float newAttackRange,
            float newPatrolRadius, float newFieldOfView, CombatStyle newCombatStyle, float newAttackWindup)
        {
            detectionRange = Mathf.Max(1f, newDetectionRange);
            patrolSpeed = Mathf.Max(0f, newPatrolSpeed);
            chaseSpeed = Mathf.Max(0f, newChaseSpeed);
            attackDamage = Mathf.Max(0f, newAttackDamage);
            attackCooldown = Mathf.Max(0.1f, newAttackCooldown);
            attackRange = Mathf.Max(0.1f, newAttackRange);
            patrolRadius = Mathf.Max(1f, newPatrolRadius);
            fieldOfView = Mathf.Clamp(newFieldOfView, 30f, 180f);
            combatStyle = newCombatStyle;
            attackWindup = Mathf.Max(0f, newAttackWindup);
            baseChaseSpeed = chaseSpeed;
            baseAttackDamage = attackDamage;
            ChoosePatrolPoint();
        }

        public void SetAssaultSide(int side)
        {
            preferredSiegeSide = Mathf.Clamp(side, -1, 1);
        }

        public void SetSiegeRole(SiegeRole role)
        {
            siegeRole = role;
            if (role == SiegeRole.Scout)
            {
                combatStyle = CombatStyle.Agile;
                agileStrafeDistance = 7.5f;
                agileStrafeSpeed = 3.1f;
                detectionRange = Mathf.Max(detectionRange, 42f);
                attackWindup = Mathf.Min(attackWindup, 0.1f);
            }
            else if (role == SiegeRole.Brute)
            {
                combatStyle = CombatStyle.Heavy;
                agileStrafeDistance = 0f;
                attackWindup = Mathf.Max(attackWindup, 0.65f);
            }
            else if (role == SiegeRole.Breacher)
            {
                combatStyle = CombatStyle.Heavy;
                agileStrafeDistance = 0f;
                attackWindup = Mathf.Max(attackWindup, 0.8f);
                attackRange = Mathf.Max(attackRange, 2.3f);
            }
            else if (role == SiegeRole.Ranged)
            {
                combatStyle = CombatStyle.Balanced;
                attackRange = Mathf.Max(attackRange, 10.5f);
                stoppingDistance = 8f;
                agileStrafeDistance = 0f;
                attackWindup = Mathf.Max(attackWindup, 0.35f);
            }
            else if (role == SiegeRole.Leader)
            {
                combatStyle = CombatStyle.Balanced;
                agileStrafeDistance = 0f;
                attackWindup = Mathf.Max(attackWindup, 0.3f);
                nextLeaderAuraTime = Time.time + 1f;
            }
            else
            {
                combatStyle = CombatStyle.Balanced;
                agileStrafeDistance = 4.8f;
            }
        }

        private void Update()
        {
            if (state == EnemyState.Dead) return;
            UpdateHitFlash();
            if (Time.time >= nextDistanceCheckTime)
            {
                nextDistanceCheckTime = Time.time + 1f;
                if (playerForDistanceCheck == null)
                {
                    GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
                    if (playerObject != null) playerForDistanceCheck = playerObject.transform;
                }
                outsideSimulationRange = playerForDistanceCheck != null &&
                    (playerForDistanceCheck.position - transform.position).sqrMagnitude > 125f * 125f;
            }
            if (outsideSimulationRange && !WildFrontier.World.FortressSiegeManager.IsUnderAttack)
            {
                if (state == EnemyState.Chase || state == EnemyState.Return)
                {
                    target = null;
                    targetIsStructure = false;
                    state = EnemyState.Patrol;
                }
                return;
            }
            if (!hasRetreatedAtLowHealth && (siegeRole == SiegeRole.Scout || siegeRole == SiegeRole.Raider) &&
                health != null && health.MaxHealth > 0f && health.CurrentHealth / health.MaxHealth <= 0.2f)
            {
                hasRetreatedAtLowHealth = true;
                target = null;
                targetIsStructure = false;
                attackWindupActive = false;
                state = EnemyState.Return;
            }
            UpdateLeaderBoost();
            if (siegeRole == SiegeRole.Leader) UpdateLeaderAura();
            if (hasRetreatedAtLowHealth)
            {
                // A wounded scout/raider stays withdrawn at its original rally point.
                MoveTowards(homePosition, patrolSpeed);
                return;
            }

            if (investigatingNoise && (Time.time >= investigateNoiseUntil ||
                FlatDistance(transform.position, lastKnownTargetPosition) <= 1.1f))
            {
                investigatingNoise = false;
                state = EnemyState.Return;
                target = null;
            }

            if (!investigatingNoise &&
                (Time.time >= nextTargetSelectionTime || target == null || !IsTargetAlive(target)))
            {
                nextTargetSelectionTime = Time.time + 0.65f;
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                Transform playerTarget = player != null && IsTargetAlive(player.transform) ? player.transform : null;
                WildFrontier.World.FortressGuardPatrol guard =
                    WildFrontier.World.FortressGuardPatrol.FindNearestAlive(transform.position, detectionRange);
                Transform combatTarget = playerTarget;
                if (guard != null && (combatTarget == null ||
                    (guard.transform.position - transform.position).sqrMagnitude <
                    (combatTarget.position - transform.position).sqrMagnitude))
                    combatTarget = guard.transform;

                int targetSide = siegeRole == SiegeRole.Raider ? preferredSiegeSide : 0;
                // Scouts deliberately pull nearby guards away from the fortifications.
                if (siegeRole == SiegeRole.Scout && guard != null)
                    combatTarget = guard.transform;
                if (combatTarget == ignoredTarget && Time.time < ignoreTargetUntil)
                    combatTarget = null;
                WildFrontier.World.FortressDefenseStructure structure = hasBreachedFortification
                    ? null
                    : WildFrontier.World.FortressDefenseStructure.FindBestSiegeTarget(
                        transform.position, (siegeRole == SiegeRole.Brute || siegeRole == SiegeRole.Breacher) ? 20f : 13f, targetSide);
                if (structure != null && structure.transform == ignoredTarget && Time.time < ignoreTargetUntil)
                    structure = null;

                bool chooseStructure = structure != null &&
                    (combatTarget == null ||
                     (siegeRole == SiegeRole.Brute || siegeRole == SiegeRole.Breacher) ||
                     (siegeRole == SiegeRole.Raider &&
                      (structure.transform.position - transform.position).sqrMagnitude <
                      (combatTarget.position - transform.position).sqrMagnitude));

                // Scouts harass defenders and draw guards away from the weakest wall.
                // Brutes commit to fortifications; raiders choose the nearest useful target.
                if (chooseStructure)
                {
                    target = structure.transform;
                    targetIsStructure = true;
                }
                else
                {
                    target = combatTarget;
                    targetIsStructure = false;
                }
            }

            if (target != null && !IsTargetAlive(target))
            {
                if (targetIsStructure)
                {
                    // A destroyed wall or gate is a breach: push through instead of attacking another wall.
                    hasBreachedFortification = true;
                    GameObject playerAfterBreach = GameObject.FindGameObjectWithTag("Player");
                    if (playerAfterBreach != null && IsTargetAlive(playerAfterBreach.transform))
                    {
                        target = playerAfterBreach.transform;
                        targetIsStructure = false;
                        state = EnemyState.Chase;
                        lastKnownTargetPosition = target.position;
                        lostTargetTimer = 0f;
                        nextTargetSelectionTime = Time.time + 1.25f;
                    }
                    else
                    {
                        target = null;
                        targetIsStructure = false;
                        state = EnemyState.Chase;
                    }
                }
                else
                {
                    target = null;
                    targetIsStructure = false;
                    state = EnemyState.Return;
                lostTargetTimer = 0f;
                }
                attackWindupActive = false;
                if (visualMaterial != null) visualMaterial.color = originalVisualColor;
            }

            bool seesTarget = hasBreachedFortification && target != null ? true : CanSeeTarget();
            if (seesTarget && target != null)
            {
                investigatingNoise = false;
                state = EnemyState.Chase;
                lastKnownTargetPosition = target.position;
                lostTargetTimer = 0f;
            }
            else if (state == EnemyState.Chase && !investigatingNoise)
            {
                lostTargetTimer += Time.deltaTime;
                if (lostTargetTimer >= loseTargetAfter)
                    state = EnemyState.Return;
            }

            switch (state)
            {
                case EnemyState.Patrol:
                    MoveTowards(patrolPoint, patrolSpeed);
                    if (FlatDistance(transform.position, patrolPoint) < 0.7f)
                        ChoosePatrolPoint();
                    break;

                case EnemyState.Chase:
                    if (investigatingNoise)
                    {
                        MoveTowards(lastKnownTargetPosition, patrolSpeed + 0.35f);
                    }
                    else if (target != null)
                    {
                        if (attackWindupActive)
                        {
                            UpdateAttackWindup();
                        }
                        else
                        {
                            float distance = FlatDistance(transform.position, target.position);
                            if (siegeRole == SiegeRole.Ranged && distance <= attackRange)
                            {
                                if (HasClearShot()) TryStartAttack();
                                else MoveRangedToClearAngle();
                            }
                            else if (siegeRole == SiegeRole.Ranged && distance < stoppingDistance)
                            {
                                Vector3 away = Vector3.ProjectOnPlane(transform.position - target.position, Vector3.up).normalized;
                                MoveTowards(target.position + away * stoppingDistance, chaseSpeed * 0.8f);
                            }
                            else if (distance <= attackRange)
                                TryStartAttack();
                            else if (combatStyle == CombatStyle.Agile && distance <= agileStrafeDistance)
                                MoveAgileAroundTarget();
                            else
                                MoveTowards(target.position, chaseSpeed);
                        }
                    }
                    break;

                case EnemyState.Return:
                    MoveTowards(homePosition, patrolSpeed);
                    if (FlatDistance(transform.position, homePosition) < 0.8f)
                    {
                        state = EnemyState.Patrol;
                        ChoosePatrolPoint();
                    }
                    else if (FlatDistance(transform.position, lastKnownTargetPosition) < 1f)
                    {
                        MoveTowards(homePosition, patrolSpeed);
                    }
                    break;
            }
            UpdateStuckTargetCheck();
        }

        private void UpdateStuckTargetCheck()
        {
            if (Time.time < nextStuckCheckTime) return;
            nextStuckCheckTime = Time.time + 1f;
            if (state != EnemyState.Chase || target == null ||
                FlatDistance(transform.position, target.position) <= attackRange + 0.6f)
            {
                stuckTimer = 0f;
                lastStuckCheckPosition = transform.position;
                return;
            }
            float moved = FlatDistance(transform.position, lastStuckCheckPosition);
            lastStuckCheckPosition = transform.position;
            if (moved < 0.18f) stuckTimer += 1f;
            else stuckTimer = Mathf.Max(0f, stuckTimer - 1f);
            if (stuckTimer >= 4f)
            {
                ignoredTarget = target;
                ignoreTargetUntil = Time.time + 8f;
                target = null;
                targetIsStructure = false;
                attackWindupActive = false;
                stuckTimer = 0f;
                state = EnemyState.Return;
            }
        }

        private static bool IsTargetAlive(Transform candidate)
        {
            if (candidate == null) return false;
            WildFrontier.World.FortressDefenseStructure structure =
                candidate.GetComponent<WildFrontier.World.FortressDefenseStructure>();
            if (structure != null) return structure.IsIntact;
            HealthComponent targetHealth = candidate.GetComponent<HealthComponent>();
            if (targetHealth == null)
                targetHealth = candidate.GetComponentInParent<HealthComponent>();
            return targetHealth == null || targetHealth.IsAlive;
        }

        private bool CanSeeTarget()
        {
            if (target == null) return false;

            Vector3 toTarget = target.position - transform.position;
            float distance = toTarget.magnitude;
            if (distance > detectionRange || distance < 0.01f) return false;

            Vector3 flatDirection = Vector3.ProjectOnPlane(toTarget, Vector3.up).normalized;
            if (Vector3.Angle(transform.forward, flatDirection) > fieldOfView * 0.5f)
                return false;

            Vector3 origin = transform.position + Vector3.up * 1.2f;
            Vector3 destination = target.position + Vector3.up * 0.9f;
            Vector3 rayDirection = destination - origin;
            if (Physics.Raycast(origin, rayDirection.normalized, out RaycastHit hit, rayDirection.magnitude))
                return hit.transform == target || hit.transform.IsChildOf(target);

            return true;
        }

        private void MoveTowards(Vector3 destination, float speed)
        {
            Vector3 direction = Vector3.ProjectOnPlane(destination - transform.position, Vector3.up);
            direction += GetCrowdSeparation();
            if (direction.sqrMagnitude > 0.04f)
            {
                direction.Normalize();
                Quaternion facing = Quaternion.LookRotation(direction, Vector3.up);
                float turnBlend = 1f - Mathf.Exp(-rotationSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnBlend);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            verticalVelocity -= gravity * Time.deltaTime;
            Vector3 desiredHorizontal = direction.sqrMagnitude > 0.04f
                ? direction * Mathf.Max(0f, speed) : Vector3.zero;
            float response = desiredHorizontal.sqrMagnitude > 0.01f ? 12f : 20f;
            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity,
                desiredHorizontal, response * Time.deltaTime);
            if (desiredHorizontal.sqrMagnitude < 0.01f &&
                horizontalVelocity.sqrMagnitude < 0.0025f)
                horizontalVelocity = Vector3.zero;

            Vector3 velocity = horizontalVelocity;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
        }

        private Vector3 GetCrowdSeparation()
        {
            if (Time.time < nextCrowdCheckTime) return cachedCrowdSeparation;
            nextCrowdCheckTime = Time.time + 0.35f;
            Vector3 separation = Vector3.zero;
            const float spacingRadius = 1.45f;
            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI ally = ActiveEnemies[i];
                if (ally == null || ally == this || !ally.isActiveAndEnabled ||
                    ally.health == null || !ally.health.IsAlive) continue;
                Vector3 away = Vector3.ProjectOnPlane(transform.position - ally.transform.position, Vector3.up);
                float distance = away.magnitude;
                if (distance > 0.01f && distance < spacingRadius)
                    separation += away / distance * ((spacingRadius - distance) / spacingRadius);
            }
            cachedCrowdSeparation = Vector3.ClampMagnitude(separation, 0.9f);
            return cachedCrowdSeparation;
        }

        private void TryStartAttack()
        {
            if (target == null || Time.time < nextAttackTime) return;

            attackWindupActive = true;
            attackWindupRemaining = attackWindup;
            nextAttackTime = Time.time + attackCooldown;
            if (combatStyle == CombatStyle.Heavy && visualMaterial != null)
                visualMaterial.color = new Color(1f, 0.48f, 0.12f, 1f);
            FaceTarget();
            if (attackWindupRemaining <= 0f)
                ResolveAttack();
        }

        private void UpdateAttackWindup()
        {
            if (target == null)
            {
                attackWindupActive = false;
                return;
            }

            FaceTarget();
            attackWindupRemaining -= Time.deltaTime;
            if (visualMaterial != null && combatStyle == CombatStyle.Heavy)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 15f);
                Color warning = Color.Lerp(new Color(1f, 0.22f, 0.06f, 1f),
                    new Color(1f, 0.78f, 0.12f, 1f), pulse);
                visualMaterial.color = warning;
            }
            if (attackWindupRemaining <= 0f)
                ResolveAttack();
        }

        private void ResolveAttack()
        {
            attackWindupActive = false;
            if (visualMaterial != null) visualMaterial.color = originalVisualColor;
            if (target == null || FlatDistance(transform.position, target.position) > attackRange + 0.35f)
                return;

            float adjustedDamage = attackDamage * WildFrontier.Options.GameOptionsController.EnemyDamageMultiplier;
            if (targetIsStructure)
            {
                WildFrontier.World.FortressDefenseStructure structure =
                    target.GetComponent<WildFrontier.World.FortressDefenseStructure>();
                if (structure != null)
                {
                    float siegeDamage = siegeRole == SiegeRole.Breacher ? adjustedDamage * 1.75f :
                        siegeRole == SiegeRole.Brute ? adjustedDamage * 1.35f : adjustedDamage;
                    structure.ApplyDamage(siegeDamage);
                }
                return;
            }

            if (siegeRole == SiegeRole.Ranged)
            {
                Vector3 origin = transform.position + Vector3.up * 1.25f;
                Vector3 destination = target.position + Vector3.up * 0.9f;
                Vector3 shotDirection = destination - origin;
                float shotDistance = shotDirection.magnitude;
                if (shotDistance > 0.01f &&
                    Physics.Raycast(origin, shotDirection.normalized, out RaycastHit hit, shotDistance + 0.4f))
                {
                    if (hit.transform == target || hit.transform.IsChildOf(target))
                    {
                        HealthComponent rangedTargetHealth = target.GetComponent<HealthComponent>();
                        if (rangedTargetHealth == null)
                            rangedTargetHealth = target.GetComponentInParent<HealthComponent>();
                        if (rangedTargetHealth != null)
                            rangedTargetHealth.ApplyDamage(adjustedDamage);
                    }
                }
                return;
            }

            HealthComponent playerHealth = target.GetComponent<HealthComponent>();
            if (playerHealth == null) playerHealth = target.GetComponentInParent<HealthComponent>();
            if (playerHealth != null)
            {
                playerHealth.ApplyDamage(adjustedDamage);

                // A close-range blow can cause blunt trauma as well as HP loss.
                // Ranged attacks are deliberately excluded from contusion handling.
                WildFrontier.Survival.PlayerInjuryController injuries =
                    target.GetComponent<WildFrontier.Survival.PlayerInjuryController>();
                if (injuries == null)
                    injuries = target.GetComponentInParent<WildFrontier.Survival.PlayerInjuryController>();
                if (injuries != null)
                {
                    float severity = Mathf.Clamp(adjustedDamage / 55f, 0.08f, 0.5f);
                    float recoverySeconds = Mathf.Lerp(12f, 60f, severity);
                    injuries.ApplyContusion(severity, recoverySeconds);
                }
            }
        }

        private bool HasClearShot()
        {
            if (target == null) return false;
            Vector3 origin = transform.position + Vector3.up * 1.25f;
            Vector3 destination = target.position + Vector3.up * 0.9f;
            Vector3 ray = destination - origin;
            float distance = ray.magnitude;
            if (distance <= 0.01f) return true;
            if (!Physics.Raycast(origin, ray.normalized, out RaycastHit hit, distance + 0.4f)) return true;
            return hit.transform == target || hit.transform.IsChildOf(target);
        }

        private void MoveRangedToClearAngle()
        {
            if (target == null) return;
            if (!hasRangedRepositionPoint || Time.time >= nextRangedRepositionTime)
            {
                Vector3 toward = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up).normalized;
                Vector3 lateral = Vector3.Cross(Vector3.up, toward) * (Random.value < 0.5f ? -1f : 1f);
                rangedRepositionPoint = transform.position + lateral * 3.5f;
                nextRangedRepositionTime = Time.time + 2.2f;
                hasRangedRepositionPoint = true;
            }
            if (FlatDistance(transform.position, rangedRepositionPoint) < 0.65f)
            {
                hasRangedRepositionPoint = false;
                return;
            }
            MoveTowards(rangedRepositionPoint, chaseSpeed * 0.85f);
        }

        private void FaceTarget()
        {
            if (target == null) return;
            Vector3 direction = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up);
            if (direction.sqrMagnitude < 0.01f) return;
            Quaternion facing = Quaternion.LookRotation(direction.normalized, Vector3.up);
            float turnBlend = 1f - Mathf.Exp(-rotationSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, turnBlend);
        }

        private void MoveAgileAroundTarget()
        {
            if (target == null) return;

            if (Time.time >= nextStrafeSwitchTime)
            {
                strafeDirection *= -1;
                nextStrafeSwitchTime = Time.time + Random.Range(0.8f, 1.5f);
            }

            Vector3 towardTarget = Vector3.ProjectOnPlane(target.position - transform.position, Vector3.up).normalized;
            Vector3 lateral = Vector3.Cross(Vector3.up, towardTarget) * strafeDirection;
            Vector3 movement = (lateral + towardTarget * 0.22f).normalized;
            Quaternion facing = Quaternion.LookRotation(towardTarget, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, rotationSpeed * Time.deltaTime);

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= gravity * Time.deltaTime;
            Vector3 velocity = movement * agileStrafeSpeed;
            velocity.y = verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
        }

        private void ChoosePatrolPoint()
        {
            Vector2 offset = Random.insideUnitCircle * patrolRadius;
            patrolPoint = homePosition + new Vector3(offset.x, 0f, offset.y);
        }

        public void PlayHitFeedback()
        {
            if (visualMaterial == null || state == EnemyState.Dead) return;
            visualMaterial.color = new Color(1f, 0.9f, 0.78f, 1f);
            hitFlashRemaining = 0.14f;
        }

        public void ReactToHit(Vector3 attackerPosition, float impactStrength)
        {
            if (state == EnemyState.Dead || controller == null || !controller.enabled) return;

            attackWindupActive = false;
            nextAttackTime = Mathf.Max(nextAttackTime, Time.time + 0.35f);
            if (visualMaterial != null) visualMaterial.color = originalVisualColor;
            hitFlashRemaining = 0f;
            PlayHitFeedback();

            Vector3 away = Vector3.ProjectOnPlane(transform.position - attackerPosition, Vector3.up);
            if (away.sqrMagnitude < 0.01f) away = -transform.forward;
            away.Normalize();

            if (combatStyle == CombatStyle.Agile && Time.time >= nextDodgeTime && Random.value < 0.35f)
            {
                nextDodgeTime = Time.time + Random.Range(2.2f, 3.6f);
                Vector3 lateral = Vector3.Cross(Vector3.up, away) * (Random.value < 0.5f ? -1f : 1f);
                controller.Move(lateral * 0.95f);
            }
            else
            {
                float push = Mathf.Clamp(impactStrength / 40f, 0.2f, 0.7f);
                controller.Move(away * push);
            }
        }

        private void UpdateLeaderAura()
        {
            if (Time.time < nextLeaderAuraTime) return;
            nextLeaderAuraTime = Time.time + 5f;
            for (int i = ActiveEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI ally = ActiveEnemies[i];
                if (ally == null || ally == this || !ally.isActiveAndEnabled ||
                    ally.health == null || !ally.health.IsAlive)
                    continue;
                if ((ally.transform.position - transform.position).sqrMagnitude <= 18f * 18f)
                    ally.ReceiveLeaderRally(3.5f);
            }
        }

        private void ReceiveLeaderRally(float duration)
        {
            if (leaderBoostRemaining <= 0f)
            {
                chaseSpeed = baseChaseSpeed * 1.15f;
                attackDamage = baseAttackDamage * 1.15f;
            }
            leaderBoostRemaining = Mathf.Max(leaderBoostRemaining, duration);
        }

        private void UpdateLeaderBoost()
        {
            if (leaderBoostRemaining <= 0f) return;
            leaderBoostRemaining -= Time.deltaTime;
            if (leaderBoostRemaining <= 0f)
            {
                chaseSpeed = baseChaseSpeed;
                attackDamage = baseAttackDamage;
            }
        }

        private void UpdateHitFlash()
        {
            if (hitFlashRemaining <= 0f) return;
            hitFlashRemaining -= Time.deltaTime;
            if (hitFlashRemaining <= 0f && visualMaterial != null)
                visualMaterial.color = originalVisualColor;
        }

        private void HandleDeath()
        {
            state = EnemyState.Dead;
            AwardNearbyPlayerExperience();
            controller.enabled = false;
            foreach (Collider item in GetComponentsInChildren<Collider>())
                item.enabled = false;

            // A spawned network enemy is despawned by its server-side network wrapper.
            NetworkBasicEnemyCombat networkCombat = GetComponent<NetworkBasicEnemyCombat>();
            if (networkCombat != null && networkCombat.IsSpawned)
                return;

            Destroy(gameObject, 2f);
        }

        private void AwardNearbyPlayerExperience()
        {
            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (network != null && network.IsListening) return;

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null || (player.transform.position - transform.position).sqrMagnitude > 1600f)
                return;

            HealthComponent playerHealth = player.GetComponent<HealthComponent>();
            if (playerHealth == null || !playerHealth.IsAlive) return;

            WildFrontier.World.FrontierCharacterProgression progression =
                player.GetComponent<WildFrontier.World.FrontierCharacterProgression>();
            if (progression == null) return;

            int reward = combatStyle == CombatStyle.Heavy ? 50 :
                combatStyle == CombatStyle.Agile ? 25 : 35;
            WildFrontier.Creatures.MythicCreatureIdentity mythic =
                GetComponent<WildFrontier.Creatures.MythicCreatureIdentity>();
            if (mythic != null)
                reward += Mathf.Clamp(mythic.ThreatRank, 1, 10) * 10;

            progression.AddExperience(reward);
        }

        private static float FlatDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
