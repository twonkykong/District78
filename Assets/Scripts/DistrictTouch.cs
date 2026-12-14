using UnityEngine;
using UnityEngine.EventSystems;

namespace District78
{
    public sealed class DistrictTouch : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler, IEndDragHandler
    {
        public bool cameraPad;
        public RectTransform knob;
        public Vector2 Value { get; private set; }
        Vector2 delta;
        int finger = int.MinValue;
        Vector2 previous;
        public Vector2 ConsumeLook() { Vector2 v = delta; delta = Vector2.zero; return v; }
        public void OnPointerDown(PointerEventData e)
        {
            if (finger != int.MinValue) return;
            finger = e.pointerId; previous = e.position;
            if (!cameraPad) OnDrag(e);
        }
        public void OnDrag(PointerEventData e)
        {
            if (finger != e.pointerId) return;
            if (cameraPad) { delta += (e.position - previous) * (1080f / Mathf.Max(1f, Screen.height)); previous = e.position; return; }
            var rect = (RectTransform)transform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, e.position, e.pressEventCamera, out Vector2 p)) return;
            p -= rect.rect.center;
            float radius = Mathf.Min(rect.rect.width, rect.rect.height) * .35f;
            Vector2 raw = Vector2.ClampMagnitude(p / Mathf.Max(1, radius), 1);
            Value = raw.magnitude < .12f ? Vector2.zero : raw.normalized * Mathf.InverseLerp(.12f, 1f, raw.magnitude);
            if (knob) knob.anchoredPosition = Value * radius;
        }
        public void OnPointerUp(PointerEventData e) { if (finger == e.pointerId) ResetPad(); }
        public void OnEndDrag(PointerEventData e) { if (finger == e.pointerId) ResetPad(); }
        public void ClearInput() => ResetPad();
        void OnDisable() => ResetPad();
        void ResetPad() { finger = int.MinValue; Value = delta = Vector2.zero; if (knob) knob.anchoredPosition = Vector2.zero; }
    }
}
