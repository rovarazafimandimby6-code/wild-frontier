using UnityEngine;
using UnityEngine.EventSystems;

namespace WildFrontier.InputSystem
{
    public sealed class MobileLookArea : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private Vector2 previousPosition;
        private Vector2 lookDelta;

        public Vector2 ConsumeLookDelta()
        {
            Vector2 result = lookDelta;
            lookDelta = Vector2.zero;
            return result;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            previousPosition = eventData.position;
            lookDelta = Vector2.zero;
        }

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 current = eventData.position;
            lookDelta += current - previousPosition;
            previousPosition = current;
        }

        public void OnPointerUp(PointerEventData eventData) => lookDelta = Vector2.zero;
    }
}