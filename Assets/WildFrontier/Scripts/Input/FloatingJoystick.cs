using UnityEngine;
using UnityEngine.EventSystems;

namespace WildFrontier.InputSystem
{
    public sealed class FloatingJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform background;
        [SerializeField] private RectTransform handle;
        [SerializeField, Range(0.1f, 1f)] private float handleRange = 0.65f;
        [SerializeField] private bool floatingOrigin = true;

        public Vector2 Value { get; private set; }
        public bool IsPressed { get; private set; }

        private Vector2 originalPosition;
        private Vector2 originalBackgroundPosition;

        private void Awake()
        {
            if (background == null) background = transform as RectTransform;
            if (handle != null) originalPosition = handle.anchoredPosition;
            if (background != null) originalBackgroundPosition = background.anchoredPosition;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            IsPressed = true;
            if (background == null || handle == null) return;

            if (floatingOrigin &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    background.parent as RectTransform, eventData.position,
                    eventData.pressEventCamera, out Vector2 localPoint))
            {
                background.anchoredPosition = localPoint;
            }
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (background == null || handle == null) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                background, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
                return;

            Vector2 radius = background.rect.size * 0.5f;
            if (radius.x <= 0f || radius.y <= 0f) return;

            Vector2 normalized = new Vector2(localPoint.x / radius.x, localPoint.y / radius.y);
            Value = Vector2.ClampMagnitude(normalized, 1f);
            handle.anchoredPosition = new Vector2(
                Value.x * radius.x * handleRange,
                Value.y * radius.y * handleRange);
        }

        public void OnPointerUp(PointerEventData eventData) => ResetInput();

        private void OnDisable() => ResetInput();

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus) ResetInput();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused) ResetInput();
        }

        private void ResetInput()
        {
            IsPressed = false;
            Value = Vector2.zero;
            if (handle != null) handle.anchoredPosition = originalPosition;
            if (background != null) background.anchoredPosition = originalBackgroundPosition;
        }
    }
}
