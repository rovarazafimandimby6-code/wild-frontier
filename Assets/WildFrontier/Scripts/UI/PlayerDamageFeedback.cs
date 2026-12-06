using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Combat;

namespace WildFrontier.UI
{
    /// <summary>Brief red hit feedback and a subtle pulse while health is critical.</summary>
    public sealed class PlayerDamageFeedback : MonoBehaviour
    {
        [SerializeField] private HealthComponent playerHealth;
        [SerializeField] private Image overlayImage;
        [SerializeField, Min(0.05f)] private float flashDuration = 0.24f;
        [SerializeField, Range(0f, 0.6f)] private float hitFlashAlpha = 0.24f;
        [SerializeField, Range(0f, 0.2f)] private float criticalPulseAlpha = 0.055f;
        [SerializeField, Range(0.05f, 0.8f)] private float criticalHealthThreshold = 0.25f;

        private float previousHealth;
        private float flashRemaining;

        public void Initialize(HealthComponent health, Image image)
        {
            playerHealth = health;
            overlayImage = image;
            previousHealth = playerHealth != null ? playerHealth.CurrentHealth : 0f;
            Subscribe();
            RefreshVisual();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            if (playerHealth != null) playerHealth.HealthChanged -= OnHealthChanged;
            if (overlayImage != null)
            {
                Color color = overlayImage.color;
                color.a = 0f;
                overlayImage.color = color;
            }
        }

        private void Subscribe()
        {
            if (playerHealth == null) return;
            playerHealth.HealthChanged -= OnHealthChanged;
            playerHealth.HealthChanged += OnHealthChanged;
        }

        private void OnHealthChanged(float current, float maximum)
        {
            if (current < previousHealth)
                flashRemaining = flashDuration;
            previousHealth = current;
        }

        private void Update()
        {
            if (flashRemaining > 0f)
                flashRemaining = Mathf.Max(0f, flashRemaining - Time.unscaledDeltaTime);
            RefreshVisual();
        }

        private void RefreshVisual()
        {
            if (playerHealth == null || overlayImage == null) return;
            float ratio = playerHealth.MaxHealth > 0f
                ? Mathf.Clamp01(playerHealth.CurrentHealth / playerHealth.MaxHealth) : 0f;
            float alpha = 0f;
            if (flashRemaining > 0f)
                alpha = hitFlashAlpha * (flashRemaining / flashDuration);
            else if (playerHealth.IsAlive && ratio <= criticalHealthThreshold)
                alpha = criticalPulseAlpha * (0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 3.4f));

            Color color = overlayImage.color;
            color.a = Mathf.Clamp01(alpha);
            overlayImage.color = color;
        }
    }
}