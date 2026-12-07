using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Enemies;

namespace WildFrontier.World
{
    /// <summary>Low-cost guard patrol and stationary watch behaviour.</summary>
    public sealed class FortressGuardPatrol : MonoBehaviour
    {
        private static readonly List<FortressGuardPatrol> ActiveGuards = new List<FortressGuardPatrol>(8);
        private HealthComponent health;
        public bool IsAlive => health == null || health.IsAlive;

        public static FortressGuardPatrol FindNearestAlive(Vector3 position, float maxDistance)
        {
            float best = maxDistance * maxDistance;
            FortressGuardPatrol nearest = null;
            for (int i = ActiveGuards.Count - 1; i >= 0; i--)
            {
                FortressGuardPatrol guard = ActiveGuards[i];
                if (guard == null || !guard.isActiveAndEnabled || !guard.IsAlive)
                { ActiveGuards.RemoveAt(i); continue; }
                float distance = (guard.transform.position - position).sqrMagnitude;
                if (distance < best) { best = distance; nearest = guard; }
            }
            return nearest;
        }

        private void Awake()
        {
            SanitizeSettings();
            health = GetComponent<HealthComponent>();
            if (health != null) health.Died += HandleDeath;
        }
        private void OnEnable() { if (!ActiveGuards.Contains(this)) ActiveGuards.Add(this); }
        private void OnDisable() { ActiveGuards.Remove(this); }
        private void OnDestroy() { ActiveGuards.Remove(this); if (health != null) health.Died -= HandleDeath; }
        private void HandleDeath()
        {
            FortressBattleLedger.RecordGuardLost();
            patrolEnabled = false;
            alertTarget = null;
            alertRemaining = 0f;
            if (spearStrikeRoutine != null) StopCoroutine(spearStrikeRoutine);
            if (spearTransform != null) spearTransform.localPosition = spearRestPosition;
            enabled = false;
        }
        [SerializeField, Min(0.1f)] private float patrolRadius = 1.5f;
        [SerializeField, Min(0.1f)] private float moveSpeed = 0.65f;
        [SerializeField, Min(0.1f)] private float turnSpeed = 4f;
        [SerializeField, Min(0f)] private float pauseAtWaypoint = 1.8f;
        [SerializeField] private bool patrolEnabled = true;
        [SerializeField, Min(1f)] private float threatDetectionRange = 14f;
        [SerializeField] private string assignedPost = "Patrouille";
        [SerializeField, Range(15f, 120f)] private float postScanArc = 56f;
        [SerializeField, Min(0.1f)] private float threatScanInterval = 0.45f;
        [SerializeField, Min(0.1f)] private float alertHoldDuration = 2.5f;
        [SerializeField, Min(0.1f)] private float guardAttackRange = 2.3f;
        [SerializeField, Min(0f)] private float guardAttackDamage = 9f;
        [SerializeField, Min(0.1f)] private float guardAttackCooldown = 1.4f;

        private Vector3 homePosition;
        private Vector3[] waypoints;
        private int waypointIndex;
        private float pauseRemaining;
        private float watchBaseYaw;
        private float postScanOffset;
        private Transform alertTarget;
        private float nextThreatScan;
        private float alertRemaining;
        private float nextGuardAttackTime;
        private Transform spearTransform;
        private Vector3 spearRestPosition;
        private Coroutine spearStrikeRoutine;
        private bool retreatingToShelter;
        private bool recoveringAtShelter;
        private float recoveryElapsed;
        private Transform playerTransform;
        private float nextDistanceCheckTime;
        private bool outsideSimulationRange;

        private void OnValidate() { SanitizeSettings(); }

        private void SanitizeSettings()
        {
            patrolRadius = Mathf.Clamp(patrolRadius, 0.1f, 30f);
            moveSpeed = Mathf.Clamp(moveSpeed, 0.1f, 5f);
            turnSpeed = Mathf.Clamp(turnSpeed, 0.1f, 20f);
            pauseAtWaypoint = Mathf.Clamp(pauseAtWaypoint, 0f, 15f);
            threatDetectionRange = Mathf.Clamp(threatDetectionRange, 1f, 60f);
            postScanArc = Mathf.Clamp(postScanArc, 15f, 120f);
            threatScanInterval = Mathf.Clamp(threatScanInterval, 0.1f, 3f);
            alertHoldDuration = Mathf.Clamp(alertHoldDuration, 0.1f, 15f);
            guardAttackRange = Mathf.Clamp(guardAttackRange, 0.1f, 5f);
            guardAttackDamage = Mathf.Clamp(guardAttackDamage, 0f, 100f);
            guardAttackCooldown = Mathf.Clamp(guardAttackCooldown, 0.1f, 10f);
        }

        public void SetSpear(Transform spear)
        {
            spearTransform = spear;
            if (spearTransform != null) spearRestPosition = spearTransform.localPosition;
        }

        public void Configure(float radius, float speed, bool patrol = true)
        {
            patrolRadius = Mathf.Max(0.1f, radius);
            moveSpeed = Mathf.Max(0.1f, speed);
            patrolEnabled = patrol;
            if (patrol) assignedPost = "Patrouille";
        }

        /// <summary>Assigns a stationary watchman to a named defensive sector.</summary>
        public void ConfigureWatchPost(string postName, float detectionRange, float scanArc = 56f)
        {
            patrolEnabled = false;
            assignedPost = string.IsNullOrEmpty(postName) ? "Poste de garde" : postName;
            threatDetectionRange = Mathf.Max(8f, detectionRange);
            postScanArc = Mathf.Clamp(scanArc, 15f, 120f);
        }

        public string AssignedPost { get { return assignedPost; } }

        private void Start()
        {
            homePosition = transform.position;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
            watchBaseYaw = transform.eulerAngles.y;
            postScanOffset = Random.Range(-postScanArc * 0.18f, postScanArc * 0.18f);
            waypoints = new[]
            {
                homePosition + new Vector3(-patrolRadius, 0f, -patrolRadius),
                homePosition + new Vector3(patrolRadius, 0f, -patrolRadius),
                homePosition + new Vector3(patrolRadius, 0f, patrolRadius),
                homePosition + new Vector3(-patrolRadius, 0f, patrolRadius)
            };
            waypointIndex = 0;
            pauseRemaining = Random.Range(0.4f, pauseAtWaypoint);
        }

        private void Update()
        {
            if (Time.time >= nextDistanceCheckTime)
            {
                nextDistanceCheckTime = Time.time + 1.5f;
                if (playerTransform == null || !playerTransform.gameObject.activeInHierarchy)
                {
                    GameObject player = GameObject.FindGameObjectWithTag("Player");
                    if (player != null) playerTransform = player.transform;
                    else playerTransform = null;
                }
                outsideSimulationRange = playerTransform != null &&
                    (playerTransform.position - transform.position).sqrMagnitude > 90f * 90f;
            }
            if (outsideSimulationRange && !FortressSiegeManager.IsUnderAttack) return;
            ScanForThreats();
            if (alertRemaining > 0f)
            {
                alertRemaining -= Time.deltaTime;
                if (alertTarget != null)
                {
                    Vector3 threatDirection = alertTarget.position - transform.position;
                    threatDirection.y = 0f;
                    if (threatDirection.sqrMagnitude > 0.01f)
                    {
                        Quaternion alertRotation = Quaternion.LookRotation(threatDirection, Vector3.up);
                        transform.rotation = Quaternion.Slerp(transform.rotation, alertRotation, 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
                    }

                    if (threatDirection.magnitude <= guardAttackRange && Time.time >= nextGuardAttackTime)
                    {
                        HealthComponent enemyHealth = alertTarget.GetComponent<HealthComponent>();
                        if (enemyHealth == null) enemyHealth = alertTarget.GetComponentInParent<HealthComponent>();
                        if (enemyHealth != null && enemyHealth.IsAlive)
                        {
                            enemyHealth.ApplyDamage(guardAttackDamage);
                            if (spearTransform != null)
                            {
                                if (spearStrikeRoutine != null) StopCoroutine(spearStrikeRoutine);
                                spearStrikeRoutine = StartCoroutine(SpearStrike());
                            }
                            BasicEnemyAI enemyAI = alertTarget.GetComponent<BasicEnemyAI>();
                            if (enemyAI != null) enemyAI.PlayHitFeedback();
                            nextGuardAttackTime = Time.time + guardAttackCooldown;
                        }
                    }
                }
                return;
            }

            if (!patrolEnabled)
            {
                ScanFromPost();
                return;
            }

            if (waypoints == null || waypoints.Length == 0) return;
            if (pauseRemaining > 0f)
            {
                pauseRemaining -= Time.deltaTime;
                return;
            }

            Vector3 direction = waypoints[waypointIndex] - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= 0.04f)
            {
                waypointIndex = (waypointIndex + 1) % waypoints.Length;
                pauseRemaining = pauseAtWaypoint;
                return;
            }

            direction.Normalize();
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
            transform.position = Vector3.MoveTowards(transform.position,
                waypoints[waypointIndex], moveSpeed * Time.deltaTime);
        }

        private void HandleWoundedRetreat()
        {
            alertTarget = null;
            alertRemaining = 0f;
            Vector3 shelter = FortressSiegeManager.ShelterPosition;
            Vector3 destination = new Vector3(shelter.x, transform.position.y, shelter.z);
            float distance = Vector3.Distance(transform.position, destination);
            if (distance > 1.8f)
            {
                recoveringAtShelter = false;
                Vector3 direction = destination - transform.position;
                direction.y = 0f;
                if (direction.sqrMagnitude > 0.01f)
                {
                    Quaternion facing = Quaternion.LookRotation(direction.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, facing, 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
                }
                transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * 2.1f * Time.deltaTime);
                return;
            }
            recoveringAtShelter = true;
            recoveryElapsed += Time.deltaTime;
            if (health != null && health.IsAlive)
            {
                health.Restore(5f * Time.deltaTime);
                if (health.CurrentHealth >= health.MaxHealth * 0.75f)
                {
                    retreatingToShelter = false;
                    recoveringAtShelter = false;
                    recoveryElapsed = 0f;
                    homePosition = transform.position;
                    waypoints = null;
                    pauseRemaining = 1f;
                }
            }
        }

        private void ScanForThreats()
        {
            if (Time.time < nextThreatScan) return;
            nextThreatScan = Time.time + threatScanInterval;

            BasicEnemyAI threat = BasicEnemyAI.FindNearestAlive(transform.position, threatDetectionRange);
            if (threat != null)
            {
                alertTarget = threat.transform;
                alertRemaining = alertHoldDuration;
            }
            else
            {
                if (alertTarget != null)
                {
                    HealthComponent previousHealth = alertTarget.GetComponent<HealthComponent>();
                    if (previousHealth == null) previousHealth = alertTarget.GetComponentInParent<HealthComponent>();
                    if (previousHealth == null || !previousHealth.IsAlive)
                        alertTarget = null;
                }
                if (alertTarget == null && alertRemaining <= 0f)
                    alertRemaining = 0f;
            }
        }

        private IEnumerator SpearStrike()
        {
            Vector3 thrustPosition = spearRestPosition + Vector3.forward * 0.48f;
            float elapsed = 0f;
            const float duration = 0.22f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float curve = t < 0.5f ? t * 2f : (1f - t) * 2f;
                spearTransform.localPosition = Vector3.Lerp(spearRestPosition, thrustPosition, curve);
                yield return null;
            }
            spearTransform.localPosition = spearRestPosition;
            spearStrikeRoutine = null;
        }

        private void ScanFromPost()
        {
            float sweep = Mathf.Sin(Time.time * 0.42f) * (postScanArc * 0.5f);
            Quaternion desired = Quaternion.Euler(0f, watchBaseYaw + postScanOffset + sweep, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, 1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
        }
    }
}