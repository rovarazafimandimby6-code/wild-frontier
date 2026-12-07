using Unity.Netcode;
using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Survival;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Bridges offline-compatible local controllers to the host-owned network player state.
    /// </summary>
    public sealed class NetworkLocalPlayerBridge : MonoBehaviour
    {
        private NetworkObject localPlayerObject;
        private NetworkPlayerVitals localVitals;
        private NetworkPlayerNeeds localNeeds;
        private HealthComponent localHealth;
        private SurvivalNeedsController localNeedsController;
        private float retryTimer;
        private float lastObservedHealth;
        private bool applyingReplicatedHealth;

        public bool IsNetworkPlayerBound =>
            localPlayerObject != null && localPlayerObject.IsSpawned && localVitals != null;

        public bool TryRequestDamage(float amount)
        {
            if (!IsNetworkPlayerBound || applyingReplicatedHealth) return false;
            localVitals.RequestDamage(amount);
            return true;
        }

        public bool TryRequestHealing(float amount)
        {
            if (!IsNetworkPlayerBound || applyingReplicatedHealth) return false;
            localVitals.RequestHealing(amount);
            return true;
        }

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
                if (localPlayerObject != null) BindLocalState();
            }

            if (localPlayerObject == null || !localPlayerObject.IsSpawned) return;
            localPlayerObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
        }

        private void BindLocalState()
        {
            localVitals = localPlayerObject.GetComponent<NetworkPlayerVitals>();
            localNeeds = localPlayerObject.GetComponent<NetworkPlayerNeeds>();
            localHealth = GetComponent<HealthComponent>();
            localNeedsController = GetComponent<SurvivalNeedsController>();

            if (localVitals != null && localHealth != null)
            {
                lastObservedHealth = localHealth.CurrentHealth;
                localVitals.HealthReplicated += ApplyReplicatedHealth;
                localHealth.HealthChanged += OnLocalHealthChanged;
                localVitals.InitializeOwnerHealth(localHealth.CurrentHealth);
            }

            if (localNeeds != null && localNeedsController != null)
            {
                localNeedsController.NeedsChanged += OnLocalNeedsChanged;
                localNeeds.ReportOwnerNeeds(localNeedsController.Hunger, localNeedsController.Thirst);
            }
        }

        private void OnLocalHealthChanged(float current, float maximum)
        {
            if (applyingReplicatedHealth || localVitals == null) return;
            float difference = current - lastObservedHealth;
            lastObservedHealth = current;
            if (difference < -0.001f) localVitals.RequestDamage(-difference);
            else if (difference > 0.001f) localVitals.RequestHealing(difference);
        }

        private void ApplyReplicatedHealth(float value)
        {
            if (localHealth == null) return;
            applyingReplicatedHealth = true;
            localHealth.SetHealthFromNetwork(value);
            lastObservedHealth = localHealth.CurrentHealth;
            applyingReplicatedHealth = false;
        }

        private void OnLocalNeedsChanged()
        {
            if (localNeeds == null || localNeedsController == null) return;
            localNeeds.ReportOwnerNeeds(localNeedsController.Hunger, localNeedsController.Thirst);
        }

        private void UnbindLocalState()
        {
            if (localVitals != null) localVitals.HealthReplicated -= ApplyReplicatedHealth;
            if (localHealth != null) localHealth.HealthChanged -= OnLocalHealthChanged;
            if (localNeedsController != null) localNeedsController.NeedsChanged -= OnLocalNeedsChanged;
            localVitals = null;
            localNeeds = null;
            localHealth = null;
            localNeedsController = null;
            lastObservedHealth = 0f;
        }

        private void OnDisable()
        {
            UnbindLocalState();
            localPlayerObject = null;
            retryTimer = 0f;
        }
    }
}