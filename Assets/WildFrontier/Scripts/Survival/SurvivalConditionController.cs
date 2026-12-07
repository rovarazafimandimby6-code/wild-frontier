using UnityEngine;
using WildFrontier.Player;

namespace WildFrontier.Survival
{
    /// <summary>
    /// Tracks accumulated fatigue separately from sprint stamina.
    /// Rest recovery is deliberately exposed as an interaction point for future shelter/camp systems.
    /// </summary>
    [RequireComponent(typeof(ThirdPersonPlayerMotor))]
    public sealed class SurvivalConditionController : MonoBehaviour
    {
        [SerializeField, Range(0f, 100f)] private float fatigue;
        [SerializeField, Min(0f)] private float movementFatiguePerMinute = 2.4f;
        [SerializeField, Min(0f)] private float idleRecoveryPerMinute = 0.45f;
        [SerializeField, Min(0f)] private float shelterRecoveryPerMinute = 8f;
        [SerializeField, Range(0f, 1f)] private float tiredSpeedPenalty = 0.12f;
        [SerializeField, Range(0f, 1f)] private float exhaustedSpeedPenalty = 0.28f;
        [SerializeField, Range(0.5f, 1f)] private float trailBootsFatigueMultiplier = 0.88f;
        [SerializeField, Range(1f, 4f)] private float sprintFatigueMultiplier = 2.1f;

        private const string SaveKey = "WildFrontier.V1.Condition.Fatigue";
        private ThirdPersonPlayerMotor motor;
        private bool resting;
        private bool trailBootsEquipped;
        private float saveTimer;

        public float Fatigue => fatigue;
        public bool IsExhausted => fatigue >= 90f;
        public bool IsResting => resting;

        private void Awake()
        {
            motor = GetComponent<ThirdPersonPlayerMotor>();
            fatigue = Mathf.Clamp(PlayerPrefs.GetFloat(SaveKey, fatigue), 0f, 100f);
            RefreshMovement();
        }

        private void Update()
        {
            float delta = Time.deltaTime;
            if (delta <= 0f) return;

            bool moving = motor != null && motor.IsMoving;
            bool sprinting = motor != null && motor.IsSprinting;
            if (resting)
                fatigue = Mathf.Max(0f, fatigue - shelterRecoveryPerMinute * delta / 60f);
            else if (moving)
                fatigue = Mathf.Min(100f, fatigue + movementFatiguePerMinute *
                    (trailBootsEquipped ? trailBootsFatigueMultiplier : 1f) *
                    (sprinting ? sprintFatigueMultiplier : 1f) * delta / 60f);
            else
                fatigue = Mathf.Max(0f, fatigue - idleRecoveryPerMinute * delta / 60f);

            RefreshMovement();
            saveTimer += delta;
            if (saveTimer >= 5f)
            {
                saveTimer = 0f;
                Save();
            }
        }

        /// <summary>Called by a future validated campfire/shelter interaction.</summary>
        public void SetResting(bool value)
        {
            resting = value;
            if (value && motor != null)
                motor.SetMoveInput(Vector2.zero);
        }

        public void SetTrailBootsEquipped(bool value)
        {
            trailBootsEquipped = value;
        }

        private void RefreshMovement()
        {
            if (motor == null) return;
            float multiplier = fatigue >= 90f
                ? 1f - exhaustedSpeedPenalty
                : fatigue >= 65f
                    ? 1f - tiredSpeedPenalty
                    : 1f;
            motor.SetSurvivalSpeedMultiplier(multiplier);
        }

        private void Save()
        {
            PlayerPrefs.SetFloat(SaveKey, fatigue);
            PlayerPrefs.Save();
        }

        private void OnDisable()
        {
            Save();
            if (motor != null) motor.SetSurvivalSpeedMultiplier(1f);
        }
    }
}