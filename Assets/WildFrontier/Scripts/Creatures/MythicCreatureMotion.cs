using UnityEngine;

namespace WildFrontier.Creatures
{
    /// <summary>Lightweight species-specific procedural motion for mythic enemy silhouettes.</summary>
    [DisallowMultipleComponent]
    public sealed class MythicCreatureMotion : MonoBehaviour
    {
        private MythicCreatureKind kind;
        private Transform visualRoot;
        private Transform signaturePart;
        private Vector3 visualBasePosition;
        private Quaternion signatureBaseRotation;
        private Vector3 signatureBasePosition;
        private Vector3 signatureBaseScale;
        private float phaseOffset;

        public void Initialize(MythicCreatureKind creatureKind, Transform visual)
        {
            kind = creatureKind;
            visualRoot = visual;
            if (visualRoot == null) return;

            visualBasePosition = visualRoot.localPosition;
            string partName = kind == MythicCreatureKind.Bibiolona ? "Bibiolona Tail" :
                kind == MythicCreatureKind.Rapeto ? "Rapeto Shoulder Mantle" :
                kind == MythicCreatureKind.Werewolf ? "Werewolf Muzzle" :
                kind == MythicCreatureKind.ForestWraith ? "Wraith Hood" :
                kind == MythicCreatureKind.Gargoyle ? "Gargoyle Wing" :
                kind == MythicCreatureKind.Kelibetratra ? "Creature Brow Ridge" :
                "Creature Brow Ridge";
            signaturePart = FindChild(visualRoot, partName);
            if (signaturePart != null)
            {
                signatureBasePosition = signaturePart.localPosition;
                signatureBaseScale = signaturePart.localScale;
                signatureBaseRotation = signaturePart.localRotation;
            }
            phaseOffset = Random.Range(0f, 6.28f);
        }

        private void Update()
        {
            if (visualRoot == null) return;
            float t = Time.time + phaseOffset;
            float speed = kind == MythicCreatureKind.Kalanoro ? 5.2f :
                kind == MythicCreatureKind.Kelibetratra ? 4.1f :
                kind == MythicCreatureKind.Rapeto ? 1.35f : 2.2f;

            float bob = Mathf.Sin(t * speed) * (kind == MythicCreatureKind.Rapeto ? 0.018f : 0.035f);
            if (kind == MythicCreatureKind.ForestWraith)
                bob += Mathf.Sin(t * 1.1f) * 0.075f;
            visualRoot.localPosition = visualBasePosition + Vector3.up * bob;

            if (signaturePart == null) return;
            switch (kind)
            {
                case MythicCreatureKind.Bibiolona:
                    signaturePart.localRotation = signatureBaseRotation *
                        Quaternion.Euler(Mathf.Sin(t * 2.8f) * 12f, Mathf.Sin(t * 1.7f) * 18f, 0f);
                    break;
                case MythicCreatureKind.Rapeto:
                    signaturePart.localScale = signatureBaseScale * (1f + Mathf.Sin(t * 1.35f) * 0.025f);
                    break;
                case MythicCreatureKind.Kelibetratra:
                case MythicCreatureKind.Kalanoro:
                    signaturePart.localRotation = signatureBaseRotation *
                        Quaternion.Euler(Mathf.Sin(t * speed) * 9f, Mathf.Sin(t * speed * 0.7f) * 14f, 0f);
                    break;
                case MythicCreatureKind.Werewolf:
                    signaturePart.localRotation = signatureBaseRotation *
                        Quaternion.Euler(Mathf.Sin(t * 2.1f) * 7f, Mathf.Sin(t * 1.4f) * 12f, 0f);
                    break;
                case MythicCreatureKind.ForestWraith:
                    signaturePart.localPosition = signatureBasePosition +
                        Vector3.up * (Mathf.Sin(t * 1.4f) * 0.045f);
                    break;
                case MythicCreatureKind.Gargoyle:
                    signaturePart.localRotation = signatureBaseRotation *
                        Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2.4f) * 8f);
                    break;
            }
        }

        private static Transform FindChild(Transform root, string childName)
        {
            if (root == null) return null;
            for (int i = 0; i < root.childCount; i++)
            {
                Transform child = root.GetChild(i);
                if (child.name == childName) return child;
                Transform nested = FindChild(child, childName);
                if (nested != null) return nested;
            }
            return null;
        }
    }
}
