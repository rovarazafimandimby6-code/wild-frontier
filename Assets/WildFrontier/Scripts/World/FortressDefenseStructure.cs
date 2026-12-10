using System.Collections.Generic;
using UnityEngine;

namespace WildFrontier.World
{
    /// <summary>Damageable fortress obstacle that hostile creatures can attack.</summary>
    public sealed class FortressDefenseStructure : MonoBehaviour
    {
        public static readonly List<FortressDefenseStructure> ActiveStructures =
            new List<FortressDefenseStructure>();

        [SerializeField] private string structureId;
        [SerializeField] private string displayName;
        [SerializeField, Min(1f)] private float baseHealth = 180f;
        [SerializeField] private Renderer visualRenderer;
        [SerializeField] private Collider solidCollider;

        private float currentHealth;
        private float maximumHealth;
        private Material runtimeMaterial;
        private Color intactColor;
        private bool destroyed;
        private float flashTimer;
        private float nextHealthSaveTime;
        private bool healthDirty;
        private Vector3 originalLocalScale;

        public bool IsIntact { get { return !destroyed && currentHealth > 0f; } }
        public bool NeedsRepair { get { return destroyed || currentHealth < maximumHealth * 0.999f; } }
        public bool IsDestroyed { get { return destroyed; } }
        public float HealthFraction { get { return maximumHealth > 0f ? currentHealth / maximumHealth : 0f; } }
        public string DisplayName { get { return displayName; } }

        public void Configure(string id, string title, float health)
        {
            structureId = id;
            displayName = title;
            baseHealth = Mathf.Max(1f, health);
            originalLocalScale = transform.localScale;
            if (visualRenderer == null) visualRenderer = GetComponentInChildren<Renderer>();
            if (solidCollider == null) solidCollider = GetComponent<Collider>();
            if (visualRenderer != null)
            {
                runtimeMaterial = visualRenderer.material;
                intactColor = runtimeMaterial.color;
            }

            int level = FortressDefenseManager.GetUpgradeLevel(structureId);
            maximumHealth = baseHealth + level * baseHealth * 0.35f;
            currentHealth = PlayerPrefs.GetFloat(HealthKey, maximumHealth);
            if (float.IsNaN(currentHealth) || float.IsInfinity(currentHealth))
                currentHealth = maximumHealth;
            currentHealth = Mathf.Clamp(currentHealth, 0f, maximumHealth);
            if (currentHealth <= 0f) BreakStructure();
            else
            {
                if (currentHealth > maximumHealth) currentHealth = maximumHealth;
                destroyed = false;
                if (solidCollider != null) solidCollider.enabled = true;
            }
            ApplyUpgradeVisual(level);
            if (!destroyed) UpdateDamageVisual();
        }

        private string HealthKey { get { return "WildFrontier.V1.StructureHealth." + structureId; } }

        private void OnEnable()
        {
            if (!ActiveStructures.Contains(this)) ActiveStructures.Add(this);
        }

        private void OnDisable()
        {
            ActiveStructures.Remove(this);
            PersistHealth(true);
        }

        private void OnDestroy()
        {
            ActiveStructures.Remove(this);
            PersistHealth(true);
        }

        public static FortressDefenseStructure FindNearest(Vector3 position, float radius)
        {
            float best = radius * radius;
            FortressDefenseStructure result = null;
            for (int i = ActiveStructures.Count - 1; i >= 0; i--)
            {
                FortressDefenseStructure item = ActiveStructures[i];
                if (item == null || !item.isActiveAndEnabled)
                {
                    ActiveStructures.RemoveAt(i);
                    continue;
                }
                if (!item.IsIntact) continue;
                float distance = (item.transform.position - position).sqrMagnitude;
                if (distance < best) { best = distance; result = item; }
            }
            return result;
        }

        public static FortressDefenseStructure FindBestSiegeTarget(Vector3 position, float radius)
        {
            return FindBestSiegeTarget(position, radius, 0);
        }

        public static FortressDefenseStructure FindBestSiegeTarget(
            Vector3 position, float radius, int preferredSide)
        {
            float radiusSquared = radius * radius;
            float bestScore = float.MaxValue;
            FortressDefenseStructure result = null;
            FortressDefenseStructure fallback = null;
            float fallbackScore = float.MaxValue;

            for (int i = ActiveStructures.Count - 1; i >= 0; i--)
            {
                FortressDefenseStructure item = ActiveStructures[i];
                if (item == null || !item.isActiveAndEnabled)
                {
                    ActiveStructures.RemoveAt(i);
                    continue;
                }
                if (!item.IsIntact) continue;

                float distanceSquared = (item.transform.position - position).sqrMagnitude;
                if (distanceSquared > radiusSquared) continue;

                // Damaged defenses remain attractive; flankers prefer their assigned side.
                float damagePriority = (1f - item.HealthFraction) * radiusSquared * 0.65f;
                float score = distanceSquared - damagePriority;
                if (score < fallbackScore)
                {
                    fallbackScore = score;
                    fallback = item;
                }

                bool onPreferredSide = preferredSide == 0 ||
                    (preferredSide < 0 && item.transform.position.x < -2f) ||
                    (preferredSide > 0 && item.transform.position.x > 2f);
                if (!onPreferredSide) continue;

                if (score < bestScore)
                {
                    bestScore = score;
                    result = item;
                }
            }

            // If a flank has no reachable structure, do not leave the raider idle.
            return result != null ? result : fallback;
        }

        public static FortressDefenseStructure FindNearestRepairable(Vector3 position, float radius)
        {
            float best = radius * radius;
            FortressDefenseStructure result = null;
            for (int i = ActiveStructures.Count - 1; i >= 0; i--)
            {
                FortressDefenseStructure item = ActiveStructures[i];
                if (item == null || !item.isActiveAndEnabled)
                {
                    ActiveStructures.RemoveAt(i);
                    continue;
                }
                if (!item.NeedsRepair) continue;
                float distance = (item.transform.position - position).sqrMagnitude;
                if (distance < best) { best = distance; result = item; }
            }
            return result;
        }

        public bool TryUpgrade(out string message)
        {
            bool wasDestroyed = destroyed;
            if (!FortressDefenseManager.TryUpgrade(structureId, out message)) return false;
            maximumHealth = baseHealth + FortressDefenseManager.GetUpgradeLevel(structureId) * baseHealth * 0.35f;
            currentHealth = maximumHealth;
            PlayerPrefs.SetFloat(HealthKey, currentHealth);
            PlayerPrefs.Save();
            if (solidCollider != null) solidCollider.enabled = true;
            destroyed = false;
            ApplyUpgradeVisual(FortressDefenseManager.GetUpgradeLevel(structureId));
            if (wasDestroyed) message = "Structure reconstruite et renforcée. " + message;
            return true;
        }

        public bool TryRepair(out string message)
        {
            if (!NeedsRepair)
            {
                message = "Cette structure est déjà en bon état.";
                return false;
            }
            if (!FortressDefenseManager.TryRepair(structureId, out message)) return false;

            currentHealth = Mathf.Min(maximumHealth, currentHealth + maximumHealth * 0.35f);
            PlayerPrefs.SetFloat(HealthKey, currentHealth);
            PlayerPrefs.Save();
            destroyed = false;
            if (solidCollider != null) solidCollider.enabled = true;
            UpdateDamageVisual();
            message += " 35 % de la résistance maximale récupérée.";
            return true;
        }

        public void ApplyDamage(float damage)
        {
            Unity.Netcode.NetworkManager network = Unity.Netcode.NetworkManager.Singleton;
            if (network != null && network.IsListening) return;
            if (!IsIntact || damage <= 0f || float.IsNaN(damage) || float.IsInfinity(damage)) return;
            currentHealth = Mathf.Max(0f, currentHealth - damage);
            flashTimer = 0.12f;
            if (currentHealth <= 0f)
            {
                PersistHealth(true);
                FortressBattleLedger.RecordStructureDestroyed();
                SpawnRubble();
                BreakStructure();
            }
            else
            {
                MarkHealthDirty();
                UpdateDamageVisual();
            }
        }

        private void SpawnRubble()
        {
            Vector3 origin = visualRenderer != null ? visualRenderer.bounds.center : transform.position;
            for (int i = 0; i < 4; i++)
            {
                GameObject fragment = GameObject.CreatePrimitive(PrimitiveType.Cube);
                fragment.name = displayName + " rubble";
                fragment.transform.position = origin + Random.insideUnitSphere * 0.45f + Vector3.up * 0.35f;
                fragment.transform.rotation = Random.rotation;
                fragment.transform.localScale = new Vector3(
                    Random.Range(0.18f, 0.42f),
                    Random.Range(0.12f, 0.28f),
                    Random.Range(0.18f, 0.38f));
                Renderer fragmentRenderer = fragment.GetComponent<Renderer>();
                if (fragmentRenderer != null && runtimeMaterial != null)
                    fragmentRenderer.sharedMaterial = runtimeMaterial;
                Rigidbody body = fragment.AddComponent<Rigidbody>();
                body.mass = 4f;
                body.AddForce((Random.insideUnitSphere + Vector3.up).normalized * Random.Range(1.5f, 3.5f),
                    ForceMode.Impulse);
                Destroy(fragment, 14f);
            }
        }

        private void Update()
        {
            if (healthDirty && Time.unscaledTime >= nextHealthSaveTime)
                PersistHealth(false);

            if (runtimeMaterial == null || flashTimer <= 0f) return;
            flashTimer -= Time.deltaTime;
            runtimeMaterial.color = flashTimer > 0f
                ? new Color(0.9f, 0.22f, 0.12f, 1f)
                : DamagedColor();
        }

        private void MarkHealthDirty()
        {
            healthDirty = true;
            PersistHealth(false);
        }

        private void PersistHealth(bool force)
        {
            if (string.IsNullOrEmpty(structureId)) return;
            if (!healthDirty && !force) return;
            if (!force && Time.unscaledTime < nextHealthSaveTime) return;
            PlayerPrefs.SetFloat(HealthKey, currentHealth);
            PlayerPrefs.Save();
            healthDirty = false;
            nextHealthSaveTime = Time.unscaledTime + 2f;
        }

        private Color DamagedColor()
        {
            float damage = 1f - Mathf.Clamp01(HealthFraction);
            Color worn = Color.Lerp(intactColor, new Color(0.30f, 0.22f, 0.17f, 1f), damage * 0.78f);
            return Color.Lerp(worn, new Color(0.55f, 0.24f, 0.12f, 1f), damage * 0.18f);
        }

        private void UpdateDamageVisual()
        {
            if (runtimeMaterial != null && !destroyed)
                runtimeMaterial.color = DamagedColor();
        }

        private void BreakStructure()
        {
            destroyed = true;
            if (solidCollider != null) solidCollider.enabled = false;
            if (runtimeMaterial != null) runtimeMaterial.color = new Color(0.16f, 0.12f, 0.1f);
        }

        private void ApplyUpgradeVisual(int level)
        {
            if (transform == null) return;
            // Always derive scale from the authored size; never multiply an already-upgraded
            // scale, otherwise every scene reload would enlarge the structure again.
            transform.localScale = originalLocalScale * (1f + Mathf.Min(level, 3) * 0.035f);
            if (runtimeMaterial != null)
                runtimeMaterial.color = Color.Lerp(intactColor, new Color(0.28f, 0.32f, 0.34f), Mathf.Min(level, 3) * 0.12f);
        }
    }
}
