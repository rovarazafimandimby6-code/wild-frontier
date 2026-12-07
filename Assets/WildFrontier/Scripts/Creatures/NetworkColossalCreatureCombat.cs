using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace WildFrontier.Creatures
{
    /// <summary>
    /// Server-authoritative health and phase replication for a colossal creature.
    /// Attach beside NetworkObject and ColossalCreatureCombat on a spawned creature.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    [RequireComponent(typeof(ColossalCreatureCombat))]
    public sealed class NetworkColossalCreatureCombat : NetworkBehaviour
    {
        private const float MaximumRequestDamage = 120f;
        private const float RequestCooldown = 0.18f;
        private const float MaximumMeleeDistance = 4.5f;

        private readonly NetworkVariable<float> health = new NetworkVariable<float>(
            2500f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<bool> staggered = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<bool> coreExposed = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<bool> defeated = new NetworkVariable<bool>(
            false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<int> phase = new NetworkVariable<int>(
            1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private ColossalCreatureCombat combat;
        private readonly Dictionary<ulong, float> nextAcceptedHitByClient = new Dictionary<ulong, float>();
        private ColossalWeakPointHitbox[] weakPoints = new ColossalWeakPointHitbox[0];

        private void Awake()
        {
            combat = GetComponent<ColossalCreatureCombat>();
        }

        public override void OnNetworkSpawn()
        {
            if (combat == null) combat = GetComponent<ColossalCreatureCombat>();
            weakPoints = GetComponentsInChildren<ColossalWeakPointHitbox>(true);
            health.OnValueChanged += OnReplicatedStateChanged;
            staggered.OnValueChanged += OnReplicatedBoolChanged;
            coreExposed.OnValueChanged += OnReplicatedBoolChanged;
            defeated.OnValueChanged += OnReplicatedBoolChanged;
            phase.OnValueChanged += OnReplicatedPhaseChanged;

            if (IsServer && combat != null)
                PublishServerState();
            else
                ApplyStateToPresentation();
        }

        public override void OnNetworkDespawn()
        {
            nextAcceptedHitByClient.Clear();
            weakPoints = new ColossalWeakPointHitbox[0];
            health.OnValueChanged -= OnReplicatedStateChanged;
            staggered.OnValueChanged -= OnReplicatedBoolChanged;
            coreExposed.OnValueChanged -= OnReplicatedBoolChanged;
            defeated.OnValueChanged -= OnReplicatedBoolChanged;
            phase.OnValueChanged -= OnReplicatedPhaseChanged;
        }

        private void Update()
        {
            if (!IsSpawned || !IsServer || combat == null) return;
            PublishServerState();
        }

        /// <summary>Called by the owning player's melee controller; the server rechecks range and visibility.</summary>
        public void RequestWeakPointHit(ColossalWeakPoint point, float requestedDamage, bool heavyAttack)
        {
            if (!IsSpawned || !IsClient || !IsFinite(requestedDamage) || requestedDamage <= 0f) return;
            float safeDamage = Mathf.Clamp(requestedDamage, 0f, MaximumRequestDamage);
            if (IsServer) AcceptHit(NetworkManager.LocalClientId, point, safeDamage, heavyAttack);
            else RequestWeakPointHitServerRpc((int)point, safeDamage, heavyAttack);
        }

        [ServerRpc(RequireOwnership = false)]
        private void RequestWeakPointHitServerRpc(int pointValue, float requestedDamage, bool heavyAttack,
            ServerRpcParams rpcParams = default)
        {
            if (pointValue < 0 || pointValue > (int)ColossalWeakPoint.ExposedCore ||
                !IsFinite(requestedDamage) || requestedDamage <= 0f) return;
            AcceptHit(rpcParams.Receive.SenderClientId, (ColossalWeakPoint)pointValue,
                Mathf.Clamp(requestedDamage, 0f, MaximumRequestDamage), heavyAttack);
        }

        private void AcceptHit(ulong senderClientId, ColossalWeakPoint point, float requestedDamage, bool heavyAttack)
        {
            if (!IsServer || combat == null || combat.IsDead) return;
            if (nextAcceptedHitByClient.TryGetValue(senderClientId, out float nextAllowed) &&
                Time.unscaledTime < nextAllowed) return;

            if (NetworkManager.Singleton == null ||
                !NetworkManager.Singleton.ConnectedClients.TryGetValue(senderClientId, out NetworkClient client) ||
                client.PlayerObject == null) return;

            ColossalWeakPointHitbox hitbox = FindNearestWeakPoint(point, client.PlayerObject.transform.position);
            if (hitbox == null) return;

            Vector3 playerPosition = client.PlayerObject.transform.position + Vector3.up;
            Vector3 targetPosition = hitbox.transform.position;
            Vector3 toTarget = targetPosition - playerPosition;
            float distance = toTarget.magnitude;
            if (distance > MaximumMeleeDistance || distance < 0.05f) return;

            Vector3 flatDirection = Vector3.ProjectOnPlane(toTarget, Vector3.up);
            Vector3 playerForward = Vector3.ProjectOnPlane(client.PlayerObject.transform.forward, Vector3.up);
            if (flatDirection.sqrMagnitude > 0.001f && playerForward.sqrMagnitude > 0.001f &&
                Vector3.Dot(playerForward.normalized, flatDirection.normalized) < 0.05f) return;

            if (Physics.Linecast(playerPosition, targetPosition, out RaycastHit obstruction,
                ~0, QueryTriggerInteraction.Ignore))
            {
                if (obstruction.transform != transform && !obstruction.transform.IsChildOf(transform))
                    return;
            }

            nextAcceptedHitByClient[senderClientId] = Time.unscaledTime + RequestCooldown;
            combat.ReceiveHit(point, requestedDamage, heavyAttack);
            PublishServerState();
        }

        private ColossalWeakPointHitbox FindNearestWeakPoint(ColossalWeakPoint point, Vector3 from)
        {
            ColossalWeakPointHitbox nearest = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < weakPoints.Length; i++)
            {
                if (weakPoints[i] == null || weakPoints[i].WeakPoint != point) continue;
                float distance = (weakPoints[i].transform.position - from).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = weakPoints[i];
                }
            }
            return nearest;
        }

        private void PublishServerState()
        {
            if (!IsServer || combat == null) return;
            health.Value = combat.Health;
            staggered.Value = combat.IsStaggered;
            coreExposed.Value = combat.IsCoreExposed;
            defeated.Value = combat.IsDead;
            phase.Value = combat.Phase;
        }

        private void ApplyStateToPresentation()
        {
            if (combat == null) return;
            combat.ApplyReplicatedState(health.Value, staggered.Value, coreExposed.Value,
                defeated.Value, phase.Value);
        }

        private void OnReplicatedStateChanged(float previous, float current) => ApplyStateToPresentation();
        private void OnReplicatedBoolChanged(bool previous, bool current) => ApplyStateToPresentation();
        private void OnReplicatedPhaseChanged(int previous, int current) => ApplyStateToPresentation();

        private static bool IsFinite(float value) => !float.IsNaN(value) && !float.IsInfinity(value);
    }
}