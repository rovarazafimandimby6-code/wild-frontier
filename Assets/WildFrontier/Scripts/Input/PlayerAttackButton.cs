using UnityEngine;
using UnityEngine.EventSystems;
using WildFrontier.Combat;

namespace WildFrontier.InputSystem
{
    public sealed class PlayerAttackButton : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private PlayerCombatController combatController;

        public void SetController(PlayerCombatController controller)
        {
            combatController = controller;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (combatController != null)
                combatController.TryAttack();
        }
    }
}
