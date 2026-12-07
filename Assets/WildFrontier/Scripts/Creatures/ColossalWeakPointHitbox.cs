using UnityEngine;

namespace WildFrontier.Creatures
{
    /// <summary>Place on a creature's weak-point collider and call ApplyHit from weapon hit detection.</summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider))]
    public sealed class ColossalWeakPointHitbox : MonoBehaviour
    {
        [SerializeField] private ColossalCreatureCombat creature;
        [SerializeField] private ColossalWeakPoint weakPoint = ColossalWeakPoint.Limbs;
        [SerializeField, Min(0.01f)] private float damageScale = 1f;

        private void Awake()
        {
            if (creature == null) creature = GetComponentInParent<ColossalCreatureCombat>();
            Collider hitCollider = GetComponent<Collider>();
            if (hitCollider != null) hitCollider.isTrigger = true;
        }

        public float ApplyHit(float weaponDamage, bool heavyAttack)
        {
            if (creature == null || weaponDamage <= 0f) return 0f;
            return creature.ReceiveHit(weakPoint, weaponDamage * damageScale, heavyAttack);
        }

        public ColossalWeakPoint WeakPoint => weakPoint;
    }
}