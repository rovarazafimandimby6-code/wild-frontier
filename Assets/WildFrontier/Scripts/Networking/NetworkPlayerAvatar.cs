using Unity.Netcode;
using UnityEngine;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Lightweight replicated representation of a remote survivor.
    /// The owning client keeps its full local character visible and hides this proxy.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkPlayerAvatar : NetworkBehaviour
    {
        private Renderer[] renderers;

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>(true);
        }

        public override void OnNetworkSpawn()
        {
            SetProxyVisible(!IsOwner);
        }

        private void SetProxyVisible(bool visible)
        {
            if (renderers == null) renderers = GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
                if (renderers[i] != null) renderers[i].enabled = visible;
        }
    }
}
