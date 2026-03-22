using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using Utilities.Screen;
public class ShipInputHandler : NetworkBehaviour {
	[SerializeField] private InputActionAsset inputActions;
	private InputAction shootAction;
	private InputAction dashAction;
	private InputAction triggerPowerUpAction;

	public override void OnNetworkSpawn() {
		if (IsOwner) inputActions.FindActionMap("Player").Enable();
	}

	public override void OnNetworkDespawn() {
		if (IsOwner) inputActions.FindActionMap("Player").Disable();
	}

	private void Awake() {
		shootAction = inputActions.FindActionMap("Player").FindAction("Shoot");
		dashAction = inputActions.FindActionMap("Player").FindAction("Dash");
		triggerPowerUpAction = inputActions.FindActionMap("Player").FindAction("TriggerPowerUp");
	}

	public void Init(ShipController player) {
		// Currently no initialization needed, but method kept for consistency
	}

	// Public API
	public Vector2 MouseWorldPos { get; private set; }
	public bool ShootPressed { get; private set; }
	public bool DashPressed { get; private set; }
	public bool DashReleased { get; private set; }
	public bool TriggerPowerUpPressed { get; private set; }

	public void Tick() {
		MouseWorldPos = Utils.GetMouseWorldPosition();
		ShootPressed = shootAction.WasPressedThisFrame();
		DashPressed = dashAction.WasPressedThisFrame();
		DashReleased = dashAction.WasReleasedThisFrame();
		TriggerPowerUpPressed = triggerPowerUpAction.WasPressedThisFrame();
	}

	public void ClearFrameInput() {
		ShootPressed = false;
		DashPressed = false;
		DashReleased = false;
		TriggerPowerUpPressed = false;
	}
}
