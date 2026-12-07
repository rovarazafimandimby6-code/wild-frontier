using Unity.Netcode;
using UnityEngine;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Replicates hunger and thirst snapshots for remote survivor display.
    /// The owning client still simulates its solo-compatible needs locally for now.
    /// </summary>
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkPlayerNeeds : NetworkBehaviour
    {
        private const float MaximumSnapshotDelta = 20f;
        private const float MinimumReportInterval = 0.45f;

        private readonly NetworkVariable<float> hunger = new NetworkVariable<float>(
            100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
        private readonly NetworkVariable<float> thirst = new NetworkVariable<float>(
            100f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

        private float lastAcceptedReportTime = -100f;
        private bool hasAcceptedInitialSnapshot;

        public float Hunger => hunger.Value;
        public float Thirst => thirst.Value;

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                hunger.Value = 100f;
                thirst.Value = 100f;
            }
        }

        /// <summary>Owner-only snapshot bridge from the local survival needs controller.</summary>
        public void ReportOwnerNeeds(float requestedHunger, float requestedThirst)
        {
            if (!IsSpawned || !IsOwner || !IsFinite(requestedHunger) ||
                !IsFinite(requestedThirst))
                return;

            float safeHunger = Mathf.Clamp(requestedHunger, 0f, 100f);
            float safeThirst = Mathf.Clamp(requestedThirst, 0f, 100f);
            if (IsServer)
                AcceptSnapshot(safeHunger, safeThirst);
            else
                ReportNeedsServerRpc(safeHunger, safeThirst);
        }

        [ServerRpc]
        private void ReportNeedsServerRpc(float requestedHunger, float requestedThirst)
        {
            if (!IsFinite(requestedHunger) || !IsFinite(requestedThirst)) return;
            AcceptSnapshot(Mathf.Clamp(requestedHunger, 0f, 100f),
                Mathf.Clamp(requestedThirst, 0f, 100f));
        }

        private void AcceptSnapshot(float requestedHunger, float requestedThirst)
        {
            if (!IsServer || Time.unscaledTime - lastAcceptedReportTime < MinimumReportInterval)
                return;

            if (!hasAcceptedInitialSnapshot)
            {
                hunger.Value = requestedHunger;
                thirst.Value = requestedThirst;
                hasAcceptedInitialSnapshot = true;
            }
            else
            {
                hunger.Value = Mathf.Clamp(requestedHunger,
                    hunger.Value - MaximumSnapshotDelta, hunger.Value + MaximumSnapshotDelta);
                thirst.Value = Mathf.Clamp(requestedThirst,
                    thirst.Value - MaximumSnapshotDelta, thirst.Value + MaximumSnapshotDelta);
            }

            lastAcceptedReportTime = Time.unscaledTime;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }
}