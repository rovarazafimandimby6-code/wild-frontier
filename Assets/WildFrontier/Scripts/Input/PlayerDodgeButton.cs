using UnityEngine;
using UnityEngine.EventSystems;
using WildFrontier.Player;

namespace WildFrontier.InputSystem
{
    /// <summary>One-tap mobile binding for the short evasive dodge.</summary>
    public sealed class PlayerDodgeButton : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private SurvivorDodgeController dodgeController;

        public void SetController(SurvivorDodgeController controller)
        {
            dodgeController = controller;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (dodgeController != null)
                dodgeController.TryDodge();
        }
    }
}