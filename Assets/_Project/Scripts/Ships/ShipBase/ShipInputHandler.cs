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
		if (IsOwner && !IsBotShip()) inputActions.FindActionMap("Player").Enable();
	}

	public override void OnNetworkDespawn() {
		// Bots are owned by the host too; a bot dying must not switch off the host's own controls.
		if (IsOwner && !IsBotShip()) inputActions.FindActionMap("Player").Disable();
	}

	private void Awake() {
		shootAction = inputActions.FindActionMap("Player").FindAction("Shoot");
		dashAction = inputActions.FindActionMap("Player").FindAction("Dash");
		triggerPowerUpAction = inputActions.FindActionMap("Player").FindAction("TriggerPowerUp");
	}

	private bool IsBotShip() {
		ShipNetwork network = GetComponentInParent<ShipNetwork>();
		return network != null && network.IsBot;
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
	public Vector2 DashPivot { get; private set; }

	// Orbit direction for ArcDash. Drag the DASH button up for clockwise, down for counter-clockwise.
	public ArcDashDirection DashDirection { get; private set; } = ArcDashDirection.CounterClockwise;
	public bool DashDirectionChanged { get; private set; }

	// How far ahead of the ship the joystick direction is projected to make an aim point.
	private const float JoystickAimDistance = 10f;

	// How far ahead of the ship the ArcDash orbit centre is placed. Smaller means a tighter circle that hits fewer walls.
	private const float JoystickDashRadius = 5f;

	private Vector2 lastJoystickDir;
	private bool hasJoystickDir;

	public void Tick() {
		// The on-screen joystick and FIRE button are used on every platform; WASD drives the joystick on PC.
		bool useTouchControls = MobileControls.IsActive;

		if (useTouchControls) {
			// The joystick only steers the aim; the ship keeps its last heading when released.
			Vector2 joystick = MobileControls.AimInput;
			if (joystick.sqrMagnitude > 0.0001f) {
				lastJoystickDir = joystick.normalized;
				hasJoystickDir = true;
			}
			Vector2 dir = hasJoystickDir ? lastJoystickDir : (Vector2)transform.up;
			MouseWorldPos = (Vector2)transform.position + dir * JoystickAimDistance;
			DashPivot = (Vector2)transform.position + dir * JoystickDashRadius;
		} else {
			MouseWorldPos = Utils.GetMouseWorldPosition();
			DashPivot = MouseWorldPos;
		}

		if (useTouchControls) {
			Keyboard keyboard = Keyboard.current;
			ShootPressed = MobileControls.ConsumeFire() || (keyboard != null && keyboard.enterKey.wasPressedThisFrame);
			DashPressed = MobileControls.ConsumeDashPressed() || dashAction.WasPressedThisFrame()
				|| (keyboard != null && keyboard.spaceKey.wasPressedThisFrame);
			DashReleased = MobileControls.ConsumeDashReleased() || dashAction.WasReleasedThisFrame()
				|| (keyboard != null && keyboard.spaceKey.wasReleasedThisFrame);
			TriggerPowerUpPressed = MobileControls.ConsumePowerUp() || triggerPowerUpAction.WasPressedThisFrame()
				|| (keyboard != null && keyboard.quoteKey.wasPressedThisFrame);

			// Every dash starts counter-clockwise until the button is dragged.
			if (DashPressed) DashDirection = ArcDashDirection.CounterClockwise;
			if (MobileControls.ConsumeDashDirection(out ArcDashDirection requested)) {
				DashDirectionChanged = !DashPressed && requested != DashDirection;
				DashDirection = requested;
			}
		} else {
			ShootPressed = shootAction.WasPressedThisFrame();
			DashPressed = dashAction.WasPressedThisFrame();
			DashReleased = dashAction.WasReleasedThisFrame();
			TriggerPowerUpPressed = triggerPowerUpAction.WasPressedThisFrame();
		}

		// A paused practice match ignores the controls.
		if (Time.timeScale <= 0f) ClearFrameInput();
	}

	public void ClearFrameInput() {
		ShootPressed = false;
		DashPressed = false;
		DashReleased = false;
		TriggerPowerUpPressed = false;
		DashDirectionChanged = false;
	}
}
