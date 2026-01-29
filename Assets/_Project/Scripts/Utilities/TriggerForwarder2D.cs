using UnityEngine;

public class TriggerForwarder2D : MonoBehaviour
{
    public delegate void TriggerEnter2DHandler(Collider2D collider);
    public event TriggerEnter2DHandler OnTriggerEnter2DEvent;

    public delegate void TriggerExit2DHandler(Collider2D collider);
    public event TriggerExit2DHandler OnTriggerExit2DEvent;

    public bool IsOnTrigger { get; private set; }

    private void OnTriggerEnter2D(Collider2D collider)
    {
        OnTriggerEnter2DEvent?.Invoke(collider);
        IsOnTrigger = true;
    }

    private void OnTriggerExit2D(Collider2D collider)
    {
        OnTriggerExit2DEvent?.Invoke(collider);
        IsOnTrigger = false;
    }
}
