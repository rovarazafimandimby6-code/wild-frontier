using System;
using System.Collections;
using UnityEngine;

namespace WildFrontier.Creatures
{
    public enum ColossalAttackType { GroundSlam, SweepingStrike, ChargeImpact }

    /// <summary>
    /// Telegraphs and resolves large creature attacks. Subscribe to AttackImpact to apply
    /// player damage through the project's health/network authority layer.
    /// </summary>
    public sealed class ColossalAttackPatternController : MonoBehaviour
    {
        [Serializable]
        public sealed class AttackProfile
        {
            public ColossalAttackType type;
            [Min(0.1f)] public float telegraphSeconds = 1.4f;
            [Min(0.1f)] public float recoverySeconds = 2.2f;
            [Min(0f)] public float damage = 35f;
            [Min(0.5f)] public float radius = 6f;
            [Range(0f, 180f)] public float halfAngle = 70f;
            public Vector3 localOffset = new Vector3(0f, 0.5f, 2f);
        }

        [SerializeField] private AttackProfile[] attacks =
        {
            new AttackProfile { type = ColossalAttackType.GroundSlam, telegraphSeconds = 1.6f, recoverySeconds = 2.5f, damage = 45f, radius = 8f, halfAngle = 180f, localOffset = new Vector3(0f, 0.2f, 1f) },
            new AttackProfile { type = ColossalAttackType.SweepingStrike, telegraphSeconds = 1.1f, recoverySeconds = 1.8f, damage = 30f, radius = 10f, halfAngle = 85f, localOffset = new Vector3(0f, 1f, 3f) },
            new AttackProfile { type = ColossalAttackType.ChargeImpact, telegraphSeconds = 1.9f, recoverySeconds = 3f, damage = 55f, radius = 5f, halfAngle = 55f, localOffset = new Vector3(0f, 1f, 4f) }
        };
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField, Min(0f)] private float minimumAttackInterval = 4f;

        public event Action<ColossalAttackType, Vector3, float> AttackTelegraphed;
        public event Action<ColossalAttackType, Collider, float> AttackImpact;
        public event Action<ColossalAttackType> AttackRecovered;

        public bool IsAttacking { get; private set; }
        public float RecoveryRemaining { get; private set; }
        private float nextAttackTime;

        public bool TryBeginAttack(ColossalAttackType type)
        {
            if (IsAttacking || Time.time < nextAttackTime || attacks == null) return false;
            AttackProfile profile = Array.Find(attacks, item => item != null && item.type == type);
            if (profile == null) return false;
            StartCoroutine(ExecuteAttack(profile));
            return true;
        }

        private IEnumerator ExecuteAttack(AttackProfile profile)
        {
            IsAttacking = true;
            Vector3 center = transform.TransformPoint(profile.localOffset);
            AttackTelegraphed?.Invoke(profile.type, center, profile.telegraphSeconds);
            yield return new WaitForSeconds(profile.telegraphSeconds);

            center = transform.TransformPoint(profile.localOffset);
            Collider[] hits = Physics.OverlapSphere(center, profile.radius, targetLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits.Length; i++)
            {
                Collider hit = hits[i];
                if (hit == null || hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                Vector3 direction = hit.bounds.center - center;
                if (profile.halfAngle < 179.9f && direction.sqrMagnitude > 0.001f &&
                    Vector3.Angle(transform.forward, direction) > profile.halfAngle) continue;
                AttackImpact?.Invoke(profile.type, hit, profile.damage);
            }

            RecoveryRemaining = profile.recoverySeconds;
            float elapsed = 0f;
            while (elapsed < profile.recoverySeconds)
            {
                elapsed += Time.deltaTime;
                RecoveryRemaining = Mathf.Max(0f, profile.recoverySeconds - elapsed);
                yield return null;
            }
            RecoveryRemaining = 0f;
            IsAttacking = false;
            nextAttackTime = Time.time + minimumAttackInterval;
            AttackRecovered?.Invoke(profile.type);
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            IsAttacking = false;
            RecoveryRemaining = 0f;
        }

        private void OnDrawGizmosSelected()
        {
            if (attacks == null) return;
            foreach (AttackProfile profile in attacks)
            {
                if (profile == null) continue;
                Gizmos.DrawWireSphere(transform.TransformPoint(profile.localOffset), profile.radius);
            }
        }
    }
}