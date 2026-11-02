using UnityEngine;

public class ShipController : MonoBehaviour {
	[Title("Modules")]
	public ShipInputHandler input;
	public ShipMovement movement;
	public ShipCombat combat;
	public ShipAbilities abilities;
	public ShipCameraPivot cameraPivotHandler;
	public Health health;

	[Header("Data")]
	public ShipStatsSO stats;
	[HideInInspector] public Rigidbody2D rb;

	public void Init() {
		rb = GetComponent<Rigidbody2D>();

		input.Init(this);
		movement.Init(this);
		combat.Init(this);
		abilities.Init(this);
		// Classic mode plays with a single hull point; the pilot is the second life.
		health.Init(MatchRules.Mode == MatchMode.Classic ? MatchRules.ClassicHull : stats.maxHealth);
	}

	public PlayerSnapshot CaptureSnapshot() {
		return new PlayerSnapshot(
			position: rb.position,
			velocity: rb.linearVelocity
		);
	}

	public void SyncPlayerSnapshot(PlayerSnapshot playerState) {
		rb.position = playerState.position;
		rb.linearVelocity = playerState.velocity;
	}
}
