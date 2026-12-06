using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Enemies;

namespace WildFrontier.World
{
    /// <summary>Low-cost automated watchtower weapon for the first fortress defence loop.</summary>
    public sealed class FortressWatchtowerTurret : MonoBehaviour
    {
        public enum TargetPriority { Nearest, Brute, Ranged, Leader }
        [SerializeField] private TargetPriority targetPriority = TargetPriority.Nearest;
        [SerializeField, Min(2f)] private float range = 23f;
        [SerializeField, Min(0f)] private float damage = 7f;
        [SerializeField, Min(0.1f)] private float shotInterval = 1.25f;
        [SerializeField, Min(0f)] private float turnSpeed = 95f;
        [SerializeField, Min(0)] private int ammunition = 24;
        [SerializeField] private string towerId;
        private float baseRange;
        private float baseDamage;
        private float baseShotInterval;
        private int appliedUpgradeLevel = -1;
        private bool ammunitionLoaded;
        [SerializeField] private Transform rotatingHead;
        [SerializeField] private Transform muzzle;

        private float nextShotTime;
        private float nextScanTime;
        private BasicEnemyAI target;
        private Light muzzleFlash;
        private FortressDefenseStructure defenseStructure;
        private Renderer statusRenderer;
        private float nextStatusRefresh;

        private void Awake()
        {
            defenseStructure = GetComponent<FortressDefenseStructure>();
            GameObject status = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            status.name = "Watchtower Status Beacon";
            status.transform.SetParent(transform, false);
            status.transform.localPosition = new Vector3(0f, 4.95f, 0f);
            status.transform.localScale = Vector3.one * 0.24f;
            Collider statusCollider = status.GetComponent<Collider>();
            if (statusCollider != null) Destroy(statusCollider);
            statusRenderer = status.GetComponent<Renderer>();
            if (statusRenderer != null)
            {
                statusRenderer.material = new Material(Shader.Find("Standard"));
                statusRenderer.material.EnableKeyword("_EMISSION");
            }
        }

        public void SetTargetPriority(TargetPriority priority) { targetPriority = priority; }

        public bool NeedsAmmo { get { EnsureAmmunitionLoaded(); return ammunition <= 0; } }
        public int Ammunition { get { EnsureAmmunitionLoaded(); return ammunition; } }

        public void Configure(string id, Transform head, Transform barrel, float attackRange,
            float attackDamage, float interval)
        {
            towerId = id;
            rotatingHead = head;
            muzzle = barrel;
            baseRange = Mathf.Max(2f, attackRange);
            baseDamage = Mathf.Max(0f, attackDamage);
            baseShotInterval = Mathf.Max(0.1f, interval);
            ApplyUpgradeStats();
            EnsureAmmunitionLoaded();
        }

        public bool TryReload(out string message)
        {
            EnsureAmmunitionLoaded();
            if (ammunition > 0)
            {
                message = "La tour possède encore " + ammunition + " cartouches.";
                return false;
            }
            if (!FortressDefenseManager.TryLoadWatchtowerAmmo(out int rounds, out message))
                return false;
            ammunition = rounds;
            SaveAmmunition();
            return true;
        }

        private void EnsureAmmunitionLoaded()
        {
            if (ammunitionLoaded || string.IsNullOrEmpty(towerId)) return;
            ammunition = Mathf.Max(0, PlayerPrefs.GetInt(AmmoKey, 24));
            ammunitionLoaded = true;
        }

        private string AmmoKey { get { return "WildFrontier.V1.WatchtowerAmmo." + towerId; } }

        private void SaveAmmunition()
        {
            if (string.IsNullOrEmpty(towerId)) return;
            PlayerPrefs.SetInt(AmmoKey, ammunition);
            PlayerPrefs.Save();
        }

        private void ApplyUpgradeStats()
        {
            if (defenseStructure == null || baseRange <= 0f) return;
            int level = FortressDefenseManager.GetUpgradeLevel(towerId);
            if (level == appliedUpgradeLevel) return;
            appliedUpgradeLevel = level;
            range = baseRange + Mathf.Min(level, 4) * 1.5f;
            damage = baseDamage + Mathf.Min(level, 4) * 1.5f;
            shotInterval = Mathf.Max(0.75f, baseShotInterval - Mathf.Min(level, 4) * 0.08f);
        }

        private void RefreshStatusBeacon()
        {
            if (statusRenderer == null) return;
            Color status = defenseStructure == null || !defenseStructure.IsIntact
                ? new Color(0.28f, 0.025f, 0.02f)
                : defenseStructure.HealthFraction < 0.25f
                    ? new Color(1f, 0.06f, 0.02f)
                    : defenseStructure.HealthFraction < 0.5f
                        ? new Color(1f, 0.48f, 0.02f)
                        : new Color(0.08f, 0.85f, 0.22f);
            if (ammunition <= 0 && defenseStructure != null && defenseStructure.IsIntact)
                status = new Color(0.95f, 0.72f, 0.04f);
            statusRenderer.material.color = status;
            statusRenderer.material.SetColor("_EmissionColor", status * 1.4f);
        }

        private void Update()
        {
            if (Time.time >= nextStatusRefresh)
            {
                nextStatusRefresh = Time.time + 0.4f;
                RefreshStatusBeacon();
            }

            // A destroyed tower is silent until the player repairs or rebuilds it.
            if (defenseStructure != null && !defenseStructure.IsIntact)
            {
                target = null;
                return;
            }
            ApplyUpgradeStats();
            EnsureAmmunitionLoaded();
            if (ammunition <= 0) { target = null; return; }

            if (Time.time >= nextScanTime || target == null || !target.isActiveAndEnabled)
            {
                nextScanTime = Time.time + 0.35f;
                target = targetPriority == TargetPriority.Nearest
                    ? BasicEnemyAI.FindNearestVisibleThreat(transform.position, Vector3.up * 2f, range)
                    : BasicEnemyAI.FindVisibleThreatWithPriority(transform.position, Vector3.up * 2f,
                        range, targetPriority == TargetPriority.Brute
                            ? BasicEnemyAI.SiegeRole.Brute
                            : targetPriority == TargetPriority.Ranged
                                ? BasicEnemyAI.SiegeRole.Ranged
                                : BasicEnemyAI.SiegeRole.Leader);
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
                target.ReactToHit(transform.position, damage);
                ammunition = Mathf.Max(0, ammunition - 1);
                SaveAmmunition();
                nextShotTime = Time.time + shotInterval;
                return;
            }

            // No hit means the target is not actually visible; do not shoot through walls.
        }
    }
}
