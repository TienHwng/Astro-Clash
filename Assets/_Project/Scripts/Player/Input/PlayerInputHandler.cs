using UnityEngine;
using UnityEngine.InputSystem;
using Utilities.Screen;
public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionAsset inputActions;
    private InputAction shootAction;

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
        shootAction = inputActions.FindActionMap("Player").FindAction("Shoot");
    }

    public void Init(Player player)
    {
        // Currently no initialization needed, but method kept for consistency
    }

    // Public API
    public Vector2 MouseWorldPos { get; private set; }
    public bool ShootPressed { get; private set; }

    public void Tick()
    {
        MouseWorldPos = Utils.GetMouseWorldPosition();
        ShootPressed = shootAction.WasPressedThisFrame();
    }

    public void ClearFrameInput()
    {
        ShootPressed = false;
    }
}