using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>Two-leaf fortress gate with proximity interaction and automatic siege closure.</summary>
    public sealed class FortressGateController : MonoBehaviour
    {
        [SerializeField] private Transform leftLeaf;
        [SerializeField] private Transform rightLeaf;
        [SerializeField, Min(0.1f)] private float swingSpeed = 105f;
        [SerializeField, Min(0f)] private float interactionRange = 3.4f;

        private Quaternion leftClosed;
        private Quaternion rightClosed;
        private Quaternion leftOpen;
        private Quaternion rightOpen;
        private bool configured;
        private bool manuallyOpen;
        private bool wasUnderAttack;
        private bool opening;

        public bool IsOpen { get; private set; }
        public string DisplayName { get { return "Porte principale"; } }
        public float DistanceFrom(Vector3 position)
        {
            return configured ? Vector3.Distance(position, (leftLeaf.position + rightLeaf.position) * 0.5f) : float.MaxValue;
        }
        public bool IsInRange(Vector3 position) { return DistanceFrom(position) <= interactionRange; }
        public string ActionLabel { get { return IsOpen ? "FERMER LA PORTE" : "OUVRIR LA PORTE"; } }

        public void Configure(Transform left, Transform right)
        {
            leftLeaf = left;
            rightLeaf = right;
            if (leftLeaf == null || rightLeaf == null) return;
            leftClosed = leftLeaf.localRotation;
            rightClosed = rightLeaf.localRotation;
            leftOpen = leftClosed * Quaternion.Euler(0f, -92f, 0f);
            rightOpen = rightClosed * Quaternion.Euler(0f, 92f, 0f);
            configured = true;
            SetOpen(false, false);
        }

        public void Interact()
        {
            if (!configured) return;
            manuallyOpen = !IsOpen;
            SetOpen(manuallyOpen, true);
        }

        private void Update()
        {
            if (!configured) return;
            bool siege = IsUnderSiege();
            if (siege && !wasUnderAttack)
            {
                manuallyOpen = false;
                SetOpen(false, true);
            }
            wasUnderAttack = siege;

            Quaternion leftTarget = opening ? leftOpen : leftClosed;
            Quaternion rightTarget = opening ? rightOpen : rightClosed;
            leftLeaf.localRotation = Quaternion.RotateTowards(leftLeaf.localRotation, leftTarget, swingSpeed * Time.deltaTime);
            rightLeaf.localRotation = Quaternion.RotateTowards(rightLeaf.localRotation, rightTarget, swingSpeed * Time.deltaTime);
            IsOpen = Quaternion.Angle(leftLeaf.localRotation, leftOpen) < 4f
                && Quaternion.Angle(rightLeaf.localRotation, rightOpen) < 4f;
        }

        private static bool IsUnderSiege()
        {
            return FortressSiegeManager.IsUnderAttack;
        }

        private void SetOpen(bool value, bool animate)
        {
            opening = value;
            if (!animate)
            {
                leftLeaf.localRotation = value ? leftOpen : leftClosed;
                rightLeaf.localRotation = value ? rightOpen : rightClosed;
            }
            IsOpen = value && !animate;
            if (!value) IsOpen = false;
        }
    }
}
