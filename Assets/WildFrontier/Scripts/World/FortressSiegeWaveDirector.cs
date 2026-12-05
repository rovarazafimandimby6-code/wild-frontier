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
        [SerializeField, Range(1, 10)] private int maximumActiveEnemies = 10;
        [SerializeField, Min(5f)] private float firstWaveDelay = 22f;
        [SerializeField, Min(5f)] private float restBetweenWaves = 28f;

        private readonly List<BasicEnemyAI> spawnedEnemies = new List<BasicEnemyAI>(10);
        private int waveNumber;
        private float nextWaveTime;
        private bool started;

        public void Configure(Vector3 center, float radius, int enemyCap,
            float initialDelay, float waveRest)
        {
            fortressCenter = center;
            spawnRadius = Mathf.Max(8f, radius);
            maximumActiveEnemies = Mathf.Clamp(enemyCap, 1, 10);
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
            if (Time.time < nextWaveTime) return;

            int alive = spawnedEnemies.Count;
            if (alive >= maximumActiveEnemies)
            {
                nextWaveTime = Time.time + 8f;
                return;
            }

            // A new wave begins only after the previous spawned group is cleared.
            if (alive > 0)
            {
                nextWaveTime = Time.time + 8f;
                return;
            }

            waveNumber++;
            int desiredCount = Mathf.Min(maximumActiveEnemies,
                Mathf.Min(2 + waveNumber, 4));
            for (int i = 0; i < desiredCount && spawnedEnemies.Count < maximumActiveEnemies; i++)
            {
                BasicEnemyAI enemy = SpawnSiegeEnemy(i, desiredCount);
                if (enemy != null) spawnedEnemies.Add(enemy);
            }

            nextWaveTime = Time.time + restBetweenWaves;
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
            float angle = (Mathf.PI * 2f * index / Mathf.Max(1, count)) +
                Random.Range(-0.22f, 0.22f);
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
            Vector3 position = fortressCenter + direction * Random.Range(spawnRadius - 2f, spawnRadius + 2f);
            position.y = 0f;

            GameObject enemy = new GameObject("Siege Wave " + waveNumber + " - Raider");
            enemy.transform.position = position;

            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Raider Body";
            body.transform.SetParent(enemy.transform, false);
            body.transform.localPosition = Vector3.up;
            body.transform.localScale = new Vector3(0.82f, 1f, 0.82f);
            Collider bodyCollider = body.GetComponent<Collider>();
            if (bodyCollider != null) Destroy(bodyCollider);
            Renderer renderer = body.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material material = new Material(Shader.Find("Standard"));
                material.color = waveNumber % 3 == 0
                    ? new Color(0.24f, 0.17f, 0.19f)
                    : new Color(0.48f, 0.20f, 0.12f);
                renderer.sharedMaterial = material;
            }

            CharacterController controller = enemy.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.38f;
            controller.center = Vector3.up;
            controller.slopeLimit = 45f;
            controller.stepOffset = 0.3f;

            HealthComponent health = enemy.AddComponent<HealthComponent>();
            float healthValue = 75f + Mathf.Min(waveNumber, 5) * 8f;
            health.SetMaxHealth(healthValue);

            BasicEnemyAI ai = enemy.AddComponent<BasicEnemyAI>();
            bool heavy = waveNumber >= 3 && index == count - 1;
            ai.Configure(38f, 1.35f, heavy ? 2.35f : 2.8f,
                heavy ? 19f : 12f, heavy ? 2.1f : 1.45f,
                heavy ? 2.15f : 1.65f, 2f, 135f,
                heavy ? BasicEnemyAI.CombatStyle.Heavy : BasicEnemyAI.CombatStyle.Balanced,
                heavy ? 0.55f : 0.18f);
            return ai;
        }
    }
}
