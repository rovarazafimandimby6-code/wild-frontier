using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Player;

namespace WildFrontier.UI
{
    /// <summary>Displays the player's recoverable sprint stamina.</summary>
    public sealed class PlayerStaminaBar : MonoBehaviour
    {
        [SerializeField] private ThirdPersonPlayerMotor playerMotor;
        [SerializeField] private Image fillImage;

        public void Initialize(ThirdPersonPlayerMotor motor, Image fill)
        {
            playerMotor = motor;
            fillImage = fill;
            Refresh();
        }

        private void Update() { Refresh(); }

        private void Refresh()
        {
            if (playerMotor == null || fillImage == null) return;
            float fraction = playerMotor.StaminaFraction;
            fillImage.fillAmount = fraction;
            fillImage.color = fraction <= 0.28f
                ? new Color(0.82f, 0.28f, 0.16f, 1f)
                : fraction <= 0.55f
                    ? new Color(0.88f, 0.66f, 0.18f, 1f)
                    : new Color(0.22f, 0.62f, 0.82f, 1f);
        }
    }
}