using Unity.Netcode;
using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Networking;
using WildFrontier.World;

namespace WildFrontier.Creatures
{
    /// <summary>
    /// Routes colossal attack hitboxes into destructible fortress structures and player health.
    /// In an online session only the server instance resolves impacts.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(ColossalAttackPatternController))]
    public sealed class ColossalSiegeImpactRouter : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float structureDamageMultiplier = 1.8f;
        [SerializeField, Min(0f)] private float playerDamageMultiplier = 1f;
        private ColossalAttackPatternController attacks;

        private void Awake()
        {
            attacks = GetComponent<ColossalAttackPatternController>();
            structureDamageMultiplier = Mathf.Clamp(structureDamageMultiplier, 0f, 10f);
            playerDamageMultiplier = Mathf.Clamp(playerDamageMultiplier, 0f, 5f);
        }

        private void OnEnable()
        {
            if (attacks == null) attacks = GetComponent<ColossalAttackPatternController>();
            if (attacks != null) attacks.AttackImpact += ResolveImpact;
        }

        private void OnDisable()
        {
            if (attacks != null) attacks.AttackImpact -= ResolveImpact;
        }

        private void ResolveImpact(ColossalAttackType attackType, Collider hit, float baseDamage)
        {
            if (hit == null || baseDamage <= 0f) return;
            NetworkManager network = NetworkManager.Singleton;
            if (network != null && network.IsListening && !network.IsServer) return;

            FortressDefenseStructure structure = hit.GetComponentInParent<FortressDefenseStructure>();
            if (structure != null && structure.IsIntact)
            {
                structure.ApplyDamage(baseDamage * structureDamageMultiplier);
                return;
            }

            NetworkPlayerVitals networkVitals = hit.GetComponentInParent<NetworkPlayerVitals>();
            if (networkVitals != null && networkVitals.IsSpawned)
            {
                if (network != null && network.IsListening && network.IsServer)
                    networkVitals.ApplyServerDamage(baseDamage * playerDamageMultiplier);
                return;
            }

            HealthComponent health = hit.GetComponentInParent<HealthComponent>();
            if (health != null && health.IsAlive)
            {
                float impactDamage = baseDamage * playerDamageMultiplier;
                health.ApplyDamage(impactDamage);

                // Offline/local player impacts also produce temporary blunt trauma.
                // NetworkPlayerVitals is handled above; its injury state still needs
                // a dedicated replicated implementation before online parity is claimed.
                WildFrontier.Survival.PlayerInjuryController injuries =
                    hit.GetComponentInParent<WildFrontier.Survival.PlayerInjuryController>();
                if (injuries != null)
                {
                    float severity = Mathf.Clamp(impactDamage / 140f, 0.18f, 0.85f);
                    float recoverySeconds = Mathf.Lerp(25f, 150f, severity);
                    injuries.ApplyContusion(severity, recoverySeconds);
                }
            }
        }
    }
}
