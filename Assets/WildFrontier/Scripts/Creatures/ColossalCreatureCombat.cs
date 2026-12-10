using System;
using UnityEngine;

namespace WildFrontier.Creatures
{
    public enum ColossalWeakPoint { Head, Eyes, Joints, Limbs, ExposedCore }

    /// <summary>Attach to a colossal creature root. Damage is accepted only through explicit hit calls.</summary>
    public sealed class ColossalCreatureCombat : MonoBehaviour
    {
        [Header("Creature")]
        [SerializeField, Min(1f)] private float maximumHealth = 2500f;
        [SerializeField, Min(0f)] private float staggerThreshold = 180f;
        [SerializeField, Min(0.1f)] private float staggerDuration = 5f;
        [SerializeField, Min(0f)] private float exposedCoreMultiplier = 2.5f;
        [SerializeField, Min(0f)] private float headMultiplier = 1.6f;
        [SerializeField, Min(0f)] private float jointMultiplier = 1.35f;
        [SerializeField, Min(0f)] private float ordinaryHitMultiplier = 0.35f;

        public float Health { get; private set; }
        public float MaximumHealth => maximumHealth;
        public bool IsDead { get; private set; }
        public bool IsStaggered { get; private set; }
        public bool IsCoreExposed { get; private set; }
        public int Phase { get; private set; } = 1;

        public event Action<float, float> HealthChanged;
        public event Action<ColossalWeakPoint> WeakPointHit;
        public event Action StaggerStarted;
        public event Action StaggerEnded;
        public event Action<int> PhaseChanged;
        public event Action CreatureDefeated;

        private float staggerDamage;
        private float staggerTimer;
        private float coreExposureTimer;

        private void Awake()
        {
            Health = maximumHealth;
            ColossalCreatureHUD hud = GetComponent<ColossalCreatureHUD>();
            if (hud == null) hud = gameObject.AddComponent<ColossalCreatureHUD>();
            hud.Initialize(this);
        }

        private void Update()
        {
            // A network wrapper owns timers and state replication while this creature is spawned online.
            var networkState = GetComponent<NetworkColossalCreatureCombat>();
            if (networkState != null && networkState.IsSpawned && !networkState.IsServer) return;
            if (IsDead) return;
            if (IsStaggered)
            {
                staggerTimer -= Time.deltaTime;
                if (staggerTimer <= 0f)
                {
                    IsStaggered = false;
                    StaggerEnded?.Invoke();
                }
            }
            if (IsCoreExposed)
            {
                coreExposureTimer -= Time.deltaTime;
                if (coreExposureTimer <= 0f) IsCoreExposed = false;
            }
        }

        public float ReceiveHit(ColossalWeakPoint point, float baseDamage, bool heavyAttack = false)
        {
            if (IsDead || baseDamage <= 0f || float.IsNaN(baseDamage) || float.IsInfinity(baseDamage)) return 0f;
            float multiplier = ordinaryHitMultiplier;
            switch (point)
            {
                case ColossalWeakPoint.Head: multiplier = headMultiplier; break;
                case ColossalWeakPoint.Eyes: multiplier = headMultiplier * 1.4f; break;
                case ColossalWeakPoint.Joints: multiplier = jointMultiplier; break;
                case ColossalWeakPoint.Limbs: multiplier = jointMultiplier * 0.8f; break;
                case ColossalWeakPoint.ExposedCore: multiplier = IsCoreExposed ? exposedCoreMultiplier : ordinaryHitMultiplier; break;
            }
            float damage = Mathf.Clamp(baseDamage, 0f, 500f) * multiplier * (heavyAttack ? 1.35f : 1f);
            float before = Health;
            Health = Mathf.Max(0f, Health - damage);
            staggerDamage += damage;
            HealthChanged?.Invoke(before, Health);
            WeakPointHit?.Invoke(point);

            if (!IsStaggered && staggerDamage >= staggerThreshold)
            {
                IsStaggered = true;
                staggerTimer = staggerDuration;
                staggerDamage = 0f;
                StaggerStarted?.Invoke();
                ExposeCore(7f);
            }

            int nextPhase = Health <= maximumHealth * 0.25f ? 3 :
                            Health <= maximumHealth * 0.60f ? 2 : 1;
            if (nextPhase != Phase)
            {
                Phase = nextPhase;
                PhaseChanged?.Invoke(Phase);
            }
            if (Health <= 0f)
            {
                IsDead = true;
                CreatureDefeated?.Invoke();
            }
            return before - Health;
        }

        public void ExposeCore(float seconds)
        {
            if (IsDead) return;
            IsCoreExposed = true;
            coreExposureTimer = Mathf.Max(coreExposureTimer, Mathf.Clamp(seconds, 1f, 30f));
        }

        public bool CanBeFinisherTarget => IsStaggered && !IsDead;

        /// <summary>Applies server-replicated state on clients without running local combat simulation.</summary>
        public void ApplyReplicatedState(float health, bool staggered, bool coreExposed, bool dead, int phase)
        {
            float previousHealth = Health;
            bool previousStaggered = IsStaggered;
            Health = Mathf.Clamp(health, 0f, maximumHealth);
            IsStaggered = staggered;
            IsCoreExposed = coreExposed;
            IsDead = dead;
            Phase = Mathf.Clamp(phase, 1, 3);
            if (!Mathf.Approximately(previousHealth, Health)) HealthChanged?.Invoke(previousHealth, Health);
            if (previousStaggered != IsStaggered)
            {
                if (IsStaggered) StaggerStarted?.Invoke();
                else StaggerEnded?.Invoke();
            }
        }
    }
}