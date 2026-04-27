using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class VirtualActionButton : MonoBehaviour
{
    [Header("Evento de presionar")]
    public UnityEvent OnButtonDown;

    [Header("Evento de al soltar")]
    public UnityEvent OnButtonup;

    private bool isPressed;

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
        OnButtonDown.Invoke();
    }

    private void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
        OnButtonup.Invoke();
    }

    public bool IsPressed()
    {
        return isPressed;
    }
}
