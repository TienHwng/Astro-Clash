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

	// How far ahead of the ship the ArcDash orbit centre is placed. Smaller means a tighter circle that hits fewer walls.
	private const float JoystickDashRadius = 5f;

	private Vector2 lastJoystickDir;
	private bool hasJoystickDir;

	// Aim assist for the joystick, which is much coarser than a mouse: an enemy within a narrow cone of the
	// aim line pulls the aim most of the way onto it. Only the aim point changes; the server still decides hits.
	private const float AssistRange = 16f;
	private const float AssistAngle = 12f;
	private const float AssistPull = 0.75f;

	// The ship aim assist is currently pulling towards, or null. Shown by ShipAimGuide.
	public ShipNetwork AimTarget { get; private set; }

	private ShipNetwork self;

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
			Vector2 aim = hasJoystickDir ? ApplyAimAssist(dir) : dir;
			if (!hasJoystickDir) AimTarget = null;
			// Aiming a laser or missile with POWER: the ship turns to the POWER direction instead.
			if (MobileControls.TryGetPowerAim(out Vector2 powerAim)) aim = ApplyAimAssist(powerAim);
			MouseWorldPos = (Vector2)transform.position + aim * JoystickAimDistance;
			DashPivot = (Vector2)transform.position + dir * JoystickDashRadius;
		} else {
			AimTarget = null;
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

			// DASH dragged toward a side orbits around a point on that side, turning the way that keeps the ship
			// moving where its nose points (so dragging left curves left). A plain press orbits ahead, as before.
			if (DashPressed) {
				DashDirection = ArcDashDirection.CounterClockwise;
				if (MobileControls.ConsumeDashAim(out Vector2 aim)) {
					DashPivot = (Vector2)transform.position + aim * JoystickDashRadius;
					Vector2 nose = transform.up;
					bool left = nose.x * aim.y - nose.y * aim.x >= 0f;
					DashDirection = left ? ArcDashDirection.CounterClockwise : ArcDashDirection.Clockwise;
				}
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

	private Vector2 ApplyAimAssist(Vector2 dir) {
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
			if (distance < 0.01f || distance > AssistRange) continue;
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
