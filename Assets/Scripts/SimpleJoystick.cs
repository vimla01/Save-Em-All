using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleJoystick : MonoBehaviour, IDragHandler, IPointerUpHandler
{
    public PlayerMovement player;

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 dir = new Vector2(eventData.delta.x, eventData.delta.y).normalized;

        if (player != null)
            player.SetJoystickInput(dir);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player != null)
            player.SetJoystickInput(Vector2.zero);
    }
}