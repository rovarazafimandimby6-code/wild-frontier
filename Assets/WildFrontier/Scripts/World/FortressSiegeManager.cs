using UnityEngine;
using WildFrontier.Combat;
using WildFrontier.Enemies;

namespace WildFrontier.World
{
    /// <summary>
    /// Lightweight perimeter alarm. Scans at a fixed interval and flashes the
    /// fortress beacon while a living hostile is inside the protected radius.
    /// </summary>
    public sealed class FortressSiegeManager : MonoBehaviour
    {
        public static bool IsUnderAttack { get; private set; }
        public static Transform CurrentThreat { get; private set; }

        [SerializeField, Min(1f)] private float perimeterRadius = 32f;
        [SerializeField, Min(0.1f)] private float scanInterval = 0.45f;
        [SerializeField, Min(0f)] private float alarmHoldDuration = 4f;
        [SerializeField, Min(0.05f)] private float flashInterval = 0.35f;

        private static Material reserveGuardMaterial;
        private Light alarmLight;
        private Vector3 fortressCenter;
        private float nextScanTime;
        private float alarmRemaining;
        private float nextFlashTime;
        private bool configured;
        private bool reserveReinforcementsDeployed;

        public static Vector3 ShelterPosition { get; private set; } = new Vector3(-1f, 0f, 37f);
        public static Vector3 SecondaryShelterPosition { get; private set; } = new Vector3(9f, 0f, 42f);

        public void Configure(Light beacon, Vector3 center, float radius, Vector3 shelterPosition, Vector3 secondaryShelterPosition = default(Vector3))
        {
            ShelterPosition = shelterPosition;
            SecondaryShelterPosition = secondaryShelterPosition == default(Vector3)
                ? shelterPosition + new Vector3(10f, 0f, 4f) : secondaryShelterPosition;
            alarmLight = beacon;
            fortressCenter = center;
            perimeterRadius = Mathf.Max(1f, radius);
            configured = true;
            IsUnderAttack = false;
            CurrentThreat = null;
            alarmRemaining = 0f;
            if (alarmLight != null) alarmLight.enabled = false;
        }

        private void Update()
        {
            if (!configured) return;

            if (Time.time >= nextScanTime)
            {
                nextScanTime = Time.time + scanInterval;
                BasicEnemyAI threat = BasicEnemyAI.FindNearestAlive(fortressCenter, perimeterRadius);
                if (threat != null)
                {
                    CurrentThreat = threat.transform;
                    alarmRemaining = alarmHoldDuration;
                    if (!IsUnderAttack)
                    {
                        BasicEnemyAI.AlertNearbyEnemies(fortressCenter, perimeterRadius * 1.5f);
                        DeployReserveReinforcements();
                    }
                    IsUnderAttack = true;
                }
                else
                {
                    if (CurrentThreat == null || !CurrentThreat.gameObject.activeInHierarchy)
                        CurrentThreat = null;
                }
            }

            if (alarmRemaining > 0f)
                alarmRemaining -= Time.deltaTime;

            if (alarmRemaining <= 0f)
            {
                IsUnderAttack = false;
                CurrentThreat = null;
                if (alarmLight != null) alarmLight.enabled = false;
                return;
            }

            if (alarmLight != null && Time.time >= nextFlashTime)
            {
                nextFlashTime = Time.time + flashInterval;
                alarmLight.enabled = !alarmLight.enabled;
            }
        }

        private void DeployReserveReinforcements()
        {
            if (reserveReinforcementsDeployed) return;
            reserveReinforcementsDeployed = true;
            Vector3 shelter = ShelterPosition;
            for (int i = 0; i < 2; i++)
            {
                GameObject reserve = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                reserve.name = "Fortress Reserve Guard " + (i + 1);
                Vector3 guardPosition = shelter + new Vector3(i == 0 ? -1.4f : 1.4f, 30f, -1.2f);
                RaycastHit[] groundHits = Physics.RaycastAll(guardPosition, Vector3.down,
                    60f, ~0, QueryTriggerInteraction.Ignore);
                bool foundTerrain = false;
                for (int hitIndex = 0; hitIndex < groundHits.Length; hitIndex++)
                {
                    if (groundHits[hitIndex].collider == null ||
                        groundHits[hitIndex].collider.gameObject.name != "Expanded Wilderness Terrain - 300m")
                        continue;
                    guardPosition.y = groundHits[hitIndex].point.y;
                    foundTerrain = true;
                    break;
                }
                if (!foundTerrain) guardPosition.y = shelter.y;
                reserve.transform.position = guardPosition;
                reserve.transform.localScale = new Vector3(0.82f, 1f, 0.82f);
                Renderer body = reserve.GetComponent<Renderer>();
                if (body != null)
                {
                    if (reserveGuardMaterial == null)
                    {
                        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                        if (shader == null) shader = Shader.Find("Standard");
                        if (shader == null) shader = Shader.Find("Unlit/Color");
                        if (shader != null)
                        {
                            reserveGuardMaterial = new Material(shader);
                            reserveGuardMaterial.color = new Color(0.24f, 0.29f, 0.22f);
                        }
                    }
                    if (reserveGuardMaterial != null)
                        body.sharedMaterial = reserveGuardMaterial;
                }
                HealthComponent reserveHealth = reserve.AddComponent<HealthComponent>();
                reserveHealth.SetMaxHealth(90f);
                FortressGuardPatrol patrol = reserve.AddComponent<FortressGuardPatrol>();
                patrol.Configure(1.8f, 0.9f, true);
            }
        }

        private void OnDisable()
        {
            IsUnderAttack = false;
            CurrentThreat = null;
            if (alarmLight != null) alarmLight.enabled = false;
        }

        private void OnDestroy()
        {
            IsUnderAttack = false;
            CurrentThreat = null;
        }
    }
}