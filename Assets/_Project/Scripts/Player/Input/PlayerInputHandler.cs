using UnityEngine;
using UnityEngine.InputSystem;
using Utilities.Screen;
public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    private Vector2 mouseWorldPos;
    private InputAction m_fireAction;

    public Vector2 MouseWorldPos { get => mouseWorldPos; }

    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }
    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    private void Awake()
    {
        m_fireAction = inputActions.FindActionMap("Player").FindAction("Fire");
    }

    public void Init(Player player)
    {
        // Currently no initialization needed, but method kept for consistency
    }

    public void Tick()
    {
        mouseWorldPos = Utils.GetMouseWorldPosition();
    }

    public bool IsFirePressed()
    {
        return m_fireAction.WasPressedThisFrame();
    }
}