using System;
using Unity.Netcode;
using UnityEngine;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Server-owned health state. The owner may initialize its spawn health once,
    /// then submits bounded damage/healing requests; it cannot write health directly.
    /// This is a host-authoritative migration step, not complete anti-cheat validation.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkPlayerVitals : NetworkBehaviour
    {
        private const float MaximumDamagePerRequest = 35f;
        private const float MaximumHealingPerRequest = 35f;
        private const float MinimumRequestInterval = 0.12f;

        private readonly NetworkVariable<float> replicatedHealth =
            new NetworkVariable<float>(100f, NetworkVariableReadPermission.Everyone,
                NetworkVariableWritePermission.Server);

        public event Action<float> HealthReplicated;
        public float ReplicatedHealth => replicatedHealth.Value;

        private float lastAcceptedRequestTime = -100f;
        private bool hasAcceptedInitialHealth;

        public override void OnNetworkSpawn()
        {
            replicatedHealth.OnValueChanged += OnHealthChanged;
            HealthReplicated?.Invoke(replicatedHealth.Value);
        }

        public override void OnNetworkDespawn()
        {
            replicatedHealth.OnValueChanged -= OnHealthChanged;
        }

        public void InitializeOwnerHealth(float requestedHealth)
        {
            if (!IsSpawned || !IsOwner || !IsFinite(requestedHealth) || hasAcceptedInitialHealth)
                return;

            float safeValue = Mathf.Clamp(requestedHealth, 0f, 100f);
            if (IsServer) AcceptInitialHealth(safeValue);
            else InitializeHealthServerRpc(safeValue);
        }

        public void RequestDamage(float amount)
        {
            if (!IsSpawned || !IsOwner || !IsFinite(amount) || amount <= 0f) return;
            float safeAmount = Mathf.Clamp(amount, 0f, MaximumDamagePerRequest);
            if (IsServer) ApplyDamageOnServer(safeAmount);
            else RequestDamageServerRpc(safeAmount);
        }

        public void RequestHealing(float amount)
        {
            if (!IsSpawned || !IsOwner || !IsFinite(amount) || amount <= 0f) return;
            float safeAmount = Mathf.Clamp(amount, 0f, MaximumHealingPerRequest);
            if (IsServer) ApplyHealingOnServer(safeAmount);
            else RequestHealingServerRpc(safeAmount);
        }

        [ServerRpc]
        private void InitializeHealthServerRpc(float requestedHealth)
        {
            if (!IsFinite(requestedHealth)) return;
            AcceptInitialHealth(Mathf.Clamp(requestedHealth, 0f, 100f));
        }

        [ServerRpc]
        private void RequestDamageServerRpc(float amount)
        {
            if (!IsFinite(amount) || amount <= 0f) return;
            ApplyDamageOnServer(Mathf.Clamp(amount, 0f, MaximumDamagePerRequest));
        }

        [ServerRpc]
        private void RequestHealingServerRpc(float amount)
        {
            if (!IsFinite(amount) || amount <= 0f) return;
            ApplyHealingOnServer(Mathf.Clamp(amount, 0f, MaximumHealingPerRequest));
        }

        private void AcceptInitialHealth(float value)
        {
            if (!IsServer || hasAcceptedInitialHealth) return;
            replicatedHealth.Value = value;
            hasAcceptedInitialHealth = true;
        }

        private bool CanAcceptRequest()
        {
            if (!IsServer || !hasAcceptedInitialHealth ||
                Time.unscaledTime - lastAcceptedRequestTime < MinimumRequestInterval)
                return false;
            lastAcceptedRequestTime = Time.unscaledTime;
            return true;
        }

        /// <summary>Host-only damage entry point for validated world threats such as colossal creatures.</summary>
        public void ApplyServerDamage(float amount)
        {
            if (!IsServer || !IsSpawned || !IsFinite(amount) || amount <= 0f) return;
            ApplyDamageOnServer(Mathf.Clamp(amount, 0f, MaximumDamagePerRequest));
        }

        private void ApplyDamageOnServer(float amount)        {
            if (!CanAcceptRequest() || replicatedHealth.Value <= 0f) return;
            replicatedHealth.Value = Mathf.Max(0f, replicatedHealth.Value - amount);
        }

        private void ApplyHealingOnServer(float amount)
        {
            if (!CanAcceptRequest() || replicatedHealth.Value <= 0f) return;
            replicatedHealth.Value = Mathf.Min(100f, replicatedHealth.Value + amount);
        }

        private void OnHealthChanged(float previous, float current)
        {
            HealthReplicated?.Invoke(current);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}