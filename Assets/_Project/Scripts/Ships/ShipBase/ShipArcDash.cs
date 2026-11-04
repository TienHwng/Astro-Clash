using Abilities;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;

public struct ArcDashAbilityArgs : IAbilityArgs {
	public Vector2 pivot;
	public ArcDashDirection direction;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter {
		serializer.SerializeValue(ref pivot);
		serializer.SerializeValue(ref direction);
	}

	public ArcDashAbilityArgs(Vector2 pivot, ArcDashDirection direction) {
		this.pivot = pivot;
		this.direction = direction;
	}

}

public enum ArcDashDirection {
	CounterClockwise = 1,
	Clockwise = -1
}

// The DASH ability: a short, straight burst toward the point in the args (only its direction is used), then a stop.
// It used to orbit around that point, which was hard to steer; the class, its RPCs and their arguments keep their
// old names so nothing in the prefabs or the network messages has to change.
public class ShipArcDash : AbilityBase<ArcDashAbilityArgs> {
	[Header("Dash Settings")]
	[SerializeField] private TriggerForwarder2D triggerForwarder;

	private Rigidbody2D rb;
	private ShipStatsSO stats;

	// Every dash covers DashDistance at stats.arcDashSpeed (about a quarter of a second), unless a wall or an
	// enemy stops it first.
	public const float DashDistance = 6f;

	private Vector2 dashStart;
	private Vector2 dashDirection;
	private float travelled;

	private const float InterruptKnockback = 6f;

	// Dash stamina: every dash costs one third of the bar (three in a row from full), and the bar refills from
	// empty in arcDashCooldown seconds. Every machine runs the same numbers from the start RPC, so the HUD needs
	// nothing extra over the network; only the host's value decides whether a dash may start.
	public const int DashesInFullBar = 3;
	public const float DashCost = 1f / DashesInFullBar;
	public const float MinEnergyToStart = DashCost - 0.001f; // so float rounding never costs the third dash

	// 0 = empty, 1 = full.
	public float Energy { get; private set; } = 1f;
	public bool CanStart => Energy >= MinEnergyToStart;

	private bool endSent;
	private CircleCollider2D hull;

	public override void Init(ShipController player, ShipNetwork network) {
		base.Init(player, network);
		rb = player.rb;
		foreach (CircleCollider2D circle in rb.GetComponents<CircleCollider2D>()) {
			if (!circle.isTrigger) hull = circle;
		}
		stats = player.stats;
		duration = stats.arcDashDuration; // a safety limit; a dash normally ends after DashDistance
		cooldown = 0f; // the stamina bar decides when a dash may start

		triggerForwarder.OnTriggerEnter2DEvent += OnDashCollision;
	}

	private void Update() {
		if (stats == null || isActive) return;
		Energy = Mathf.Min(1f, Energy + Time.deltaTime / Mathf.Max(0.05f, stats.arcDashCooldown));
	}

	public override void ClientActivate() {
		base.ClientActivate();
		Energy = Mathf.Max(0f, Energy - DashCost);
		endSent = false;
	}

	// Server only: a hit while dashing stops the dash and knocks the ship back, so a dash can be answered.
	public void ServerInterrupt() {
		if (!network.IsServer || !isActive) return;

		Vector2 knock = rb.linearVelocity.sqrMagnitude > 0.01f ? -rb.linearVelocity.normalized : -(Vector2)transform.up;
		ServerDeactivate();
		InterruptKnockbackClientRpc(knock);
	}

	[ClientRpc]
	private void InterruptKnockbackClientRpc(Vector2 direction) {
		rb.AddForce(direction * InterruptKnockback, ForceMode2D.Impulse);
		GameEffects.HitSparks(rb.position);
	}

	// The dash heads from where the ship is toward `args.pivot`.
	private void InitArgs(ArcDashAbilityArgs args) {
		dashStart = rb.position;
		Vector2 toward = args.pivot - dashStart;
		dashDirection = toward.sqrMagnitude > 0.0001f ? toward.normalized : (Vector2)transform.up;
		travelled = 0f;
	}

	protected override bool ServerActivate(ArcDashAbilityArgs args) {
		if (!network.IsServer) return false;
		if (triggerForwarder.IsOnTrigger) return false;
		if (MatchManager.Instance != null && MatchManager.Instance.IsCountingDown) return false;
		if (owner.health != null && owner.health.IsPilot.Value) return false; // pilots cannot dash
		if (!CanStart) return false;

		PlayerSnapshot snapshot = owner.CaptureSnapshot();
		ArcDashActivateClientRpc(args, snapshot);

		return true;
	}

	[ClientRpc]
	public void ArcDashActivateClientRpc(ArcDashAbilityArgs args, PlayerSnapshot snapshot) {
		owner.SyncPlayerSnapshot(snapshot);
		InitArgs(args);
		ClientActivate();
		owner.cameraPivotHandler.SetCameraPivot(dashStart + dashDirection * DashDistance);
		if (network != null && network.IsOwner && !network.IsBot) Haptics.Play(Haptics.Strength.Light);
	}

	protected override bool ServerDeactivate() {
		if (!network.IsServer) return false;

		PlayerSnapshot snapshot = owner.CaptureSnapshot();
		ArcDashDeactivateClientRpc(snapshot);

		return true;
	}

	[ClientRpc]
	public void ArcDashDeactivateClientRpc(PlayerSnapshot snapshot) {
		owner.SyncPlayerSnapshot(snapshot);
		rb.linearVelocity = Vector3.zero;
		ClientDeactivate();
		owner.cameraPivotHandler.ResetCameraPivot();
	}

	[ServerRpc]
	public void ServerTryActivateServerRpc(ArcDashAbilityArgs args) {
		ServerTryActivate(args);
	}

	// Kept for the network protocol. A straight dash always runs its course, so letting go of DASH does nothing.
	[ServerRpc]
	public void ServerTryDeactivateServerRpc() {
	}

	// Kept for the network protocol; straight dashes have no orbit direction.
	[ServerRpc]
	public void SetDirectionServerRpc(ArcDashDirection newDirection) {
	}

	public void FixedTick() {
		if (!isActive) return;

		float step = Mathf.Min(stats.arcDashSpeed * Time.fixedDeltaTime, DashDistance - travelled);
		Vector2 next = dashStart + dashDirection * (travelled + step);

		// MovePosition places the ship without asking physics, so check for walls on the way and stop short of them.
		bool blocked = step <= 0f || HitsWall(rb.position, next);
		if (!blocked) {
			travelled += step;
			rb.MovePosition(next);
			rb.angularVelocity = 0f;
		}

		// The host ends the dash (once) when it has gone the full distance or hit a wall.
		if ((blocked || travelled >= DashDistance - 0.001f) && network != null && network.IsServer && !endSent) {
			endSent = true;
			ServerDeactivate();
		}
	}

	// Walls, pillars and arena fences (solid, not moving) between two points, for a ship of this hull size.
	private bool HitsWall(Vector2 from, Vector2 to) {
		if (hull == null) return false;
		Vector2 move = to - from;
		float distance = move.magnitude;
		if (distance < 0.0001f) return false;

		float hullRadius = hull.radius * Mathf.Max(Mathf.Abs(hull.transform.lossyScale.x), Mathf.Abs(hull.transform.lossyScale.y));
		foreach (RaycastHit2D hit in Physics2D.CircleCastAll(from, hullRadius * 0.9f, move / distance, distance)) {
			Collider2D other = hit.collider;
			if (other == null || other.isTrigger) continue;
			Rigidbody2D body = other.attachedRigidbody;
			if (body != null && body.bodyType != RigidbodyType2D.Static) continue; // ships, bullets, pickups
			return true;
		}
		return false;
	}

	private void OnDashCollision(Collider2D collider) {
		if (!isActive) return;
		if (!network.IsServer) return;
		//Debug.Log("Arc Dash Collision with " + collider.name);

		if (collider.TryGetComponent<IDamageable>(out var damageable)) {
			damageable.TakeDamage(1, network != null ? network.PlayerId : OwnerClientId);
		}

		ServerDeactivate();
	}
}
