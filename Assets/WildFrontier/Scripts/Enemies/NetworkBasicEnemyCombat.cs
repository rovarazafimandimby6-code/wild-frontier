using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Enemies
{
    /// <summary>
    /// Server-authoritative health and AI ownership for a networked ordinary enemy.
    /// The prefab must also contain a NetworkObject and a server-authoritative NetworkTransform.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    [RequireComponent(typeof(HealthComponent))]
    [RequireComponent(typeof(BasicEnemyAI))]
    public sealed class NetworkBasicEnemyCombat : NetworkBehaviour
    {
        private const float MaximumRequestDamage = 100f;
        private const float MaximumMeleeDistance = 3.2f;
        private const float RequestCooldown = 0.22f;

        private readonly NetworkVariable<float> replicatedHealth = new NetworkVariable<float>(
            100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly Dictionary<ulong, float> nextHitByClient = new Dictionary<ulong, float>();

        private HealthComponent health;
        private BasicEnemyAI ai;
        private float deathDespawnTimer = -1f;

        private void Awake()
        {
            health = GetComponent<HealthComponent>();
            ai = GetComponent<BasicEnemyAI>();
        }

        public override void OnNetworkSpawn()
        {
            if (health == null) health = GetComponent<HealthComponent>();
            if (ai == null) ai = GetComponent<BasicEnemyAI>();

            replicatedHealth.OnValueChanged += OnHealthChanged;
            if (!IsServer && ai != null)
                ai.enabled = false;

            if (IsServer && health != null)
                replicatedHealth.Value = health.CurrentHealth;
            else
                ApplyReplicatedHealth(replicatedHealth.Value);
        }

        public override void OnNetworkDespawn()
        {
            replicatedHealth.OnValueChanged -= OnHealthChanged;
            nextHitByClient.Clear();
        }

        private void Update()
        {
            if (!IsSpawned || !IsServer || health == null) return;

            if (!health.IsAlive)
            {
                if (deathDespawnTimer < 0f) deathDespawnTimer = Time.unscaledTime + 2f;
                if (Time.unscaledTime >= deathDespawnTimer)
                    GetComponent<NetworkObject>().Despawn(true);
                return;
            }

            if (!Mathf.Approximately(replicatedHealth.Value, health.CurrentHealth))
                replicatedHealth.Value = health.CurrentHealth;
        }

        /// <summary>Called by the local melee controller. The server independently validates the hit.</summary>
        public void RequestMeleeDamage(float requestedDamage)
        {
            if (!IsSpawned || !IsClient || !IsFinite(requestedDamage) || requestedDamage <= 0f)
                return;

            float safeDamage = Mathf.Clamp(requestedDamage, 0f, MaximumRequestDamage);
            if (IsServer)
                AcceptMeleeDamage(NetworkManager.LocalClientId, safeDamage);
            else
                RequestMeleeDamageServerRpc(safeDamage);
        }

        [ServerRpc(RequireOwnership = false)]
        private void RequestMeleeDamageServerRpc(float requestedDamage, ServerRpcParams rpcParams = default)
        {
            if (!IsFinite(requestedDamage) || requestedDamage <= 0f) return;
            AcceptMeleeDamage(rpcParams.Receive.SenderClientId,
                Mathf.Clamp(requestedDamage, 0f, MaximumRequestDamage));
        }

        private void AcceptMeleeDamage(ulong senderClientId, float requestedDamage)
        {
            if (!IsServer || health == null || !health.IsAlive || NetworkManager.Singleton == null)
                return;

            if (nextHitByClient.TryGetValue(senderClientId, out float nextAllowed) &&
                Time.unscaledTime < nextAllowed)
                return;

            if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderClientId, out NetworkClient client) ||
                client.PlayerObject == null)
                return;

            Transform player = client.PlayerObject.transform;
            Vector3 playerPosition = player.position + Vector3.up;
            Vector3 enemyPosition = transform.position + Vector3.up;
            Vector3 toEnemy = enemyPosition - playerPosition;
            float distance = toEnemy.magnitude;
            if (distance < 0.05f || distance > MaximumMeleeDistance)
                return;

            Vector3 flatDirection = Vector3.ProjectOnPlane(toEnemy, Vector3.up);
            Vector3 flatForward = Vector3.ProjectOnPlane(player.forward, Vector3.up);
            if (flatDirection.sqrMagnitude > 0.001f && flatForward.sqrMagnitude > 0.001f &&
                Vector3.Dot(flatForward.normalized, flatDirection.normalized) < 0.1f)
                return;

            if (Physics.Linecast(playerPosition, enemyPosition, out RaycastHit obstruction,
                ~0, QueryTriggerInteraction.Ignore))
            {
                if (obstruction.transform != transform && !obstruction.transform.IsChildOf(transform))
                    return;
            }

            nextHitByClient[senderClientId] = Time.unscaledTime + RequestCooldown;
            health.ApplyDamage(requestedDamage);
            replicatedHealth.Value = health.CurrentHealth;
        }

        private void OnHealthChanged(float previous, float current)
        {
            if (!IsServer) ApplyReplicatedHealth(current);
        }

        private void ApplyReplicatedHealth(float value)
        {
            if (health != null) health.SetHealthFromNetwork(value);
        }

        private static bool IsFinite(float value) =>
            !float.IsNaN(value) && !float.IsInfinity(value);
    }
}
