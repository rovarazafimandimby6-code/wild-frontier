using Unity.Netcode.Components;

namespace WildFrontier.Networking
{
    /// <summary>Allows each owning client to publish its own player proxy transform.</summary>
    public sealed class ClientNetworkTransform : NetworkTransform
    {
        protected override bool OnIsServerAuthoritative() => false;
    }
}
