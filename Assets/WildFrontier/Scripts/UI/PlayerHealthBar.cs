using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Combat;

namespace WildFrontier.UI
{
    public sealed class PlayerHealthBar : MonoBehaviour
    {
        [SerializeField] private HealthComponent playerHealth;
        [SerializeField] private Image fillImage;

        public void Initialize(HealthComponent health, Image fill)
        {
            playerHealth = health;
            fillImage = fill;
            Subscribe();
            Refresh(playerHealth != null ? playerHealth.CurrentHealth : 0f,
                playerHealth != null ? playerHealth.MaxHealth : 1f);
        }

        private void OnEnable()
        {
            Subscribe();
            if (playerHealth != null)
                Refresh(playerHealth.CurrentHealth, playerHealth.MaxHealth);
        }

        private void OnDisable()
        {
            if (playerHealth != null)
                playerHealth.HealthChanged -= Refresh;
        }

        private void Subscribe()
        {
            if (playerHealth == null) return;
            playerHealth.HealthChanged -= Refresh;
            playerHealth.HealthChanged += Refresh;
        }

        private void Refresh(float current, float maximum)
        {
            if (fillImage == null) return;
            fillImage.fillAmount = maximum > 0f ? Mathf.Clamp01(current / maximum) : 0f;
        }
    }
}
