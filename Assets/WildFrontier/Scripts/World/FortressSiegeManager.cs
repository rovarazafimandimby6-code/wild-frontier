using UnityEngine;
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

        private Light alarmLight;
        private Vector3 fortressCenter;
        private float nextScanTime;
        private float alarmRemaining;
        private float nextFlashTime;
        private bool configured;

        public static Vector3 ShelterPosition { get; private set; } = new Vector3(-8f, 0f, 39f);

        public void Configure(Light beacon, Vector3 center, float radius, Vector3 shelterPosition)
        {
            ShelterPosition = shelterPosition;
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
