using Unity.Netcode;
using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Survival;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Bridges the existing offline-compatible controller and survival state to NGO player objects.
    /// </summary>
    public sealed class NetworkLocalPlayerBridge : MonoBehaviour
    {
        private NetworkObject localPlayerObject;
        private NetworkPlayerVitals localVitals;
        private NetworkPlayerNeeds localNeeds;
        private HealthComponent localHealth;
        private SurvivalNeedsController localNeedsController;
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
                    BindLocalState();
            }

            if (localPlayerObject == null || !localPlayerObject.IsSpawned)
                return;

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
                localVitals.HealthReplicated += ApplyReplicatedHealth;
                localHealth.HealthChanged += OnLocalHealthChanged;
                localVitals.ReportOwnerHealth(localHealth.CurrentHealth);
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
            localVitals.ReportOwnerHealth(current);
        }

        private void ApplyReplicatedHealth(float value)
        {
            if (localHealth == null) return;
            applyingReplicatedHealth = true;
            localHealth.SetHealthFromNetwork(value);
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
        }

        private void OnDisable()
        {
            UnbindLocalState();
            localPlayerObject = null;
            retryTimer = 0f;
        }
    }
}