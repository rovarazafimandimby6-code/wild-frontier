using Unity.Netcode;
using UnityEngine;
using WildFrontier.Combat;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Bridges the existing offline-compatible controller and health to the NGO player object.
    /// </summary>
    public sealed class NetworkLocalPlayerBridge : MonoBehaviour
    {
        private NetworkObject localPlayerObject;
        private NetworkPlayerVitals localVitals;
        private HealthComponent localHealth;
        private float retryTimer;
        private bool applyingReplicatedHealth;

        private void LateUpdate()
        {
            NetworkManager manager = NetworkManager.Singleton;
            if (manager == null || !manager.IsListening || manager.LocalClient == null)
                return;

            if (localPlayerObject == null)
            {
                retryTimer -= Time.unscaledDeltaTime;
                if (retryTimer > 0f) return;
                retryTimer = 0.25f;
                localPlayerObject = manager.LocalClient.PlayerObject;
                if (localPlayerObject != null)
                    BindLocalVitals();
            }

            if (localPlayerObject == null || !localPlayerObject.IsSpawned)
                return;

            localPlayerObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
        }

        private void BindLocalVitals()
        {
            localVitals = localPlayerObject.GetComponent<NetworkPlayerVitals>();
            localHealth = GetComponent<HealthComponent>();
            if (localVitals == null || localHealth == null) return;

            localVitals.HealthReplicated += ApplyReplicatedHealth;
            localHealth.HealthChanged += OnLocalHealthChanged;
            localVitals.ReportOwnerHealth(localHealth.CurrentHealth);
        }

        private void OnLocalHealthChanged(float current, float maximum)
        {
            if (applyingReplicatedHealth || localVitals == null) return;
            localVitals.ReportOwnerHealth(current);
        }

        private void ApplyReplicatedHealth(float value)
        {
            if (localHealth == null) return;
            applyingReplicatedHealth = true;
            localHealth.SetHealthFromNetwork(value);
            applyingReplicatedHealth = false;
        }

        private void UnbindLocalVitals()
        {
            if (localVitals != null) localVitals.HealthReplicated -= ApplyReplicatedHealth;
            if (localHealth != null) localHealth.HealthChanged -= OnLocalHealthChanged;
            localVitals = null;
            localHealth = null;
        }

        private void OnDisable()
        {
            UnbindLocalVitals();
            localPlayerObject = null;
            retryTimer = 0f;
        }
    }
}