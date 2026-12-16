
using UnityEngine;
using UnityEngine.EventSystems;

public class MobileControls : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public enum ControlType
    {
        Joystick,
        CameraLook,
        RunButton
    }

    [Header("Configuration")]
    public ControlType controlType;

    [Header("Player")]
    public PlayerController player;

    [Header("Joystick")]
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;
    public float joystickRadius = 70f;

    private Vector2 joystickInput;
    private Vector2 lastPointerPosition;
    private bool running;

    public void OnPointerDown(PointerEventData eventData)
    {
        lastPointerPosition = eventData.position;

        if (controlType == ControlType.RunButton)
        {
            running = true;
            UpdateRun();
        }

        if (controlType == ControlType.Joystick)
            UpdateJoystick(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (controlType == ControlType.Joystick)
            UpdateJoystick(eventData);

        if (controlType == ControlType.CameraLook && player != null)
        {
            Vector2 delta =
                eventData.position - lastPointerPosition;

            player.SetLook(delta);
            lastPointerPosition = eventData.position;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (controlType == ControlType.Joystick)
        {
            joystickInput = Vector2.zero;

            if (joystickHandle != null)
                joystickHandle.anchoredPosition = Vector2.zero;

            if (player != null)
                player.SetMovement(Vector2.zero);
        }

        if (controlType == ControlType.RunButton)
        {
            running = false;
            UpdateRun();
        }
    }

    private void UpdateJoystick(PointerEventData eventData)
    {
        if (joystickBackground == null || player == null)
            return;

        Vector2 localPosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground,
            eventData.position,
            eventData.pressEventCamera,
            out localPosition
        );

        joystickInput = Vector2.ClampMagnitude(
            localPosition / joystickRadius,
            1f
        );

        if (joystickHandle != null)
            joystickHandle.anchoredPosition =
                joystickInput * joystickRadius;

        player.SetMovement(joystickInput);
    }

    private void UpdateRun()
    {
        if (player != null)
            player.SetRunning(running);
    }

    public void Jump()
    {
        if (player != null)
            player.Jump();
    }
}
