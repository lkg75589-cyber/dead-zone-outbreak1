using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MobileTouchSurface : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public enum SurfaceMode { MoveJoystick, LookDrag }

    [SerializeField] private SurfaceMode mode;
    [SerializeField, Min(20f)] private float joystickRadius = 90f;
    [SerializeField] private float lookSensitivity = 0.12f;

    private int activePointerId = int.MinValue;
    private Vector2 origin;
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = transform as RectTransform;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (activePointerId != int.MinValue)
            return;

        activePointerId = eventData.pointerId;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, eventData.position, eventData.pressEventCamera, out origin);
        UpdateInput(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerId == activePointerId)
            UpdateInput(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId)
            return;

        if (mode == SurfaceMode.MoveJoystick)
            MobileInputState.Move = Vector2.zero;

        activePointerId = int.MinValue;
    }

    private void UpdateInput(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rectTransform, eventData.position, eventData.pressEventCamera, out Vector2 current);

        Vector2 delta = current - origin;
        if (mode == SurfaceMode.MoveJoystick)
        {
            MobileInputState.Move = Vector2.ClampMagnitude(delta / joystickRadius, 1f);
        }
        else
        {
            MobileInputState.Look += delta * lookSensitivity;
            origin = current;
        }
    }

    private void OnDisable()
    {
        if (mode == SurfaceMode.MoveJoystick)
            MobileInputState.Move = Vector2.zero;
        else
            MobileInputState.ClearLook();
        activePointerId = int.MinValue;
    }
}
