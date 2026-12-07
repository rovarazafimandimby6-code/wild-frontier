using Unity.Netcode;
using UnityEngine;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Mirrors the existing offline-compatible player controller into its NGO player object.
    /// Offline controls and survival systems remain unchanged.
    /// </summary>
    public sealed class NetworkLocalPlayerBridge : MonoBehaviour
    {
        private NetworkObject localPlayerObject;
        private float retryTimer;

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
            }

            if (localPlayerObject == null || !localPlayerObject.IsSpawned)
                return;

            localPlayerObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
        }

        private void OnDisable()
        {
            localPlayerObject = null;
            retryTimer = 0f;
        }
    }
}
