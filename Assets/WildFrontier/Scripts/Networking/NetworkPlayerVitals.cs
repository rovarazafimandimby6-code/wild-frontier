using System;
using Unity.Netcode;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Replicates the owning survivor's health through a server-written NetworkVariable.
    /// Owner reports are bounded and rate-limited; this is a migration bridge, not anti-cheat.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkPlayerVitals : NetworkBehaviour
    {
        private const float MaximumReportedDelta = 35f;
        private const float MinimumReportInterval = 0.12f;

        private readonly NetworkVariable<float> replicatedHealth =
            new NetworkVariable<float>(100f, NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server);

        public event Action<float> HealthReplicated;
        public float ReplicatedHealth => replicatedHealth.Value;

        private float lastAcceptedReportTime = -100f;
        private bool hasAcceptedInitialReport;

        public override void OnNetworkSpawn()
        {
            replicatedHealth.OnValueChanged += OnHealthChanged;
            HealthReplicated?.Invoke(replicatedHealth.Value);
        }

        public override void OnNetworkDespawn()
        {
            replicatedHealth.OnValueChanged -= OnHealthChanged;
        }

        /// <summary>Called only by the local bridge when its offline-compatible health changes.</summary>
        public void ReportOwnerHealth(float requestedHealth)
        {
            if (!IsSpawned || !IsOwner || float.IsNaN(requestedHealth) ||
                float.IsInfinity(requestedHealth))
                return;

            float safeValue = Mathf.Clamp(requestedHealth, 0f, 100f);
            if (IsServer)
                AcceptOwnerHealth(safeValue);
            else
                ReportHealthServerRpc(safeValue);
        }

        [ServerRpc]
        private void ReportHealthServerRpc(float requestedHealth)
        {
            if (float.IsNaN(requestedHealth) || float.IsInfinity(requestedHealth))
                return;

            AcceptOwnerHealth(Mathf.Clamp(requestedHealth, 0f, 100f));
        }

        private void AcceptOwnerHealth(float requestedHealth)
        {
            if (!IsServer || Time.unscaledTime - lastAcceptedReportTime < MinimumReportInterval)
                return;

            if (!hasAcceptedInitialReport)
            {
                replicatedHealth.Value = requestedHealth;
                hasAcceptedInitialReport = true;
                lastAcceptedReportTime = Time.unscaledTime;
                return;
            }

            float bounded = Mathf.Clamp(requestedHealth,
                replicatedHealth.Value - MaximumReportedDelta,
                replicatedHealth.Value + MaximumReportedDelta);

            replicatedHealth.Value = Mathf.Clamp(bounded, 0f, 100f);
            lastAcceptedReportTime = Time.unscaledTime;
        }

        private void OnHealthChanged(float previous, float current)
        {
            HealthReplicated?.Invoke(current);
        }
    }
}