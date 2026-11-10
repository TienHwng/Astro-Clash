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

	// Orbit direction for ArcDash, worked out from the way the DASH button was dragged.
	public ArcDashDirection DashDirection { get; private set; } = ArcDashDirection.CounterClockwise;

	// How far ahead of the ship the joystick direction is projected to make an aim point.
	private const float JoystickAimDistance = 10f;

	// The dash target sent to the host is this far out in the dash direction; only its direction matters
	// (a dash always covers ShipArcDash.DashDistance).
	private const float JoystickDashRadius = 5f;

	private Vector2 lastJoystickDir;
	private bool hasJoystickDir;

	// Aim assist for the joystick, which is much coarser than a mouse: an enemy within a narrow cone of the
	// aim line pulls the aim most of the way onto it. Only the aim point changes; the server still decides hits.
	private const float AssistRange = 16f;
	private const float AssistAngle = 12f;
	private const float AssistPull = 0.75f;
	private const float PowerAssistRange = 40f; // lasers and missiles reach much further than bullets

	// The ship aim assist is currently pulling towards, or null. Shown by ShipAimGuide.
	public ShipNetwork AimTarget { get; private set; }

	private ShipNetwork self;

	public void Tick() {
		// The on-screen controls are the game's controls. In the Unity Editor the keyboard also works, for testing.
		bool useTouchControls = MobileControls.IsActive;

		if (useTouchControls) {
			// The joystick only steers the aim; the ship keeps its last heading when released.
			Vector2 joystick = MobileControls.AimInput;
			if (joystick.sqrMagnitude > 0.0001f) {
				lastJoystickDir = joystick.normalized;
				hasJoystickDir = true;
			}
			Vector2 dir = hasJoystickDir ? lastJoystickDir : (Vector2)transform.up;
			Vector2 aim = hasJoystickDir ? ApplyAimAssist(dir) : dir;
			if (!hasJoystickDir) AimTarget = null;
			// Aiming a laser or missile with POWER: the ship turns to the POWER direction instead.
			if (MobileControls.TryGetPowerAim(out Vector2 powerAim)) aim = ApplyAimAssist(powerAim, PowerAssistRange);
			MouseWorldPos = (Vector2)transform.position + aim * JoystickAimDistance;
			DashPivot = (Vector2)transform.position + dir * JoystickDashRadius;
		} else {
			AimTarget = null;
			MouseWorldPos = Utils.GetMouseWorldPosition();
			DashPivot = MouseWorldPos;
		}

		if (useTouchControls) {
			ShootPressed = MobileControls.ConsumeFire();
			DashPressed = MobileControls.ConsumeDashPressed();
			DashReleased = MobileControls.ConsumeDashReleased();
			TriggerPowerUpPressed = MobileControls.ConsumePowerUp();
#if UNITY_EDITOR
			// Editor-only test keys: Enter fires, Space dashes, Q or ' uses the item.
			Keyboard keyboard = Keyboard.current;
			if (keyboard != null) {
				ShootPressed |= keyboard.enterKey.wasPressedThisFrame;
				DashPressed |= keyboard.spaceKey.wasPressedThisFrame || dashAction.WasPressedThisFrame();
				DashReleased |= keyboard.spaceKey.wasReleasedThisFrame || dashAction.WasReleasedThisFrame();
				TriggerPowerUpPressed |= keyboard.quoteKey.wasPressedThisFrame || triggerPowerUpAction.WasPressedThisFrame();
			}
#endif

			// DASH dragged that way dashes that way; a tap dashes the way the ship faces.
			if (DashPressed) {
				Vector2 dashWay = MobileControls.ConsumeDashAim(out Vector2 aim) ? aim : (Vector2)transform.up;
				DashPivot = (Vector2)transform.position + dashWay * JoystickDashRadius;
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

	private Vector2 ApplyAimAssist(Vector2 dir, float range = AssistRange) {
		AimTarget = null;
		if (!GameSettings.AimAssist) return dir;
		if (self == null) self = GetComponentInParent<ShipNetwork>();

		Vector2 origin = transform.position;
		float bestScore = float.MaxValue;
		Vector2 bestDir = dir;
		foreach (ShipNetwork other in ShipNetwork.All) {
			if (other == null || other == self || !other.IsSpawned || !other.isActiveAndEnabled) continue;
			ShipController controller = other.GetComponent<ShipController>();
			if (controller != null && controller.health != null && controller.health.IsDead) continue;

			Vector2 toOther = (Vector2)other.transform.position - origin;
			float distance = toOther.magnitude;
			if (distance < 0.01f || distance > range) continue;
			float angle = Vector2.Angle(dir, toOther);
			if (angle > AssistAngle) continue;

			// Prefer the ship closest to the aim line, then the nearer one.
			float score = angle + distance * 0.5f;
			if (score < bestScore) {
				bestScore = score;
				bestDir = toOther / distance;
				AimTarget = other;
			}
		}

		return AimTarget == null ? dir : ((Vector2)Vector3.Slerp(dir, bestDir, AssistPull)).normalized;
	}

	public void ClearFrameInput() {
		ShootPressed = false;
		DashPressed = false;
		DashReleased = false;
		TriggerPowerUpPressed = false;
	}
}
