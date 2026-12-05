using System.Collections.Generic;
using UnityEngine;
using WildFrontier.Enemies;
using WildFrontier.Combat;

namespace WildFrontier.World
{
    /// <summary>Lightweight, capped siege waves for the first playable area.</summary>
    public sealed class FortressSiegeWaveDirector : MonoBehaviour
    {
        [SerializeField] private Vector3 fortressCenter = new Vector3(0f, 0f, 38f);
        [SerializeField, Min(8f)] private float spawnRadius = 27f;
        [SerializeField, Range(1, 16)] private int maximumActiveEnemies = 16;
        [SerializeField, Min(5f)] private float firstWaveDelay = 22f;
        [SerializeField, Min(5f)] private float restBetweenWaves = 28f;

        private static Material scoutMaterial;
        private static Material raiderMaterial;
        private static Material bruteMaterial;

        private readonly List<BasicEnemyAI> spawnedEnemies = new List<BasicEnemyAI>(16);
        private int waveNumber;
        private float nextWaveTime;
        private bool started;
        private bool waitingForWaveClear;

        public int CurrentWave { get { return waveNumber; } }
        public int ActiveWaveEnemyCount
        {
            get
            {
                PruneDeadEnemies();
                return spawnedEnemies.Count;
            }
        }
        public int TotalActiveEnemyCount { get { return BasicEnemyAI.GetActiveAliveCount(); } }
        public bool IsNextWaveImminent
        {
            get
            {
                PruneDeadEnemies();
                return !waitingForWaveClear && spawnedEnemies.Count == 0 &&
                    nextWaveTime > Time.time && nextWaveTime - Time.time <= 6f;
            }
        }

        public void Configure(Vector3 center, float radius, int enemyCap,
            float initialDelay, float waveRest)
        {
            fortressCenter = center;
            spawnRadius = Mathf.Max(8f, radius);
            maximumActiveEnemies = Mathf.Clamp(enemyCap, 1, 16);
            firstWaveDelay = Mathf.Max(5f, initialDelay);
            restBetweenWaves = Mathf.Max(5f, waveRest);
            nextWaveTime = Time.time + firstWaveDelay;
            started = true;
        }

        private void Start()
        {
            if (!started)
                nextWaveTime = Time.time + firstWaveDelay;
        }

        private void Update()
        {
            PruneDeadEnemies();

            // The inter-wave rest starts only after every enemy in the previous wave is defeated.
            if (waitingForWaveClear && spawnedEnemies.Count == 0)
            {
                waitingForWaveClear = false;
                FortressBattleLedger.RecordWaveCleared();
                // Small salvage cache rewards successful defence without flooding the economy.
                FortressDefenseManager.Add(FortressMaterial.Timber, 2 + Mathf.Min(waveNumber, 3));
                FortressDefenseManager.Add(FortressMaterial.Stone, 1);
                FortressDefenseManager.Add(FortressMaterial.ScrapMetal, 1);
                if (waveNumber % 3 == 0)
                    FortressDefenseManager.Add(FortressMaterial.Components, 1);
                nextWaveTime = Time.time + restBetweenWaves;
            }
            if (waitingForWaveClear || Time.time < nextWaveTime) return;

            int activeTotal = BasicEnemyAI.GetActiveAliveCount();
            if (activeTotal >= maximumActiveEnemies)
            {
                nextWaveTime = Time.time + 8f;
                return;
            }

            waveNumber++;
            int desiredCount = Mathf.Min(6, 3 + waveNumber);
            int availableSlots = Mathf.Max(0, maximumActiveEnemies - activeTotal);
            int spawnCount = Mathf.Min(desiredCount, availableSlots);
            for (int i = 0; i < spawnCount; i++)
            {
                BasicEnemyAI enemy = SpawnSiegeEnemy(i, spawnCount);
                if (enemy != null) spawnedEnemies.Add(enemy);
            }

            if (spawnCount == 0)
            {
                nextWaveTime = Time.time + 8f;
                return;
            }

            if (spawnCount > 0)
            {
                waitingForWaveClear = true;
                nextWaveTime = float.PositiveInfinity;
            }
            else
            {
                nextWaveTime = Time.time + 8f;
            }
        }

        private void PruneDeadEnemies()
        {
            for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
            {
                BasicEnemyAI enemy = spawnedEnemies[i];
                if (enemy == null || !enemy.isActiveAndEnabled)
                    spawnedEnemies.RemoveAt(i);
            }
        }

        private BasicEnemyAI SpawnSiegeEnemy(int index, int count)
        {
            // Role distribution: a scout probes the perimeter, raiders pressure defenses,
            // and a brute joins from wave three onward.
            bool brute = waveNumber >= 3 && index == count - 1;
            bool scout = !brute && index == 0;
            string roleName = brute ? "Brute" : scout ? "Scout" : "Raider";

            float angle = (Mathf.PI * 2f * index / Mathf.Max(1, count)) +
                Random.Range(-0.22f, 0.22f);
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            Vector3 position = fortressCenter + direction * Random.Range(spawnRadius - 2f, spawnRadius + 2f);
            position.y = 0f;

            GameObject enemy = new GameObject("Siege Wave " + waveNumber + " - " + roleName);
            enemy.transform.position = position;

            Color roleColor = brute ? new Color(0.19f, 0.12f, 0.13f) :
                scout ? new Color(0.24f, 0.31f, 0.22f) :
                new Color(0.48f, 0.20f, 0.12f);
            Material roleMaterial = GetRoleMaterial(brute, scout, roleColor);

            CreateVisualPart(enemy.transform, PrimitiveType.Capsule, "Torso",
                new Vector3(0f, 1.02f, 0f),
                brute ? new Vector3(1.08f, 1.12f, 0.9f) :
                scout ? new Vector3(0.68f, 0.92f, 0.68f) :
                new Vector3(0.82f, 1f, 0.82f), roleMaterial);
            CreateVisualPart(enemy.transform, PrimitiveType.Sphere, "Head",
                new Vector3(0f, 2.05f, 0f),
                brute ? new Vector3(0.62f, 0.62f, 0.62f) :
                new Vector3(0.42f, 0.42f, 0.42f), roleMaterial);
            if (brute)
            {
                CreateVisualPart(enemy.transform, PrimitiveType.Cube, "Shoulder Armor",
                    new Vector3(0f, 1.72f, 0f), new Vector3(1.45f, 0.34f, 0.82f), roleMaterial);
            }
            else if (scout)
            {
                CreateVisualPart(enemy.transform, PrimitiveType.Cube, "Scout Pack",
                    new Vector3(0f, 1.15f, -0.43f), new Vector3(0.42f, 0.58f, 0.24f), roleMaterial);
            }

            CharacterController controller = enemy.AddComponent<CharacterController>();
            controller.height = brute ? 2.35f : 2f;
            controller.radius = brute ? 0.48f : scout ? 0.32f : 0.38f;
            controller.center = Vector3.up * (controller.height * 0.5f);
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            HealthComponent health = enemy.AddComponent<HealthComponent>();
            float waveBonus = Mathf.Min(waveNumber, 5) * 8f;
            health.SetMaxHealth((brute ? 145f : scout ? 52f : 85f) + waveBonus);

            BasicEnemyAI ai = enemy.AddComponent<BasicEnemyAI>();
            float speed = brute ? 2.05f : scout ? 3.35f : 2.8f;
            float damage = brute ? 23f : scout ? 8f : 12f;
            damage *= 1f + Mathf.Min(Mathf.Max(0, waveNumber - 1), 5) * 0.06f;
            float cooldown = brute ? 2.25f : scout ? 1.05f : 1.45f;
            float range = brute ? 2.25f : scout ? 1.45f : 1.65f;
            float windup = brute ? 0.72f : scout ? 0.08f : 0.18f;
            BasicEnemyAI.CombatStyle style = brute ? BasicEnemyAI.CombatStyle.Heavy :
                scout ? BasicEnemyAI.CombatStyle.Agile : BasicEnemyAI.CombatStyle.Balanced;
            ai.Configure(scout ? 42f : 38f, scout ? 1.8f : 1.35f, speed,
                damage, cooldown, range, scout ? 3.5f : 2f, 180f, style, windup);
            ai.SetSiegeRole(brute ? BasicEnemyAI.SiegeRole.Brute :
                scout ? BasicEnemyAI.SiegeRole.Scout : BasicEnemyAI.SiegeRole.Raider);
            return ai;
        }

        private static Material GetRoleMaterial(bool brute, bool scout, Color color)
        {
            if (brute)
            {
                if (bruteMaterial == null) bruteMaterial = CreateRoleMaterial(color);
                return bruteMaterial;
            }
            if (scout)
            {
                if (scoutMaterial == null) scoutMaterial = CreateRoleMaterial(color);
                return scoutMaterial;
            }
            if (raiderMaterial == null) raiderMaterial = CreateRoleMaterial(color);
            return raiderMaterial;
        }

        private static Material CreateRoleMaterial(Color color)
        {
            Material material = new Material(Shader.Find("Standard"));
            material.color = color;
            return material;
        }

        private static void CreateVisualPart(Transform parent, PrimitiveType type, string partName,
            Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            Collider partCollider = part.GetComponent<Collider>();
            if (partCollider != null) Destroy(partCollider);
            Renderer partRenderer = part.GetComponent<Renderer>();
            if (partRenderer != null) partRenderer.sharedMaterial = material;
        }
    }
}
