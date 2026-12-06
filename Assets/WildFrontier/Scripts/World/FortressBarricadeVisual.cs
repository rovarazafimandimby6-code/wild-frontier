using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>Shows progressive brace wear on a repairable field barricade.</summary>
    public sealed class FortressBarricadeVisual : MonoBehaviour
    {
        [SerializeField] private FortressDefenseStructure structure;
        [SerializeField] private Renderer[] braces;
        [SerializeField, Min(0.1f)] private float refreshInterval = 0.4f;
        private float nextRefresh;
        private Material[] braceMaterials;

        public void Configure(FortressDefenseStructure target, Renderer[] braceRenderers)
        {
            structure = target;
            braces = braceRenderers;
            if (braces == null) return;
            braceMaterials = new Material[braces.Length];
            for (int i = 0; i < braces.Length; i++)
                if (braces[i] != null) braceMaterials[i] = braces[i].material;
            RefreshVisuals();
        }

        private void Update()
        {
            if (Time.time < nextRefresh) return;
            nextRefresh = Time.time + refreshInterval;
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            if (structure == null || braces == null || braceMaterials == null) return;
            float health = structure.HealthFraction;
            for (int i = 0; i < braces.Length; i++)
            {
                if (braceMaterials[i] == null) continue;
                bool broken = structure.IsDestroyed || (health < 0.25f) || (health < 0.5f && i == 1);
                Color metal = broken ? new Color(0.12f, 0.10f, 0.09f) :
                    health < 0.75f ? new Color(0.35f, 0.24f, 0.15f) :
                    new Color(0.24f, 0.29f, 0.31f);
                braceMaterials[i].color = metal;
            }
        }
    }
}
