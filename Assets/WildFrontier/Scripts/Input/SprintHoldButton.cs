using UnityEngine;
using UnityEngine.EventSystems;

namespace WildFrontier.InputSystem
{
    public sealed class SprintHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private PlayerMobileInputAdapter inputAdapter;

        public void OnPointerDown(PointerEventData eventData) => inputAdapter?.SetSprintHeld(true);
        public void OnPointerUp(PointerEventData eventData) => inputAdapter?.SetSprintHeld(false);
        public void OnPointerExit(PointerEventData eventData) => inputAdapter?.SetSprintHeld(false);

        private void OnDisable() => inputAdapter?.SetSprintHeld(false);
    }
}
