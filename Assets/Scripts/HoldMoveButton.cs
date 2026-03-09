using UnityEngine;
using UnityEngine.EventSystems;

public class HoldMoveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public PlayerMovement player;
    public Vector2 direction;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player != null)
            player.SetJoystickInput(direction);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player != null)
            player.SetJoystickInput(Vector2.zero);
    }
}